namespace Forethought.Models
{


    // Stores everything displayed in the interface, including calculated historical performance
    public class WatchlistItem
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string InvestmentType { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public decimal? LastPrice { get; set; }
        public double? AnnualGrowth { get; set; }
        public string Trend { get; set; } = string.Empty;
    }
}