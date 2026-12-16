using System.ComponentModel;
using System.Text;
using Forethought.Core.Services;

namespace Forethought.Tools
{
    public static class ForecastTools
    {
        // Analyze historical trends and estimate future investment prices.
        //[Description("Analyze historical investment trends and estimate future prices using historical annual growth.")]

        // Analyze historical trends and estimate future investment values.
        [Description("Analyze historical investment trends and estimate future values using historical annual growth.")]
        public static async Task<string> ForecastInvestment(
            [Description("Investment symbol")] string symbol,
            [Description("Forecast period between 1 and 10 years")] int years)
        {
            InvestmentComparisonService service =
                new InvestmentComparisonService(App.ConnectionString);

            // Breakpoint for testing forecasting tool execution.
            var forecast = await service.GetForecastAsync(symbol, years);

            StringBuilder message = new StringBuilder();

            message.AppendLine($"Investment: {forecast.Symbol}");
            message.AppendLine($"Last price date: {forecast.LastPriceDate:yyyy-MM-dd}");
            message.AppendLine($"Last closing price: {forecast.LastPrice:F2}");
            message.AppendLine($"Historical annual growth: {forecast.HistoricalAnnualReturn:F2}%");
            message.AppendLine($"Historical trend: {forecast.Trend}");
            message.AppendLine($"Forecast period: {forecast.ForecastYears} years");
        //  message.AppendLine($"Estimated future price: {forecast.EstimatedFuturePrice:F2}");
            message.AppendLine($"Estimated future value: {forecast.EstimatedFuturePrice:F2}");
            message.AppendLine();
            // message.AppendLine("Source: Alpha Vantage historical price data.");
            message.AppendLine("Source: Alpha Vantage adjusted closing price data.");
            // message.AppendLine("Price returns exclude dividends.");
            message.AppendLine("Historical returns use closing prices adjusted for stock splits and dividends.");
            message.AppendLine("This projection is hypothetical and does not guarantee future performance.");

            return message.ToString();
        }
    }
}