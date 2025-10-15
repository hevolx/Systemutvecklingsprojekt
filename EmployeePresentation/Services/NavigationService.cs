using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.View;
using EmployeePresentation.ViewModel;
using EmployeePresentation.Views;
using Entities.Model.Employees;
using System.Windows;
using System.Windows.Navigation;

namespace EmployeePresentation.Services
{
    public class NavigationService : INavigationService
    {
        private static Window? GetActiveWindow()
        {
            return Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        }

        public void NavigateToCustomerRegisterView()
        {
            var currentWindow = GetActiveWindow();

            var customerRegisterView = new CustomerRegisterView
            {
                DataContext = new CustomerRegisterViewModel()
            };

            customerRegisterView.Show();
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
        public void NavigateToVDView()
        {
            var currentWindow = GetActiveWindow();
            VD? vd = SessionManagerService.Instance.CurrentUser as VD;

            if (vd is not null)
            {
                try
                {
                    var vdView = new VDView
                    {
                        DataContext = new VDViewModel(vd)
                    };

                    // Visa nya vyn
                    vdView.Show();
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
