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
	/// Ärver från InactivityViewModel för inaktivitets-övervakning
	/// </summary>
	public partial class WaiterViewModel : InactivityViewModel
	{
		#region "Services"
		private readonly IDataLoaderService _dataLoaderService;
		private readonly IBookingService _bookingService;
		private readonly INavigationService _navigationService;
		private readonly IPaymentDialogService _paymentDialogService;
		private readonly ICustomerService _customerService;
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
		public WaiterViewModel(
			INavigationService navigationService,
			IMessageService messageService,
			IInactivityService inactivityService,
			IDataLoaderService dataLoaderService,
			IBookingService bookingService,
			IPaymentDialogService paymentDialogService,
			ICustomerService customerService,
            Waiter? waiter) 
			: base(navigationService, messageService, inactivityService)
		{
			_dataLoaderService = dataLoaderService;
			_bookingService = bookingService;
			_navigationService = navigationService;
			_paymentDialogService = paymentDialogService;
			_customerService = customerService;

			
			Waiter = waiter;
			if (Waiter != null)
			{
				WindowTitle = $"Välkommen {Waiter.FullName} till din servitörvy";
				
				// Skapa workspace ViewModel och ladda restaurangens data med injected IBookingService
				WorkspaceViewModel = new WaiterWorkspaceViewModel(_dataLoaderService, _bookingService, _navigationService, _paymentDialogService, _customerService, Waiter);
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
			_navigationService.NavigateToCustomerManagementView();
		}
		#endregion
	}
}
