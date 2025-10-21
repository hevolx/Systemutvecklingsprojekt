using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IMessageService
    {
        void ShowSuccessMessage(string message);
        void ShowErrorMessage(string message);
        void ShowInfoMessage(string message);

        MessageBoxResult ShowMultipleChoiceMessage(string message);
    }
}
