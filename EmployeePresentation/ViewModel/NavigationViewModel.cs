using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Base view model class for navigation functionality
    /// </summary>
    public abstract partial class NavigationViewModel : ViewModelBase
    {
        protected readonly INavigationService _navigationService;

        public NavigationViewModel()
        {
            _navigationService = new NavigationService();
        }

        /// <summary>
        ///  Alla commands här använder sig av navigation service för att följa dependency inversion
        /// </summary>
        [RelayCommand]
        private void NavigateToAdminView()
        {
            _navigationService.NavigateToAdminView();
        }
        [RelayCommand]
        private void NavigateToWaiterView()
        {
            _navigationService.NavigateToWaiterView();
        }
        [RelayCommand]
        private void NavigateToRestaurantManagerView()
        {
            _navigationService.NavigateToRestaurantManagerView();
        }

        [RelayCommand]
        private void NavigateToRestaurantMenuItemView()         
        {
            _navigationService.NavigateToRestaurantMenuItemView();
        }
        /// <summary>
        /// Log out the current user
        /// </summary>
        [RelayCommand]
        private void Logout()
        {
            _navigationService.LogOut();
        }
    }
}