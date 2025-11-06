using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System.Collections.ObjectModel;
using System.Security;
using System.Windows.Media.Imaging;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Hanterar logiken för inloggning och binder till vyn
    /// </summary>
    /// 

    // ViewModelBase är en klass som ärver från ObservableObject och implementerar INotifyPropertyChanged
    public partial class LoginViewModel : NavigationViewModel
    {
        #region "Controller"
        //private readonly IFileDialogService _fileDialogService;
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        #endregion

        #region "Properties"
        [ObservableProperty] 
        private string employeeId = string.Empty;
        public SecureString? SecurePassword { private get; set; }

        [ObservableProperty]
        private string windowTitle = "Login";

        [ObservableProperty]
        private ObservableCollection<Region> regions = new();

        [ObservableProperty]
        private ObservableCollection<Restaurant> restaurants = new();

        [ObservableProperty]
        private Region? selectedRegion;

        [ObservableProperty]
        private Restaurant? selectedRestaurant;
        #endregion

        #region "Constructor"
        public LoginViewModel(
            INavigationService navigationService,
            IDataLoaderService dataLoaderService,
            IMessageService messageService)
            : base(navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;

            LoadInitialData();
        }
        #endregion

        #region "Initialization"
        public void LoadInitialData()
        {
            try
            {
                var regionList = _dataLoaderService.GetAllRegions(); // Via EmployeeController -> EmployeeRepository
                Regions = new ObservableCollection<Region>(regionList);

                var restaurantList = _dataLoaderService.GetRestaurantsWithinRegion(null);
                Restaurants = new ObservableCollection<Restaurant>(restaurantList);
            }
            catch (Exception ex)
            {
                // Logga fel men visa ingen MessageBox
                _messageService.ShowErrorMessage($"Kunde inte ladda grunddata, kontakta admin");
                System.Diagnostics.Debug.WriteLine($"LoadInitialData error: {ex.Message}");
            }
        }
        #endregion

        #region "Partial property changed"
        partial void OnEmployeeIdChanged(string value)
        {
            LoadEmployeeContext(value);
        }

        partial void OnSelectedRegionChanged(Region? value)
        {
            ReloadRestaurantsForSelectedRegion();
        }
        #endregion

        #region "Employee context"
        private void LoadEmployeeContext(string inputId)
        {
            if (!int.TryParse(inputId, out var id) || id <= 0)
            {
                SelectedRegion = null;
                SelectedRestaurant = null;
                return;
            }

            var employee = _dataLoaderService.GetEmployeeStandardRestaurant(id);
            if (employee == null)
                return;

            var restaurant = employee.Restaurant;
            var region = restaurant.Region;

            if (region != null)
            {
                // Kontrollera om region redan finns
                Region? found = null;
                foreach (var reg in Regions)
                {
                    if (reg.RegionId == region.RegionId)
                    {
                        found = reg;
                        break;
                    }
                }
                if (found == null)
                {
                    Regions.Add(region);
                    found = region;
                }
                SelectedRegion = found;
            }
            else
            {
                SelectedRegion = null;
            }

            ReloadRestaurantsForSelectedRegion();

            if (restaurant != null)
            {
                Restaurant? restFound = null;
                foreach (var rest in Restaurants)
                {
                    if (rest.RestaurantId == restaurant.RestaurantId)
                    {
                        restFound = rest;
                        break;
                    }
                }
                if (restFound == null)
                {
                    Restaurants.Add(restaurant);
                    restFound = restaurant;
                }
                SelectedRestaurant = restFound;
            }
            else
            {
                SelectedRestaurant = null;
            }
        }
        #endregion

        #region "Restaurant reload"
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
        #endregion

        #region "Commands"
        /// <summary>
        /// Log in metod som autentiserar användare mot databasen
        /// </summary>
        [RelayCommand]
        private void Login()
        {
            if (string.IsNullOrWhiteSpace(EmployeeId))
            {
                _messageService.ShowErrorMessage("Anställningsnummer saknas.");
                return;
            }

            if (!int.TryParse(EmployeeId, out var parsedEmployeeId))
            {
                _messageService.ShowErrorMessage("Anställningsnummer måste vara ett tal.");
                return;
            }

            if (SecurePassword == null || SecurePassword.Length == 0)
            {
                _messageService.ShowErrorMessage("Lösenord saknas.");
                return;
            }

            Employee? authenticatedEmployee = _dataLoaderService.AuthenticateUser(parsedEmployeeId, SecurePassword);

            if (authenticatedEmployee is null)
            {
                _messageService.ShowErrorMessage("Fel anställningsnummer eller lösenord.");
                return;
            }
            // Uppdatera den inloggade användarens restaurangkontext med den valda restaurangen
            authenticatedEmployee.RestaurantId = SelectedRestaurant.RestaurantId;
            authenticatedEmployee.Restaurant = SelectedRestaurant;

            // Uppdatera den inloggade användarens restaurangkontext med den valda restaurangen
            authenticatedEmployee.RestaurantId = SelectedRestaurant.RestaurantId;
            authenticatedEmployee.Restaurant = SelectedRestaurant;


            SessionManagerService.Instance.CurrentUser = authenticatedEmployee;

            NavigateByRole(authenticatedEmployee);
        }

        private void NavigateByRole(Employee employee)
        {
            if (employee is IEmployeeRole roleEmployee)
            {
                switch (roleEmployee.RoleType)
                {
                    case EmployeeRoleType.Waiter:
                        _navigationService.NavigateToWaiterView();
                        break;
                    case EmployeeRoleType.RestaurantManager:
                        _navigationService.NavigateToRestaurantManagerView();
                        break;
                    case EmployeeRoleType.Admin:
                        _navigationService.NavigateToAdminView();
                        break;
                    default:
                        _messageService.ShowErrorMessage($"{employee.FullName} saknar behörighet");
                        break;
                }
            }
            else
            {
                _messageService.ShowErrorMessage($"{employee.FullName} saknar behörighet");
            }
        }

        #endregion
    }
}
