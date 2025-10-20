using Businesslayer.Controller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel.AdminViewModels
{
    public partial class LoggingViewModel : ObservableObject
    {
        private readonly LoggingController _loggingController;

        [ObservableProperty]
        private ObservableCollection<Logging> logs;

        [ObservableProperty]
        private DateTime? filterFromDate;

        [ObservableProperty]
        private DateTime? filterToDate;

        [ObservableProperty]
        private Logging.LoggingModule? selectedModule;

        public Array ModuleOptions => Enum.GetValues(typeof(Logging.LoggingModule));

        public LoggingViewModel()
        {
            _loggingController = new LoggingController();
            logs = new ObservableCollection<Logging>();

            // Sätt default datumfilter till senaste 7 dagarna (använd privata fält)
            filterFromDate = DateTime.Now.AddDays(-7);
            filterToDate = DateTime.Now;
        }

        [RelayCommand]
        private void LoadLogs()
        {
            var logList = _loggingController.GetAllLogs();
            PopulateLogs(logList);
        }

        [RelayCommand]
        private void ApplyFilters()
        {
            var logList = _loggingController.GetLogsFiltered(
                FilterFromDate,
                FilterToDate,
                SelectedModule,
                null // employeeId - kan läggas till senare
            );
            PopulateLogs(logList);
        }

        [RelayCommand]
        private void ClearFilters()
        {
            FilterFromDate = DateTime.Now.AddDays(-7);
            FilterToDate = DateTime.Now;
            SelectedModule = null;
            ApplyFilters();
        }

        private void PopulateLogs(List<Logging> logList)
        {
            Logs.Clear();
            foreach (var log in logList)
            {
                Logs.Add(log);
            }
        }
    }
}
