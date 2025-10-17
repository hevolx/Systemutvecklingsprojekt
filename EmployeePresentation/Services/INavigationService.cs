using System.Windows;

namespace EmployeePresentation.Services
{
    public interface INavigationService
    {

        void NavigateToCustomerRegisterView();
        void NavigateToAdminView();
        void NavigateToWaiterView();
        void NavigateToRestaurantManagerView();
        void NavigateToMenuItemView();
        void LogOut();
    }
}
