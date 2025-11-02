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

        #region "Services"
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;

        #endregion

        #region "Properties"
        [ObservableProperty]
        private string windowTitle;

        [ObservableProperty]
        private Admin? admin;
        #endregion

        // Fields for the new waiter
        [ObservableProperty]
        private string? newWaiterFirstName;

        [ObservableProperty]
        private string? newWaiterLastName;

        [ObservableProperty]
        private string? newWaiterEmail;

        [ObservableProperty]
        private string? newWaiterPhone;

        [ObservableProperty]
        private int newWaiterRestaurantId;

        [ObservableProperty]
        private bool isAddVisible;

        [ObservableProperty]
        private bool isListVisible;

        [ObservableProperty]
        private bool isEditVisible;

        [ObservableProperty]
        private bool isCompletedBookingsVisible;  //Kunna se genomförda bokningar

        [ObservableProperty]
        private Waiter? selectedWaiter;

        [ObservableProperty]
        private Waiter? editableWaiter;

        // New property for editable waiter restaurant ID
        [ObservableProperty]
        private int editableWaiterRestaurantId;

        [ObservableProperty]
        private bool isMenuVisible;


        #region Booking Management
        [ObservableProperty]
        private ObservableCollection<Booking> completedBookings = new();

        [ObservableProperty]
        private Booking? selectedBooking;
        #endregion

        // Hämtar restauranger för dropdown i new waiter
        [ObservableProperty]
        private ObservableCollection<Waiter> waiters;

        [ObservableProperty]
        private ObservableCollection<Restaurant> restaurants;

        [ObservableProperty]
        private ObservableCollection<Region> regions;

        [ObservableProperty]
        private Region? selectedRegion;

        private Restaurant? _selectedRestaurant;
        public Restaurant? SelectedRestaurant
        {
            get => _selectedRestaurant;
            set
            {
                if (_selectedRestaurant != value)
                {
                    _selectedRestaurant = value;
                    OnPropertyChanged();
                    if (value != null)
                    {
                        // Automatiskt sätt region baserat på restaurangens region
                        var region = Regions.FirstOrDefault(r => r.RegionId == value.RegionId);
                        if (region != null && region != SelectedRegion)
                        {
                            SelectedRegion = region;
                        }
                    }
                }
            }
        }

        // Ny lösenord för Update/editWaiter
        [ObservableProperty]
        private string newPassword;

        // Kunder
        [ObservableProperty]
        private ObservableCollection<Customer> customers = new();

        [ObservableProperty]
        private Customer selectedCustomer;

        [ObservableProperty]
        private bool isCustomerMenuVisible;

        // Logging
        [ObservableProperty]
        private bool isLoggingVisible;

        [ObservableProperty]
        private LoggingViewModel? loggingViewModel;


        public AdminViewModel(INavigationService navigationService,
           IMessageService messageService,
           IInactivityService inactivityService,
           IDataLoaderService dataLoaderService,
           Admin? admin)
           : base(navigationService, messageService, inactivityService)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;
            Admin = admin;

            if (Admin != null)
                WindowTitle = $"Välkommen {Admin.FullName} till din adminvy";

            RefreshCustomerList();
            LoadInitialData();

            // Set default restaurant based on admin's home restaurant
            if (Admin != null && Admin.RestaurantId > 0)
            {
                var adminRestaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == Admin.RestaurantId);
                if (adminRestaurant != null)
                {
                    SelectedRestaurant = adminRestaurant;
                }
            }

            ShowListCommand.Execute(null); // Visa Hantera servitörer som startvy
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

            EditableWaiterRestaurantId = SelectedWaiter.RestaurantId;

            // Sätt region och restaurang baserat på servitörens RestaurantId
            if (SelectedWaiter.RestaurantId > 0)
            {
                // Hitta restaurangen baserat på RestaurantId
                var restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == SelectedWaiter.RestaurantId);
                
                // Om restaurangen inte finns i listan, ladda om alla restauranger först
                if (restaurant == null)
                {
                    var allRestaurants = _dataLoaderService.GetRestaurantsWithinRegion(null);
                    Restaurants.Clear();
                    foreach (var r in allRestaurants)
                        Restaurants.Add(r);
                    
                    restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == SelectedWaiter.RestaurantId);
                }
                
                if (restaurant != null)
                {
                    // Sätt region (detta kommer trigga OnSelectedRegionChanged och ladda om restauranger)
                    var targetRegion = Regions.FirstOrDefault(reg => reg.RegionId == restaurant.RegionId);
                    if (targetRegion != null && targetRegion != SelectedRegion)
                    {
                        SelectedRegion = targetRegion;
                    }
                    
                    // Sätt restaurang (efter att rätt regions restauranger är laddade)
                    var updatedRestaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == SelectedWaiter.RestaurantId);
                    if (updatedRestaurant != null)
                    {
                        SelectedRestaurant = updatedRestaurant;
                    }
                }
            }

            IsEditVisible = true;
            IsAddVisible = false;
            IsListVisible = false;
            IsCustomerMenuVisible = false;
            IsLoggingVisible = false;
            IsCompletedBookingsVisible = false;
        }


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
        {
            DeleteWaiterCommand.NotifyCanExecuteChanged();
        }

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
            RefreshCustomerList();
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

        #region "Helper Methods"
        /// <summary>
        /// Laddar om kundlistan från databasen
        /// </summary>
        private void RefreshCustomerList()
        {
            try
            {
                var customerList = new ObservableCollection<Customer>(_dataLoaderService.GetAllCustomers());
                Customers.Clear();
                foreach (var customer in customerList)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte uppdatera kundlistan: {ex.Message}");
            }
        }

        public void LoadInitialData()
        {
            try
            {
                IEnumerable<Region> regionList = _dataLoaderService.GetAllRegions();
                Regions = new ObservableCollection<Region>(regionList);

                IEnumerable<Restaurant> restaurantList = _dataLoaderService.GetRestaurantsWithinRegion(null);
                Restaurants = new ObservableCollection<Restaurant>(restaurantList);

                IEnumerable<Waiter> waiterList = _dataLoaderService.GetAllWaiters();
                Waiters = new ObservableCollection<Waiter>(waiterList);

                IEnumerable<Customer> customerList = _dataLoaderService.GetAllCustomers();
                Customers = new ObservableCollection<Customer>(customerList);

                IEnumerable<Booking> bookings = _dataLoaderService.LoadCompletedBookings();
                CompletedBookings = new ObservableCollection<Booking>(bookings);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda grunddata: {ex.Message}");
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

                if (SelectedRestaurant == null)
                {
                    _messageService.ShowErrorMessage("Välj en restaurang.");
                    return;
                }

                var waiter = new Waiter
                {
                    FirstName = NewWaiterFirstName!,
                    LastName = NewWaiterLastName!,
                    Email = NewWaiterEmail!,
                    PhoneNumber = NewWaiterPhone ?? "",
                    RestaurantId = SelectedRestaurant.RestaurantId
                };

                _dataLoaderService.AddWaiter(waiter, password); // Använder LoggingHelper automatiskt

                Waiters.Add(waiter); //  Lägg till i listan direkt så att UI uppdateras

                LoadInitialData();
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

        [RelayCommand(CanExecute = nameof(CanDelete))]
        private void DeleteWaiter(Waiter? w)
        {
            if (w is null) return;

            try
            {
                // Anonymisera istället för hard delete för att undvika foreign key constraints
                w.FirstName = "RADERAD";
                w.LastName = "SERVITÖR";
                w.Email = "raderad@exempel.com";
                w.PhoneNumber = "00000000000";

                // Uppdatera servitören med anonymiserad data
                _dataLoaderService.UpdateWaiter(w);

                Waiters.Remove(w);
                LoadInitialData();
                SelectedWaiter = null;
                _messageService.ShowSuccessMessage("Servitören togs bort (anonymiserad).");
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

            LoadInitialData();

            // Set selected region and restaurant based on the waiter's restaurant
            var restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == EditableWaiter.RestaurantId);
            if (restaurant != null)
            {
                SelectedRegion = Regions.FirstOrDefault(reg => reg.RegionId == restaurant.RegionId);
                SelectedRestaurant = restaurant;
            }

            IsEditVisible = true;
            IsAddVisible = false;
            IsListVisible = false;
        }

        [RelayCommand]
        private void SaveEditedWaiter(Waiter waiter)
        {
            if (waiter == null)
            {
                _messageService.ShowErrorMessage("Ingen servitör att spara.");
                return;
            }

            if (SelectedRestaurant == null)
            {
                _messageService.ShowErrorMessage("Välj en restaurang.");
                return;
            }

            waiter.RestaurantId = SelectedRestaurant.RestaurantId;

            // Hasha och spara nytt lösenord
            if (!string.IsNullOrWhiteSpace(NewPassword))
                waiter.SetPassword(NewPassword);

            // Skicka till BusinessLayer
            _dataLoaderService.UpdateWaiter(waiter);

            _messageService.ShowSuccessMessage("Ändringar sparade.");

            LoadInitialData();
            // Rensa fältet
            NewPassword = string.Empty;

            IsListVisible = true;
            IsEditVisible = false;
        }

        [RelayCommand]
        private void CancelEdit()
        {
            IsEditVisible = false;
            IsListVisible = true;
        }

        [RelayCommand]
        private void NavigateToMenuItem()
        {
            _navigationService.NavigateToMenuItemView();
        }

        [RelayCommand]
        private void NavigateToRestaurantMenuItem()
        {
            _navigationService.NavigateToRestaurantMenuItemView();
        }

        [RelayCommand]
        private void NavigateToCustomerManagement()
        {
            _navigationService.NavigateToCustomerManagementView();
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
            LoadInitialData();
        }

        partial void OnNewWaiterRestaurantIdChanged(int value)
        {
            var restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == value);
            SelectedRegion = restaurant?.Region;
        }

        partial void OnSelectedRegionChanged(Region? value)
        {
            // Alltid ladda om restauranger när region ändras
            if (value != null)
            {
                ReloadRestaurantsForSelectedRegion();
            }
        }

        private void ReloadRestaurantsForSelectedRegion()
        {
            int? regionId = SelectedRegion?.RegionId;

            var list = _dataLoaderService.GetRestaurantsWithinRegion(regionId);
            // Behåll nuvarande vald restaurang-id för återställning
            int? previousRestaurantId = SelectedRestaurant?.RestaurantId;

            Restaurants.Clear();
            foreach (var r in list)
                Restaurants.Add(r);

            // Om tidigare vald restaurang inte längre finns -> välj första om finns
            if (previousRestaurantId.HasValue)
            {
                Restaurant? match = null;
                foreach (var r in Restaurants)
                {
                    if (r.RestaurantId == previousRestaurantId.Value)
                    {
                        match = r;
                        break;
                    }
                }
                SelectedRestaurant = match ?? (Restaurants.Count > 0 ? Restaurants[0] : null);
            }
            else
            {
                SelectedRestaurant = Restaurants.Count > 0 ? Restaurants[0] : null;
            }
        }
    }
}