using Businesslayer.Controller;
using Businesslayer.Controller.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel.AdminViewModels
{
	/// <summary>
	/// ViewModel för loggningsvy
	/// Visar systemloggar med filtrering
	/// Används som nested ViewModel i AdminView (inte separat fönster)
	/// Följer korrekt arkitektur: ViewModel ? IDataLoaderService ? ILoggingController ? LoggingRepository
	/// </summary>
	public partial class LoggingViewModel : ObservableObject
	{
		private readonly IDataLoaderService _dataLoaderService;

		[ObservableProperty]
		private ObservableCollection<Logging> logs;

		[ObservableProperty]
		private DateTime? filterFromDate;

		[ObservableProperty]
		private DateTime? filterToDate;

		[ObservableProperty]
		private Logging.LoggingModule? selectedModule;

		public Array ModuleOptions => Enum.GetValues(typeof(Logging.LoggingModule));

		public LoggingViewModel(IDataLoaderService dataLoaderService)
		{
			_dataLoaderService = dataLoaderService;
			logs = new ObservableCollection<Logging>();

			// Sätt default datumfilter till senaste 7 dagarna
			filterFromDate = DateTime.Now.AddDays(-7);
			filterToDate = DateTime.Now;
		}

		[RelayCommand]
		private void LoadLogs()
		{
			var logList = _dataLoaderService.GetAllLogs();
			PopulateLogs(logList);
		}

		[RelayCommand]
		private void ApplyFilters()
		{
			var logList = _dataLoaderService.GetLogsFiltered(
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
