using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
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
    public partial class EmailDialogViewModel : ObservableObject
    {
        private readonly EmailService _emailService;
        private readonly Window _dialogWindow;

        #region Properties

        [ObservableProperty]
        private string _fromEmail = string.Empty;

        [ObservableProperty]
        private string _toEmail = string.Empty;

        [ObservableProperty]
        private string _subject = string.Empty;

        [ObservableProperty]
        private string _message = string.Empty;

        [ObservableProperty]
        private string _attachmentFileName = "Ingen fil vald";

        [ObservableProperty]
        private string? _attachmentFilePath;

        #endregion

        #region Constructor

        /// <summary>
        /// Konstruktor för EmailDialogViewModel
        /// Följer Dependency Injection principle
        /// </summary>
        public EmailDialogViewModel(Window dialogWindow, string defaultSubject = "", string defaultMessage = "")
        {
            _dialogWindow = dialogWindow;
            _emailService = new EmailService();

            // Sätt standardvärden
            _fromEmail = "restaurangchef@restonation.se";
            _toEmail = "restaurangchef@restonation.se";
            _subject = string.IsNullOrEmpty(defaultSubject) ? "Statistikrapport fran RestoNation" : defaultSubject;
            _message = string.IsNullOrEmpty(defaultMessage) 
                ? "Hej,\n\nBifogat finns den senaste statistikrapporten.\n\nMed vanliga halsningar,\nRestoNation" 
                : defaultMessage;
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
                MessageBox.Show("Vanligen ange avsandarens email-adress.", "Valideringsfel", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ToEmail))
            {
                MessageBox.Show("Vanligen ange mottagarens email-adress.", "Valideringsfel", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Subject))
            {
                MessageBox.Show("Vanligen ange ett amne for emailet.", "Valideringsfel", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(AttachmentFilePath))
            {
                MessageBox.Show("Vanligen valj en fil att bifoga.", "Valideringsfel", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!File.Exists(AttachmentFilePath))
            {
                MessageBox.Show("Den valda filen kunde inte hittas.", "Filfel", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Enkel email-validering
            if (!FromEmail.Contains("@") || !ToEmail.Contains("@"))
            {
                MessageBox.Show("Vanligen ange giltiga email-adresser.", "Valideringsfel", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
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
                bool success = await _emailService.SendEmailWithAttachmentAsync(
                    fromEmail: FromEmail,
                    toEmail: ToEmail,
                    subject: Subject,
                    body: Message,
                    attachmentBytes: pdfBytes,
                    attachmentFileName: AttachmentFileName
                );

                if (success)
                {
                    MessageBox.Show($"Email skickat till {ToEmail}!", "Email skickat", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    _dialogWindow.DialogResult = true;
                    _dialogWindow.Close();
                }
                else
                {
                    MessageBox.Show("Kunde inte skicka email. Kontrollera email-installningar och forsok igen.", 
                        "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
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
            _dialogWindow.DialogResult = false;
            _dialogWindow.Close();
        }

        #endregion
    }
}
