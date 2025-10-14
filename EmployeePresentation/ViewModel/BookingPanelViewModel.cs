using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för BookingPanel UserControl - hanterar bokningslogik
    /// </summary>
    public partial class BookingPanelViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly IBookingService _bookingService;
        private readonly MessageService _messageService;
        private readonly TableMapViewModel _tableMapViewModel;
        private readonly ObservableCollection<TableViewModel> _allTables;
        private readonly TableStatusViewModel _tableStatusViewModel;

        // Properties från WaiterWorkspaceViewModel som flyttas hit
        [ObservableProperty]
        private DateTime selectedDate = DateTime.Today;

        [ObservableProperty]
        private DateTime minDate = DateTime.Today;

        [ObservableProperty]
        private DateTime maxDate = DateTime.Today.AddMonths(3);

        [ObservableProperty]
        private int numberOfGuests = 2;

        [ObservableProperty]
        private TimeSlotViewModel? selectedTimeSlot;

        [ObservableProperty]
        private bool isLoadingTimeSlots = false;

        [ObservableProperty]
        private bool showBookingPanel = false;

        [ObservableProperty]
        private string customerFirstName = string.Empty;

        [ObservableProperty]
        private string customerLastName = string.Empty;

        [ObservableProperty]
        private string customerPhoneNumber = string.Empty;

        [ObservableProperty]
        private string customerEmail = string.Empty;

        [ObservableProperty]
        private string specialRequests = string.Empty;

        [ObservableProperty]
        private bool hasExistingCustomer = false;

        [ObservableProperty]
        private int currentRestaurantId;

        [ObservableProperty]
        private Customer? existingCustomer;

        [ObservableProperty]
        private Region? selectedRegion;

        [ObservableProperty]
        private Restaurant? selectedRestaurant;

        [ObservableProperty]
        private TableViewModel? selectedTable;

        public ObservableCollection<Region> AllRegions { get; } = new();
        public ObservableCollection<Restaurant> FilteredRestaurants { get; } = new();
        public ObservableCollection<TimeSlotViewModel> AvailableTimeSlots { get; } = new();
        public Action<int> RestaurantChanged { get; internal set; }

        public BookingPanelViewModel(DataLoaderService dataLoaderService, IBookingService bookingService, TableMapViewModel tableMapViewModel, ObservableCollection<TableViewModel> allTables, TableStatusViewModel tableStatusViewModel, int restaurantId)
        {
            _dataLoaderService = dataLoaderService;
            _bookingService = bookingService;
            _tableMapViewModel = tableMapViewModel;
            _allTables = allTables;
            _tableStatusViewModel = tableStatusViewModel;
            _messageService = new MessageService();

            LoadInitialDataAndSetDefaults(restaurantId);
        }

        // Commands och metoder flyttas hit från WaiterWorkspaceViewModel
        [RelayCommand]
        private void SelectTimeSlot(TimeSlotViewModel? timeSlot)
        {
            if (timeSlot == null)
                return;

            // Om samma tidsslot väljs igen, avmarkera den
            if (timeSlot == SelectedTimeSlot)
            {
                timeSlot.Deselect();
                SelectedTimeSlot = null;
                ShowBookingPanel = false;
                return;
            }

            // Avmarkera alla tidsslots
            foreach (TimeSlotViewModel slot in AvailableTimeSlots)
            {
                slot.Deselect();
            }

            // Markera den valda
            timeSlot.Select();
            SelectedTimeSlot = timeSlot;

            // Filtrera borden baserat på vald tidsslot
            FilterTablesByTimeSlot();

            // Dölj bokningspanelen om den är öppen
            ShowBookingPanel = false;
        }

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

            if (SelectedTable == null)
            {
                _messageService.ShowErrorMessage("Välj ett bord.");
                return;
            }

            try
            {
                int customerId;
                string? emailToUse = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;
                bool isLoyaltyMember = !string.IsNullOrWhiteSpace(emailToUse);

                // Om kunden inte finns, skapa en ny
                if (ExistingCustomer == null)
                {
                    Customer newCustomer = new Customer
                    {
                        FirstName = CustomerFirstName,
                        LastName = CustomerLastName,
                        PhoneNumber = CustomerPhoneNumber,
                        Email = emailToUse,
                        RestaurantId = SelectedRestaurant.RestaurantId,
                        LoyaltyLevel = Customer.Loyalty.Bronze,
                        IsLoyaltyMember = isLoyaltyMember
                    };

                    _dataLoaderService._customerController.CreateCustomer(newCustomer);
                    customerId = newCustomer.CustomerId;
                }
                else
                {
                    customerId = ExistingCustomer.CustomerId;
                }

                // Skapa bokningsobjektet
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
                TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;
                string? specialRequestsToUse = string.IsNullOrWhiteSpace(SpecialRequests) ? null : SpecialRequests;

                Booking newBooking = new Booking
                {
                    CustomerId = customerId,
                    RestaurantId = SelectedRestaurant.RestaurantId,
                    TableId = SelectedTable.TableId,
                    Date = bookingDate,
                    TimeSlot = bookingTime,
                    NumberOfGuests = NumberOfGuests,
                    SpecialRequests = specialRequestsToUse,
                    Type = Booking.BookingType.Dinner,
                    Status = Booking.BookingStatus.Bokat
                };

                // Lägg till bokningen via BookingController med objekt
                _dataLoaderService._bookingController.AddBooking(newBooking);

                // Notifiera genom IBookingService
                _bookingService.NotifyBookingCreated(newBooking);

                // Rensa formuläret
                ClearBookingForm();
                
                _messageService.ShowSuccessMessage("Bokning skapad!");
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

        [RelayCommand]
        private void CancelBooking()
        {
            ClearBookingForm();
        }

        private void ClearBookingForm()
        {
            CustomerFirstName = string.Empty;
            CustomerLastName = string.Empty;
            CustomerPhoneNumber = string.Empty;
            CustomerEmail = string.Empty;
            SpecialRequests = string.Empty;
            HasExistingCustomer = false;
            ExistingCustomer = null;
            ShowBookingPanel = false;
            SelectedTable = null;
            
            // Avmarkera tidsslot
            if (SelectedTimeSlot != null)
            {
                SelectedTimeSlot.Deselect();
                SelectedTimeSlot = null;
            }

            // Ladda om alla bord och återställ deras status
            RefreshTablesAfterBooking();
        }

        private void LoadAllRegions()
        {
            try
            {
                IEnumerable<Region> regions = _dataLoaderService._regionController.GetAllRegions();
                
                AllRegions.Clear();
                foreach (Region region in regions)
                {
                    AllRegions.Add(region);
                    //LoadRestaurantsForRegion(region.RegionId);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda regioner: {ex.Message}");
            }
        }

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
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda restauranger: {ex.Message}");
            }
        }

        private void LoadAvailableTimeSlots()
        {
            if (SelectedRestaurant == null)
                return;

            IsLoadingTimeSlots = true;
            AvailableTimeSlots.Clear();
            SelectedTimeSlot = null;

            try
            {
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

                IEnumerable<TimeOnly> availableSlots = _dataLoaderService._bookingController
                    .GetAvailableTimeSlots(SelectedRestaurant.RestaurantId, bookingDate, NumberOfGuests);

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


        /// <summary>
        /// Laddar bord för en specifik restaurang
        /// </summary>
        public void LoadRestaurant(int restaurantId)
        {
            CurrentRestaurantId = restaurantId;

            // Delegera till TableMapViewModel
            _tableMapViewModel.LoadRestaurant(restaurantId);

            // Wrappa Tables i TableViewModel
            RefreshAllTables();
            RefreshActiveTables();
        }

        /// <summary>
        /// Uppdaterar bordslistan (används från CreateBookingView)
        /// </summary>
        public void RefreshTablesAfterBooking()
        {
            _tableMapViewModel.RefreshAfterBooking();
            RefreshAllTables();
            RefreshActiveTables();
            
            // Återställ tidsslot-filtrering efter uppdatering
            if (SelectedTimeSlot != null)
            {
                FilterTablesByTimeSlot();
            }
        }

        /// <summary>
        /// Uppdaterar listan över aktiva bord
        /// </summary>
        private void RefreshActiveTables()
        {
            if (_tableStatusViewModel != null)
            {
                _tableStatusViewModel.RefreshActiveTablesFromTableViewModels(_allTables);
            }
        }

        /// <summary>
        /// Uppdaterar alla bord (kallas efter bokning skapats)
        /// </summary>
        public void RefreshAllTables()
        {
            _allTables.Clear();
            foreach (var table in _tableMapViewModel.Tables)
            {
                var tableVm = new TableViewModel(table);
                _allTables.Add(tableVm);
            }
            
            // Om ingen tidsslot är vald, säkerställ att alla bord är i grundläge
            if (SelectedTimeSlot == null)
            {
                foreach (var tableVm in _allTables)
                {
                    tableVm.Refresh(); // Återställer IsAvailableForSlot till null
                }
            }
        }

        // Partial methods för property changes
        partial void OnCustomerPhoneNumberChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
                return;
            }

            Customer? customer = _dataLoaderService._customerController.FindCustomerByPhoneNumber(value);
            
            if (customer != null)
            {
                ExistingCustomer = customer;
                HasExistingCustomer = true;
                CustomerFirstName = customer.FirstName;
                CustomerLastName = customer.LastName;
                CustomerEmail = customer.Email ?? string.Empty;
            }
            else
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
            }
        }

        partial void OnSelectedDateChanged(DateTime value)
        {
            LoadAvailableTimeSlots();
        }

        partial void OnNumberOfGuestsChanged(int value)
        {
            LoadAvailableTimeSlots();
        }

        partial void OnSelectedRegionChanged(Region? value)
        {
            if (value != null)
            {
                LoadRestaurantsForRegion(value.RegionId);
            }
        }

        partial void OnSelectedRestaurantChanged(Restaurant? value)
        {
            if (value != null)
            {
                LoadAvailableTimeSlots();
                // Ladda om borden för den nya restaurangen
                LoadRestaurant(value.RestaurantId);
                RestaurantChanged?.Invoke(value.RestaurantId);
            }
        }

        partial void OnSelectedTimeSlotChanged(TimeSlotViewModel? value)
        {
            // Om en ny tidsslot väljs medan ett bord redan är valt
            if (value != null && SelectedTable != null)
            {
                // Återställ det valda bordet
                SelectedTable = null;
                ShowBookingPanel = false; // Dölj bokningspanelen
            }
            
            FilterTablesByTimeSlot();
        }

        partial void OnSelectedTableChanged(TableViewModel? value)
        {
            if (value != null && SelectedTimeSlot != null)
            {
                ShowBookingPanel = true;
            }
        }

        public void OnRestaurantChanged(int restaurantId)
        {
            // Uppdatera bordskartan för den nya restaurangen
            LoadRestaurant(restaurantId);
        }

        public void OnBookingCreated(object? sender, BookingCreatedEventArgs e)
        {
            // Uppdatera bordslistan när bokning skapas
            RefreshTablesAfterBooking();
        }

        private void LoadInitialDataAndSetDefaults(int restaurantId)
        {
            try
            {
                // Ladda alla regioner
                var regionList = _dataLoaderService._regionController.GetAllRegions();
                AllRegions.Clear();
                foreach (var region in regionList)
                {
                    AllRegions.Add(region);
                }

                // Ladda alla restauranger initialt
                var restaurantList = _dataLoaderService._restaurantController.GetRestaurantsWithinRegion(null);
                FilteredRestaurants.Clear();
                foreach (var restaurant in restaurantList)
                {
                    FilteredRestaurants.Add(restaurant);
                }

                // Sätt standard restaurang baserat på restaurantId
                Restaurant? defaultRestaurant = null;
                foreach (var r in FilteredRestaurants)
                {
                    if (r.RestaurantId == restaurantId)
                    {
                        defaultRestaurant = r;
                        break;
                    }
                }

                if (defaultRestaurant != null)
                {
                    // Hitta regionen i AllRegions
                    Region? foundRegion = null;
                    foreach (var r in AllRegions)
                    {
                        if (r.RegionId == defaultRestaurant.RegionId)
                        {
                            foundRegion = r;
                            break;
                        }
                    }

                    if (foundRegion != null)
                    {
                        SelectedRegion = foundRegion;
                    }

                    // Hitta restaurangen i FilteredRestaurants (eftersom SelectedRegion har laddat rätt restauranger)
                    Restaurant? foundRestaurant = null;
                    foreach (var r in FilteredRestaurants)
                    {
                        if (r.RestaurantId == restaurantId)
                        {
                            foundRestaurant = r;
                            break;
                        }
                    }

                    if (foundRestaurant != null)
                    {
                        SelectedRestaurant = foundRestaurant;
                        // Ladda tidsslots för standard restaurang
                        LoadAvailableTimeSlots();
                    }
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda grunddata: {ex.Message}");
            }
        }

        /// <summary>
        /// Filtrerar bord baserat på vald tidsslot och uppdaterar deras status
        /// </summary>
        private void FilterTablesByTimeSlot()
        {
            if (SelectedRestaurant == null) return;

            // Hämta alla bord för restaurangen från TableMapViewModel
            var allTableModels = _tableMapViewModel.Tables.Select(t => _allTables.FirstOrDefault(vm => vm.TableId == t.TableId)).Where(vm => vm != null);

            if (SelectedTimeSlot == null)
            {
                // Återställ status för alla bord om ingen tidsslot är vald
                foreach (var tableVm in allTableModels)
                {
                    tableVm!.Refresh(); // Använder Refresh för att återställa till grundstatus
                }
                return;
            }

            DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
            TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;
            TimeOnly endTime = bookingTime.AddHours(2); // Standard 2-timmars sittning

            foreach (var tableVm in allTableModels)
            {
                // Kontrollera om bordet är tillgängligt
                bool isAvailable = IsTableAvailableAtTime(tableVm!.Table, bookingDate, bookingTime, endTime);

                // Uppdatera TableViewModel för att reflektera tillgänglighet för den valda tiden
                tableVm.UpdateAvailabilityStatus(isAvailable, NumberOfGuests);
            }
        }

        /// <summary>
        /// Kontrollerar om ett bord är tillgängligt vid en viss tid
        /// En bokning blockerar endast tider som BÖRJAR inom dess 2-timmars fönster
        /// </summary>
        private bool IsTableAvailableAtTime(Table table, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            // Kontrollera om det finns några bokningar för detta bord vid den tiden
            // Bokningar med status Bokat, Anlände eller Nota blockerar bordet
            var relevantBookings = table.Bookings?
                .Where(b => b.Date == date &&
                           (b.Status == Booking.BookingStatus.Bokat ||
                            b.Status == Booking.BookingStatus.Anlände ||
                            b.Status == Booking.BookingStatus.Nota))
                .ToList();

            if (relevantBookings == null || !relevantBookings.Any())
                return true;

            // Kontrollera varje bokning för konflikt
            foreach (var booking in relevantBookings)
            {
                TimeOnly bookingStart = booking.TimeSlot;
                TimeOnly bookingEnd = booking.TimeSlot.AddHours(2);

                // Konflikt sker endast om den nya bokningen BÖRJAR inom den befintliga bokningens tidsperiod
                // Detta tillåter bokningar som slutar strax innan eller precis när en ny börjar
                bool startsWithinBooking = startTime >= bookingStart && startTime < bookingEnd;

                if (startsWithinBooking)
                {
                    return false; // Konflikt hittad
                }
            }

            return true; // Ingen konflikt
        }
    }
}