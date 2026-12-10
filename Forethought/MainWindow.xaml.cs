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



    }
}