using Microsoft.Data.SqlClient;
using Forethought.Core.Models;

namespace Forethought.Core.Services
{
    public class InvestmentComparisonService
    {
        private readonly string connectionString;

        public InvestmentComparisonService(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Retrieve historical monthly closing prices for an investment.
        public async Task<List<HistoricalPrice>> GetPriceHistoryAsync(string symbol)
        {
            List<HistoricalPrice> prices = new List<HistoricalPrice>();

            using SqlConnection connection = new SqlConnection(connectionString);

            await connection.OpenAsync();

            string sql = """
                SELECT Symbol, PriceDate, ClosePrice
                FROM PriceHistory
                WHERE Symbol = @symbol
                ORDER BY PriceDate
                """;

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@symbol", symbol);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                prices.Add(new HistoricalPrice
                {
                    Symbol = reader.GetString(0),
                    PriceDate = reader.GetDateTime(1),
                    ClosePrice = reader.GetDecimal(2)
                });
            }

            return prices;
        }


        // Calculate historical performance using monthly closing prices.
        public async Task<InvestmentPerformance> GetPerformanceAsync(string symbol)
        {
            var prices = await GetPriceHistoryAsync(symbol);

            if (prices.Count < 2)
            {
                throw new ArgumentException("Not enough historical price data.");
            }

            decimal startPrice = prices[0].ClosePrice;
            decimal endPrice = prices[prices.Count - 1].ClosePrice;

            if (prices.Any(p => p.ClosePrice <= 0))
            {
                throw new ArgumentException("Invalid historical price data.");
            }

            // Calculate the overall percentage price change.
            double totalReturn = (double)((endPrice - startPrice) / startPrice) * 100;

            List<double> monthlyReturns = new List<double>();

            // Calculate the percentage return for each month.
            for (int i = 1; i < prices.Count; i++)
            {
                decimal previousPrice = prices[i - 1].ClosePrice;
                decimal currentPrice = prices[i].ClosePrice;

                double monthlyReturn =
                    (double)((currentPrice - previousPrice) / previousPrice) * 100;

                monthlyReturns.Add(monthlyReturn);
            }

            double averageReturn = monthlyReturns.Average();

            // Calculate monthly volatility using standard deviation.
            double variance = monthlyReturns.Average(
                r => Math.Pow(r - averageReturn, 2));


            double volatility = Math.Sqrt(variance);

            // Calculate the average compounded annual growth.
            double historicalYears =
                (prices[prices.Count - 1].PriceDate - prices[0].PriceDate).TotalDays / 365.25;

            double annualizedReturn =
                (Math.Pow((double)(endPrice / startPrice), 1 / historicalYears) - 1) * 100;

            // Identify the best and worst monthly returns.
            double bestMonthlyReturn = monthlyReturns.Max();
            double worstMonthlyReturn = monthlyReturns.Min();

            // Calculate the percentage of months with positive returns.
            double positiveMonthsPercentage =
                (double)monthlyReturns.Count(r => r > 0) / monthlyReturns.Count * 100;

            // Calculate the largest historical decline from a previous peak.
            decimal peakPrice = startPrice;
            double maximumDrawdown = 0;

            foreach (var price in prices)
            {
                if (price.ClosePrice > peakPrice)
                {
                    peakPrice = price.ClosePrice;
                }

                double drawdown =
                    (double)((peakPrice - price.ClosePrice) / peakPrice) * 100;

                if (drawdown > maximumDrawdown)
                {
                    maximumDrawdown = drawdown;
                }
            }

            return new InvestmentPerformance
            {
                Symbol = symbol,
                StartDate = prices[0].PriceDate,
                EndDate = prices[prices.Count - 1].PriceDate,
                StartPrice = startPrice,
                EndPrice = endPrice,
                TotalReturn = Math.Round(totalReturn, 2),
                AverageMonthlyReturn = Math.Round(averageReturn, 2),
                Volatility = Math.Round(volatility, 2),

                AnnualizedReturn = Math.Round(annualizedReturn, 2),
                BestMonthlyReturn = Math.Round(bestMonthlyReturn, 2),
                WorstMonthlyReturn = Math.Round(worstMonthlyReturn, 2),
                PositiveMonthsPercentage = Math.Round(positiveMonthsPercentage, 2),
                MaximumDrawdown = Math.Round(maximumDrawdown, 2),

                HighestPrice = prices.Max(p => p.ClosePrice),
                LowestPrice = prices.Min(p => p.ClosePrice)
            };
        }

        // Compare the historical performance of two different investments.
        public async Task<List<InvestmentPerformance>> CompareInvestmentsAsync(
            string firstSymbol, string secondSymbol)
        {
            if (string.IsNullOrWhiteSpace(firstSymbol) ||
                string.IsNullOrWhiteSpace(secondSymbol))
            {
                throw new ArgumentException("Two investment symbols are required.");
            }

            if (firstSymbol.ToUpper() == secondSymbol.ToUpper())
            {
                throw new ArgumentException("Please select two different investments.");
            }

            var firstInvestment = await GetPerformanceAsync(firstSymbol);
            var secondInvestment = await GetPerformanceAsync(secondSymbol);

            List<InvestmentPerformance> comparison = new List<InvestmentPerformance>();

            comparison.Add(firstInvestment);
            comparison.Add(secondInvestment);

            return comparison;
        }

        // Estimate future prices using historical compound annual growth.
        public async Task<InvestmentForecast> GetForecastAsync(
            string symbol, int years)
        {

            // Limits forecasts to 10 years because historical markt trends become less reliable over longer periods of time
            if (years <= 0 || years > 10)
            {
                throw new ArgumentException("Forecast period must be between 1 and 10 years.");
            }

            var prices = await GetPriceHistoryAsync(symbol);

            if (prices.Count < 12)
            {
                throw new ArgumentException("Not enough historical data for forecasting.");
            }

            decimal firstPrice = prices[0].ClosePrice;
            decimal lastPrice = prices[prices.Count - 1].ClosePrice;

            if (firstPrice <= 0 || lastPrice <= 0)
            {
                throw new ArgumentException("Invalid historical price data.");
            }

            // Calculate the historical investment period in years.
            double historicalYears =
                (prices[prices.Count - 1].PriceDate - prices[0].PriceDate).TotalDays / 365.25;

            // Calculate the compound annual growth rate (CAGR).
            double annualGrowth =
                Math.Pow((double)(lastPrice / firstPrice), 1 / historicalYears) - 1;

            // Estimate the future price using historical annual growth.
            double futurePrice =
                (double)lastPrice * Math.Pow(1 + annualGrowth, years);

            string trend = "Stable";

            if (annualGrowth > 0.01)
            {
                trend = "Upward";
            }
            else if (annualGrowth < -0.01)
            {
                trend = "Downward";
            }

            return new InvestmentForecast
            {
                Symbol = symbol,
                LastPriceDate = prices[prices.Count - 1].PriceDate,
                LastPrice = lastPrice,
                HistoricalAnnualReturn = Math.Round(annualGrowth * 100, 2),
                ForecastYears = years,
                EstimatedFuturePrice = Math.Round(futurePrice, 2),
                Trend = trend
            };
        }

        // Retrieve investment names and symbols for the selection dropdown comparisons menus.
        public async Task<List<string>> GetInvestmentSymbolsAsync()
        {
            List<string> investments = new List<string>();

            using SqlConnection connection = new SqlConnection(connectionString);

            await connection.OpenAsync();

            string sql = """
        SELECT Symbol, Name
        FROM Investments
        ORDER BY Name
        """;

            using SqlCommand command = new SqlCommand(sql, connection);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                investments.Add($"{reader.GetString(0)} - {reader.GetString(1)}");
            }

            return investments;
        }
    }
}