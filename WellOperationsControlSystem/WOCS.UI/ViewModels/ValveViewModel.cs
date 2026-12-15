using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using WOCS.UI.Navigation;

namespace WOCS.UI.ViewModels
{
    public partial class ValveViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        public ICommand BackCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand GetValveStatusCommand { get; }

        [ObservableProperty]
        private string statusMessage = "Ready";

        public ValveViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            BackCommand = new RelayCommand(() => _navigationService.GoBack());
            // Placeholder handlers until valve communication is wired up.
            OpenCommand = new RelayCommand(() => StatusMessage = "Open command requested");
            CloseCommand = new RelayCommand(() => StatusMessage = "Close command requested");
            GetValveStatusCommand = new RelayCommand(() => StatusMessage = "Valve status requested");
        }
    }
}
