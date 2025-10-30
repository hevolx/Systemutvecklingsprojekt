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
        void CustomerManagementView();
        void NavigateToMenuItemView();
        void CloseCurrentWindow(Window currentWindow);
        void CloseCurrentWindow();
        void LogOut();
        void NavigateToCustomerManagementView();
        void NavigateToEmailView();
        bool NavigateToUpdateBookingView(Booking booking);
        void NavigateToRestaurantMenuItemView();
        bool NavigateToOrderView(Booking booking);
        void NavigateToReceiptView(Booking booking);
    }
}
