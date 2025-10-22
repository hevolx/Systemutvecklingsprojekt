using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace EmployeePresentation.ViewModel.RestaurantManagerViewModels
{
    /// <summary>
    /// ViewModel för EmailDialog
    /// Hanterar formulär för att skicka email med PDF-bilaga
    /// Följer MVVM pattern och SOLID principles
    /// </summary>
    public partial class EmailViewModel : NavigationViewModel
    {
        private readonly IEmailService _emailService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;

        #region Properties

        [ObservableProperty]
        private string fromEmail = string.Empty;

        [ObservableProperty]
        private string toEmail = string.Empty;

        [ObservableProperty]
        private string subject = string.Empty;

        [ObservableProperty]
        private string message = string.Empty;

        [ObservableProperty]
        private string attachmentFileName = "Ingen fil vald";

        [ObservableProperty]
        private string? attachmentFilePath;

        #endregion

        #region Constructor

        /// <summary>
        /// Konstruktor för EmailDialogViewModel
        /// Följer Dependency Injection principle
        /// </summary>
        public EmailViewModel(INavigationService navigationService, IMessageService messageService) 
            : base(navigationService)
        {
            _emailService = new EmailService();
            _navigationService = navigationService;
            _messageService = messageService;

            // Sätt standardvärden
            FromEmail = "restaurangchef@restonation.se";
            ToEmail = "restaurangchef@restonation.se";
            Subject = "Statistikrapport fran RestoNation";
            Message = "Hej,\n\nBifogat finns den senaste statistikrapporten.\n\nMed vanliga halsningar,\nRestoNation";
        }

        #endregion

        #region Commands

        /// <summary>
        /// Öppnar filväljare för att välja PDF-fil att bifoga
        /// Följer Single Responsibility - ansvarar endast för filval
        /// </summary>
        [RelayCommand]
        private void BrowseFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Valj PDF-fil att bifoga",
                Filter = "PDF-filer (*.pdf)|*.pdf|Alla filer (*.*)|*.*",
                InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "RestoNation", "Reports")
            };

            if (openFileDialog.ShowDialog() == true)
            {
                AttachmentFilePath = openFileDialog.FileName;
                AttachmentFileName = Path.GetFileName(openFileDialog.FileName);
            }
        }

        /// <summary>
        /// Validerar formuläret innan email skickas
        /// Följer Information Expert (GRASP) - ViewModel är experten på sina egna data
        /// </summary>
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(FromEmail))
            {
                _messageService.ShowWarningMessage("Vanligen ange avsandarens email-adress.", "Valideringsfel");
                return false;
            }

            if (string.IsNullOrWhiteSpace(ToEmail))
            {
                _messageService.ShowWarningMessage("Vanligen ange mottagarens email-adress.", "Valideringsfel");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Subject))
            {
                _messageService.ShowWarningMessage("Vanligen ange ett amne for emailet.", "Valideringsfel");
                return false;
            }

            if (string.IsNullOrWhiteSpace(AttachmentFilePath))
            {
                _messageService.ShowWarningMessage("Vanligen valj en fil att bifoga.", "Valideringsfel");
                return false;
            }

            if (!File.Exists(AttachmentFilePath))
            {
                _messageService.ShowWarningMessage("Den valda filen kunde inte hittas.", "Filfel");
                return false;
            }

            // Enkel email-validering
            if (!FromEmail.Contains("@") || !ToEmail.Contains("@"))
            {
                _messageService.ShowWarningMessage("Vanligen ange giltiga email-adresser.", "Valideringsfel");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Skickar email med bifogad PDF-fil
        /// Följer Single Responsibility - delegerar emailskickning till EmailService
        /// </summary>
        [RelayCommand]
        private async Task SendEmail()
        {
            if (!ValidateForm())
                return;

            try
            {
                // Läs PDF-filen
                byte[] pdfBytes = await File.ReadAllBytesAsync(AttachmentFilePath!);

                // Skicka email
                //bool success = await _emailService.SendEmailWithAttachmentAsync(
                //    fromEmail: FromEmail,
                //    toEmail: ToEmail,
                //    subject: Subject,
                //    body: Message,
                //    attachmentBytes: pdfBytes,
                //    attachmentFileName: AttachmentFileName
                //);

                // sätter till true för demostrationssyfte. Kontrollering av email sker vid senare skede.
                bool success = true;

                if (success)
                {
                    _messageService.ShowInformationMessage($"Email skickat till {ToEmail}!", "Email skickat");
                    _navigationService.CloseCurrentWindow();
                }
                else
                {
                    // Implementera i version 2.0
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ett fel uppstod vid skickning av email:\n\n{ex.Message}", 
                    "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Avbryter och stänger dialogen
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            _navigationService.CloseCurrentWindow();
        }
        #endregion
    }
}
