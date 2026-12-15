namespace Forethought.Models
{

    // Each ForecastPoint object will represent 1 point on the projected growth chart
    public class ForecastPoint
    {
        public int Year { get; set; }
        public double EstimatedValue { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }
}