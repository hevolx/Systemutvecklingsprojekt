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

		private ObservableCollection<Logging> _logs;
		public ObservableCollection<Logging> Logs
		{
			get => _logs;
			set
			{
				_logs = value;
				OnPropertyChanged();
			}
		}

		private DateTime? _filterFromDate;
		public DateTime? FilterFromDate
		{
			get => _filterFromDate;
			set
			{
				if (_filterFromDate != value)
				{
					_filterFromDate = value;
					OnPropertyChanged();
					ApplyFilters();
				}
			}
		}

		private DateTime? _filterToDate;
		public DateTime? FilterToDate
		{
			get => _filterToDate;
			set
			{
				if (_filterToDate != value)
				{
					_filterToDate = value;
					OnPropertyChanged();
					ApplyFilters();
				}
			}
		}

		private Logging.LoggingModule? _selectedModule;
		public Logging.LoggingModule? SelectedModule
		{
			get => _selectedModule;
			set
			{
				_selectedModule = value;
				OnPropertyChanged();
			}
		}

		private string _selectedModuleString;
		public string SelectedModuleString
		{
			get => _selectedModuleString;
			set
			{
				if (_selectedModuleString != value)
				{
					_selectedModuleString = value;
					OnPropertyChanged();
					if (value == "Alla")
						SelectedModule = null;
					else
						SelectedModule = (Logging.LoggingModule)Enum.Parse(typeof(Logging.LoggingModule), value);
					ApplyFilters();
				}
			}
		}

		public ObservableCollection<string> ModuleOptionsWithAll { get; } = new() { "Alla", "Employee", "Customer", "Order", "Booking", "MenuItem" };

		public LoggingViewModel(IDataLoaderService dataLoaderService)
		{
			_dataLoaderService = dataLoaderService;
			_logs = new ObservableCollection<Logging>();

			// Sätt default datumfilter till senaste 7 dagarna
			_filterFromDate = DateTime.Now.AddDays(-7);
			_filterToDate = DateTime.Now;
			_selectedModuleString = "Alla";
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
			SelectedModuleString = "Alla";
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
