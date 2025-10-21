using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using EmployeePresentation.Services;
using Entities.Model.Employees;
using Microsoft.Extensions.DependencyInjection;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// Hanterar logiken för servitörsvyn
    /// Ärver från BaseAuthenticatedViewModel för inaktivitets-övervakning
    /// </summary>
    public partial class WaiterViewModel : InactivityViewModel
    {
        #region "Services"
        private readonly DataLoaderService _dataLoaderService;
        private readonly IBookingService _bookingService;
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
            : base()
        {
            // Services (MessageService finns redan i BaseAuthenticatedViewModel)
            _dataLoaderService = new DataLoaderService();
            _bookingService = App.ServiceProvider.GetRequiredService<IBookingService>();
            
            Waiter = waiter;
            if (Waiter != null)
            {
                WindowTitle = $"Välkommen {Waiter.FullName} till din servitörvy";
                
                // Skapa workspace ViewModel och ladda restaurangens data med injected IBookingService
                WorkspaceViewModel = new WaiterWorkspaceViewModel(_dataLoaderService, Waiter, _bookingService);
            }
            else
            {
                WindowTitle = "Servitörvy";
            }
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void CustomerManagementView()
        {
            _navigationService.CustomerManagementView();
        }
        #endregion
    }
}
