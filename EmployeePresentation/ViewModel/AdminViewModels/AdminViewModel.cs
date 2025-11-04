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
        private string? newFirstName;

        [ObservableProperty]
        private string? newLastName;

        [ObservableProperty]
        private string? newEmail;

        [ObservableProperty]
        private string? newPhoneNumber;

        [ObservableProperty]
        private int newRestaurantId;

        [ObservableProperty]
        private ObservableCollection<EmployeeRoleType> availableRoles = new()
        {
            EmployeeRoleType.Waiter,
            EmployeeRoleType.RestaurantManager,
            EmployeeRoleType.Admin
        };

        [ObservableProperty]
        private EmployeeRoleType selectedEmployeeRole = EmployeeRoleType.Waiter;

        [ObservableProperty]
        private bool isAddVisible;

        [ObservableProperty]
        private bool isListVisible;

        [ObservableProperty]
        private bool isEditVisible;

        [ObservableProperty]
        private bool isCompletedBookingsVisible;  //Kunna se genomförda bokningar
                                                  // Ny lösenord för Update/editWaiter
        [ObservableProperty]
        private string newPassword;

        [ObservableProperty]
        private Employee? selectedEmployee;

        [ObservableProperty]
        private Employee? editableEmployee;
        
        // New property for editable waiter restaurant ID
        [ObservableProperty]
        private int editableEmployeeRestaurantId;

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
        private ObservableCollection<RestaurantManager> restaurantManagers;

        [ObservableProperty]
        private ObservableCollection<Admin> admins;

        /// <summary>
        /// Kombinerad kollektion av alla anställdtyper
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Employee> allEmployees = new();

        [ObservableProperty]
        private ObservableCollection<Restaurant> restaurants;

        [ObservableProperty]
        private ObservableCollection<Region> regions;

        [ObservableProperty]
        private Region? selectedRegion;

        [ObservableProperty]
        private Restaurant? selectedRestaurant;
        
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
            if (SelectedEmployee is null)
                return;

            // Kopiera data från vald anställd OCH sätt rätt roll
            EditableEmployee = SelectedEmployee switch
            {
                Waiter w => new Waiter
                {
                    EmployeeId = w.EmployeeId,
                    FirstName = w.FirstName,
                    LastName = w.LastName,
                    Email = w.Email,
                    PhoneNumber = w.PhoneNumber,
                    RestaurantId = w.RestaurantId
                },
                RestaurantManager rm => new RestaurantManager
                {
                    EmployeeId = rm.EmployeeId,
                    FirstName = rm.FirstName,
                    LastName = rm.LastName,
                    Email = rm.Email,
                    PhoneNumber = rm.PhoneNumber,
                    RestaurantId = rm.RestaurantId
                },
                Admin a => new Admin
                {
                    EmployeeId = a.EmployeeId,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Email = a.Email,
                    PhoneNumber = a.PhoneNumber,
                    RestaurantId = a.RestaurantId
                },
                _ => null
            };

            if (EditableEmployee is null)
                return;

            // Sätt rätt roll baserat på typ
            SelectedEmployeeRole = SelectedEmployee switch
            {
                Waiter _ => EmployeeRoleType.Waiter,
                RestaurantManager _ => EmployeeRoleType.RestaurantManager,
                Admin _ => EmployeeRoleType.Admin,
                _ => EmployeeRoleType.Waiter
            };

            EditableEmployeeRestaurantId = SelectedEmployee.RestaurantId;

            // Sätt region och restaurang baserat på anställdens RestaurantId
            if (SelectedEmployee.RestaurantId > 0)
            {
                var restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == SelectedEmployee.RestaurantId);

                if (restaurant == null)
                {
                    var allRestaurants = _dataLoaderService.GetRestaurantsWithinRegion(null);
                    Restaurants.Clear();
                    foreach (var r in allRestaurants)
                        Restaurants.Add(r);

                    restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == SelectedEmployee.RestaurantId);
                }

                if (restaurant != null)
                {
                    var targetRegion = Regions.FirstOrDefault(reg => reg.RegionId == restaurant.RegionId);
                    if (targetRegion != null && targetRegion != SelectedRegion)
                    {
                        SelectedRegion = targetRegion;
                    }

                    var updatedRestaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == SelectedEmployee.RestaurantId);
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
        partial void OnSelectedEmployeeChanged(Employee? value)
        {
            DeleteEmployeeCommand.NotifyCanExecuteChanged();
        }

        private bool CanDelete(Employee? e) => e is not null;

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
            LoadInitialData();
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

                IEnumerable<RestaurantManager> managerList = _dataLoaderService.GetAllRestaurantManagers();
                RestaurantManagers = new ObservableCollection<RestaurantManager>(managerList);

                IEnumerable<Admin> adminList = _dataLoaderService.GetAllAdmins();
                Admins = new ObservableCollection<Admin>(adminList);

                IEnumerable<Customer> customerList = _dataLoaderService.GetAllCustomers();
                Customers = new ObservableCollection<Customer>(customerList);

                IEnumerable<Booking> bookings = _dataLoaderService.LoadCompletedBookings();
                CompletedBookings = new ObservableCollection<Booking>(bookings);

                // Kombinera alla anställdtyper
                AllEmployees.Clear();
    
                // Lägg till alla Waiters
                foreach (var waiter in waiterList)
                    AllEmployees.Add(waiter);
  
                // Lägg till alla RestaurantManagers
                foreach (var manager in managerList)
                    AllEmployees.Add(manager);
         
                // Lägg till alla Admins
                foreach (var admin in adminList)
                    AllEmployees.Add(admin);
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
        private void AddEmployee(PasswordBox? pwdBox)
        {
            try
            {
                var password = pwdBox?.Password ?? string.Empty;

                if (string.IsNullOrWhiteSpace(NewFirstName) ||
                    string.IsNullOrWhiteSpace(NewLastName) ||
                    string.IsNullOrWhiteSpace(NewEmail) ||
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

                // Skapa rätt anställdtyp baserat på vald roll
                Employee newEmployee = SelectedEmployeeRole switch
                {
                    EmployeeRoleType.Waiter => new Waiter
                    {
                        FirstName = NewFirstName!,
                        LastName = NewLastName!,
                        Email = NewEmail!,
                        PhoneNumber = NewPhoneNumber ?? "",
                        RestaurantId = SelectedRestaurant.RestaurantId
                    },
                    EmployeeRoleType.RestaurantManager => new RestaurantManager
                    {
                        FirstName = NewFirstName!,
                        LastName = NewLastName!,
                        Email = NewEmail!,
                        PhoneNumber = NewPhoneNumber ?? "",
                        RestaurantId = SelectedRestaurant.RestaurantId
                    },
                    EmployeeRoleType.Admin => new Admin
                    {
                        FirstName = NewFirstName!,
                        LastName = NewLastName!,
                        Email = NewEmail!,
                        PhoneNumber = NewPhoneNumber ?? "",
                        RestaurantId = SelectedRestaurant.RestaurantId
                    },
                    _ => throw new InvalidOperationException("Okänd anställdroll")
                };

                // Lägg till anställd baserat på typ
                if (newEmployee is Waiter waiter)
                {
                    _dataLoaderService.AddWaiter(waiter, password);
                    Waiters.Add(waiter);
                }
                else if (newEmployee is RestaurantManager manager)
                {
                    _dataLoaderService.AddRestaurantManager(manager, password);
                    RestaurantManagers.Add(manager);

                }
                else if (newEmployee is Admin admin)
                {
                    _dataLoaderService.AddAdmin(admin, password);
                    Admins.Add(admin);
                }
                // För RestaurantManager och Admin behövs motsvarande Add-metoder
                
 

                LoadInitialData();
                IsAddVisible = false;
                IsListVisible = true;

                // Clear fields and password box
                NewFirstName = NewLastName = NewEmail = NewPhoneNumber = string.Empty;
                NewRestaurantId = 0;
                SelectedEmployeeRole = EmployeeRoleType.Waiter; // Reset to default
                SelectedEmployee = null; // Töm urval för att tvinga uppdatering
                pwdBox?.Clear();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }

        [RelayCommand(CanExecute = nameof(CanDelete))]
        private void DeleteEmployee(Employee? employee)
        {
            if (employee is null) return;

            try
            {
                // Anonymisera istället för hard delete
                employee.FirstName = "RADERAD";
                employee.LastName = "ANSTÄLLD";
                employee.Email = "raderad@exempel.com";
                employee.PhoneNumber = "00000000000";
                employee.PlainPassword = "000000-00000";

                // Uppdatera baserat på typ
                if (employee is Waiter waiter)
                {
                    _dataLoaderService.UpdateWaiter(waiter);
                    Waiters.Remove(waiter);
                }
                else if (employee is RestaurantManager manager)
                {
                    _dataLoaderService.UpdateRestaurantManager(manager);
                    RestaurantManagers.Remove(manager);
                }
                else if (employee is Admin admin)
                {
                    _dataLoaderService.UpdateAdmin(admin);
                    Admins.Remove(admin);
                }

                LoadInitialData();
                SelectedEmployee = null;
                _messageService.ShowSuccessMessage("Anställd togs bort (anonymiserad).");
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
        }

        [RelayCommand]
        private void EditEmployee()
        {
            if (SelectedEmployee == null)
            {
                _messageService.ShowErrorMessage("Välj en anställd att redigera.");
                return;
            }

            // ShowEdit gör det här redan
            ShowEditCommand.Execute(null);
        }

        [RelayCommand]
        private void SaveEditedEmployee(Employee? employee)
        {
            System.Diagnostics.Debug.WriteLine("SaveEditedEmployee called");
            if (employee == null)
            {
                _messageService.ShowSuccessMessage("Ingen anställd att spara.");
                return;
            }

            if (SelectedRestaurant == null)
            {
                _messageService.ShowErrorMessage("Välj en restaurang.");
                return;
            }

            employee.RestaurantId = SelectedRestaurant.RestaurantId;

            // Kontrollera om rollen har ändrats
            bool roleChanged = false;
            EmployeeRoleType currentRole = EmployeeRoleType.Waiter; // default
      
            if (SelectedEmployee is Waiter)
                currentRole = EmployeeRoleType.Waiter;
            else if (SelectedEmployee is RestaurantManager)
                currentRole = EmployeeRoleType.RestaurantManager;
            else if (SelectedEmployee is Admin)
                currentRole = EmployeeRoleType.Admin;

            roleChanged = currentRole != SelectedEmployeeRole;
            System.Diagnostics.Debug.WriteLine($"Role changed: {roleChanged}, Current role: {currentRole}, Selected role: {SelectedEmployeeRole}");

            // Om roll har ändrats, kräv lösenord
            if (roleChanged && string.IsNullOrWhiteSpace(NewPassword))
            {
                _messageService.ShowErrorMessage("Lösenord krävs när du ändrar en anställds roll.");
                return;
            }

            try
            {
                if (roleChanged)
                {
                    System.Diagnostics.Debug.WriteLine("Creating new employee object for role change");
                    // Rollen har ändrats - skapa nytt objekt med rätt typ och uppdatera
                    Employee newEmployee = SelectedEmployeeRole switch
                    {
                        EmployeeRoleType.Waiter => new Waiter
                        {
                            EmployeeId = employee.EmployeeId,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            Email = employee.Email,
                            PhoneNumber = employee.PhoneNumber,
                            RestaurantId = SelectedRestaurant.RestaurantId
                        },
                        EmployeeRoleType.RestaurantManager => new RestaurantManager
                        {
                            EmployeeId = employee.EmployeeId,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            Email = employee.Email,
                            PhoneNumber = employee.PhoneNumber,
                            RestaurantId = SelectedRestaurant.RestaurantId
                        },
                        EmployeeRoleType.Admin => new Admin
                        {
                            EmployeeId = employee.EmployeeId,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            Email = employee.Email,
                            PhoneNumber = employee.PhoneNumber,
                            RestaurantId = SelectedRestaurant.RestaurantId
                        },
                        _ => throw new InvalidOperationException("Okänd anställdroll")
                    };

                    System.Diagnostics.Debug.WriteLine($"New employee created: {newEmployee.GetType().Name}, EmployeeId: {newEmployee.EmployeeId}");

                    // Hasha och spara nytt lösenord (om angivet)
                    if (!string.IsNullOrWhiteSpace(NewPassword))
                        newEmployee.SetPassword(NewPassword);

                    System.Diagnostics.Debug.WriteLine("Updating employee based on new role");
                    // Uppdatera baserat på ny roll
                    if (SelectedEmployeeRole == EmployeeRoleType.Waiter)
                        _dataLoaderService.UpdateWaiter((Waiter)newEmployee);
                    else if (SelectedEmployeeRole == EmployeeRoleType.RestaurantManager)
                        _dataLoaderService.UpdateRestaurantManager((RestaurantManager)newEmployee);
                    else if (SelectedEmployeeRole == EmployeeRoleType.Admin)
                        _dataLoaderService.UpdateAdmin((Admin)newEmployee);

                    _messageService.ShowSuccessMessage($"Anställd uppdaterad och roll ändrad till {SelectedEmployeeRole}.");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("No role change, updating existing employee");
                    // Ingen rolländring - uppdatera bara befintlig entitet
                    if (!string.IsNullOrWhiteSpace(NewPassword))
                        employee.SetPassword(NewPassword);

                    employee.RestaurantId = SelectedRestaurant.RestaurantId;

                    if (employee is Waiter waiter)
                    {
                        _dataLoaderService.UpdateWaiter(waiter);
                    }
                    else if (employee is RestaurantManager manager)
                    {
                        _dataLoaderService.UpdateRestaurantManager(manager);
                    }
                    else if (employee is Admin admin)
                    {
                        _dataLoaderService.UpdateAdmin(admin);
                    }
                    else
                    {
                        _messageService.ShowErrorMessage("Okänd anställdtyp.");
                        return;
                    }

                    _messageService.ShowSuccessMessage("Ändringar sparade.");
                }

                // Ladda om ALL data för att säkerställa DataGrid uppdateras korrekt
                LoadInitialData();
 
                NewPassword = string.Empty;
                SelectedEmployeeRole = EmployeeRoleType.Waiter; // Reset roll
                SelectedEmployee = null; // Töm urval för att tvinga uppdatering

                IsListVisible = true;
                IsEditVisible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception in SaveEditedEmployee: {ex.Message}");
                _messageService.ShowErrorMessage($"Kunde inte spara ändringar: {ex.Message}");
            }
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