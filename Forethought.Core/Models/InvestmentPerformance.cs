namespace Forethought.Core.Models
{
    public class InvestmentPerformance
    {
        public string Symbol { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal StartPrice { get; set; }

        public decimal EndPrice { get; set; }

        public double TotalReturn { get; set; }

        public double AverageMonthlyReturn { get; set; }

        public double Volatility { get; set; }

        public decimal HighestPrice { get; set; }

        public decimal LowestPrice { get; set; }
    }
}