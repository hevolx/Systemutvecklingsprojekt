using Entities.Model;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface INavigationService
    {

        //void NavigateToCustomerRegisterView();
        void NavigateToAdminView();
        void NavigateToWaiterView();
        void NavigateToRestaurantManagerView();
        void NavigateToCustomerManagementView();
        void NavigateToMenuItemView();
        void CloseCurrentWindow(Window currentWindow);
        void CloseCurrentWindow();
        void LogOut();
        void NavigateToEmailView();
        Task<bool> NavigateToUpdateBookingView(Booking booking);
        void NavigateToRestaurantMenuItemView();
        Task<bool> NavigateToOrderView(Booking booking);
        Task NavigateToReceiptView(Booking booking);
    }
}
