using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using WOCS.UI.Navigation;

namespace WOCS.UI.ViewModels
{
    public partial class EMModemViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        public ICommand BackCommand { get; }

        public IReadOnlyList<int> PowerOptions { get; } = Enumerable.Range(1, 10).Select(i => i * 10).ToList();
        public IReadOnlyList<int> UplinkOptions { get; } = Enumerable.Range(1, 10).Select(i => i * 10).ToList();
        public IReadOnlyList<int> DownlinkOptions { get; } = Enumerable.Range(1, 10).Select(i => i * 10).ToList();

        public IReadOnlyList<string> ChirpRangeOptions { get; } = new List<string>
        {
            "0.57Hz to 2.9Hz",
            "0.15Hz to 1.06Hz",
            "0.2Hz to 0.6Hz",
            "0.2Hz to 0.6Hz ASM"
        };

        [ObservableProperty]
        private int selectedPower = 100;

        [ObservableProperty]
        private int selectedUplink = 100;

        [ObservableProperty]
        private int selectedDownlink = 100;

        [ObservableProperty]
        private string? selectedChirpRange;

        public EMModemViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            BackCommand = new RelayCommand(() => _navigationService.GoBack());
            selectedChirpRange = ChirpRangeOptions[0];
        }
    }
}
