using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using EmployeePresentation.Services;
using System.Windows.Media.Imaging;
using Entities.Model.Employees;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class RestaurantManagerViewModel : NavigationViewModel

    {
        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private RestaurantManager? restaurantManager;

        [ObservableProperty]
        private StatisticsViewModel statisticsViewModel = new StatisticsViewModel();
        #endregion

        #region "Constructor"
        public RestaurantManagerViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
        }

        public RestaurantManagerViewModel(RestaurantManager? restaurantManager)
           : this()
        {
            RestaurantManager = restaurantManager;
            if (RestaurantManager != null)
            {
                WindowTitle = $"Välkommen restaurangchef, {RestaurantManager?.FullName} till din restaurangd {RestaurantManager?.Restaurant.Name}";
                LoadStatistics();
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void LogoutCommand()
        {
            _navigationService.LogOut();
        }

        //Lägga till i navigationService?
        [RelayCommand]
        private void LoadStatistics()
        {
            if (RestaurantManager != null)
            {
                this.statisticsViewModel.LoadStatistics(RestaurantManager);
            }
        }
        #endregion
    }
}
