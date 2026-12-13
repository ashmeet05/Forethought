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



    }
}