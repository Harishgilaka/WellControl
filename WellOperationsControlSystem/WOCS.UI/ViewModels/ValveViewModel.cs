using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using WOCS.UI.Navigation;

namespace WOCS.UI.ViewModels
{
    public partial class ValveViewModel
    {
        private readonly INavigationService _navigationService;

        public ICommand BackCommand { get; }

        public ValveViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            BackCommand = new RelayCommand(() => _navigationService.GoBack());
        }
    }
}
