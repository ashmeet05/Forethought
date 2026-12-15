namespace Forethought.Core.Models



{           // Stores investment details retrieved directly from the database
    public class WatchlistRecord
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string InvestmentType { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
    }
}