using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.AI;

namespace Forethought.Core.Services;

/// <summary>One search hit from the vector database.</summary>
/// <param name="RecordType">"Knowledge" or "Investment"</param>
/// <param name="Key">KnowledgeRecords.Id or Investments.Symbol</param>
/// <param name="Distance">Cosine distance (0 = identical meaning, larger = less similar)</param>
public record SearchResult(
    string RecordType,
    string Key,
    string Title,
    string Content,
    string Source,
    double Distance)
{
    /// <summary>Cosine similarity, shown to users as a score (1 = identical).</summary>
    public double Similarity => 1 - Distance;
}

/// <summary>
/// Semantic search: embeds the user's query with the same model used for the
/// dataset, then finds the closest records in SQL Server 2025 using
/// VECTOR_DISTANCE with cosine distance.
/// </summary>
public class SemanticSearchService
{
    public const int MaxQueryLength = 1000;
    public const int MaxTopK = 20;

    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;
    private readonly string _connectionString;

    public SemanticSearchService(IEmbeddingGenerator<string, Embedding<float>> generator, string connectionString)
    {
        _generator = generator;
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(
        string query, int topK = 5, CancellationToken cancellationToken = default)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Search query cannot be empty.", nameof(query));
        if (query.Length > MaxQueryLength)
            throw new ArgumentException($"Search query must be {MaxQueryLength} characters or fewer.", nameof(query));
        topK = Math.Clamp(topK, 1, MaxTopK);

        // 1. Embed the query
        var embedding = await _generator.GenerateAsync(query.Trim(), cancellationToken: cancellationToken);
        var vectorJson = ToVectorJson(embedding.Vector.ToArray());

        // 2. Search both searchable tables, ordered by cosine distance
        const string sql = """
            DECLARE @q VECTOR(1536) = CAST(@Vector AS VECTOR(1536));

            SELECT TOP (@TopK) RecordType, [Key], Title, Content, Source, Distance
            FROM (
                SELECT 'Knowledge' AS RecordType,
                       CAST(Id AS NVARCHAR(20)) AS [Key],
                       Title, Content, Source,
                       VECTOR_DISTANCE('cosine', Embedding, @q) AS Distance
                FROM KnowledgeRecords
                WHERE Embedding IS NOT NULL

                UNION ALL

                SELECT 'Investment',
                       Symbol,
                       Name + ' (' + Symbol + ')',
                       Description, Source,
                       VECTOR_DISTANCE('cosine', Embedding, @q)
                FROM Investments
                WHERE Embedding IS NOT NULL
            ) AS results
            ORDER BY Distance;
            """;

        var results = new List<SearchResult>();
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Vector", System.Data.SqlDbType.NVarChar, -1).Value = vectorJson;
        cmd.Parameters.Add("@TopK", System.Data.SqlDbType.Int).Value = topK;

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new SearchResult(
                RecordType: reader.GetString(0),
                Key: reader.GetString(1),
                Title: reader.GetString(2),
                Content: reader.GetString(3),
                Source: reader.GetString(4),
                Distance: Convert.ToDouble(reader.GetValue(5), CultureInfo.InvariantCulture)));
        }
        return results;
    }

    private static string ToVectorJson(float[] values) =>
        "[" + string.Join(",", values.Select(v => v.ToString("R", CultureInfo.InvariantCulture))) + "]";
}
