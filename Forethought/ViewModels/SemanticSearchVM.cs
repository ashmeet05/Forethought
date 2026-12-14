using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Forethought.ViewModels
{
    public partial class SemanticSearchVM : ObservableObject
    {
        [ObservableProperty]
        private string query = string.Empty;

        [ObservableProperty]
        private string results = string.Empty;

        [ObservableProperty]
        private bool isBusy;

        [RelayCommand]
        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(Query))
            {
                Results = "Please enter a search query.";
                return;
            }

            try
            {
                IsBusy = true;
                Results = "Searching...";

                var searchResults = await App.SearchService.SearchAsync(Query, 5);

                StringBuilder message = new StringBuilder();

                foreach (var result in searchResults)
                {
                    message.AppendLine(result.Title);
                    message.AppendLine($"Similarity: {result.Similarity:P2}");
                    message.AppendLine(result.Content);
                    message.AppendLine($"Source: {result.Source}");
                    message.AppendLine();
                }

                Results = message.Length > 0
                    ? message.ToString()
                    : "No results found.";
            }
            catch (Exception ex)
            {
                Results = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Clearing the search query and results.
        [RelayCommand]
        private void Clear()
        {
            if (IsBusy)
            {
                return;
            }

            Query = string.Empty;
            Results = string.Empty;
        }
    }
}