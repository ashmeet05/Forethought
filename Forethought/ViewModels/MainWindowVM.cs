using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Forethought.ViewModels
{
    public partial class MainWindowVM : ObservableObject
    {
        [ObservableProperty]
        private ObservableObject? currentView;

        public MainWindowVM()
        {
            CurrentView = new DashboardVM();
        }

        [RelayCommand]
        private void Dashboard()
        {
            CurrentView = new DashboardVM();
        }

        [RelayCommand]
        private void Prometheus()
        {
            CurrentView = new PrometheusVM();
        }

        [RelayCommand]
        private void SemanticSearch()
        {
            CurrentView = new SemanticSearchVM();
        }

        [RelayCommand]
        private void InvestmentEducation()
        {
            CurrentView = new InvestmentEducationVM();
        }
    }
}