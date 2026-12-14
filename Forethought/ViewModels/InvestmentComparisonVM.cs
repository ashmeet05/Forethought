using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forethought.Core.Services;
using Forethought.Core.Models;
using Forethought.Models;

namespace Forethought.ViewModels
{
    public partial class InvestmentComparisonVM : ObservableObject
    {
        [ObservableProperty]
        private List<string> investments = new();

        [ObservableProperty]
        private string? firstSymbol;                      // Investment A

        [ObservableProperty]
        private string? secondSymbol;                     // Investment B

        [ObservableProperty]
        private List<InvestmentPerformance> results = new();

        // Comparison advantages table properties
        [ObservableProperty]
        private List<ComparisonRow> comparisonRows = new();

        [ObservableProperty]
        private string firstInvestmentSymbol = string.Empty;

        [ObservableProperty]
        private string secondInvestmentSymbol = string.Empty;


        [ObservableProperty]
        private List<ComparisonRow> summaryRows = new();        // comparison summary visual enhancement

        [ObservableProperty]
        private string interpretation = string.Empty;           // explanation of results for begginers

        [ObservableProperty]
        private string status = string.Empty;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private bool hasResults;                            // visibility property

        // Load available investments from the database.
        public async Task LoadInvestmentsAsync()
        {
            try
            {
                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                Investments = await service.GetInvestmentSymbolsAsync();
            }
            catch (Exception ex)
            {
                Status = ex.Message;
            }
        }

        [RelayCommand]
        private async Task CompareAsync()
        {
            if (string.IsNullOrWhiteSpace(FirstSymbol) ||
                string.IsNullOrWhiteSpace(SecondSymbol))
            {
                Status = "Please Select Two Investments.";
                return;
            }

            try
            {
                IsBusy = true;
                HasResults = false;
                Status = "Comparing investments...";
                Results = new List<InvestmentPerformance>();

                // prevent previus comparison results from remaining visible while a new comp is being processed
                ComparisonRows = new List<ComparisonRow>();
                SummaryRows = new List<ComparisonRow>();
                FirstInvestmentSymbol = string.Empty;
                SecondInvestmentSymbol = string.Empty;
                
                Interpretation = string.Empty;

                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                Results = await service.CompareInvestmentsAsync(
                FirstSymbol.Split(" - ")[0],
                SecondSymbol.Split(" - ")[0]);

                // Comparison table create
                BuildComparisonTable();
                BuildComparisonSummary();
                BuildInterpretation();

                HasResults = true;

                Status = "Comparison complete.";
            }
            catch (Exception ex)
            {
                Status = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }



        // Explain the comparison results in beginner-friendly language.
        private void BuildInterpretation()
        {
            InvestmentPerformance first = Results[0];
            InvestmentPerformance second = Results[1];

            string performanceExplanation;
            string volatilityExplanation;

            if (first.TotalReturn > second.TotalReturn)
            {
                performanceExplanation =
                    $"{first.Symbol} achieved a higher historical return than {second.Symbol}.";
            }
            else if (second.TotalReturn > first.TotalReturn)
            {
                performanceExplanation =
                    $"{second.Symbol} achieved a higher historical return than {first.Symbol}.";
            }
            else
            {
                performanceExplanation =
                    "Both investments achieved the same historical return.";
            }

            if (first.Volatility < second.Volatility)
            {
                volatilityExplanation =
                    $"{first.Symbol} experienced smaller monthly price fluctuations than {second.Symbol}.";
            }
            else if (second.Volatility < first.Volatility)
            {
                volatilityExplanation =
                    $"{second.Symbol} experienced smaller monthly price fluctuations than {first.Symbol}.";
            }
            else
            {
                volatilityExplanation =
                    "Both investments experienced similar levels of historical volatility.";
            }

            Interpretation =
                performanceExplanation + "\n\n" +
                volatilityExplanation + "\n\n" +
                "Higher historical returns indicate stronger past performance, " +
                "while lower volatility indicates more consistent monthly returns. " +
                "Neither guarantees better future performance.";
        }

        // Summarize the advantages of each investment.
        private void BuildComparisonSummary()
        {
            List<ComparisonRow> summary = new();

            foreach (ComparisonRow row in ComparisonRows)
            {
                if (row.Advantage != "-")
                {
                    summary.Add(row);
                }
            }

            SummaryRows = summary;
        }

        

        // Organize the investments A and B performance data into comparison rows.
        private void BuildComparisonTable()
        {
            InvestmentPerformance first = Results[0];
            InvestmentPerformance second = Results[1];

            FirstInvestmentSymbol = first.Symbol;
            SecondInvestmentSymbol = second.Symbol;

            ComparisonRows = new List<ComparisonRow>
    {
        new ComparisonRow
        {
            Metric = "Start Date",
            Explanation = GetMetricExplanation("Start Date"),
            FirstValue = $"{first.StartDate:yyyy-MM-dd}",
            SecondValue = $"{second.StartDate:yyyy-MM-dd}",
            Advantage = "-"
        },

        new ComparisonRow
        {
            Metric = "End Date",
            Explanation = GetMetricExplanation("End Date"),
            FirstValue = $"{first.EndDate:yyyy-MM-dd}",
            SecondValue = $"{second.EndDate:yyyy-MM-dd}",
            Advantage = "-"
        },

        new ComparisonRow
        {
            Metric = "Starting Price",
            Explanation = GetMetricExplanation("Starting Price"),
            FirstValue = $"${first.StartPrice:F2}",
            SecondValue = $"${second.StartPrice:F2}",
            Advantage = "-"
        },

        new ComparisonRow
        {
            Metric = "Ending Price",
            Explanation = GetMetricExplanation("Ending Price"),
            FirstValue = $"${first.EndPrice:F2}",
            SecondValue = $"${second.EndPrice:F2}",
            Advantage = "-"
        },

        CreateComparisonRow(
            "Overall Growth",
            first.TotalReturn,
            second.TotalReturn,
            true),

        CreateComparisonRow(
            "Average Monthly Growth",
            first.AverageMonthlyReturn,
            second.AverageMonthlyReturn,
            true),

        CreateComparisonRow(
            "Monthly Price Fluctuations",
            first.Volatility,
            second.Volatility,
            false),

        CreateComparisonRow(
            "Average Annual Growth",
            first.AnnualizedReturn,
            second.AnnualizedReturn,
            true),

        CreateComparisonRow(
            "Best Month",
            first.BestMonthlyReturn,
            second.BestMonthlyReturn,
            true),

        CreateComparisonRow(
            "Worst Month",
            first.WorstMonthlyReturn,
            second.WorstMonthlyReturn,
            true),

        CreateComparisonRow(
            "Months with Gains",
            first.PositiveMonthsPercentage,
            second.PositiveMonthsPercentage,
            true),

        CreateComparisonRow(
            "Largest Historical Decline",
            first.MaximumDrawdown,
            second.MaximumDrawdown,
            false),

        new ComparisonRow
        {
            Metric = "Highest Closing Price",
            Explanation = GetMetricExplanation("Highest Closing Price"),
            FirstValue = $"${first.HighestPrice:F2}",
            SecondValue = $"${second.HighestPrice:F2}",
            Advantage = "-"
        },

        new ComparisonRow
        {
            Metric = "Lowest Closing Price",
            Explanation = GetMetricExplanation("Lowest Closing Price"),
            FirstValue = $"${first.LowestPrice:F2}",
            SecondValue = $"${second.LowestPrice:F2}",
            Advantage = "-"
        }
    };
        }

        // Provide beginner-friendly explanations of each investment metric.
        private string GetMetricExplanation(string metric)
        {
            switch (metric)
            {
                case "Start Date":
                    return "The earliest date included in the historical comparison.";

                case "End Date":
                    return "The most recent date included in the historical comparison.";

                case "Starting Price":
                    return "The recorded closing price at the beginning of the comparison period.";

                case "Ending Price":
                    return "The recorded closing price at the end of the comparison period.";

                case "Overall Growth":
                    return "The total percentage increase or decrease in investment value over the historical period. Also known as historical return.";

                case "Average Monthly Growth":
                    return "The average percentage gain or loss across the months included in the comparison.";

                case "Monthly Price Fluctuations":
                    return "Also known as volatility. Measures how much monthly percentage returns vary. Lower values indicate more consistent historical returns.";

                case "Average Annual Growth":
                    return "Also known as CAGR. The equivalent annual growth rate if the investment grew at a consistent compounded rate.";

                case "Best Month":
                    return "The highest monthly percentage return recorded during the historical period.";

                case "Worst Month":
                    return "The lowest monthly percentage return recorded during the historical period.";

                case "Months with Gains":
                    return "The percentage of recorded monthly returns that were positive.";

                case "Largest Historical Decline":
                    return "Also known as maximum drawdown. The largest percentage decline from a previous peak to a subsequent low, based on monthly closing prices.";

                case "Highest Closing Price":
                    return "The highest recorded monthly closing price during the historical period.";

                case "Lowest Closing Price":
                    return "The lowest recorded monthly closing price during the historical period.";

                default:
                    return "No explanation available.";
            }
        }



        // Compare each category of a investment metric and determine which of the 2 investments has the advantage.
        private ComparisonRow CreateComparisonRow(
            string metric,
            double firstValue,
            double secondValue,
            bool higherIsBetter)
        {
            bool firstIsBetter;
            bool secondIsBetter;

            if (higherIsBetter)
            {
                firstIsBetter = firstValue > secondValue;
                secondIsBetter = secondValue > firstValue;
            }
            else
            {
                firstIsBetter = firstValue < secondValue;
                secondIsBetter = secondValue < firstValue;
            }

            string advantage = "Equal";

            if (firstIsBetter)
            {
                advantage = FirstInvestmentSymbol;
            }
            else if (secondIsBetter)
            {
                advantage = SecondInvestmentSymbol;
            }

            return new ComparisonRow
            {
                Metric = metric,
                Explanation = GetMetricExplanation(metric),
                FirstValue = $"{firstValue:F2}%",
                SecondValue = $"{secondValue:F2}%",
                Advantage = advantage,
                FirstIsBetter = firstIsBetter,
                SecondIsBetter = secondIsBetter
            };
        }

        // Clear the investment symbols and comparison results.
        [RelayCommand]
        private void Clear()
        {
            if (IsBusy)
            {
                return;
            }



            FirstSymbol = null;
            SecondSymbol = null;

            Results = new List<InvestmentPerformance>();
            ComparisonRows = new List<ComparisonRow>();
            SummaryRows = new List<ComparisonRow>();

            FirstInvestmentSymbol = string.Empty;
            SecondInvestmentSymbol = string.Empty;
            
            Interpretation = string.Empty;
            HasResults = false;


            Status = string.Empty;
        }
    }
}