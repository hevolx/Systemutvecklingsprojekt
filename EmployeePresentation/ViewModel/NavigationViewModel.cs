using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System.Windows;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Base view model class for navigation functionality
    /// Provides navigation commands and services to all child ViewModels
    /// Uses Dependency Injection for INavigationService
    /// </summary>
    public abstract partial class NavigationViewModel : ViewModelBase
    {
        protected readonly INavigationService _navigationService;

        /// <summary>
        /// Constructor that accepts INavigationService via Dependency Injection
        /// </summary>
        /// <param name="navigationService">Navigation service (injected via DI)</param>
        protected NavigationViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        /// <summary>
        /// Alla commands här använder sig av navigation service för att följa dependency inversion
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
        private void CloseCurrentWindow()
        {
            _navigationService.CloseCurrentWindow();
        }

        [RelayCommand]
        private void NavigateToCustomerManagementView()
        {
            _navigationService.NavigateToCustomerManagementView();
        }

        [RelayCommand]
        private void NavigateToEmailView()
        {
            _navigationService.NavigateToEmailView();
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