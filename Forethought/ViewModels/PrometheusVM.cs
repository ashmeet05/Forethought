using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forethought.Agents;

namespace Forethought.ViewModels
{
    public partial class PrometheusVM : ObservableObject
    {
        [ObservableProperty]
        private string question = string.Empty;

        [ObservableProperty]
        private string response = string.Empty;

        [ObservableProperty]
        private bool isBusy;

        [RelayCommand]
        private async Task AskPrometheusAsync()
        {
            if (string.IsNullOrWhiteSpace(Question))
            {
                Response = "Please enter a question.";
                return;
            }

            if (Question.Length > 1000)
            {
                Response = "Please limit your question to 1000 characters.";
                return;
            }

            try
            {
                IsBusy = true;
                Response = "Prometheus is thinking...";

                PrometheusAgent agent = new PrometheusAgent();

                var prometheus = agent.CreateAgent();

                
                string submittedQuestion = Question;
                Question = string.Empty;

                var result = await prometheus.RunAsync(submittedQuestion);

                Response = result.Text;
            }
            catch (Exception ex)
            {
                Response = $"Unable to process your question: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Clear the question and response when no request is running.
        [RelayCommand]
        private void Clear()
        {
            if (IsBusy)
            {
                return;
            }

            Question = string.Empty;
            Response = string.Empty;
        }
    }
}