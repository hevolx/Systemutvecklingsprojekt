using Businesslayer.Controller.Interfaces;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.View;
using EmployeePresentation.View.UserControls;
using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.AdminViewModels;
using EmployeePresentation.ViewModel.RestaurantManagerViewModels;
using EmployeePresentation.ViewModel.WaiterViewModels;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;
using System.Windows.Navigation;

namespace EmployeePresentation.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly IBookingService _bookingService;
        private readonly IDialogService _dialogService;
        private readonly ICustomerService _customerService;

        public NavigationService(
            IDataLoaderService dataLoaderService,
            IMessageService messageService,
            IBookingService bookingService,
            IDialogService dialogService,
            ICustomerService customerService)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;
            _bookingService = bookingService;
            _dialogService = dialogService;
            _customerService = customerService;
        }

        private static Window? GetActiveWindow()
        {
            return Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
        }

        public void CustomerManagementView()
        {
            // Hämta nuvarande aktivt fönster
            var currentWindow = GetActiveWindow();

            var customerManagementView = new CustomerManagementView
            {
                DataContext = new CustomerManagementViewModel(this, _dataLoaderService, _messageService)
            };

            customerManagementView.Show();
        }

        public void NavigateToCustomerManagementView()
        {
            var currentWindow = GetActiveWindow();

            var customerManagementViewModel = new CustomerManagementViewModel(
                this,
                _dataLoaderService,
                _messageService);

            var customerManagementView = new CustomerManagementView
            {
                DataContext = customerManagementViewModel
            };

            customerManagementView.Show();
        }

        public void NavigateToWaiterView()
        {
            var currentWindow = GetActiveWindow();
            Waiter? waiter = SessionManagerService.Instance.CurrentUser as Waiter;

            if (waiter is not null)
            {
                try
                {
                    // Hämta IInactivityService från DI-containern (Transient - ny instans)
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();
                    var paymentDialogService = App.ServiceProvider.GetRequiredService<IPaymentDialogService>();

                    var waiterViewModel = new WaiterViewModel(
                        this,
                        _messageService,
                        inactivityService,
                        _dataLoaderService,
                        _bookingService,
                        paymentDialogService,
                        _customerService,
                        waiter);

                    var waiterView = new WaiterView
                    {
                        DataContext = waiterViewModel
                    };

                    waiterView.Show();
                }
                catch (Exception ex)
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

        /*public void NavigateToAdminView()
        {
            var currentWindow = GetActiveWindow();
            Admin? admin = SessionManagerService.Instance.CurrentUser as Admin;

            if (admin is not null)
            {
                try
                {
                    // Hämta IInactivityService från DI-containern (Transient - ny instans)
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();

                    var adminViewModel = new AdminViewModel(
                        this,
                        _messageService,
                        inactivityService,
                        _dataLoaderService,
                        admin);

                    var adminView = new AdminView
                    {
                        DataContext = adminViewModel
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
        }*/

        public void NavigateToAdminView()
        {
            var currentWindow = GetActiveWindow();
            Admin? admin = SessionManagerService.Instance.CurrentUser as Admin;

            if (admin is not null)
            {
                try
                {
                    // Hämta InactivityService från DI (Transient – ny instans)
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();

                    // ✅ create the ViewModel first
                    var adminViewModel = new AdminViewModel(
                        this,                // INavigationService
                        _messageService,     // IMessageService
                        inactivityService,   // IInactivityService
                        _dataLoaderService,  // IDataLoaderService
                        admin                // Admin
                    );

                    // ✅ pass the ViewModel to the view
                    var adminView = new AdminView(adminViewModel);

                    adminView.Show();

                    // Close the current window
                    currentWindow?.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till adminvyn: {ex.Message}");
                }
            }
        }


        public void NavigateToMenuItemView()
        {
            var currentWindow = GetActiveWindow();

            // Skapa MenuItemViewModel med injicerade services
            var menuItemViewModel = new MenuItemViewModel(
                this,
                _dataLoaderService,
                _messageService);

            var menuItemView = new MenuItemView(menuItemViewModel)
            {
                DataContext = menuItemViewModel
            };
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

        public void NavigateToRestaurantManagerView()
        {
            var currentWindow = GetActiveWindow();
            RestaurantManager? restaurantManager = SessionManagerService.Instance.CurrentUser as RestaurantManager;

            if (restaurantManager is not null)
            {
                try
                {
                    // Hämta IInactivityService från DI-containern (Transient - ny instans)
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();

                    var restaurantManagerViewModel = new RestaurantManagerViewModel(
                        this,
                        _messageService,
                        inactivityService,
                        _dataLoaderService,
                        restaurantManager);

                    var restaurantManagerView = new RestaurantManagerView
                    {
                        DataContext = restaurantManagerViewModel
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
        public void NavigateToRestaurantMenuItemView()
        {
            var currentWindow = GetActiveWindow();

            var restaurantMenuItemViewModel = new RestaurantMenuItemViewModel(this, _dataLoaderService, _messageService);

            var restaurantMenuItemView = new RestaurantMenuItemView
            {
                DataContext = restaurantMenuItemViewModel
            };

            restaurantMenuItemView.Show();
        }
        public void NavigateToEmailView()
        {
            var currentWindow = GetActiveWindow();

            var emailViewModel = new EmailViewModel(this, _messageService);

            var emailView = new EmailView
            {
                DataContext = emailViewModel
            };

            emailView.Show();
        }

        /// <summary>
        /// Opens the Update Booking dialog for editing a booking
        /// </summary>
        public bool NavigateToUpdateBookingView(Booking booking, Customer customer)
        {
            var currentWindow = GetActiveWindow();

            var updateBookingViewModel = new UpdateBookingViewModel(this, _dataLoaderService, _messageService,_bookingService, booking, customer);        // la till_bookingService 10.29

            var updateBookingView = new UpdateBookingView(updateBookingViewModel)
            {
                DataContext = updateBookingViewModel
            };
            updateBookingView.Show();

            bool result = true;

            return result;
        }

        public void CloseCurrentWindow(Window currentWindow)
        {
            currentWindow.Close();
        }

        public void CloseCurrentWindow()
        {
            var currentWindow = GetActiveWindow();
            CloseCurrentWindow(currentWindow);
        }

        public void LogOut()
        {
            SessionManagerService.Instance.CurrentUser = null;

            var windowsToClose = Application.Current?.Windows
                .OfType<Window>()
                .Where(w => w.GetType() != typeof(LoginView))
                .ToList();

            if (windowsToClose != null)
            {
                foreach (var window in windowsToClose)
                {
                    try
                    {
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