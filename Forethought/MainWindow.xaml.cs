using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Forethought.Agents;
using Forethought.Core.Services;
using Forethought.ViewModels;

namespace Forethought
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainWindowVM();

            // Loaded += MainWindow_Loaded;

        }

        // Test - Semantic Search - Successful
        /* 
       private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
       {
           try
           {
               var results = await App.SearchService.SearchAsync("What is a TFSA?", 5);

               StringBuilder message = new StringBuilder();

               foreach (var result in results)
               {
                   message.AppendLine($"{result.Title}:  {result.Similarity:F3}");
               }

               MessageBox.Show(message.ToString(), "Semantic Search Test");

           }
           catch (Exception ex)
           {
               MessageBox.Show(ex.Message, "Error");
           }
       }*/

        // RAG Test - Successful
        /* private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
         {
             try
             {
                 var result = await App.RagService.AskAsync("What is a TFSA?", true);

                 MessageBox.Show(result.Answer, "RAG Test");
             }
             catch (Exception ex) {
                 MessageBox.Show(ex.Message, "Error");
                     }
         }*/

        // Non-Rag Test - Successful
        /* private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
         {
             try
             {
                 var result = await App.RagService.AskAsync("What is a TFSA?", false);

                 MessageBox.Show(result.Answer, "Non-RAG Test");
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.Message, "Error");
             }
         }*/

        // Insufficient Evidence Test - Successful
        /*private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = await App.RagService.AskAsync("How do i repair a car engine?", true);

                MessageBox.Show(result.Answer, "Insufficent Evidence Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }*/

        // Prometheus Agent Test - Successful
        /* private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
         {
             try
             {
                 PrometheusAgent agent = new PrometheusAgent();

                 var prometheus = agent.CreateAgent();

                 var response = await prometheus.RunAsync("What is diversification in investing?");

                 MessageBox.Show(response.Text, "Prometheus Agent Test");
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.Message, "Error");
             }
         }*/


        // Investment Growth Tool Test - SUccessful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PrometheusAgent agent = new PrometheusAgent();

                var prometheus = agent.CreateAgent();

                var response = await prometheus.RunAsync(
                    "Calculate the growth of a $1000 investment over 10 years with an annual return of 6%.");

                MessageBox.Show(response.Text, "Investment Growth Tool Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        } */

        // Multi-Step Agent Test - Successful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PrometheusAgent agent = new PrometheusAgent();

                var prometheus = agent.CreateAgent();

                var response = await prometheus.RunAsync(
                    "Use SearchInvestments to explain what an ETF is, then use CalculateGrowth to calculate the value of a $5000 investment after 10 years at an assumed annual return of 7%.");

                MessageBox.Show(response.Text, "Multi-Step Agent Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }*/


        // Invalid Investment Parameters Test - Successful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PrometheusAgent agent = new PrometheusAgent();

                var prometheus = agent.CreateAgent();

                var response = await prometheus.RunAsync(
                    "Calculate the growth of a $5000 investment over 600 years at an annual return of 7%.");

                MessageBox.Show(response.Text, "Invalid Parameters Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        } */


        // Historical Price Retrieval Test - Successful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                var prices = await service.GetPriceHistoryAsync("AAPL");

                StringBuilder message = new StringBuilder();

                message.AppendLine($"Total records: {prices.Count}");
                message.AppendLine();

                foreach (var price in prices)
                {
                    message.AppendLine(
                        $"{price.Symbol} | {price.PriceDate:yyyy-MM-dd} | ${price.ClosePrice:F2}");
                }

                MessageBox.Show(message.ToString(), "Historical Price Retrieval Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        } */


        // Investment Performance Test - Successful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                var performance = await service.GetPerformanceAsync("AAPL");

                StringBuilder message = new StringBuilder();

                message.AppendLine($"Investment: {performance.Symbol}");
                message.AppendLine($"Start date: {performance.StartDate:yyyy-MM-dd}");
                message.AppendLine($"End date: {performance.EndDate:yyyy-MM-dd}");
                message.AppendLine();
                message.AppendLine($"Starting price: ${performance.StartPrice:F2}");
                message.AppendLine($"Ending price: ${performance.EndPrice:F2}");
                message.AppendLine($"Historical price return: {performance.TotalReturn:F2}%");
                message.AppendLine($"Average monthly return: {performance.AverageMonthlyReturn:F2}%");
                message.AppendLine($"Monthly volatility: {performance.Volatility:F2}%");
                message.AppendLine($"Highest closing price: ${performance.HighestPrice:F2}");
                message.AppendLine($"Lowest closing price: ${performance.LowestPrice:F2}");

                MessageBox.Show(message.ToString(), "Investment Performance Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }*/


        // Side-by-Side Investment Comparison Test - Successful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                var comparison = await service.CompareInvestmentsAsync("AAPL", "MSFT");

                StringBuilder message = new StringBuilder();

                foreach (var investment in comparison)
                {
                    message.AppendLine($"Investment: {investment.Symbol}");
                    message.AppendLine($"Start date: {investment.StartDate:yyyy-MM-dd}");
                    message.AppendLine($"End date: {investment.EndDate:yyyy-MM-dd}");
                    message.AppendLine($"Starting price: ${investment.StartPrice:F2}");
                    message.AppendLine($"Ending price: ${investment.EndPrice:F2}");
                    message.AppendLine($"Historical price return: {investment.TotalReturn:F2}%");
                    message.AppendLine($"Average monthly return: {investment.AverageMonthlyReturn:F2}%");
                    message.AppendLine($"Monthly volatility: {investment.Volatility:F2}%");
                    message.AppendLine($"Highest closing price: ${investment.HighestPrice:F2}");
                    message.AppendLine($"Lowest closing price: ${investment.LowestPrice:F2}");
                    message.AppendLine();
                }

                MessageBox.Show(message.ToString(), "Investment Comparison Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        } */

        // Prometheus Investment Comparison Tool Test - SUccessful
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PrometheusAgent agent = new PrometheusAgent();

                var prometheus = agent.CreateAgent();

                var response = await prometheus.RunAsync(
                    "Use CompareInvestments to compare AAPL and MSFT based on historical performance, volatility and potential risks. Explain the results to a beginner investor.");

                MessageBox.Show(response.Text, "Prometheus Investment Comparison Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }*/


        // Historical Trend Analysis and Forecasting Test
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                var forecast = await service.GetForecastAsync("AAPL", 3);

                StringBuilder message = new StringBuilder();

                message.AppendLine($"Investment: {forecast.Symbol}");
                message.AppendLine($"Last price date: {forecast.LastPriceDate:yyyy-MM-dd}");
                message.AppendLine($"Last closing price: ${forecast.LastPrice:F2}");
                message.AppendLine($"Historical annual growth: {forecast.HistoricalAnnualReturn:F2}%");
                message.AppendLine($"Historical trend: {forecast.Trend}");
                message.AppendLine($"Forecast period: {forecast.ForecastYears} years");
                message.AppendLine($"Estimated future price: ${forecast.EstimatedFuturePrice:F2}");
                message.AppendLine();
                message.AppendLine("This projection is hypothetical and does not guarantee future performance.");

                MessageBox.Show(message.ToString(), "Investment Forecast Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        } */

        // Prometheus Historical Trend and Forecasting Tool Test
        /*
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                PrometheusAgent agent = new PrometheusAgent();

                var prometheus = agent.CreateAgent();

                var response = await prometheus.RunAsync(
                    "Use ForecastInvestment to analyze AAPL and estimate its price in 3 years. Briefly explain the historical trend, assumptions, risks and data source.");

                MessageBox.Show(response.Text, "Prometheus Forecasting Tool Test");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }*/

    }
}