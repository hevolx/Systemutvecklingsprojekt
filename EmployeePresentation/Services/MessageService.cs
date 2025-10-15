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

        public void ShowInfoMessage(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void MemberAlreadyBookedMessage(string message)
        {
            MessageBox.Show(message, "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void MemberNotBookedMessage(string message)
        {
            MessageBox.Show(message, "Booking Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
