/* =========================================================
   Forethought.DataLoader
   Loads the 40 investments from Data/investments.json into
   the Investments table, then downloads ~5 years of monthly
   ADJUSTED closing prices (corrected for stock splits and
   dividends) from Alpha Vantage into PriceHistory.

   dotnet run -- refresh   replaces older unadjusted prices with
   adjusted ones (resumes the next day after the daily limit).

   The free Alpha Vantage plan allows about 25 requests per day,
   so this program stops at the limit. Run it again the next day
   and it will skip investments that already have prices.

   Secrets (set with dotnet user-secrets):
     AlphaVantage:ApiKey
     ConnectionStrings:ForethoughtDb
   ========================================================= */

using System.Globalization;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

const int DailyRequestLimit = 25;
const int YearsOfHistory = 5;
var delayBetweenRequests = TimeSpan.FromSeconds(15); // stays under the per-minute limit

// ---------- Configuration ----------
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var apiKey = config["AlphaVantage:ApiKey"];
var connectionString = config["ConnectionStrings:ForethoughtDb"];

if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Missing secrets. Set AlphaVantage:ApiKey and ConnectionStrings:ForethoughtDb with dotnet user-secrets.");
    return;
}

// ---------- Knowledge mode: dotnet run -- knowledge ----------
if (args.Contains("knowledge", StringComparer.OrdinalIgnoreCase))
{
    await LoadKnowledgeAsync(connectionString);
    return;
}

// ---------- Test modes ----------
//   dotnet run -- search "your question"
//   dotnet run -- ask "your question"          (with RAG)
//   dotnet run -- ask-norag "your question"    (without RAG, for comparison)
if (args.Length >= 2 && args[0] is "search" or "ask" or "ask-norag")
{
    var question = string.Join(" ", args.Skip(1));
    var searchService = new Forethought.Core.Services.SemanticSearchService(
        Forethought.Core.Services.AiServiceFactory.CreateEmbeddingGenerator(config), connectionString);

    try
    {
        if (args[0] == "search")
        {
            var results = await searchService.SearchAsync(question, topK: 5);
            Console.WriteLine($"Top {results.Count} matches for: \"{question}\"\n");
            foreach (var r in results)
                Console.WriteLine($"  {r.Similarity:F3} similarity | {r.RecordType,-10} | {r.Title}");
        }
        else
        {
            var rag = new Forethought.Core.Services.RagService(
                searchService, Forethought.Core.Services.AiServiceFactory.CreateChatClient(config));
            var answer = await rag.AskAsync(question, useRag: args[0] == "ask");

            Console.WriteLine($"Q: {question}  ({(answer.UsedRag ? "with RAG" : "without RAG")})\n");
            Console.WriteLine(answer.Answer);
            if (answer.UsedRag)
            {
                Console.WriteLine(answer.InsufficientEvidence ? "\n[Insufficient evidence]" : "\nSources used:");
                if (!answer.InsufficientEvidence)
                    for (int i = 0; i < answer.Sources.Count; i++)
                        Console.WriteLine($"  [{i + 1}] {answer.Sources[i].Title} - {answer.Sources[i].Source} ({answer.Sources[i].Similarity:F3})");
            }
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Invalid input: {ex.Message}");
    }
    return;
}

// ---------- Export mode: dotnet run -- export ----------
// Writes all data (including embeddings) to Database/02_SeedData.sql so a
// teammate can load the same data without API keys.
if (args.Contains("export", StringComparer.OrdinalIgnoreCase))
{
    var outputPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Database", "02_SeedData.sql"));
    await ExportSeedDataAsync(connectionString, outputPath);
    return;
}

// ---------- Embedding mode: dotnet run -- embed ----------
if (args.Contains("embed", StringComparer.OrdinalIgnoreCase))
{
    var openAiKey = config["OpenAI:ApiKey"];
    if (string.IsNullOrWhiteSpace(openAiKey))
    {
        Console.WriteLine("Missing OpenAI:ApiKey in user secrets.");
        return;
    }
    await GenerateEmbeddingsAsync(connectionString, openAiKey);
    return;
}

// ---------- Load investment list ----------
var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "investments.json");
var investments = JsonSerializer.Deserialize<List<InvestmentInfo>>(
    File.ReadAllText(jsonPath),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];

Console.WriteLine($"Loaded {investments.Count} investments from investments.json");

using var http = new HttpClient();
await using var connection = new SqlConnection(connectionString);
await connection.OpenAsync();

int requestsMade = 0;
int loaded = 0, skipped = 0, failed = 0;
bool refresh = args.Contains("refresh", StringComparer.OrdinalIgnoreCase);
if (refresh) Console.WriteLine("Refresh mode: replacing prices with adjusted closing prices.");
var cutoff = DateTime.Today.AddYears(-YearsOfHistory);

foreach (var inv in investments)
{
    // 1. Save or update the investment details (no API call needed)
    await UpsertInvestmentAsync(connection, inv);

    // 2. Skip if this investment already has prices.
    //    In refresh mode, only skip investments that already have ADJUSTED prices,
    //    so older unadjusted prices are replaced (and the refresh can resume next day).
    bool alreadyDone = refresh
        ? await HasAdjustedPricesAsync(connection, inv.Symbol)
        : await HasPricesAsync(connection, inv.Symbol);
    if (alreadyDone)
    {
        Console.WriteLine($"[skip] {inv.Symbol} already has {(refresh ? "adjusted " : "")}prices");
        skipped++;
        continue;
    }

    if (requestsMade >= DailyRequestLimit)
    {
        Console.WriteLine($"Reached the daily limit of {DailyRequestLimit} requests. Run again tomorrow to finish.");
        break;
    }

    if (requestsMade > 0)
        await Task.Delay(delayBetweenRequests);

    // 3. Download monthly ADJUSTED prices (corrected for stock splits and dividends)
    var url = "https://www.alphavantage.co/query?function=TIME_SERIES_MONTHLY_ADJUSTED" +
              $"&symbol={Uri.EscapeDataString(inv.ApiSymbol)}&apikey={apiKey}";

    string body;
    try
    {
        body = await http.GetStringAsync(url);
        requestsMade++;
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"[fail] {inv.Symbol}: network error - {ex.Message}");
        failed++;
        continue;
    }

    using var doc = JsonDocument.Parse(body);
    var root = doc.RootElement;

    if (root.TryGetProperty("Monthly Adjusted Time Series", out var series))
    {
        var prices = new List<(DateTime Date, decimal Close)>();
        foreach (var month in series.EnumerateObject())
        {
            var date = DateTime.Parse(month.Name, CultureInfo.InvariantCulture);
            if (date < cutoff) continue;

            var closeText = month.Value.GetProperty("5. adjusted close").GetString();
            if (decimal.TryParse(closeText, NumberStyles.Number, CultureInfo.InvariantCulture, out var close))
                prices.Add((date, close));
        }

        if (prices.Count == 0)
        {
            Console.WriteLine($"[fail] {inv.Symbol}: no prices in the last {YearsOfHistory} years, kept existing prices");
            failed++;
            continue;
        }

        // Only replaces old prices once the new ones downloaded successfully
        await SavePricesAsync(connection, inv.Symbol, prices);
        await MarkAdjustedAsync(connection, inv.Symbol);
        Console.WriteLine($"[ok]   {inv.Symbol}: saved {prices.Count} adjusted monthly prices");
        loaded++;
    }
    else if (root.TryGetProperty("Error Message", out _))
    {
        Console.WriteLine($"[fail] {inv.Symbol}: Alpha Vantage does not recognise symbol '{inv.ApiSymbol}'");
        failed++;
    }
    else if (root.TryGetProperty("Note", out var note) || root.TryGetProperty("Information", out note))
    {
        // Rate limit or plan message - stop so we don't waste requests
        Console.WriteLine($"[stop] Alpha Vantage says: {note.GetString()}");
        break;
    }
    else
    {
        Console.WriteLine($"[fail] {inv.Symbol}: unexpected response");
        failed++;
    }
}

Console.WriteLine();
Console.WriteLine($"Done. Loaded: {loaded}, Already had prices: {skipped}, Failed: {failed}, API requests used: {requestsMade}");

// ---------- Database helpers ----------

static async Task UpsertInvestmentAsync(SqlConnection conn, InvestmentInfo inv)
{
    // Updates details if the investment exists, otherwise inserts it.
    // The Embedding column is left alone so it isn't wiped on re-runs.
    const string sql = """
        IF EXISTS (SELECT 1 FROM Investments WHERE Symbol = @Symbol)
            UPDATE Investments
            SET Name = @Name, Type = @Type, Market = @Market,
                Sector = @Sector, Description = @Description
            WHERE Symbol = @Symbol;
        ELSE
            INSERT INTO Investments (Symbol, Name, Type, Market, Sector, Description)
            VALUES (@Symbol, @Name, @Type, @Market, @Sector, @Description);
        """;

    await using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@Symbol", inv.Symbol);
    cmd.Parameters.AddWithValue("@Name", inv.Name);
    cmd.Parameters.AddWithValue("@Type", inv.Type);
    cmd.Parameters.AddWithValue("@Market", inv.Market);
    cmd.Parameters.AddWithValue("@Sector", (object?)inv.Sector ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Description", inv.Description);
    await cmd.ExecuteNonQueryAsync();
}

static async Task<bool> HasPricesAsync(SqlConnection conn, string symbol)
{
    await using var cmd = new SqlCommand("SELECT COUNT(*) FROM PriceHistory WHERE Symbol = @Symbol", conn);
    cmd.Parameters.AddWithValue("@Symbol", symbol);
    var count = (int)(await cmd.ExecuteScalarAsync() ?? 0);
    return count > 0;
}

static async Task<bool> HasAdjustedPricesAsync(SqlConnection conn, string symbol)
{
    await using var cmd = new SqlCommand(
        "SELECT COUNT(*) FROM Investments i WHERE i.Symbol = @Symbol AND i.Source = @Source " +
        "AND EXISTS (SELECT 1 FROM PriceHistory p WHERE p.Symbol = i.Symbol)", conn);
    cmd.Parameters.AddWithValue("@Symbol", symbol);
    cmd.Parameters.AddWithValue("@Source", "Alpha Vantage (adjusted)");
    return (int)(await cmd.ExecuteScalarAsync() ?? 0) > 0;
}

static async Task MarkAdjustedAsync(SqlConnection conn, string symbol)
{
    await using var cmd = new SqlCommand("UPDATE Investments SET Source = @Source WHERE Symbol = @Symbol", conn);
    cmd.Parameters.AddWithValue("@Source", "Alpha Vantage (adjusted)");
    cmd.Parameters.AddWithValue("@Symbol", symbol);
    await cmd.ExecuteNonQueryAsync();
}

static async Task SavePricesAsync(SqlConnection conn, string symbol, List<(DateTime Date, decimal Close)> prices)
{
    await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();
    try
    {
        // Replace, never duplicate: remove this investment's old prices in the same transaction
        await using (var del = new SqlCommand("DELETE FROM PriceHistory WHERE Symbol = @Symbol", conn, tx))
        {
            del.Parameters.AddWithValue("@Symbol", symbol);
            await del.ExecuteNonQueryAsync();
        }

        foreach (var (date, close) in prices)
        {
            await using var cmd = new SqlCommand(
                "INSERT INTO PriceHistory (Symbol, PriceDate, ClosePrice) VALUES (@Symbol, @Date, @Close)",
                conn, tx);
            cmd.Parameters.AddWithValue("@Symbol", symbol);
            cmd.Parameters.Add("@Date", System.Data.SqlDbType.Date).Value = date;
            var closeParam = cmd.Parameters.Add("@Close", System.Data.SqlDbType.Decimal);
            closeParam.Precision = 18;
            closeParam.Scale = 4;
            closeParam.Value = close;
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }
    catch
    {
        await tx.RollbackAsync();
        throw;
    }
}

static async Task LoadKnowledgeAsync(string connectionString)
{
    // Loads Data/knowledge.json into KnowledgeRecords.
    // Matches records by Title: existing ones are updated (and their
    // embedding cleared so it gets regenerated), new ones are inserted.
    var path = Path.Combine(AppContext.BaseDirectory, "Data", "knowledge.json");
    var records = JsonSerializer.Deserialize<List<KnowledgeInfo>>(
        File.ReadAllText(path),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];

    await using var conn = new SqlConnection(connectionString);
    await conn.OpenAsync();

    const string sql = """
        IF EXISTS (SELECT 1 FROM KnowledgeRecords WHERE Title = @Title)
            UPDATE KnowledgeRecords
            SET Category = @Category, Content = @Content, Source = @Source,
                Embedding = CASE WHEN Content = @Content THEN Embedding ELSE NULL END
            WHERE Title = @Title;
        ELSE
            INSERT INTO KnowledgeRecords (Title, Category, Content, Source)
            VALUES (@Title, @Category, @Content, @Source);
        """;

    foreach (var r in records)
    {
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Title", r.Title);
        cmd.Parameters.AddWithValue("@Category", r.Category);
        cmd.Parameters.AddWithValue("@Content", r.Content);
        cmd.Parameters.AddWithValue("@Source", r.Source);
        await cmd.ExecuteNonQueryAsync();
    }

    Console.WriteLine($"Saved {records.Count} knowledge records to KnowledgeRecords.");
}

static async Task ExportSeedDataAsync(string connectionString, string outputPath)
{
    static string Str(object value) => value is DBNull ? "NULL" : "N'" + value.ToString()!.Replace("'", "''") + "'";
    static string Vec(object value) => value is DBNull ? "NULL" : $"CAST(N'{value}' AS VECTOR(1536))";

    await using var conn = new SqlConnection(connectionString);
    await conn.OpenAsync();
    await using var writer = new StreamWriter(outputPath, false, new System.Text.UTF8Encoding(false));

    await writer.WriteLineAsync("/* Forethought seed data - generated by Forethought.DataLoader (dotnet run -- export)");
    await writer.WriteLineAsync("   Run after 01_CreateTables.sql:");
    await writer.WriteLineAsync("   sqlcmd -S \"(localdb)\\MSSQLLocalDB\" -d ForethoughtDb -i Database\\02_SeedData.sql */");
    await writer.WriteLineAsync("SET NOCOUNT ON;");
    await writer.WriteLineAsync("DELETE FROM Watchlist; DELETE FROM PriceHistory; DELETE FROM Investments; DELETE FROM KnowledgeRecords;");
    await writer.WriteLineAsync("GO");

    // KnowledgeRecords (keep the same Ids so sources match between laptops)
    int knowledge = 0;
    await writer.WriteLineAsync("SET IDENTITY_INSERT KnowledgeRecords ON;");
    await using (var cmd = new SqlCommand(
        "SELECT Id, Title, Category, Content, Source, CAST(Embedding AS NVARCHAR(MAX)) FROM KnowledgeRecords ORDER BY Id", conn))
    await using (var r = await cmd.ExecuteReaderAsync())
    {
        while (await r.ReadAsync())
        {
            await writer.WriteLineAsync(
                $"INSERT INTO KnowledgeRecords (Id, Title, Category, Content, Source, Embedding) VALUES " +
                $"({r.GetInt32(0)}, {Str(r[1])}, {Str(r[2])}, {Str(r[3])}, {Str(r[4])}, {Vec(r[5])});");
            knowledge++;
        }
    }
    await writer.WriteLineAsync("SET IDENTITY_INSERT KnowledgeRecords OFF;");
    await writer.WriteLineAsync("GO");

    // Investments
    int investments = 0;
    await using (var cmd = new SqlCommand(
        "SELECT Symbol, Name, Type, Market, Sector, Description, Source, CAST(Embedding AS NVARCHAR(MAX)) FROM Investments ORDER BY Symbol", conn))
    await using (var r = await cmd.ExecuteReaderAsync())
    {
        while (await r.ReadAsync())
        {
            await writer.WriteLineAsync(
                $"INSERT INTO Investments (Symbol, Name, Type, Market, Sector, Description, Source, Embedding) VALUES " +
                $"({Str(r[0])}, {Str(r[1])}, {Str(r[2])}, {Str(r[3])}, {Str(r[4])}, {Str(r[5])}, {Str(r[6])}, {Vec(r[7])});");
            investments++;
        }
    }
    await writer.WriteLineAsync("GO");

    // PriceHistory
    int prices = 0;
    await using (var cmd = new SqlCommand(
        "SELECT Symbol, PriceDate, ClosePrice FROM PriceHistory ORDER BY Symbol, PriceDate", conn))
    await using (var r = await cmd.ExecuteReaderAsync())
    {
        while (await r.ReadAsync())
        {
            await writer.WriteLineAsync(
                $"INSERT INTO PriceHistory (Symbol, PriceDate, ClosePrice) VALUES " +
                $"({Str(r[0])}, '{r.GetDateTime(1):yyyy-MM-dd}', {r.GetDecimal(2).ToString(CultureInfo.InvariantCulture)});");
            if (++prices % 500 == 0) await writer.WriteLineAsync("GO");
        }
    }
    await writer.WriteLineAsync("GO");
    await writer.WriteLineAsync("PRINT 'Forethought seed data loaded.';");

    Console.WriteLine($"Exported {knowledge} knowledge records, {investments} investments and {prices} prices to:");
    Console.WriteLine($"  {outputPath}");
}

static async Task GenerateEmbeddingsAsync(string connectionString, string openAiKey)
{
    // Uses Microsoft.Extensions.AI with OpenAI's text-embedding-3-small model
    // (1536 dimensions) to embed every record that doesn't have an embedding yet.
    IEmbeddingGenerator<string, Embedding<float>> generator =
        new OpenAI.OpenAIClient(openAiKey)
            .GetEmbeddingClient("text-embedding-3-small")
            .AsIEmbeddingGenerator();

    await using var conn = new SqlConnection(connectionString);
    await conn.OpenAsync();

    // Knowledge records: embed title + content
    var knowledge = await ReadRowsAsync(conn,
        "SELECT CAST(Id AS NVARCHAR(20)), Title + '. ' + Content FROM KnowledgeRecords WHERE Embedding IS NULL");
    await EmbedAndSaveAsync(conn, generator, knowledge,
        "UPDATE KnowledgeRecords SET Embedding = CAST(@Vector AS VECTOR(1536)) WHERE Id = @Key");
    Console.WriteLine($"Embedded {knowledge.Count} knowledge records.");

    // Investments: embed name, symbol, type, market, sector and description
    var investments = await ReadRowsAsync(conn, """
        SELECT Symbol,
               Name + ' (' + Symbol + ') - ' + Type + ', ' +
               CASE Market WHEN 'CA' THEN 'Canadian' ELSE 'U.S.' END + ' market, ' +
               ISNULL(Sector, '') + '. ' + Description
        FROM Investments WHERE Embedding IS NULL
        """);
    await EmbedAndSaveAsync(conn, generator, investments,
        "UPDATE Investments SET Embedding = CAST(@Vector AS VECTOR(1536)) WHERE Symbol = @Key");
    Console.WriteLine($"Embedded {investments.Count} investments.");
}

static async Task<List<(string Key, string Text)>> ReadRowsAsync(SqlConnection conn, string sql)
{
    var rows = new List<(string, string)>();
    await using var cmd = new SqlCommand(sql, conn);
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
        rows.Add((reader.GetString(0), reader.GetString(1)));
    return rows;
}

static async Task EmbedAndSaveAsync(
    SqlConnection conn,
    IEmbeddingGenerator<string, Embedding<float>> generator,
    List<(string Key, string Text)> rows,
    string updateSql)
{
    const int batchSize = 50;
    for (int i = 0; i < rows.Count; i += batchSize)
    {
        var batch = rows.Skip(i).Take(batchSize).ToList();
        var embeddings = await generator.GenerateAsync(batch.Select(r => r.Text));

        for (int j = 0; j < batch.Count; j++)
        {
            // SQL Server accepts a vector as a JSON array string, e.g. "[0.1,0.2,...]"
            var vectorJson = "[" + string.Join(",",
                embeddings[j].Vector.ToArray().Select(v => v.ToString("R", CultureInfo.InvariantCulture))) + "]";

            await using var cmd = new SqlCommand(updateSql, conn);
            cmd.Parameters.Add("@Vector", System.Data.SqlDbType.NVarChar, -1).Value = vectorJson;
            cmd.Parameters.AddWithValue("@Key", batch[j].Key);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}

// ---------- Models ----------

record KnowledgeInfo(string Title, string Category, string Content, string Source);

record InvestmentInfo(
    string Symbol,      // symbol stored in our database, e.g. VFV.TO or AAPL
    string ApiSymbol,   // symbol Alpha Vantage expects, e.g. VFV.TRT for Toronto
    string Name,
    string Type,        // Stock or ETF
    string Market,      // CA or US
    string? Sector,
    string Description);
