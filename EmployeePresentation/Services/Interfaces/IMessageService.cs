using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IMessageService
    {
        void ShowSuccessMessage(string message);
        void ShowErrorMessage(string message);
        void ShowWarningMessage(string message, string title);
        void ShowInformationMessage(string message, string title);
        MessageBoxResult ShowMultipleChoiceMessage(string message);
        MessageBoxResult ShowConfirmationMessage(string message, string title);
        Task<MessageBoxResult> ShowConfirmationMessageAsync(string message, string title);
    }
}
