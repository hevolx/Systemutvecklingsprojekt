using EmployeePresentation.Services.Interfaces;
using System.Windows;

namespace EmployeePresentation.Services
{
    public class MessageService : IMessageService
    {

        public void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ShowWarningMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void ShowInformationMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public MessageBoxResult ShowMultipleChoiceMessage(string message)
        {
            return MessageBox.Show(message, "Inactive", MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.OK);
        }

        /// <summary>
        /// Visar en bekräftelsedialog med Ja/Nej-knappar
        /// </summary>
        /// <param name="message">Meddelandet som ska visas</param>
        /// <param name="title">Titeln på dialogen</param>
        /// <returns>MessageBoxResult.Yes om användaren klickade Ja, annars MessageBoxResult.No</returns>
        public Task<MessageBoxResult> ShowConfirmationMessageAsync(string message, string title)
        {
            return Task.FromResult(ShowConfirmationMessage(message, title));
        }

        public MessageBoxResult ShowConfirmationMessage(string message, string title)
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        }

    }
}
