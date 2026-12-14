namespace Forethought.Core.Models
{
    public class InvestmentForecast
    {
        public string Symbol { get; set; } = string.Empty;

        public DateTime LastPriceDate { get; set; }

        public decimal LastPrice { get; set; }

        public double HistoricalAnnualReturn { get; set; }

        public int ForecastYears { get; set; }

        public double EstimatedFuturePrice { get; set; }

        public string Trend { get; set; } = string.Empty;
    }
}