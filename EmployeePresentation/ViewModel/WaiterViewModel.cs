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
    public partial class WaiterViewModel : NavigationViewModel

    {
        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private Waiter? waiter;

        [ObservableProperty]
        private WaiterWorkspaceViewModel? workspaceViewModel;
        #endregion

        #region "Constructor"
        public WaiterViewModel(Waiter? waiter)
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
            
            Waiter = waiter;
            if (Waiter != null)
            {
                WindowTitle = $"Välkommen {Waiter.FullName} till din servitörvy";
                
                // Skapa workspace ViewModel och ladda restaurangens data
                WorkspaceViewModel = new WaiterWorkspaceViewModel(_dataLoaderService, Waiter.RestaurantId, Waiter.EmployeeId);
                WorkspaceViewModel.LoadRestaurant(Waiter.RestaurantId);
            }
            else
            {
                WindowTitle = "Servitörvy";
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void LogoutCommand()
        {
            _navigationService.LogOut();
        }
        #endregion
    }
}
