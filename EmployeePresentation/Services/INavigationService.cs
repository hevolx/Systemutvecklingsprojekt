using System.Windows;

namespace EmployeePresentation.Services
{
    public interface INavigationService
    {
        void NavigateToAdminView();
        void NavigateToWaiterView();
        void NavigateToRestaurantManagerView();
        void NavigateToMenuItemView();
        void LogOut();
        void NavigateToRestaurantMenuItemView();
    }
}
