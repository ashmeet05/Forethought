using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forethought.Core.Services;
using Forethought.Core.Models;
using Forethought.Models;
using System.Windows;
using System.Windows.Media;

namespace Forethought.ViewModels
{
    public partial class ForecastVM : ObservableObject
    {
        [ObservableProperty]
        private List<string> investments = new();

        [ObservableProperty]
        private string? selectedInvestment;

        [ObservableProperty]
        private string years = "3";

        [ObservableProperty]
        private InvestmentForecast? result;

        [ObservableProperty]
        private List<ForecastPoint> forecastPoints = new();             // stores the individual yearly values generated for the selected investment

        [ObservableProperty]
        private PointCollection chartLine = new();                      // stores the coords that WPF's element will use to draw the chart.

        [ObservableProperty]
        private double axisMaximum;                                     // store $ value on vertical y axis, highest value

        [ObservableProperty]
        private double axisUpper;                                       // store $ value on vertical y axis, 2/3 of max value

        [ObservableProperty]
        private double axisLower;                                       // store $ value on vertical y axis, 1/3 of max value

        [ObservableProperty]
        private string status = string.Empty;

        [ObservableProperty]
        private string interpretation = string.Empty;                   // store explanation of forecast results

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private bool hasResults;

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


        //  method generates a forecast for the selected investment and updates the results, chart and interpretation
        [RelayCommand]
        private async Task ForecastAsync()
        {
            HasResults = false;
            Result = null;
            ForecastPoints = new();
            ChartLine = new();
            Interpretation = string.Empty;

            if (string.IsNullOrWhiteSpace(SelectedInvestment))
            {
                Status = "Please select an investment.";
                return;
            }

            if (!int.TryParse(Years, out int forecastYears) ||
                forecastYears < 1 || forecastYears > 10)
            {
                Status = "Please enter a forecast period between 1 and 10 years.";
                return;
            }

            try
            {
                IsBusy = true;
                Status = "Generating forecast...";

                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                string symbol = SelectedInvestment.Split(" - ")[0];

                Result = await service.GetForecastAsync(symbol, forecastYears);

                BuildForecastPoints(Result);
                BuildInterpretation(Result);


                HasResults = true;
                Status = "Forecast complete.";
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

        // Calculate the estimated investment value for each forecast year.
        private void BuildForecastPoints(InvestmentForecast forecast)
        {
            List<ForecastPoint> points = new();

            double startingValue = (double)forecast.LastPrice;
            double annualGrowth = forecast.HistoricalAnnualReturn / 100.0;

            for (int year = 0; year <= forecast.ForecastYears; year++)
            {
                double estimatedValue = startingValue *
                    Math.Pow(1 + annualGrowth, year);

                if (year == forecast.ForecastYears)
                {
                    estimatedValue = (double)forecast.EstimatedFuturePrice;
                }

                points.Add(new ForecastPoint
                {
                    Year = year,
                    EstimatedValue = Math.Round(estimatedValue, 2)
                });
            }


            // This will find the value range so the forecast chart can scale automatically
            // double minimumValue = points.Min(p => p.EstimatedValue);
            double minimumValue = 0;
            double maximumValue = points.Max(p => p.EstimatedValue);
            double valueRange = maximumValue - minimumValue;

            if (valueRange == 0)
            {
                valueRange = 1;
            }

            // Calculates the dollar values for the Y-axis gridlines.
            AxisMaximum = valueRange;
            AxisUpper = valueRange * 2 / 3;
            AxisLower = valueRange / 3;

            // Calculates the position of each point on the chart
            foreach (ForecastPoint point in points)
            {
                point.X = 60 + (point.Year * 600.0 / forecast.ForecastYears);

                point.Y = 220 -
                    ((point.EstimatedValue - minimumValue) / valueRange * 180);
            }

            // Connecst the yearly forecast points to create the chart line
            PointCollection line = new();

            foreach (ForecastPoint point in points)
            {
                line.Add(new Point(point.X, point.Y));
            }

            ChartLine = line;

            ForecastPoints = points;
        }

        // Explains the forecast results in a way that beginners can understand.
        private void BuildInterpretation(InvestmentForecast forecast)
        {
            double startingValue = (double)forecast.LastPrice;
            double futureValue = (double)forecast.EstimatedFuturePrice;

            double percentageChange =
                ((futureValue - startingValue) / startingValue) * 100;

            string direction;

            if (percentageChange > 0)
            {
                direction = "increase";
            }
            else if (percentageChange < 0)
            {
                direction = "decrease";
            }
            else
            {
                direction = "change";
            }

            Interpretation =
                $"Based on its historical annual growth rate of " +
                $"{forecast.HistoricalAnnualReturn:F2}%, {forecast.Symbol} " +
                $"demonstrates a {forecast.Trend.ToLower()} historical trend.\n\n" +

                $"If this growth rate continues, its value could change from " +
                $"${startingValue:N2} to ${futureValue:N2} over the selected " +
                $"forecast period of {forecast.ForecastYears} year(s), " +
                $"representing an estimated {direction} of " +
                $"{Math.Abs(percentageChange):F2}%.\n\n" +

                "This projection assumes a constant annual growth rate and " +
                "does not account for future market conditions, economic events " +
                "or unexpected price fluctuations.";
        }

        // Clear the investment selection and forecast results.
        [RelayCommand]
        private void Clear()
        {
            if (IsBusy)
            {
                return;
            }

            SelectedInvestment = null;
            Years = "3";
            Result = null;
            ForecastPoints = new();
            ChartLine = new();
            Interpretation = string.Empty;
            HasResults = false;
            Status = string.Empty;
        }
    }
}