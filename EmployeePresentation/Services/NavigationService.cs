using EmployeePresentation.View;
using EmployeePresentation.ViewModel;
using System.Windows;

namespace EmployeePresentation.Services
{
    public class NavigationService : INavigationService
    {
        public void NavigateToEmployeeMenu()
        {
            // Get active window (if any)
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);

            // Create new window
            WaiterMenuView waiterMenuView = new WaiterMenuView();

            // Show new window
            waiterMenuView.Show();

            // Close the current window
            currentWindow?.Close();
        }
       

        public void LogOut()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            SessionManagerService.Instance.CurrentUser = null;
            LoginView loginView = new LoginView();
            loginView.Show();
            if (currentWindow != null)
            {
                try
                {
                    currentWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while trying to close the window: {ex.Message}");
                }
            }
        }
    }
}
