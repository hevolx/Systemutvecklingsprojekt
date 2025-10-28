using Businesslayer.Controller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.View;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;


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
        private readonly IMessageService _messageService;  //Tillfälligt lagt till 10/28 kl:13.12
        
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
        [ObservableProperty] private bool isCompletedBookingsVisible;  //Kunna se genomförda bokningar

		[ObservableProperty] private Waiter? selectedWaiter;
		[ObservableProperty] private Waiter? editableWaiter;

        [ObservableProperty] private bool isMenuVisible;


        #region Booking Management
        [ObservableProperty] private ObservableCollection<Booking> completedBookings = new();
        [ObservableProperty] private Booking? selectedBooking;     // selektera bokning i listan
        #endregion

        // Hämtar restauranger för dropdown i new waiter
        private ObservableCollection<Restaurant> _restaurants;
        public ObservableCollection<Restaurant> Restaurants
        {
            get => _restaurants;
            set
            {
                _restaurants = value;
                OnPropertyChanged(nameof(Restaurants));
            }
        }

        // Ny lösenord för Update/editWaiter
        private string _newPassword;
        public string NewPassword
        {
            get => _newPassword;
            set
            {
                _newPassword = value;
                OnPropertyChanged(nameof(NewPassword));
            }
        }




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
            IsEditVisible = false;
            IsCustomerMenuVisible = false;
            IsLoggingVisible = false;
            IsCompletedBookingsVisible = false;
        }

        [RelayCommand]
        private void ShowList()
        {
            IsAddVisible = false;
            IsListVisible = true;
            IsEditVisible = false;
            IsCustomerMenuVisible = false;
            IsLoggingVisible = false;
            IsCompletedBookingsVisible = false;
        }

        [RelayCommand]
        private void ShowEdit()
        {
            if (SelectedWaiter is null)
                return;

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
            IsCustomerMenuVisible = false;
            IsLoggingVisible = false;
            IsCompletedBookingsVisible = false;
        }




        // optional: hide everything (back to just menu)
        [RelayCommand]
        private void ShowMenu()
        {
            IsAddVisible = false;
            IsListVisible = false;
            IsLoggingVisible = false;
            IsMenuVisible = false;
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
            IsCompletedBookingsVisible = false;

            // Ladda kunder automatiskt när man öppnar menyn
            LoadCustomers();
        }

        [RelayCommand]
        private void ShowLogging()
        {
            IsLoggingVisible = true;
            IsCustomerMenuVisible = false;
            IsAddVisible = false;
            IsListVisible = false;
            IsEditVisible = false;
            IsCompletedBookingsVisible = false;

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
        /*public AdminViewModel(               // Fixa senare
            INavigationService navigationService,
            IMessageService messageService,
            IInactivityService inactivityService,
            IDataLoaderService dataLoaderService,
            Admin? admin)
            : base(navigationService, messageService, inactivityService)
        {
            _dataLoaderService = dataLoaderService;
        }*/

        public AdminViewModel(
                INavigationService navigationService,
                 IMessageService messageService,
                IInactivityService inactivityService,
                 IDataLoaderService dataLoaderService,
                  Admin? admin)
            : base(navigationService, messageService, inactivityService)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = messageService; // you already have this available
            Admin = admin;

            if (Admin != null)
                WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";

            LoadRestaurants(); // if needed
            LoadWaiters();     //  this line auto-loads all waiters

            ShowListCommand.Execute(null); // Visa Hantera servitörer som startvy
        }






        #region "Constructor"
        /*public AdminViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();

            LoadWaiters();
        }*/




        /*public AdminViewModel(Admin? admin) 
            : this()
        {
            Admin = admin;
            if (Admin != null)
            {
                WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";
            }
            // Ladda upp restauranger för när admin loggar in
            LoadRestaurants();

        }*/

        #region Constructor
        /*public AdminViewModel(Admin? admin)
        {
            // Initialize services directly
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();

            Admin = admin;

            if (Admin != null)
            {
                WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";

                // Ladda upp restauranger för när admin loggar in
                LoadRestaurants();
            }

            // Load waiters or any other setup
            LoadWaiters();
        }*/
        #endregion
        





        #endregion



        #region "Commands"
        [RelayCommand]
        private void LogoutCommand()
        {
            _navigationService.LogOut();
        }
        #endregion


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

                _dataLoaderService.AddWaiter(waiter, password); // Använder LoggingHelper automatiskt
                                                                
                Waiters.Add(waiter); //  Lägg till i listan direkt så att UI uppdateras

                _messageService.ShowSuccessMessage("Servitör skapades. Klart!");

                
                IsAddVisible = false;
                IsListVisible = true;   //  Växla tillbaka till listvyn

                // Clear fields and password box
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
                var list = _dataLoaderService.GetAllWaiters(); // IEnumerable<Waiter>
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

                // Hasha och spara nytt lösenord
                if (!string.IsNullOrWhiteSpace(NewPassword))
                    EditableWaiter.SetPassword(NewPassword);

                // Skicka till BusinessLayer
                _dataLoaderService.UpdateWaiter(EditableWaiter);

                _messageService.ShowSuccessMessage("Ändringar sparade.");
                LoadWaiters();

                // Rensa fältet
                NewPassword = string.Empty;

                IsListVisible = true;
                IsEditVisible = false;
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid sparning: {ex.Message}");
            }
        }



        /*[RelayCommand]
		private void SaveEditedWaiter()       // gamla metod utan "nya lösen"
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
		}*/

        [RelayCommand]
        private void CancelEdit()
        {
            IsEditVisible = false;
            IsListVisible = true;
        }

        /*[RelayCommand]       //gamla
        private void NavigateToMenuItemView()
        {
            _navigationService.NavigateToMenuItemView();
        }
        */

        [RelayCommand]
        public void NavigateToMenuItemView()
        {
            // Skapa och visa nytt fönster
            var menuItemViewModel = new MenuItemViewModel(
                _navigationService,
                _dataLoaderService,
                _messageService);

            var menuItemView = new MenuItemView(menuItemViewModel);
            menuItemView.Show();  // öppnar nytt fönster

            // OBS! AdminView stängs inte längre
        }



        [RelayCommand]
        private void ShowCompletedBookings()
        {
            IsCompletedBookingsVisible = true;
            IsCustomerMenuVisible = false;
            IsAddVisible = false;
            IsListVisible = false;
            IsEditVisible = false;
            IsLoggingVisible = false;

            // Show completed bookings view
            IsCompletedBookingsVisible = true;

            // Load data
            LoadCompletedBookings();
        }

        #region Commands - Data Actions
        [RelayCommand]
        private void LoadCompletedBookings()
        {
            var bookings = _dataLoaderService.LoadCompletedBookings();
            CompletedBookings = new ObservableCollection<Booking>(bookings);
        }
        #endregion

        private void LoadRestaurants()
        {
            var restaurants = _dataLoaderService.LoadAllRestaurants();
            Restaurants = new ObservableCollection<Restaurant>(restaurants);
        }

        [RelayCommand]
        private void NaivgateToRestaurantMenuItemView()
        {
            _navigationService.NavigateToRestaurantMenuItemView();
        }

    }
}
#endregion