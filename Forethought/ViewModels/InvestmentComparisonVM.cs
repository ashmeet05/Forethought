using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forethought.Core.Services;
using Forethought.Core.Models;

namespace Forethought.ViewModels
{
    public partial class InvestmentComparisonVM : ObservableObject
    {
        [ObservableProperty]
        private List<string> investments = new();

        [ObservableProperty]
        private string firstSymbol = string.Empty;

        [ObservableProperty]
        private string secondSymbol = string.Empty;

        [ObservableProperty]
        private List<InvestmentPerformance> results = new();

        [ObservableProperty]
        private string status = string.Empty;

        [ObservableProperty]
        private bool isBusy;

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
                Status = "Please enter two investment symbols.";
                return;
            }

            try
            {
                IsBusy = true;
                Status = "Comparing investments...";
                Results = new List<InvestmentPerformance>();

                InvestmentComparisonService service =
                    new InvestmentComparisonService(App.ConnectionString);

                Results = await service.CompareInvestmentsAsync(
                FirstSymbol.Split(" - ")[0],
                SecondSymbol.Split(" - ")[0]);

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
            Status = string.Empty;
        }
    }
}