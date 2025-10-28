using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model.Employees;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.ViewModel.RestaurantManagerViewModels;
using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeePresentation.ViewModel.RestaurantManagerViewModels
{
	/// <summary>
	/// Hanterar logiken för restaurangchefsvyn
	/// Ärver från InactivityViewModel för inaktivitets-övervakning
	/// </summary>
	public partial class RestaurantManagerViewModel : InactivityViewModel
	{
		#region "Services"
		private readonly IDataLoaderService _dataLoaderService;
		private readonly ITransactionExportService _transactionExportService;
		private readonly IStatisticsPDFService _pdfService;
		private readonly IEmailService _emailService;
		private readonly IStatisticsSchedulerService _schedulerService;
		#endregion

		#region "Properties"
		[ObservableProperty]
		private string windowTitle = string.Empty;

		[ObservableProperty]
		private RestaurantManager? restaurantManager;

		[ObservableProperty]
		private StatisticsViewModel statisticsViewModel;

		[ObservableProperty]
		private bool isSchedulerActive;
		#endregion

		#region "Constructor"
		public RestaurantManagerViewModel(
			INavigationService navigationService,
			IMessageService messageService,
			IInactivityService inactivityService,
			IDataLoaderService dataLoaderService,
			RestaurantManager? restaurantManager)
			: base(navigationService, messageService, inactivityService)
		{
			_dataLoaderService = dataLoaderService;
			
			// Hämta övriga services från DI-containern
			_transactionExportService = App.ServiceProvider.GetRequiredService<ITransactionExportService>();
			_pdfService = App.ServiceProvider.GetRequiredService<IStatisticsPDFService>();
			_emailService = App.ServiceProvider.GetRequiredService<IEmailService>();
			_schedulerService = App.ServiceProvider.GetRequiredService<IStatisticsSchedulerService>();
			
			// Skapa StatisticsViewModel med injicerade services
			var chartBuilder = App.ServiceProvider.GetRequiredService<IChartBuilderService>();
			statisticsViewModel = new StatisticsViewModel(navigationService, dataLoaderService, chartBuilder);

			RestaurantManager = restaurantManager;
			if (RestaurantManager != null)
			{
				WindowTitle = $"Välkommen restaurangchef, {RestaurantManager?.FullName} till din restaurangd {RestaurantManager?.Restaurant.Name}";
				LoadStatistics();
			}
		}
		#endregion

		#region "Commands"
		[RelayCommand]
		private void LogoutCommand()
		{
			if (IsSchedulerActive)
			{
				_schedulerService.StopScheduler();
				IsSchedulerActive = false;
			}
			
			_navigationService.LogOut();
		}

		[RelayCommand]
		private void LoadStatistics()
		{
			if (RestaurantManager != null)
			{
				StatisticsViewModel.LoadStatistics(RestaurantManager);
			}
		}

		/// <summary>
		/// Exporterar dagens transaktioner till CSV-fil
		/// </summary>
		[RelayCommand]
		private void ExportTransactionsToCSV()
		{
			try
			{
				if (RestaurantManager?.Restaurant == null) return;

				var csvContent = _transactionExportService.ExportTodayTransactionsToCSV(RestaurantManager.Restaurant.RestaurantId);
				var filePath = _transactionExportService.SaveTransactionFile(RestaurantManager.Restaurant.RestaurantId, csvContent, "csv");

				_messageService.ShowInformationMessage($"Bokföringsfil sparad!\n\nFilen sparades på:\n{filePath}", "Bokföring exporterad");
			}
			catch (Exception ex)
			{
                _messageService.ShowWarningMessage($"Kunde inte exportera transaktioner: {ex.Message}", "Fel");
			}
		}

		/// <summary>
		/// Genererar och sparar PDF-rapport med aktuell statistik
		/// </summary>
		[RelayCommand]
		private void GeneratePDFReport()
		{
			try
			{
				if (RestaurantManager == null) return;

				var filePath = _pdfService.SavePDFReport(
					RestaurantManager,
					StatisticsViewModel.SelectedFilter,
					StatisticsViewModel.SelectedMonth?.Year,
					StatisticsViewModel.SelectedMonth?.Month);

				System.Diagnostics.Process.Start(filePath);
			}
			catch (Exception ex)
			{
                _messageService.ShowWarningMessage($"Kunde inte generera PDF: {ex.Message}", "Fel");
			}
		}

		/// <summary>
		/// Öppnar dialog för att skicka PDF-rapport via email
		/// </summary>
		[RelayCommand]
		private void SendPDFReport()
		{
			try
			{
				if (RestaurantManager == null) return;

				var period = StatisticsViewModel.FilterDescription;
				var defaultSubject = $"Statistikrapport - {RestaurantManager.Restaurant.Name} - {period}";
				var defaultMessage = $"Hej,\n\nBifogat finns statistikrapporten för {RestaurantManager.Restaurant.Name} för perioden: {period}.\n\nMed vänliga hälsningar,\nRestoNation";

				_navigationService.NavigateToEmailView();
			}
			catch (Exception ex)
			{
				_messageService.ShowWarningMessage($"Kunde inte öppna email-dialog: {ex.Message}", "Fel");
			}
		}

		/// <summary>
		/// Startar automatisk schemaläggning av rapporter (15:00, 20:00, 23:00)
		/// </summary>
		[RelayCommand]
		private void StartScheduler()
		{
			try
			{
				if (RestaurantManager == null) return;

				if (!IsSchedulerActive)
				{
					_schedulerService.StartScheduler(RestaurantManager);
					IsSchedulerActive = true;
                    _messageService.ShowInformationMessage("Automatisk schemaläggning aktiverad!\n\nRapporter skickas automatiskt kl. 15:00, 20:00 och 23:00.", "Schemaläggning startad");
				}
				else
				{
                    _messageService.ShowInformationMessage("Schemaläggning är redan aktiv.", "Info");
				}
			}
			catch (Exception ex)
			{
                _messageService.ShowInformationMessage($"Kunde inte starta schemaläggning: {ex.Message}", "Fel");
			}
		}

		/// <summary>
		/// Stoppar automatisk schemaläggning
		/// </summary>
		[RelayCommand]
		private void StopScheduler()
		{
			try
			{
				if (IsSchedulerActive)
				{
					_schedulerService.StopScheduler();
					IsSchedulerActive = false;
                    _messageService.ShowInformationMessage("Automatisk schemaläggning stoppad.", "Schemaläggning stoppad");
				}
				else
				{
                    _messageService.ShowInformationMessage("Schemaläggning är inte aktiv.", "Info");
				}
			}
			catch (Exception ex)
			{
                _messageService.ShowWarningMessage($"Kunde inte stoppa schemaläggning: {ex.Message}", "Fel");
			}
		}
		#endregion
	}
}
