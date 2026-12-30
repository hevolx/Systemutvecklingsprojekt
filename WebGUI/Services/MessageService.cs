using EmployeePresentation.Services.Interfaces;
using System.Windows;
using WebGUI.Services;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/MessageService.cs. Samma rubriker och ikoner;
    /// skillnaden är att Ja/Nej-frågan väntar på svaret utan att blockera webbläsaren.
    /// </summary>
    public class MessageService : IMessageService
    {
        private static Task<MessageBoxResult> Show(string message, string title, MessageBoxButton button, MessageBoxImage icon)
            => MessageBoxService.Instance.ShowAsync(message, title, button, icon);

        public void ShowSuccessMessage(string message)
            => Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);

        public void ShowErrorMessage(string message)
            => Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

        public void ShowWarningMessage(string message, string title)
            => Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);

        public void ShowInformationMessage(string message, string title)
            => Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

        public MessageBoxResult ShowMultipleChoiceMessage(string message)
        {
            Show(message, "Inactive", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            return MessageBoxResult.OK;
        }

        public MessageBoxResult ShowConfirmationMessage(string message, string title)
        {
            // Används inte av ViewModels (de använder Async-varianten); en blockerande fråga går inte i webbläsaren
            Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return MessageBoxResult.No;
        }

        public Task<MessageBoxResult> ShowConfirmationMessageAsync(string message, string title)
            => Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
    }
}
