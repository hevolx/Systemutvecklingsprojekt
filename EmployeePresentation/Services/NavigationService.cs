using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.View;
using EmployeePresentation.ViewModel;
using Entities.Model.Employees;
using System.Windows;
using System.Windows.Navigation;
using EmployeePresentation.ViewModel.WaiterViewModels;
using EmployeePresentation.ViewModel.AdminViewModels;
using EmployeePresentation.ViewModel.RestaurantManagerViewModels;

namespace EmployeePresentation.Services
{
    public class NavigationService : INavigationService
    {
        private static Window? GetActiveWindow()
        {
            return Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        }

        public void NavigateToWaiterView()
        {
            // Hämta nuvarande aktivt fönster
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

                // Stäng nuvarande vy om den inte är null
                if (currentWindow is not null)
                {
                    try
                    {
                        currentWindow.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                    }
                }
            }

            // Stäng nuvarande vy om den inte är null
            if (currentWindow is not null)
            {
                try
                {
                    currentWindow.Close();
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

                    // Visa nya vyn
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
                    currentWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }
        public void NavigateToMenuItemView()
        {
            // Hämta nuvarande aktivt fönster
            var currentWindow = GetActiveWindow();

            // Skapa ny vy om användaren är en servitör och inte null
            var menuItemView = new MenuItemView();

            // Visa nya vyn
            menuItemView.Show();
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

                    // Visa nya vyn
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
                    currentWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }
      
        public void LogOut()
        {
            var currentWindow = GetActiveWindow();
            SessionManagerService.Instance.CurrentUser = null;
            LoginView loginView = new LoginView();
            loginView.Show();
            if (currentWindow is not null)
            {
                try
                {
                    currentWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid stängning av fönster: {ex.Message}");
                }
            }
        }
    }
}
