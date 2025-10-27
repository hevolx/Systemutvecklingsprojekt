using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.View;
using EmployeePresentation.ViewModel;
using Entities.Model.Employees;
using System.Windows;
using System.Windows.Navigation;
using EmployeePresentation.ViewModel.WaiterViewModels;
using EmployeePresentation.ViewModel.AdminViewModels;
using EmployeePresentation.ViewModel.RestaurantManagerViewModels;
using EmployeePresentation.View.UserControls;
using System.Linq;

namespace EmployeePresentation.Services
{
    public class NavigationService : INavigationService
    {
        private static Window? GetActiveWindow()
        {
            return Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        }

        public void CustomerManagementView()
        {
            var currentWindow = GetActiveWindow();
            var customerManagementView = new CustomerManagementView
            {
                DataContext = new CustomerManagementViewModel()
            };

            customerManagementView.Show();
        }
        public void NavigateToWaiterView()
        {
            var currentWindow = GetActiveWindow();
            Waiter? waiter = SessionManagerService.Instance.CurrentUser as Waiter;

            // Skapa ny vy om användaren är en servitör och inte null
            if (waiter is not null)
            {
                try
                {
                    var waiterView = new WaiterView
                    {
                        DataContext = new WaiterViewModel(waiter)
                    };

                    // Visa nya vyn
                    waiterView.Show();
                } catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till servitörsvyn: {ex.Message}");
                    return;
                }
            }
            if (currentWindow is not null)
            {
                try
                {
                    CloseCurrentWindow(currentWindow);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }

        public void NavigateToAdminView()
        {
            var currentWindow = GetActiveWindow();
            Admin? admin = SessionManagerService.Instance.CurrentUser as Admin;

            if (admin is not null)
            {
                try
                {
                    var adminView = new AdminView
                    {
                        DataContext = new AdminViewModel(admin)
                    };

                    adminView.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till adminvyn: {ex.Message}");
                    return;
                }
            }
            if (currentWindow is not null)
            {
                try
                {
                    CloseCurrentWindow(currentWindow);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }
        public void NavigateToMenuItemView()
        {
            var currentWindow = GetActiveWindow();
            var menuItemView = new MenuItemView();
            menuItemView.Show();
            if (currentWindow is not null)
            {
                try
                {
                    CloseCurrentWindow(currentWindow);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }
        public void NavigateToRestaurantMenuItemView()
        {
            // Hämta nuvarande aktivt fönster
            var currentWindow = GetActiveWindow();

            // Skapa ny vy om användaren är en servitör och inte null
            var restaurantMenuItemView = new RestaurantMenuItemView();

            // Visa nya vyn
            restaurantMenuItemView.Show();
        }
        public void NavigateToRestaurantManagerView()
        {
            var currentWindow = GetActiveWindow();
            RestaurantManager? restaurantManager = SessionManagerService.Instance.CurrentUser as RestaurantManager;

            if (restaurantManager is not null)
            {
                try
                {
                    var restaurantManagerView = new RestaurantManagerView
                    {
                        DataContext = new RestaurantManagerViewModel(restaurantManager)
                    };
                    restaurantManagerView.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till restaurangchefsvyn: {ex.Message}");
                    return;
                }
            }
            if (currentWindow is not null)
            {
                try
                {
                    CloseCurrentWindow(currentWindow);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }
      
        public void CloseCurrentWindow(Window currentWindow)
        {
            currentWindow.Close();
        }
        public void LogOut()
        {
            // Nollställ användarsession
            SessionManagerService.Instance.CurrentUser = null;
            
            // Hämta alla fönster som ska stängas (FÖRE vi stänger dem)
            var windowsToClose = Application.Current?.Windows
                .OfType<Window>()
                .Where(w => w.GetType() != typeof(LoginView))  // Exkludera LoginView (om den redan finns)
                .ToList();
            
            // VIKTIGT: Dispose alla ViewModels INNAN fönster stängs
            if (windowsToClose != null)
            {
                foreach (var window in windowsToClose)
                {
                    try
                    {
                        // Dispose ViewModel omedelbart (stoppar timers)
                        if (window.DataContext is IDisposable disposableViewModel)
                        {
                            disposableViewModel.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error disposing ViewModel during logout: {ex.Message}");
                    }
                }
            }

            // Öppna LoginView
            LoginView loginView = new LoginView();
            loginView.Show();
            
            
            if (windowsToClose != null)
            {
                foreach (var window in windowsToClose)
                {
                    try
                    {
                        window.Close();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error closing window during logout: {ex.Message}");
                        MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                    }
                }
            }
        }
    }
}
