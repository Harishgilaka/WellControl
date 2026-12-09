using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WOCS.Application.Interfaces.ViewModels;
using WOCS.UI.Navigation;
using WOCS.UI.Views;

namespace WOCS.UI.ViewModels
{
    public partial class DeviceListViewModel : INotifyPropertyChanged, IJobViewModel
    {
        private Guid _jobId;
        private readonly INavigationService _navigationService;
        public ObservableCollection<DeviceInfo> Devices { get; }
        public ICommand BackCommand { get; }
        public ICommand ViewDeviceCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public DeviceListViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            BackCommand = new RelayCommand(() => _navigationService.GoBack());
            ViewDeviceCommand = new RelayCommand<DeviceInfo>(async (device) => await ViewDevice(device));

            Devices = new ObservableCollection<DeviceInfo>
        {
            new DeviceInfo
            {
                Id = 1,
                DeviceName = "Intree Controller",
                SerialNumber = "PSA-1001",
                DeviceType = "Pressure Sensor",
                FirmwareVersion = "1.2.0",
                IsConnected = true,
                LastCommunicationTime = DateTime.Now.AddMinutes(-5)
            },
            new DeviceInfo
            {
                Id = 2,
                DeviceName = "ELine Controller",
                SerialNumber = "TSB-2001",
                DeviceType = "Temperature Sensor",
                FirmwareVersion = "1.5.3",
                IsConnected = true,
                LastCommunicationTime = DateTime.Now.AddMinutes(-10)
            },
            new DeviceInfo
            {
                Id = 3,
                DeviceName = "EM Modem Controller",
                SerialNumber = "FMC-3001",
                DeviceType = "Flow Meter",
                FirmwareVersion = "2.0.1",
                IsConnected = false,
                LastCommunicationTime = DateTime.Now.AddHours(-2)
            },
            new DeviceInfo
            {
                Id = 4,
                DeviceName = "Valve Controller",
                SerialNumber = "GWD-4001",
                DeviceType = "Gateway",
                FirmwareVersion = "3.1.0",
                IsConnected = true,
                LastCommunicationTime = DateTime.Now.AddMinutes(-1)
            }
        };
        }
        public void SetJobId(Guid jobId)
        {
            _jobId = jobId;
        }

        private async Task ViewDevice(DeviceInfo device)
        {
            if (device != null)
            {
                switch (device.DeviceName)
                {
                    case "Intree Controller":
                        _navigationService.NavigateTo<DeviceDashboardView>(_jobId);
                        break;
                    case "ELine Controller":
                        _navigationService.NavigateToPage<ELineView>();
                        break;
                    case "EM Modem Controller":
                        _navigationService.NavigateToPage<EMModemView>();
                        break;
                    case "Valve Controller":
                        _navigationService.NavigateToPage<ValveView>();
                        break;
                    default:
                        _navigationService.NavigateTo<DeviceDashboardView>(_jobId);
                        break;
                }
            }
            await Task.CompletedTask;
        }
    }

    public class DeviceInfo
    {
        public int Id { get; set; }

        public string DeviceName { get; set; }

        public string SerialNumber { get; set; }

        public string DeviceType { get; set; }

        public string FirmwareVersion { get; set; }

        public bool IsConnected { get; set; }

        public DateTime LastCommunicationTime { get; set; }
    }
}
