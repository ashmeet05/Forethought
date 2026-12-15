using Microsoft.Data.SqlClient;
using Forethought.Core.Models;

namespace Forethought.Core.Services
{
    public class WatchlistService
    {
        private readonly string _connectionString;                      // stores the connection to our Forethought database

        public WatchlistService(string connectionString)
        {
            _connectionString = connectionString;
        }


        // Adds an investment to the watchlist if it hasnt already been saved.
        public async Task<bool> AddInvestmentAsync(string symbol)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string query = @"
        INSERT INTO Watchlist (Symbol)
        SELECT @Symbol
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM Watchlist
            WHERE Symbol = @Symbol
        )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Symbol", symbol);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // Removes the selected investment from the watchlist.
        public async Task<bool> RemoveInvestmentAsync(string symbol)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string query = @"
        DELETE FROM Watchlist
        WHERE Symbol = @Symbol";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Symbol", symbol);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // Retrieves all investments the user has saved to their watchlist.
        public async Task<List<string>> GetWatchlistSymbolsAsync()
        {
            List<string> symbols = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string query = @"
        SELECT Symbol
        FROM Watchlist
        ORDER BY AddedDate DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                symbols.Add(reader.GetString(0));
            }

            return symbols;
        }

        // Retrieves the details of each investment saved in the watchlist.
        public async Task<List<WatchlistRecord>> GetWatchlistDetailsAsync()
        {
            List<WatchlistRecord> records = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            string query = @"
        SELECT i.Symbol, i.Name, i.Type, i.Market
        FROM Watchlist w
        INNER JOIN Investments i
            ON w.Symbol = i.Symbol
        ORDER BY w.AddedDate DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                records.Add(new WatchlistRecord
                {
                    Symbol = reader.GetString(0),
                    Name = reader.GetString(1),
                    InvestmentType = reader.GetString(2),
                    Market = reader.GetString(3)
                });
            }

            return records;
        }



    }
}