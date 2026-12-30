using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.AdminViewModels;
using EmployeePresentation.ViewModel.RestaurantManagerViewModels;
using EmployeePresentation.ViewModel.WaiterViewModels;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WebGUI.Services;
using WebGUI.Views;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/NavigationService.cs. Samma ViewModels
    /// skapas på samma sätt; fönstren öppnas i WindowManager i stället för som WPF-fönster.
    /// </summary>
    public class NavigationService : INavigationService
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly IBookingService _bookingService;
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
            _customerService = customerService;
        }

        public void NavigateToCustomerManagementView()
        {
            var customerManagementViewModel = new CustomerManagementViewModel(this, _dataLoaderService, _messageService);
            WindowManager.Show(typeof(CustomerManagementView), customerManagementViewModel);
        }

        public void NavigateToWaiterView()
        {
            var currentWindow = WindowManager.Active;
            if (SessionManagerService.Instance.CurrentUser is Waiter waiter)
            {
                try
                {
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();
                    var waiterViewModel = new WaiterViewModel(this, _messageService, inactivityService,
                        _dataLoaderService, _bookingService, _customerService, waiter);
                    WindowManager.Show(typeof(WaiterView), waiterViewModel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till servitörsvyn: {ex.Message}");
                    return;
                }
            }
            WindowManager.Close(currentWindow);
        }

        public void NavigateToAdminView()
        {
            var currentWindow = WindowManager.Active;
            if (SessionManagerService.Instance.CurrentUser is Admin admin)
            {
                try
                {
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();
                    var adminViewModel = new AdminViewModel(this, _messageService, inactivityService, _dataLoaderService, admin);
                    WindowManager.Show(typeof(AdminView), adminViewModel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till adminvyn: {ex.Message}");
                    return;
                }
            }
            WindowManager.Close(currentWindow);
        }

        public void NavigateToRestaurantManagerView()
        {
            var currentWindow = WindowManager.Active;
            if (SessionManagerService.Instance.CurrentUser is RestaurantManager restaurantManager)
            {
                try
                {
                    var inactivityService = App.ServiceProvider.GetRequiredService<IInactivityService>();
                    var restaurantManagerViewModel = new RestaurantManagerViewModel(this, _messageService,
                        inactivityService, _dataLoaderService, restaurantManager);
                    WindowManager.Show(typeof(RestaurantManagerView), restaurantManagerViewModel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ett fel uppstod vid inloggning till restaurangchefsvyn: {ex.Message}");
                    return;
                }
            }
            WindowManager.Close(currentWindow);
        }

        public void NavigateToMenuItemView()
        {
            var menuItemViewModel = new MenuItemViewModel(this, _dataLoaderService, _messageService);
            WindowManager.Show(typeof(MenuItemView), menuItemViewModel);
        }

        public void NavigateToRestaurantMenuItemView()
        {
            var restaurantMenuItemViewModel = new RestaurantMenuItemViewModel(this, _dataLoaderService, _messageService);
            WindowManager.Show(typeof(RestaurantMenuItemView), restaurantMenuItemViewModel);
        }

        public void NavigateToEmailView()
        {
            var emailViewModel = new EmailViewModel(this, _messageService);
            WindowManager.Show(typeof(EmailView), emailViewModel);
        }

        public async Task NavigateToReceiptView(Booking booking)
        {
            var receiptViewModel = new ReceiptViewModel(this, _dataLoaderService, booking);
            await WindowManager.ShowDialog(typeof(ReceiptView), receiptViewModel);
        }

        public async Task<bool> NavigateToUpdateBookingView(Booking booking)
        {
            var updateBookingViewModel = new UpdateBookingViewModel(this, _dataLoaderService, _messageService, _bookingService, booking);
            await WindowManager.ShowDialog(typeof(UpdateBookingView), updateBookingViewModel);
            return updateBookingViewModel.DialogResult;
        }

        public async Task<bool> NavigateToOrderView(Booking booking)
        {
            var kitchenOrderPDFService = App.ServiceProvider.GetRequiredService<IKitchenOrderPDFService>();
            var orderViewModel = new OrderViewModel(this, _dataLoaderService, _messageService, kitchenOrderPDFService, booking);
            await WindowManager.ShowDialog(typeof(OrderView), orderViewModel);
            return orderViewModel.DialogResult;
        }

        public void CloseCurrentWindow(Window currentWindow)
        {
            CloseCurrentWindow();
        }

        public void CloseCurrentWindow()
        {
            WindowManager.Close(WindowManager.Active);
        }

        public void LogOut()
        {
            SessionManagerService.Instance.CurrentUser = null;

            foreach (var window in WindowManager.Windows.ToList())
            {
                try
                {
                    if (window.ViewModel is IDisposable disposableViewModel)
                    {
                        disposableViewModel.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error disposing ViewModel during logout: {ex.Message}");
                }
            }

            WindowManager.CloseAll();
            ShowLogin();
        }

        /// <summary>Motsvarar StartupUri="View/LoginView.xaml".</summary>
        public static void ShowLogin()
        {
            WindowManager.Show(typeof(LoginView), App.ServiceProvider.GetRequiredService<LoginViewModel>());
        }
    }
}
