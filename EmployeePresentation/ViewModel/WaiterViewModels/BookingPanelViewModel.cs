using Businesslayer.Controller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för BookingPanel UserControl - hanterar bokningslogik
    /// </summary>
    public partial class BookingPanelViewModel : ViewModelBase
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IBookingService _bookingService;
        private readonly MessageService _messageService;
        private readonly TableMapViewModel _tableMapViewModel;
        private readonly ObservableCollection<TableViewModel> _allTables;
        private readonly TableStatusViewModel _tableStatusViewModel;
        private readonly int _currentEmployeeId; // Lagra inloggad servitörs ID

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
        private TimeSlotsViewModel? selectedTimeSlot;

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

        [ObservableProperty]
        private string selectedBookingType = "Middag";

        [ObservableProperty]
        private bool isLunchBooking = false;

        [ObservableProperty]
        private bool isDinnerBooking = true;

        [ObservableProperty]
        private bool isTakeawayBooking = false;

        [ObservableProperty]
        private Booking.DeliveryService selectedDeliveryService = Booking.DeliveryService.Avhämtning;

        public ObservableCollection<Region> AllRegions { get; } = new();
        public ObservableCollection<Restaurant> FilteredRestaurants { get; } = new();
        public ObservableCollection<TimeSlotsViewModel> AvailableTimeSlots { get; } = new();
        public ObservableCollection<string> BookingTypes { get; } = new() { "Middag", "Lunch", "Takeaway" };
        public ObservableCollection<Booking.DeliveryService> DeliveryServices { get; } = new()
        {
            Booking.DeliveryService.Avhämtning,
            Booking.DeliveryService.Foodora,
            Booking.DeliveryService.UberEats,
            Booking.DeliveryService.Wolt
        };
        public Action<int> RestaurantChanged { get; internal set; }

        public BookingPanelViewModel(IDataLoaderService dataLoaderService, IBookingService bookingService, TableMapViewModel tableMapViewModel, ObservableCollection<TableViewModel> allTables, TableStatusViewModel tableStatusViewModel, int restaurantId, int employeeId)
        {
            _dataLoaderService = dataLoaderService;
            _bookingService = bookingService;
            _tableMapViewModel = tableMapViewModel;
            _allTables = allTables;
            _tableStatusViewModel = tableStatusViewModel;
            _currentEmployeeId = employeeId; // Spara inloggad servitörs ID
            _messageService = new MessageService();

            LoadInitialDataAndSetDefaults(restaurantId);
        }

        // Commands och metoder flyttas hit från WaiterWorkspaceViewModel
        [RelayCommand]
        private void SelectTimeSlot(TimeSlotsViewModel? timeSlot)
        {
            if (timeSlot == null)
                return;

            // Om samma tidsslot väljs igen, avmarkera den
            if (timeSlot == SelectedTimeSlot)
            {
                timeSlot.Deselect();
                SelectedTimeSlot = null;
                SelectedTable = null; // Återställ valt bord
                ShowBookingPanel = false;
                return;
            }

            // Avmarkera alla tidsslots
            foreach (TimeSlotsViewModel slot in AvailableTimeSlots)
            {
                slot.Deselect();
            }

            // Markera den valda
            timeSlot.Select();
            SelectedTimeSlot = timeSlot;

            // För lunch används inte tidsslots (denna metod ska inte kallas för lunch)
            // Men om den ändå kallas, visa bara bokningspanel direkt
            if (IsLunchBooking)
            {
                ShowBookingPanel = true;
            }
            else
            {
                // För middag: filtrera borden baserat på vald tidsslot
                FilterTablesByTimeSlot();
                // Dölj bokningspanelen om den är öppen
                ShowBookingPanel = false;
            }
        }

        [RelayCommand]
        private void CreateBooking()
        {
            #region "Validering för lunch - kontrollera att det inte är för sent"
            if (IsLunchBooking)
            {
                TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
                TimeOnly openingTime = new TimeOnly(10, 30); // 10:30
                TimeOnly lunchCutoff = new TimeOnly(15, 0); // 15:00

                if (now < openingTime)
                {
                    _messageService.ShowErrorMessage("Lunch drop-in kan inte bokas innan restaurangen öppnar kl. 10:30.");
                    return;
                }
                if (now >= lunchCutoff)
                {
                    _messageService.ShowErrorMessage("Lunch drop-in kan inte bokas efter 15:00 då köket stänger för att förbereda middag.");
                    return;
                }
                if (NumberOfGuests <= 0)
                {
                    _messageService.ShowErrorMessage("Antal gäster måste vara minst 1.");
                    return;
                }

            }
            #endregion

            #region "Validering för middag"
            if (IsDinnerBooking)
            {
                if (SelectedTable == null)
                {
                    _messageService.ShowErrorMessage("Välj ett bord.");
                    return;
                }

                if (SelectedTimeSlot == null)
                {
                    _messageService.ShowErrorMessage("Välj en tidsslot.");
                    return;
                }
            }
            #endregion

            #region "Gemensam validering för (takeaway / middag)"
            if (IsDinnerBooking || IsTakeawayBooking)
            {
                if (NumberOfGuests <= 0)
                {
                    _messageService.ShowErrorMessage("Antal gäster måste vara minst 1.");
                    return;
                }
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

                // Validera e-postformat
                if (!IsValidEmail(CustomerEmail))
                {
                    _messageService.ShowErrorMessage("Ogiltig e-postadress (t.ex. namn@example.com)");
                    return;
                }

                

                if (NumberOfGuests <= 0 && !IsTakeawayBooking)
                {
                    _messageService.ShowErrorMessage("Antal gäster måste vara minst 1.");
                    return;
                }

                if (SelectedRestaurant == null)
                {
                    _messageService.ShowErrorMessage("Välj en restaurang.");
                    return;
                }
            }
            #endregion

            try
            {
                int customerId;
                int? tableId;
                Booking.BookingType bookingType;
                DateOnly bookingDate;
                TimeOnly bookingTime;
                Table? assignedTable = null; // Används för bekräftelsemeddelande

                // Bestäm bokningstyp
                switch (SelectedBookingType)
                {
                    case "Lunch":
                        bookingType = Booking.BookingType.Lunch;
                        break;
                    case "Takeaway":
                        bookingType = Booking.BookingType.Takeaway;
                        break;
                    default:
                        bookingType = Booking.BookingType.Dinner;
                        break;
                }

                // För lunch: använd Drop-in kund (CustomerId 1), realtid och hitta automatiskt bord
                if (IsLunchBooking)
                {
                    customerId = 1; // Drop-in kund
                    bookingDate = DateOnly.FromDateTime(DateTime.Now); // Alltid idag
                    bookingTime = TimeOnly.FromDateTime(DateTime.Now); // Nuvarande tid

                    // Hitta automatiskt ett ledigt bord
                    Table? availableTable = _dataLoaderService.FindAvailableTableForLunch(
                        SelectedRestaurant.RestaurantId,
                        bookingDate,
                        bookingTime,
                        NumberOfGuests);

                    if (availableTable == null)
                    {
                        _messageService.ShowErrorMessage("Inget ledigt bord hittades för detta antal gäster. Försök igen senare eller justera antal gäster.");
                        return;
                    }

                    assignedTable = availableTable;
                    tableId = availableTable.TableId;
                }
                // För takeaway: använd realtid, inget bord krävs
                else if (IsTakeawayBooking)
                {
                    bookingDate = DateOnly.FromDateTime(DateTime.Now); // Alltid idag
                    bookingTime = TimeOnly.FromDateTime(DateTime.Now); // Nuvarande tid
                    tableId = null; // Inget bord för takeaway

                    string? emailToUse = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;
                    bool isLoyaltyMember = !string.IsNullOrWhiteSpace(emailToUse);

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

                        _dataLoaderService.CreateCustomer(newCustomer); // Använder LoggingHelper
                        customerId = newCustomer.CustomerId;
                    }
                    else
                    {
                        customerId = ExistingCustomer.CustomerId;
                    }
                }
                else
                {
                    // För middag: hantera kund och bord som tidigare
                    bookingDate = DateOnly.FromDateTime(SelectedDate);
                    bookingTime = SelectedTimeSlot!.TimeSlot;

                    string? emailToUse = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;
                    bool isLoyaltyMember = !string.IsNullOrWhiteSpace(emailToUse);

                    if (ExistingCustomer == null)
                    {
                        if (emailToUse != null)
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
                            _dataLoaderService.CreateCustomer(newCustomer); // Använder LoggingHelper
                            customerId = newCustomer.CustomerId;
                        } else
                        {
                            Customer newCustomer = new Customer
                            {
                                FirstName = CustomerFirstName,
                                LastName = CustomerLastName,
                                PhoneNumber = CustomerPhoneNumber,
                                Email = emailToUse,
                                RestaurantId = SelectedRestaurant.RestaurantId,
                                LoyaltyLevel = Customer.Loyalty.None,
                                IsLoyaltyMember = isLoyaltyMember
                            };
                            _dataLoaderService.CreateCustomer(newCustomer); // Använder LoggingHelper
                            customerId = newCustomer.CustomerId;
                        }
                            
                    }
                    else
                    {
                        customerId = ExistingCustomer.CustomerId;
                    }

                    assignedTable = SelectedTable?.Table;
                    tableId = SelectedTable!.TableId;
                }

                // Skapa bokningsobjektet
                string? specialRequestsToUse = string.IsNullOrWhiteSpace(SpecialRequests) ? null : SpecialRequests;

                Booking newBooking = new Booking
                {
                    CustomerId = customerId,
                    RestaurantId = SelectedRestaurant.RestaurantId,
                    TableId = tableId,
                    Date = bookingDate,
                    TimeSlot = bookingTime,
                    NumberOfGuests = IsTakeawayBooking ? 1 : NumberOfGuests, // 1 gäst för takeaway (dolt för användaren)
                    SpecialRequests = specialRequestsToUse,
                    Type = bookingType,
                    Delivery = IsTakeawayBooking ? SelectedDeliveryService : null, // Sätt leveranssätt för takeaway
                    EmployeeId = _currentEmployeeId, // Koppla bokningen till inloggad servitör
                    Status = IsLunchBooking ? Booking.BookingStatus.Anlände : Booking.BookingStatus.Bokat // Lunch börjar direkt som "Anlände", Takeaway och Dinner som "Bokat"
                };

                // Lägg till bokningen via BookingController
                _dataLoaderService.AddBooking(newBooking); // Använder LoggingHelper

                // Notifiera genom IBookingService
                _bookingService.NotifyBookingCreated(newBooking);

                // Rensa formuläret
                ClearBookingForm();
                
                string bookingTypeText = IsLunchBooking 
                    ? $"Lunch drop-in bokning skapad (kl. {bookingTime:HH:mm})" 
                    : IsTakeawayBooking 
                        ? $"Takeaway-bokning skapad (kl. {bookingTime:HH:mm})"
                        : $"Bokning skapad (kl. {bookingTime:HH:mm})";
                _messageService.ShowSuccessMessage($"{bookingTypeText}");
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
            // För lunch och takeaway: behåll formuläret synligt och rensa endast specialönskemål
            if (IsLunchBooking || IsTakeawayBooking)
            {
                SpecialRequests = string.Empty;
                CustomerFirstName = string.Empty;
                CustomerLastName = string.Empty;
                CustomerPhoneNumber = string.Empty;
                CustomerEmail = string.Empty;
                HasExistingCustomer = false;
                ExistingCustomer = null;
                
                // Behåll ShowBookingPanel = true så formuläret förblir synligt
                ShowBookingPanel = true;
                // Behåll antal gäster, restaurang etc. för snabb nästa bokning
                
                // Uppdatera bokningslistan men behåll formuläret
                RefreshTablesAfterBooking();
            }
            else
            {
                // För middag: rensa allt som tidigare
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
        }

        /// <summary>
        /// Validerar att e-postadressen är giltig
        /// </summary>
        private bool IsValidEmail(string email)
        {
            // En email godkänns som giltig även fast ingen email anges,
            // detta är för att om man inte anger mejladress så blir man en icke-medlem.
            if (string.IsNullOrWhiteSpace(email))
                return true;

            // Enkel validering: måste innehålla @ och ha en punkt efter @
            int atIndex = email.IndexOf('@');
            if (atIndex <= 0) // @ måste finnas och inte vara först
                return false;

            // Kontrollera att det finns minst en punkt efter @
            string domain = email.Substring(atIndex + 1);
            if (!domain.Contains('.'))
                return false;

            // Kontrollera att domänen inte börjar eller slutar med en punkt
            if (domain.StartsWith('.') || domain.EndsWith('.'))
                return false;

            return true;
        }

        private void LoadRestaurantsForRegion(int regionId)
        {
            try
            {
                IEnumerable<Restaurant> restaurants = _dataLoaderService.GetRestaurantsWithinRegion(regionId);
                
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

                IEnumerable<TimeOnly> availableSlots = _dataLoaderService.GetAvailableTimeSlots(SelectedRestaurant.RestaurantId, bookingDate, NumberOfGuests);

                foreach (TimeOnly slot in availableSlots)
                {
                    TimeSlotsViewModel slotViewModel = new TimeSlotsViewModel(slot);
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
            
            // Återställ valstatus för alla bord
            foreach (var tableVm in _allTables)
            {
                tableVm.IsSelectedForBooking = false;
            }

            // Återställ SelectedTable om det finns
            if (SelectedTable != null)
            {
                var newSelectedTable = _allTables.FirstOrDefault(t => t.TableId == SelectedTable.TableId);
                SelectedTable = newSelectedTable; // Detta kommer att trigga OnSelectedTableChanged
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

        /// <summary>
        /// Returnerar alla TableViewModels för åtkomst från andra ViewModels
        /// </summary>
        public ObservableCollection<TableViewModel> GetAllTables()
        {
            return _allTables;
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

            Customer? customer = _dataLoaderService.FindCustomerByPhoneNumber(value);
            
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
    
            // Synka datumet till TableStatusViewModel
            if (_tableStatusViewModel != null)
 {
     _tableStatusViewModel.SelectedDate = value;
     }
     }

        partial void OnNumberOfGuestsChanged(int value)
        {
            if (IsLunchBooking)
            {
                // För lunch: filtrera bord baserat på nuvarande tid
                FilterTablesForLunchDropIn();
            }
            else
            {
                // För middag: ladda om tidsslots
                LoadAvailableTimeSlots();
            }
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
                // Ladda om borden för den nya restaurangen
                LoadRestaurant(value.RestaurantId);
                RestaurantChanged?.Invoke(value.RestaurantId);

                if (IsLunchBooking)
                {
                    // För lunch: filtrera bord direkt baserat på nuvarande tid
                    FilterTablesForLunchDropIn();
                    // Visa bokningspanel direkt för lunch
                    ShowBookingPanel = true;
                }
                else if (IsTakeawayBooking)
                {
                    // För takeaway: visa bokningspanel direkt (inget bordval krävs)
                    ShowBookingPanel = true;
                }
                else
                {
                    // För middag: ladda tidsslots
                    LoadAvailableTimeSlots();
                }
            }
        }

        partial void OnSelectedTimeSlotChanged(TimeSlotsViewModel? value)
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
            // Uppdatera valstatus för alla bord
            foreach (var tableVm in _allTables)
            {
                tableVm.IsSelectedForBooking = (tableVm == value);
            }

            // Endast för middag: visa bokningspanel när både bord och tidsslot är valda
            if (value != null && IsDinnerBooking && SelectedTimeSlot != null && SelectedRestaurant != null)
            {
                ShowBookingPanel = true;
            }
        }

        partial void OnSelectedBookingTypeChanged(string value)
        {
            // Uppdatera flags baserat på vald bokningstyp
            IsLunchBooking = value == "Lunch";
            IsDinnerBooking = value == "Middag";
            IsTakeawayBooking = value == "Takeaway";

            // Återställ bokningen när typ ändras
            SelectedTable = null;
            
            if (SelectedTimeSlot != null)
            {
                SelectedTimeSlot.Deselect();
                SelectedTimeSlot = null;
            }

            if (IsLunchBooking)
            {
                // För lunch: låsändra datum till idag och ladda inte tidsslots
                SelectedDate = DateTime.Today;
                AvailableTimeSlots.Clear();
                
                // Filtrera bord baserat på nuvarande tid och 1-timmes sittning
                FilterTablesForLunchDropIn();
                
                // Visa bokningspanel direkt för lunch (inget bordval krävs)
                if (SelectedRestaurant != null)
                {
                    ShowBookingPanel = true;
                }
            }
            else if (IsTakeawayBooking)
            {
                // För takeaway: låsändra datum till idag och ladda inte tidsslots eller bord
                SelectedDate = DateTime.Today;
                AvailableTimeSlots.Clear();
                
                // Visa bokningspanel direkt för takeaway (inget bordval krävs)
                if (SelectedRestaurant != null)
                {
                    ShowBookingPanel = true;
                }
            }
            else
            {
                // För middag: dölj bokningspanel och ladda tidsslots
                ShowBookingPanel = false;
                LoadAvailableTimeSlots();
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
                var regionList = _dataLoaderService.GetAllRegions();
                AllRegions.Clear();
                foreach (var region in regionList)
                {
                    AllRegions.Add(region);
                }

                // Ladda alla restauranger initialt
                var restaurantList = _dataLoaderService.GetRestaurantsWithinRegion(null);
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
        /// Filtrerar bord för lunch drop-in baserat på nuvarande tid och 1-timmes sittning
        /// </summary>
        private void FilterTablesForLunchDropIn()
        {
            if (SelectedRestaurant == null) return;

            // Hämta alla bord för restaurangen
            var allTableModels = _tableMapViewModel.Tables.Select(t => _allTables.FirstOrDefault(vm => vm.TableId == t.TableId)).Where(vm => vm != null);

            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
            TimeOnly endTime = now.AddHours(1); // 1-timmes sittning för lunch

            foreach (var tableVm in allTableModels)
            {
                // Kontrollera om bordet är tillgängligt för lunch drop-in (1 timme)
                bool isAvailable = IsTableAvailableForLunch(tableVm!.Table, today, now, endTime);

                // Uppdatera TableViewModel
                tableVm.UpdateAvailabilityStatus(isAvailable, NumberOfGuests);
            }
        }

        /// <summary>
        /// Kontrollerar om ett bord är tillgängligt vid en viss tid
        /// För lunch: Blockerar bara under lunch-tiderna (10:30-15:00)
        /// För middag: En bokning blockerar endast tider som BÖRJAR inom dess 2-timmars fönster
        /// </summary>
        private bool IsTableAvailableAtTime(Table table, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            // Kontrollera om det finns några bokningar för detta bord vid den tiden
            // Bokningar med status Bokat, Anlände eller Betald blockerar bordet
            var relevantBookings = table.Bookings?
                .Where(b => b.Date == date &&
                           (b.Status == Booking.BookingStatus.Bokat ||
                            b.Status == Booking.BookingStatus.Anlände ||
                            b.Status == Booking.BookingStatus.Betald))
                .ToList();

            if (relevantBookings == null || !relevantBookings.Any())
                return true;

            // Lunchtider: 10:30 - 15:00
            TimeOnly lunchStart = new TimeOnly(10, 30);
            TimeOnly lunchEnd = new TimeOnly(15, 0);

            // Kontrollera varje bokning för konflikt
            foreach (var booking in relevantBookings)
            {
                TimeOnly bookingStart = booking.TimeSlot;

                // För lunch: Blockera endast under lunch-tiderna (10:30-15:00)
                if (booking.Type == Booking.BookingType.Lunch)
                {
                    // Kontrollera om den nya bokningen startar under lunch-timmar
                    bool startsInLunchHours = startTime >= lunchStart && startTime < lunchEnd;

                    if (startsInLunchHours)
                    {
                        return false; // Konflikt - ny bokning startar under lunch-tid
                    }

                    // Middag efter 15:00 är OK även om lunch är aktiv
                    continue;
                }

                // För middag: 2-timmars sittningstid
                int duration = 2;
                TimeOnly bookingEnd = bookingStart.AddHours(duration);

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

        /// <summary>
        /// Kontrollerar om ett bord är tillgängligt för lunch drop-in (blockerat endast under lunchtimmar 10:30-15:00)
        /// </summary>
        private bool IsTableAvailableForLunch(Table table, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            var relevantBookings = table.Bookings?
                .Where(b => b.Date == date &&
                           (b.Status == Booking.BookingStatus.Bokat ||
                            b.Status == Booking.BookingStatus.Anlände ||
                            b.Status == Booking.BookingStatus.Betald))
                .ToList();

            if (relevantBookings == null || !relevantBookings.Any())
                return true;

            // Lunchtider: 10:30 - 15:00
            TimeOnly lunchStart = new TimeOnly(10, 30);
            TimeOnly lunchEnd = new TimeOnly(15, 0);

            // För lunch drop-in: bordet är blockerat endast under lunch-timmar
            foreach (var booking in relevantBookings)
            {
                // Kontrollera om det finns någon aktiv bokning (oavsett typ) under lunchtimmarna
                // Om det finns en aktiv bokning och vi försöker boka under lunchtimmar -> konflikt
                bool startsInLunchHours = startTime >= lunchStart && startTime < lunchEnd;

                if (startsInLunchHours)
                {
                    return false; // Konflikt - kan inte boka under lunchtid om bord är upptaget
                }
            }

            return true;
        }
    }
}