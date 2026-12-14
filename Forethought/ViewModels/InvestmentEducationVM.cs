using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text;

namespace Forethought.ViewModels
{
    public partial class InvestmentEducationVM : ObservableObject
    {
        [ObservableProperty]
        private string question = string.Empty;

        [ObservableProperty]
        private string response = string.Empty;

        [ObservableProperty]
        private bool useRag = true;

        [ObservableProperty]
        private bool isBusy;

        [RelayCommand]
        private async Task AskAsync()
        {
            if (string.IsNullOrWhiteSpace(Question))
            {
                Response = "Please enter a question.";
                return;
            }

            try
            {
                IsBusy = true;
                Response = "Processing your question...";

                var result = await App.RagService.AskAsync(Question, UseRag);

                StringBuilder message = new StringBuilder();

                message.AppendLine(result.UsedRag
                    ? "Mode: With RAG"
                    : "Mode: Without RAG");

                message.AppendLine();
                message.AppendLine(result.Answer);

                if (result.Sources.Count > 0 && !result.InsufficientEvidence)
                {
                    message.AppendLine();
                   /* if (result.InsufficientEvidence)
                    {
                        message.AppendLine("Retrieved Records - Insufficient Evidence:");
                    }
                    else*/
                    
                        message.AppendLine("Retrieved Sources:");
                    
                    

                    int number = 1;

                    foreach (var source in result.Sources)
                    {
                        message.AppendLine();
                        message.AppendLine($"[{number}] {source.Title}");
                        message.AppendLine($"Source: {source.Source}");
                        message.AppendLine($"Similarity: {source.Similarity:P2}");

                        number++;
                    }
                }

                Response = message.ToString();
            }
            catch (Exception ex)
            {
                Response = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Clear the question and response.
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