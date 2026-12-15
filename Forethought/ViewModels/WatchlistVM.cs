using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Forethought.Core.Services;
using Forethought.Models;
using Forethought.Core.Models;

namespace Forethought.ViewModels
{
        // manages watchlist interface and connects to DB service
    public partial class WatchlistVM : ObservableObject
    {
        [ObservableProperty]
        private List<string> investments = new();

        [ObservableProperty]
        private string? selectedInvestment;

        [ObservableProperty]
        private List<WatchlistItem> savedInvestments = new();

        [ObservableProperty]
        private int totalInvestments;

        [ObservableProperty]
        private int totalStocks;

        [ObservableProperty]
        private int totalETFs;

        [ObservableProperty]
        private string status = string.Empty;

        [ObservableProperty]
        private bool isBusy;


        // Loads the available investments into the watchlist dropdown.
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

        // Loads saved investments and their historical performance into the watchlist.
        public async Task LoadWatchlistAsync()
        {
            try
            {
                WatchlistService watchlistService =
                    new WatchlistService(App.ConnectionString);

                InvestmentComparisonService performanceService =
                    new InvestmentComparisonService(App.ConnectionString);

                List<WatchlistRecord> records =
                    await watchlistService.GetWatchlistDetailsAsync();

                List<WatchlistItem> items = new();

                foreach (WatchlistRecord record in records)
                {
                    WatchlistItem item = new WatchlistItem
                    {
                        Symbol = record.Symbol,
                        Name = record.Name,
                        InvestmentType = record.InvestmentType,
                        Market = record.Market,
                        Trend = "Unavailable"
                    };

                    try
                    {
                        InvestmentPerformance performance =
                            await performanceService.GetPerformanceAsync(record.Symbol);

                        item.LastPrice = performance.EndPrice;
                        item.AnnualGrowth = performance.AnnualizedReturn;

                        if (item.AnnualGrowth > 1)
                        {
                            item.Trend = "Upward";
                        }
                        else if (item.AnnualGrowth < -1)
                        {
                            item.Trend = "Downward";
                        }
                        else
                        {
                            item.Trend = "Stable";
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        // Keep the investment visible even if historical data is unavailable.
                        item.Trend = "Unavailable";
                    }

                    items.Add(item);
                }

                SavedInvestments = items;

                TotalInvestments = items.Count;
                TotalStocks = items.Count(i => i.InvestmentType == "Stock");
                TotalETFs = items.Count(i => i.InvestmentType == "ETF");
            }
            catch (Exception ex)
            {
                Status = ex.Message;
            }
        }

        // Adds the selected investment to the watchlist and updates the saved investments.
        [RelayCommand]
        private async Task AddInvestmentAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedInvestment))
            {
                Status = "Please select an investment.";
                return;
            }

            try
            {
                IsBusy = true;

                WatchlistService service =
                    new WatchlistService(App.ConnectionString);

                string symbol = SelectedInvestment.Split(" - ")[0];

                bool added = await service.AddInvestmentAsync(symbol);

                if (added)
                {
                    Status = $"{symbol} added to your watchlist.";
                    SelectedInvestment = null;

                    await LoadWatchlistAsync();
                }
                else
                {
                    Status = $"{symbol} is already in your watchlist.";
                }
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

        // Removes an investment from the watchlist and updates the saved investments.
        [RelayCommand]
        private async Task RemoveInvestmentAsync(string symbol)
        {
            if (IsBusy || string.IsNullOrWhiteSpace(symbol))
            {
                return;
            }

            try
            {
                IsBusy = true;

                WatchlistService service =
                    new WatchlistService(App.ConnectionString);

                bool removed = await service.RemoveInvestmentAsync(symbol);

                if (removed)
                {
                    Status = $"{symbol} removed from your watchlist.";

                    await LoadWatchlistAsync();
                }
                else
                {
                    Status = $"{symbol} was not found in your watchlist.";
                }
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




    }
}