using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för att skapa en ny bokning
    /// Foljer MVVM-monstret och Single Responsibility Principle
    /// Ansvarar endast for logiken kring att skapa bokningar
    /// </summary>
    public partial class CreateBookingViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly MessageService _messageService;
        private readonly int _currentRestaurantId;

        #region "Observable Properties"
        /// <summary>
        /// Kundens förnamn
        /// </summary>
        [ObservableProperty]
        private string customerFirstName = string.Empty;

        /// <summary>
        /// Kundens efternamn
        /// </summary>
        [ObservableProperty]
        private string customerLastName = string.Empty;

        /// <summary>
        /// Kundens telefonnummer
        /// </summary>
        [ObservableProperty]
        private string customerPhoneNumber = string.Empty;

        /// <summary>
        /// Kundens email
        /// </summary>
        [ObservableProperty]
        private string customerEmail = string.Empty;

        /// <summary>
        /// Valt datum for bokningen
        /// </summary>
        [ObservableProperty]
        private DateTime selectedDate = DateTime.Today;

        /// <summary>
        /// Minsta datum som kan väljas (idag)
        /// </summary>
        [ObservableProperty]
        private DateTime minDate = DateTime.Today;

        /// <summary>
        /// Största datum som kan väljas (3 månader framåt)
        /// </summary>
        [ObservableProperty]
        private DateTime maxDate = DateTime.Today.AddMonths(3);

        /// <summary>
        /// Antal gäster
        /// </summary>
        [ObservableProperty]
        private int numberOfGuests = 2;

        /// <summary>
        /// Vald tidsslot
        /// </summary>
        [ObservableProperty]
        private TimeSlotViewModel? selectedTimeSlot;

        /// <summary>
        /// Specialkost eller annan information om bokningen
        /// </summary>
        [ObservableProperty]
        private string specialRequests = string.Empty;

        /// <summary>
        /// Om tidsslots laddas
        /// </summary>
        [ObservableProperty]
        private bool isLoadingTimeSlots = false;

        /// <summary>
        /// Om det finns befintlig kund
        /// </summary>
        [ObservableProperty]
        private bool hasExistingCustomer = false;

        /// <summary>
        /// Befintlig kund (om den hittades)
        /// </summary>
        [ObservableProperty]
        private Customer? existingCustomer;

        /// <summary>
        /// Vald region för att filtrera restauranger
        /// </summary>
        [ObservableProperty]
        private Region? selectedRegion;

        /// <summary>
        /// Vald restaurang för bokningen
        /// </summary>
        [ObservableProperty]
        private Restaurant? selectedRestaurant;

        /// <summary>
        /// Visar varningstext om ingen e-post anges
        /// </summary>
        [ObservableProperty]
        private bool showEmailWarning = false;
        #endregion

        #region "Collections"
        /// <summary>
        /// Lista med tillgangliga tidsslots
        /// </summary>
        public ObservableCollection<TimeSlotViewModel> AvailableTimeSlots { get; } = new();

        /// <summary>
        /// Lista med alla regioner
        /// </summary>
        public ObservableCollection<Region> AllRegions { get; } = new();

        /// <summary>
        /// Lista med restauranger (filtrerad på vald region)
        /// </summary>
        public ObservableCollection<Restaurant> FilteredRestaurants { get; } = new();

        #endregion

        /// <summary>
        /// Konstruktor
        /// </summary>
        public CreateBookingViewModel(int restaurantId)
        {
            _dataLoaderService = new DataLoaderService();
            _messageService = new MessageService();
            _currentRestaurantId = restaurantId;

            // Ladda alla regioner
            LoadAllRegions();

            // Ladda den nuvarande restaurangen och sätt som förvald
            SelectedRestaurant = _dataLoaderService._restaurantController.GetRestaurantWithTables(_currentRestaurantId);

            // Sätt vald region baserat på nuvarande restaurang
            if (SelectedRestaurant != null)
            {
                // Använd RegionController istället för LINQ
                SelectedRegion = _dataLoaderService._regionController.FindRegionById(AllRegions, SelectedRestaurant.RegionId);
            }

            // Ladda tillgängliga tidsslots för dagens datum vid start
            LoadAvailableTimeSlots();
        }

        #region "Partial Methods - Property Changed"

        /// <summary>
        /// När telefonnumret ändras, försök hitta befintlig kund
        /// </summary>
        partial void OnCustomerPhoneNumberChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
                return;
            }

            // Försök hitta kunden
            Customer? customer = _dataLoaderService._customerController.FindCustomerByPhoneNumber(value);
            
            if (customer != null)
            {
                ExistingCustomer = customer;
                HasExistingCustomer = true;
                
                // Fyll i kundens information automatiskt
                CustomerFirstName = customer.FirstName;
                CustomerLastName = customer.LastName;

                if (customer.Email != null)
                {
                    CustomerEmail = customer.Email;
                }
                else
                {
                    CustomerEmail = string.Empty;
                }
                //// Om kunden har en hemmarestaurang, föreslå den
                //if (customer.HomeRestaurantId is int homeRestaurantId)
                //{
                //    // Försök hitta hemmarestaurangen i den aktuella filtreringen
                //    Restaurant? homeRestaurant = _dataLoaderService._restaurantController.FindRestaurantById(FilteredRestaurants, homeRestaurantId);
                    
                //    if (homeRestaurant != null)
                //    {
                //        SelectedRestaurant = homeRestaurant;
                //    }
                //    else
                //    {
                //        // Hemmarestaurangen kanske finns i en annan region, ladda den regionen
                //        IEnumerable<Restaurant> allRestaurants = _dataLoaderService._restaurantController.GetRestaurantsWithinRegion(null);
                //        Restaurant? homeRestaurantFull = _dataLoaderService._restaurantController.FindRestaurantById(allRestaurants, homeRestaurantId);
                        
                //        if (homeRestaurantFull != null)
                //        {
                //            Region? homeRegion = _dataLoaderService._regionController.FindRegionById(AllRegions, homeRestaurantFull.RegionId);
                            
                //            if (homeRegion != null)
                //            {
                //                SelectedRegion = homeRegion; // Detta kommer att trigga LoadRestaurantsForRegion
                //                SelectedRestaurant = _dataLoaderService._restaurantController.FindRestaurantById(FilteredRestaurants, homeRestaurantId);
                //            }
                //        }
                //    }
                //}
            }
            else
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
            }
        }

        /// <summary>
        /// När datum ändras, ladda om tillgängliga tidsslots
        /// </summary>
        partial void OnSelectedDateChanged(DateTime value)
        {
            LoadAvailableTimeSlots();
        }

        /// <summary>
        /// När antal gäster ändras, ladda om tillgängliga tidsslots
        /// </summary>
        partial void OnNumberOfGuestsChanged(int value)
        {
            LoadAvailableTimeSlots();
        }

        /// <summary>
        /// När region ändras, ladda restauranger för den regionen
        /// </summary>
        partial void OnSelectedRegionChanged(Region? value)
        {
            if (value != null)
            {
                LoadRestaurantsForRegion(value.RegionId);
            }
        }

        /// <summary>
        /// När restaurang ändras, ladda om tillgängliga tidsslots
        /// </summary>
        partial void OnSelectedRestaurantChanged(Restaurant? value)
        {
            if (value != null)
            {
                LoadAvailableTimeSlots();
            }
        }
        #endregion

        #region "Private Methods"

        /// <summary>
        /// Laddar alla regioner
        /// </summary>
        private void LoadAllRegions()
        {
            try
            {
                IEnumerable<Region> regions = _dataLoaderService._regionController.GetAllRegions();
                
                AllRegions.Clear();
                foreach (Region region in regions)
                {
                    AllRegions.Add(region);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda regioner: {ex.Message}");
            }
        }

        /// <summary>
        /// Laddar restauranger för en specifik region
        /// </summary>
        private void LoadRestaurantsForRegion(int regionId)
        {
            try
            {
                IEnumerable<Restaurant> restaurants = _dataLoaderService._restaurantController.GetRestaurantsWithinRegion(regionId);
                
                FilteredRestaurants.Clear();
                foreach (var restaurant in restaurants)
                {
                    FilteredRestaurants.Add(restaurant);
                }

                // Om nuvarande vald restaurang inte finns i den nya regionen, välj första restaurangen
                if (SelectedRestaurant == null || !_dataLoaderService._restaurantController.RestaurantExistsInCollection(FilteredRestaurants, SelectedRestaurant.RestaurantId))
                {
                    SelectedRestaurant = GetFirstRestaurantFromCollection(FilteredRestaurants);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda restauranger: {ex.Message}");
            }
        }

        /// <summary>
        /// Hämtar första restaurangen från en collection
        /// </summary>
        private Restaurant? GetFirstRestaurantFromCollection(ObservableCollection<Restaurant> restaurants)
        {
            foreach (Restaurant restaurant in restaurants)
            {
                return restaurant; 
            }
            return null;
        }

        /// <summary>
        /// Laddar tillgängliga tidsslots for valt datum och antal gäster
        /// Följer Information Expert (GRASP) - frågar BookingController om lediga tider
        /// </summary>
        private void LoadAvailableTimeSlots()
        {
            if (SelectedRestaurant == null)
                return;

            IsLoadingTimeSlots = true;
            AvailableTimeSlots.Clear();
            SelectedTimeSlot = null;

            try
            {
                // Konvertera DateTime till DateOnly
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

                // Hamta tillgangliga tidsslots fran controller
                IEnumerable<TimeOnly> availableSlots = _dataLoaderService._bookingController
                    .GetAvailableTimeSlots(SelectedRestaurant.RestaurantId, bookingDate, NumberOfGuests);

                // Skapa ViewModels for varje tidsslot
                foreach (TimeOnly slot in availableSlots)
                {
                    TimeSlotViewModel slotViewModel = new TimeSlotViewModel(slot);
                    AvailableTimeSlots.Add(slotViewModel);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda lediga tider: {ex.Message}");
            }
            finally
            {
                IsLoadingTimeSlots = false;
            }
        }

        #endregion

        #region "Commands"

        /// <summary>
        /// Command for att välja en tidsslot
        /// </summary>
        [RelayCommand]
        private void SelectTimeSlot(TimeSlotViewModel? timeSlot)
        {
            if (timeSlot == null)
                return;

            // Avmarkera alla tidsslots
            foreach (TimeSlotViewModel slot in AvailableTimeSlots)
            {
                slot.Deselect();
            }

            // Markera den valda
            timeSlot.Select();
            SelectedTimeSlot = timeSlot;
        }

        /// <summary>
        /// Command for att skapa bokningen
        /// Fäljer Command pattern - inkapslar en åtgard
        /// </summary>
        [RelayCommand]
        private void CreateBooking()
        {
            // Validering
            if (string.IsNullOrWhiteSpace(CustomerPhoneNumber))
            {
                _messageService.ShowErrorMessage("Telefonnummer måste anges.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CustomerFirstName))
            {
                _messageService.ShowErrorMessage("Förnamn måste anges.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CustomerLastName))
            {
                _messageService.ShowErrorMessage("Efternamn måste anges.");
                return;
            }

            if (NumberOfGuests <= 0)
            {
                _messageService.ShowErrorMessage("Antal gäster måste vara minst 1.");
                return;
            }

            if (SelectedRestaurant == null)
            {
                _messageService.ShowErrorMessage("Välj en restaurang.");
                return;
            }

            if (SelectedTimeSlot == null)
            {
                _messageService.ShowErrorMessage("Välj en tidsslot.");
                return;
            }

            try
            {
                int customerId;
                string? emailToUse;
                if (string.IsNullOrWhiteSpace(CustomerEmail))
                {
                    emailToUse = null;
                }
                else
                {
                    emailToUse = CustomerEmail;
                }

                // Om kunden inte finns, skapa en ny
                if (ExistingCustomer == null)
                {
                    Customer newCustomer = _dataLoaderService._customerController.CreateCustomer(
                        CustomerFirstName,
                        CustomerLastName,
                        CustomerPhoneNumber,
                        emailToUse,
                        SelectedRestaurant.RestaurantId,
                        SelectedRestaurant.RestaurantId // Sätt hemmarestaurang till den valda restaurangen
                    );
                    customerId = newCustomer.CustomerId;
                }
                else
                {
                    customerId = ExistingCustomer.CustomerId;
                }

                // Skapa bokningen
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
                TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;

                // Hantera specialrequests som null om fältet lämnas tomt vid bokning
                string? specialRequestsToUse;
                if (string.IsNullOrWhiteSpace(SpecialRequests))
                {
                    specialRequestsToUse = null;
                }
                else
                {
                    specialRequestsToUse = SpecialRequests;
                }

                Booking? booking = _dataLoaderService._bookingController.CreateBooking(
                    customerId,
                    SelectedRestaurant.RestaurantId,
                    bookingDate,
                    bookingTime,
                    NumberOfGuests,
                    specialRequestsToUse
                    );

                if (booking == null)
                {
                    _messageService.ShowErrorMessage("Kunde inte skapa bokningen. Inget ledigt bord hittades.");
                    return;
                }

                // Trigga en event för att uppdatera bordsvyn
                OnBookingCreated?.Invoke(this, EventArgs.Empty);

                // Stäng fönstret via NavigationService
                NavigationService.CloseWindow(this);
            }
            catch (ArgumentException ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Ett fel uppstod: {ex.Message}");
            }
        }

        /// <summary>
        /// Event som triggas när en bokning har skapats
        /// </summary>
        public event EventHandler? OnBookingCreated;

        /// <summary>
        /// Command for att avbryta och stänga fönstret
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            // Stäng fönstret via NavigationService
            NavigationService.CloseWindow(this);
        }
        #endregion
    }
}
