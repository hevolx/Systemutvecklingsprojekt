using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using Entities.Model.Employees;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace EmployeePresentation.ViewModel.AdminViewModels
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class AdminViewModel : InactivityViewModel

    {
        public ObservableCollection<Waiter> Waiters { get; } = new();
        


        #region "Controller"
        private readonly IMessageService _messageService;
        private readonly DataLoaderService _dataLoaderService;
        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private Admin? admin;
        #endregion

        // Fields for the new waiter (no DTO – straight from VM)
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
                LoggingViewModel = new LoggingViewModel();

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
                _dataLoaderService.DeleteCustomer(SelectedCustomer.CustomerId); // Använder LoggingHelper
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
        public AdminViewModel()
        {
            // Services
            _messageService = new MessageService();
            _dataLoaderService = new DataLoaderService();
        }

        public AdminViewModel(Admin? admin) 
            : this()
        {
            Admin = admin;
            if (Admin != null)
            {
                WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";
            }
            // Ladda upp restauranger för när admin loggar in
            LoadRestaurants();

        }
        #endregion



        #region "Commands"
        [RelayCommand]
        private void LogoutCommand()
        {
            _navigationService.LogOut();
        }
        #endregion


        /*[RelayCommand]
        private void AddWaiter(PasswordBox? pwdBox)
        {
            try
            {
                var password = pwdBox?.Password ?? string.Empty;

                // Validate required fields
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

                _messageService.ShowSuccessMessage("Servitör skapades. Klart!");

                // Clear fields and password box
                NewWaiterFirstName = NewWaiterLastName = NewWaiterEmail = NewWaiterPhone = string.Empty;
                NewWaiterRestaurantId = 0;
                pwdBox?.Clear();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }*/

        [RelayCommand]
        private void AddWaiter(PasswordBox? pwdBox)
        {
            try
            {
                var password = pwdBox?.Password ?? string.Empty;

                // Validate required fields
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

                _messageService.ShowSuccessMessage("Servitör skapades. Klart!");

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
                _dataLoaderService.DeleteWaiter(w.EmployeeId); // Använder LoggingHelper
                Waiters.Remove(w);                               // update UI
                SelectedWaiter = null;                           // clear selection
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

            // Make a copy of the selected waiter so you can safely edit
            EditableWaiter = new Waiter
            {
                EmployeeId = SelectedWaiter.EmployeeId,
                FirstName = SelectedWaiter.FirstName,
                LastName = SelectedWaiter.LastName,
                Email = SelectedWaiter.Email,
                PhoneNumber = SelectedWaiter.PhoneNumber,
                RestaurantId = SelectedWaiter.RestaurantId
            };

            // Show edit section, hide others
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

                _dataLoaderService.UpdateWaiter(EditableWaiter); // Använder LoggingHelper
                _messageService.ShowSuccessMessage("Servitören uppdaterades.");

                // Refresh list after save
                LoadWaiters();

                // Return to list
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

        

    }
}
