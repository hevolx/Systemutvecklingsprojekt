using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeePresentation.ViewModel.AdminViewModels
{
	/// <summary>
	/// Hanterar logiken för adminvyn
	/// Ärver från InactivityViewModel för inaktivitets-övervakning
	/// </summary>
	public partial class AdminViewModel : InactivityViewModel
	{
		public ObservableCollection<Waiter> Waiters { get; } = new();

		#region "Services"
		private readonly IDataLoaderService _dataLoaderService;
		#endregion

		#region "Properties"
		[ObservableProperty]
		private string windowTitle;

		[ObservableProperty]
		private Admin? admin;
		#endregion

		// Fields for the new waiter
		[ObservableProperty] private string? newWaiterFirstName;
		[ObservableProperty] private string? newWaiterLastName;
		[ObservableProperty] private string? newWaiterEmail;
		[ObservableProperty] private string? newWaiterPhone;
		[ObservableProperty] private int newWaiterRestaurantId;

		[ObservableProperty] private bool isAddVisible;
		[ObservableProperty] private bool isListVisible;
		[ObservableProperty] private bool isEditVisible;

		[ObservableProperty] private Waiter? selectedWaiter;
		[ObservableProperty] private Waiter? editableWaiter;

		// Kunder
		[ObservableProperty] private ObservableCollection<Customer> customers = new();
		[ObservableProperty] private Customer selectedCustomer;

		[ObservableProperty] private bool isCustomerMenuVisible;

		// Logging
		[ObservableProperty] private bool isLoggingVisible;
		private LoggingViewModel? _loggingViewModel;
		public LoggingViewModel? LoggingViewModel
		{
			get => _loggingViewModel;
			set => SetProperty(ref _loggingViewModel, value);
		}

		[RelayCommand]
		private void ShowAdd()
		{
			IsAddVisible = true;
			IsListVisible = false;
			IsLoggingVisible = false;
		}

		[RelayCommand]
		private void ShowList()
		{
			IsAddVisible = false;
			IsListVisible = true;
			IsLoggingVisible = false;
		}

		[RelayCommand]
		private void ShowMenu()
		{
			IsAddVisible = false;
			IsListVisible = false;
			IsLoggingVisible = false;
		}

		// Update CanExecute when selection changes
		partial void OnSelectedWaiterChanged(Waiter? value)
			=> DeleteWaiterCommand.NotifyCanExecuteChanged();

		private bool CanDelete(Waiter? w) => w is not null;

		[RelayCommand]
		private void ShowCustomerMenu()
		{
			IsCustomerMenuVisible = true;
			IsAddVisible = false;
			IsListVisible = false;
			IsEditVisible = false;
			IsLoggingVisible = false;
		}

		[RelayCommand]
		private void ShowLogging()
		{
			IsLoggingVisible = true;
			IsCustomerMenuVisible = false;
			IsAddVisible = false;
			IsListVisible = false;
			IsEditVisible = false;

			// Initiera LoggingViewModel om det inte finns
			if (LoggingViewModel == null)
			{
				// Använd IDataLoaderService istället för ILoggingController
				LoggingViewModel = new LoggingViewModel(_dataLoaderService);
			}

			// Ladda loggar automatiskt
			LoggingViewModel.ApplyFiltersCommand.Execute(null);
		}

		[RelayCommand]
		private void LoadCustomers()
		{
			Customers = new ObservableCollection<Customer>(_dataLoaderService.GetAllCustomers());
		}

		[RelayCommand]
		private void DeleteCustomer()
		{
			if (SelectedCustomer == null)
			{
				_messageService.ShowErrorMessage("Välj en kund att ta bort.");
				return;
			}

			try
			{
				_dataLoaderService.DeleteCustomer(SelectedCustomer.CustomerId);
				Customers.Remove(SelectedCustomer);
				_messageService.ShowSuccessMessage("Kunden togs bort.");
			}
			catch (InvalidOperationException ex)
			{
				_messageService.ShowErrorMessage(ex.Message);
			}
			catch (Exception)
			{
				_messageService.ShowErrorMessage("Ett oväntat fel inträffade vid borttagning av kund.");
			}
		}

		#region "Constructor"
		public AdminViewModel(
			INavigationService navigationService,
			IMessageService messageService,
			IInactivityService inactivityService,
			IDataLoaderService dataLoaderService,
			Admin? admin)
			: base(navigationService, messageService, inactivityService)
		{
			_dataLoaderService = dataLoaderService;

			Admin = admin;
			if (Admin != null)
			{
				WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";
			}
		}
		#endregion

		#region "Commands"
		

		[RelayCommand]
		private void AddWaiter(PasswordBox? pwdBox)
		{
			try
			{
				var password = pwdBox?.Password ?? string.Empty;

				if (string.IsNullOrWhiteSpace(NewWaiterFirstName) ||
					string.IsNullOrWhiteSpace(NewWaiterLastName) ||
					string.IsNullOrWhiteSpace(NewWaiterEmail) ||
					string.IsNullOrWhiteSpace(password))
				{
					_messageService.ShowErrorMessage("Fyll i alla obligatoriska fält. (Validering)");
					return;
				}

				var waiter = new Waiter
				{
					FirstName = NewWaiterFirstName!,
					LastName = NewWaiterLastName!,
					Email = NewWaiterEmail!,
					PhoneNumber = NewWaiterPhone ?? "",
					RestaurantId = NewWaiterRestaurantId
				};

				_dataLoaderService.AddWaiter(waiter, password);

				_messageService.ShowSuccessMessage("Servitör skapades. Klart!");

				NewWaiterFirstName = NewWaiterLastName = NewWaiterEmail = NewWaiterPhone = string.Empty;
				NewWaiterRestaurantId = 0;
				pwdBox?.Clear();
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage(ex.Message);
			}
		}

		[RelayCommand]
		private void LoadWaiters()
		{
			try
			{
				var list = _dataLoaderService.GetAllWaiters();
				Waiters.Clear();
				foreach (var w in list)
					Waiters.Add(w);
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage(ex.Message);
			}
		}

		[RelayCommand(CanExecute = nameof(CanDelete))]
		private void DeleteWaiter(Waiter? w)
		{
			if (w is null) return;

			try
			{
				_dataLoaderService.DeleteWaiter(w.EmployeeId);
				Waiters.Remove(w);
				SelectedWaiter = null;
				_messageService.ShowSuccessMessage("Servitören togs bort.");
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage(ex.Message);
			}
		}

		[RelayCommand]
		private void EditWaiter()
		{
			if (SelectedWaiter == null)
			{
				_messageService.ShowErrorMessage("Välj en servitör att redigera.");
				return;
			}

			EditableWaiter = new Waiter
			{
				EmployeeId = SelectedWaiter.EmployeeId,
				FirstName = SelectedWaiter.FirstName,
				LastName = SelectedWaiter.LastName,
				Email = SelectedWaiter.Email,
				PhoneNumber = SelectedWaiter.PhoneNumber,
				RestaurantId = SelectedWaiter.RestaurantId
			};

			IsEditVisible = true;
			IsAddVisible = false;
			IsListVisible = false;
		}

		[RelayCommand]
		private void SaveEditedWaiter()
		{
			try
			{
				if (EditableWaiter == null)
				{
					_messageService.ShowErrorMessage("Ingen servitör att spara.");
					return;
				}

				_dataLoaderService.UpdateWaiter(EditableWaiter);
				_messageService.ShowSuccessMessage("Servitören uppdaterades.");

				LoadWaiters();

				IsEditVisible = false;
				IsListVisible = true;
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage(ex.Message);
			}
		}

		[RelayCommand]
		private void CancelEdit()
		{
			IsEditVisible = false;
			IsListVisible = true;
		}

        [RelayCommand]
        private void NavigateToMenuItemView()
        {
            _navigationService.NavigateToMenuItemView();
        }

        [RelayCommand]
        private void NaivgateToRestaurantMenuItemView()
        {
            _navigationService.NavigateToRestaurantMenuItemView();
        }

    }
}
#endregion