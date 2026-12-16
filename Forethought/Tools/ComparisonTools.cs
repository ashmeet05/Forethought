using System.ComponentModel;
using System.Text;
using Forethought.Core.Services;

namespace Forethought.Tools
{
    public static class ComparisonTools
    {
        // Compare historical investment performance for Prometheus.
        [Description("Compare the historical performance and volatility of two investments.")]
        public static async Task<string> CompareInvestments(
            [Description("First investment symbol")] string firstSymbol,
            [Description("Second investment symbol")] string secondSymbol)
        {
            InvestmentComparisonService service =
                new InvestmentComparisonService(App.ConnectionString);

            // Breakpoint for testing investment comparison tool execution.
            var comparison = await service.CompareInvestmentsAsync(firstSymbol, secondSymbol);
            

            StringBuilder message = new StringBuilder();

            foreach (var investment in comparison)
            {
                message.AppendLine($"Investment: {investment.Symbol}");
                message.AppendLine($"Start date: {investment.StartDate:yyyy-MM-dd}");
                message.AppendLine($"End date: {investment.EndDate:yyyy-MM-dd}");
                message.AppendLine($"Historical price return: {investment.TotalReturn:F2}%");
                message.AppendLine($"Average monthly return: {investment.AverageMonthlyReturn:F2}%");
                message.AppendLine($"Monthly volatility: {investment.Volatility:F2}%");
                message.AppendLine($"Highest closing price: {investment.HighestPrice:F2}");
                message.AppendLine($"Lowest closing price: {investment.LowestPrice:F2}");
                message.AppendLine();
            }

            message.AppendLine("Source: Alpha Vantage adjusted closing price data.");
            message.AppendLine("Historical returns use closing prices adjusted for stock splits and dividends.");

            return message.ToString();
        }
    }
}