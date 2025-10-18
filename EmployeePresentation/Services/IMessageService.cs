using System.Windows;

namespace EmployeePresentation.Services
{
    public interface IMessageService
    {
        void ShowSuccessMessage(string message);
        void ShowErrorMessage(string message);
        MessageBoxResult ShowMultipleChoiceMessage(string message);
    }
}
