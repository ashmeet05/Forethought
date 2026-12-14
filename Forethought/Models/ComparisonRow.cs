namespace Forethought.Models
{
    public class ComparisonRow
    {
        public string Metric { get; set; } = string.Empty;

        public string Explanation { get; set; } = string.Empty;

        public string FirstValue { get; set; } = string.Empty;

        public string SecondValue { get; set; } = string.Empty;

        public string Advantage { get; set; } = string.Empty;

        public bool FirstIsBetter { get; set; }

        public bool SecondIsBetter { get; set; }
    }
}