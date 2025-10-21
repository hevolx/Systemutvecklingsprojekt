using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using System.Windows.Media.Imaging;
using System.Windows;
using Entities.Model.Employees;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.ViewModel.RestaurantManagerViewModels
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class RestaurantManagerViewModel : InactivityViewModel

    {
        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        private readonly TransactionExportService _transactionExportService;
        private readonly StatisticsPDFService _pdfService;
        private readonly EmailService _emailService;
        private readonly StatisticsSchedulerService _schedulerService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle = string.Empty;

        [ObservableProperty]
        private RestaurantManager? restaurantManager;

        [ObservableProperty]
        private StatisticsViewModel statisticsViewModel = new StatisticsViewModel();

        [ObservableProperty]
        private bool isSchedulerActive;
        #endregion

        #region "Constructor"
        public RestaurantManagerViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
            _transactionExportService = new TransactionExportService();
            _pdfService = new StatisticsPDFService();
            _emailService = new EmailService();
            _schedulerService = new StatisticsSchedulerService(_pdfService, _emailService);
        }

        public RestaurantManagerViewModel(RestaurantManager? restaurantManager)
           : this()
        {
            RestaurantManager = restaurantManager;
            if (RestaurantManager != null)
            {
                WindowTitle = $"Välkommen restaurangchef, {RestaurantManager?.FullName} till din restaurangd {RestaurantManager?.Restaurant.Name}";
                LoadStatistics();
                
                // Starta automatisk schemaläggning (valfritt - kan aktiveras manuellt)
                // StartScheduler();
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void LogoutCommand()
        {
            // Stoppa schemaläggare vid utloggning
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
                this.statisticsViewModel.LoadStatistics(RestaurantManager);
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

                MessageBox.Show($"Bokföringsfil sparad!\n\nFilen sparades på:\n{filePath}", "Bokföring exporterad", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kunde inte exportera transaktioner: {ex.Message}", "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    statisticsViewModel.SelectedFilter,
                    statisticsViewModel.SelectedMonth?.Year,
                    statisticsViewModel.SelectedMonth?.Month);

                //MessageBox.Show($"PDF-rapport sparad!\n\nFilen sparades på:\n{filePath}", "PDF skapad", MessageBoxButton.OK, MessageBoxImage.Information);
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kunde inte generera PDF: {ex.Message}", "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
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

                // Skapa standardvärden för email
                var period = statisticsViewModel.FilterDescription;
                var defaultSubject = $"Statistikrapport - {RestaurantManager.Restaurant.Name} - {period}";
                var defaultMessage = $"Hej,\n\nBifogat finns statistikrapporten för {RestaurantManager.Restaurant.Name} för perioden: {period}.\n\nMed vänliga hälsningar,\nRestoNation";

                // Skapa email-dialog
                var emailDialog = new EmployeePresentation.View.EmailDialog(
                    new EmailDialogViewModel(null!, defaultSubject, defaultMessage)
                );

                // Skapa ViewModel med rätt dialog-referens
                var viewModel = new EmailDialogViewModel(emailDialog, defaultSubject, defaultMessage);
                emailDialog.DataContext = viewModel;

                // Visa dialog
                bool? result = emailDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kunde inte öppna email-dialog: {ex.Message}", "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    MessageBox.Show("Automatisk schemaläggning aktiverad!\n\nRapporter skickas automatiskt kl. 15:00, 20:00 och 23:00.", "Schemaläggning startad", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Schemaläggning är redan aktiv.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kunde inte starta schemaläggning: {ex.Message}", "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    MessageBox.Show("Automatisk schemaläggning stoppad.", "Schemaläggning stoppad", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Schemaläggning är inte aktiv.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kunde inte stoppa schemaläggning: {ex.Message}", "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion
    }
}
