using Businesslayer.Controller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.View;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för servitörens arbetsyta - koordinerar bordskarta, bordslista och betalning
    /// </summary>
    public partial class WaiterWorkspaceViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly TableMapViewModel _tableMapViewModel;
        private readonly IBookingService _bookingService;
        private readonly MessageService _messageService;

        [ObservableProperty]
        private int currentRestaurantId;

        [ObservableProperty]
        private Restaurant currentRestaurant;

        [ObservableProperty]
        private TableViewModel? selectedTable;

        [ObservableProperty]
        private string selectedTableInfo = "Inget bord valt";

        [ObservableProperty]
        private bool hasNoOrders = true;

        [ObservableProperty]
        private decimal totalAmount = 0;

        [ObservableProperty]
        private bool canPay = false;

        [ObservableProperty]
        private ObservableCollection<OrderItemViewModel> orderItems = new();

        [ObservableProperty]
        private string currentTime = DateTime.Now.ToString("HH:mm");

        // Nya properties för tidsslots och bokning
        // [ObservableProperty]
        // private DateTime selectedDate = DateTime.Today;

        // [ObservableProperty]
        // private DateTime minDate = DateTime.Today;

        // [ObservableProperty]
        // private DateTime maxDate = DateTime.Today.AddMonths(3);

        // [ObservableProperty]
        // private int numberOfGuests = 2;

        // [ObservableProperty]
        // private TimeSlotViewModel? selectedTimeSlot;

        // [ObservableProperty]
        // private bool isLoadingTimeSlots = false;

        // [ObservableProperty]
        // private bool showBookingPanel = false;

        // För bokningsinformation
        // [ObservableProperty]
        // private string customerFirstName = string.Empty;

        // [ObservableProperty]
        // private string customerLastName = string.Empty;

        // [ObservableProperty]
        // private string customerPhoneNumber = string.Empty;

        // [ObservableProperty]
        // private string customerEmail = string.Empty;

        // [ObservableProperty]
        // private string specialRequests = string.Empty;

        // [ObservableProperty]
        // private bool hasExistingCustomer = false;

        // [ObservableProperty]
        // private Customer? existingCustomer;

        // [ObservableProperty]
        // private Region? selectedRegion;

        // [ObservableProperty]
        // private Restaurant? selectedRestaurant;

        // Ändrad till TableViewModel collection
        public ObservableCollection<TableViewModel> AllTables { get; } = new();

        // Lista för tillgängliga tidsslots
        // public ObservableCollection<TimeSlotViewModel> AvailableTimeSlots { get; } = new();

        // Lista för aktiva bord (ersätter bordsnota)
        // public ObservableCollection<TableViewModel> ActiveTables { get; } = new();

        // public ObservableCollection<Region> AllRegions { get; } = new();
        // public ObservableCollection<Restaurant> FilteredRestaurants { get; } = new();

        [ObservableProperty]
        private TableStatusViewModel? tableStatusViewModel;

        [ObservableProperty]
        private BookingPanelViewModel? bookingPanelViewModel;

        public WaiterWorkspaceViewModel(DataLoaderService dataLoaderService, Waiter waiter, IBookingService bookingService)
        {
            _dataLoaderService = dataLoaderService;
            _tableMapViewModel = new TableMapViewModel(dataLoaderService);
            _bookingService = bookingService;
            CurrentRestaurantId = waiter.RestaurantId;
            
            // Prenumerera på BookingCreated event från IBookingService
            _bookingService.BookingCreated += OnBookingCreated;
            
            // Starta en timer för att uppdatera tiden varje minut
            StartTimeUpdater();

            // Ladda den nuvarande restaurangen
            CurrentRestaurant = _dataLoaderService._restaurantController.GetRestaurantWithTables(CurrentRestaurantId);


            // Skapa sub-ViewModels
            TableStatusViewModel = new TableStatusViewModel(_dataLoaderService);
            BookingPanelViewModel = new BookingPanelViewModel(_dataLoaderService, _bookingService, CurrentRestaurant);

            // Prenumerera på restaurangändring
            BookingPanelViewModel.RestaurantChanged += OnRestaurantChanged;
        }

        private void OnRestaurantChanged(int restaurantId)
        {
            // Uppdatera bordskartan för den nya restaurangen
            LoadRestaurant(restaurantId);
        }

        /// <summary>
        /// Hanterar event när en bokning har skapats
        /// </summary>
        private void OnBookingCreated(object? sender, BookingCreatedEventArgs e)
        {
            // Uppdatera bordslistan när bokning skapas
            RefreshTablesAfterBooking();
        }

        /// <summary>
        /// Startar en timer som uppdaterar CurrentTime varje sekund
        /// </summary>
        private void StartTimeUpdater()
        {
            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };
            timer.Tick += (sender, args) =>
            {
                CurrentTime = DateTime.Now.ToString("HH:mm");
            };
            timer.Start();
        }

        /// <summary>
        /// Laddar bord för en specifik restaurang
        /// </summary>
        public void LoadRestaurant(int restaurantId)
        {
            CurrentRestaurantId = restaurantId;

            // Delegera till TableMapViewModel
            _tableMapViewModel.LoadTablesForRestaurant(restaurantId);

            // Wrappa Tables i TableViewModel
            RefreshAllTables();
            RefreshActiveTables();
        }

        /// <summary>
        /// Uppdaterar alla bord (kallas efter bokning skapats)
        /// </summary>
        public void RefreshAllTables()
        {
            AllTables.Clear();
            foreach (var table in _tableMapViewModel.Tables)
            {
                AllTables.Add(new TableViewModel(table));
            }
        }

        /// <summary>
        /// Uppdaterar listan över aktiva bord
        /// </summary>
        private void RefreshActiveTables()
        {
            if (TableStatusViewModel != null)
            {
                TableStatusViewModel.RefreshActiveTables(AllTables);
            }
        }

        /// <summary>
        /// Uppdaterar bordslistan (används från CreateBookingView)
        /// </summary>
        public void RefreshTablesAfterBooking()
        {
            _tableMapViewModel.RefreshTables();
            RefreshAllTables();
            RefreshActiveTables();
        }

        /// <summary>
        /// Command för att välja ett bord från kartan eller listan
        /// </summary>
        [RelayCommand]
        private void SelectTable(object? parameter)
        {
            TableViewModel? tableViewModel = parameter as TableViewModel;

            if (tableViewModel == null)
            {
                // Om parametern är en Table, hitta motsvarande TableViewModel
                if (parameter is Table table)
                {
                    tableViewModel = FindTableViewModelById(table.TableId);
                }
            }

            if (tableViewModel == null)
                return;

            // Om BookingPanelViewModel finns, sätt SelectedTable där
            if (BookingPanelViewModel != null)
            {
                BookingPanelViewModel.SelectedTable = tableViewModel;
                // Här kan du lägga till logik för att visa bokningspanelen om tidsslot är vald
            }

            // Annars visa bordets orders som vanligt
            SelectedTable = tableViewModel;
            UpdateSelectedTableInfo();
            LoadOrdersForSelectedTable();
        }

        /// <summary>
        /// Hittar en TableViewModel baserat på TableId
        /// Följer Information Expert (GRASP) - ViewModel vet hur man söker i sin egen collection
        /// </summary>
        private TableViewModel? FindTableViewModelById(int tableId)
        {
            foreach (TableViewModel tableVm in AllTables)
            {
                if (tableVm.TableId == tableId)
                {
                    return tableVm;
                }
            }
            return null;
        }

        /// <summary>
        /// Uppdaterar informationen om det valda bordet
        /// </summary>
        private void UpdateSelectedTableInfo()
        {
            if (SelectedTable == null)
            {
                SelectedTableInfo = "Inget bord valt";
                HasNoOrders = true;
                CanPay = false;
                return;
            }

            SelectedTableInfo = $"{SelectedTable.Name} - {SelectedTable.StatusText}";
        }

        /// <summary>
        /// Laddar beställningar för det valda bordet
        /// Följer Controller pattern - delegerar till OrderController
        /// </summary>
        private void LoadOrdersForSelectedTable()
        {
            if (SelectedTable == null)
            {
                HasNoOrders = true;
                OrderItems.Clear();
                TotalAmount = 0;
                CanPay = false;
                return;
            }

            // Använd OrderController för att kontrollera om det finns orders
            bool hasOrders = _dataLoaderService._orderController.HasOrders(SelectedTable.TableId);
            
            if (!hasOrders)
            {
                HasNoOrders = true;
                OrderItems.Clear();
                TotalAmount = 0;
                CanPay = false;
                return;
            }

            HasNoOrders = false;

            // Ladda OrderItems via OrderController
            OrderItems.Clear();
            IEnumerable<Order> unpaidOrders = _dataLoaderService._orderController.GetUnpaidOrdersByTable(SelectedTable.TableId);

            foreach (Order order in unpaidOrders)
            {
                foreach (OrderItem item in order.OrderItems)
                {
                    OrderItems.Add(new OrderItemViewModel(item));
                }
            }

            // Beräkna totalsumma via OrderController
            TotalAmount = _dataLoaderService._orderController.CalculateTotalAmount(unpaidOrders);

            CanPay = TotalAmount > 0 && SelectedTable.Status == Table.TableStatus.Aktivt;
        }

        /// <summary>
        /// Betala kommando
        /// </summary>
        [RelayCommand]
        private void Pay()
        {
            if (SelectedTable == null || !CanPay)
                return;

            // Här skulle du anropa service för att markera order som betald
            // _dataLoaderService.MarkOrdersAsPaid(SelectedTable.TableId);

            // Uppdatera bokningar till Avslutad för detta bord idag
            UpdateBookingsToCompleted(SelectedTable.TableId);

            // Uppdatera UI
            SelectedTable.Refresh();
            UpdateSelectedTableInfo();
            LoadOrdersForSelectedTable();

            // Uppdatera alla TableViewModels
            foreach (var tableVm in AllTables)
            {
                tableVm.Refresh();
            }
            
            RefreshActiveTables();
        }

        /// <summary>
        /// Uppdaterar alla aktiva bokningar för ett bord idag till Avslutad
        /// </summary>
        private void UpdateBookingsToCompleted(int tableId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            var bookingsToComplete = _dataLoaderService._bookingController.GetBookingsByRestaurantAndDate(CurrentRestaurantId, today)
                .Where(b => b.TableId == tableId && b.Status == Booking.BookingStatus.Bekräftad);

            foreach (var booking in bookingsToComplete)
            {
                _dataLoaderService._bookingController.UpdateBookingStatus(booking.BookingId, Booking.BookingStatus.Avslutad);
            }
        }

        #region "Tidsslot och bokningslogik"

        // /// <summary>
        // /// Laddar alla regioner
        // /// </summary>
        // private void LoadAllRegions()
        // {
        //     try
        //     {
        //         IEnumerable<Region> regions = _dataLoaderService._regionController.GetAllRegions();
                
        //         AllRegions.Clear();
        //         foreach (Region region in regions)
        //         {
        //             AllRegions.Add(region);
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         _messageService.ShowErrorMessage($"Kunde inte ladda regioner: {ex.Message}");
        //     }
        // }

        // /// <summary>
        // /// Laddar restauranger för en specifik region
        // /// </summary>
        // private void LoadRestaurantsForRegion(int regionId)
        // {
        //     try
        //     {
        //         IEnumerable<Restaurant> restaurants = _dataLoaderService._restaurantController.GetRestaurantsWithinRegion(regionId);
                
        //         FilteredRestaurants.Clear();
        //         foreach (var restaurant in restaurants)
        //         {
        //             FilteredRestaurants.Add(restaurant);
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         _messageService.ShowErrorMessage($"Kunde inte ladda restauranger: {ex.Message}");
        //     }
        // }

        // /// <summary>
        // /// Laddar tillgängliga tidsslots för valt datum och antal gäster
        // /// </summary>
        // private void LoadAvailableTimeSlots()
        // {
        //     if (SelectedRestaurant == null)
        //         return;

        //     IsLoadingTimeSlots = true;
        //     AvailableTimeSlots.Clear();
        //     SelectedTimeSlot = null;

        //     try
        //     {
        //         DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

        //         IEnumerable<TimeOnly> availableSlots = _dataLoaderService._bookingController
        //             .GetAvailableTimeSlots(SelectedRestaurant.RestaurantId, bookingDate, NumberOfGuests);

        //         foreach (TimeOnly slot in availableSlots)
        //         {
        //             TimeSlotViewModel slotViewModel = new TimeSlotViewModel(slot);
        //             AvailableTimeSlots.Add(slotViewModel);
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         _messageService.ShowErrorMessage($"Kunde inte ladda lediga tider: {ex.Message}");
        //     }
        //     finally
        //     {
        //         IsLoadingTimeSlots = false;
        //     }
        // }

        // /// <summary>
        // /// Filtrerar bord baserat på vald tidsslot
        // /// </summary>
        // private void FilterTablesByTimeSlot()
        // {
        //     if (SelectedTimeSlot == null || SelectedRestaurant == null)
        //     {
        //         RefreshAllTables();
        //         return;
        //     }

        //     DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
        //     TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;
        //     TimeOnly endTime = bookingTime.AddHours(2);

        //     // Hämta alla bord för restaurangen
        //     var allTables = _dataLoaderService.GetTablesForRestaurant(SelectedRestaurant.RestaurantId).ToList();
            
        //     AllTables.Clear();
        //     foreach (var table in allTables)
        //     {
        //         // Kontrollera om bordet är tillgängligt under den valda tiden
        //         bool isAvailable = IsTableAvailableAtTime(table, bookingDate, bookingTime, endTime);
                
        //         // Kontrollera också om bordet har rätt antal platser
        //         if (isAvailable && table.NumberOfSeats >= NumberOfGuests)
        //         {
        //             AllTables.Add(new TableViewModel(table));
        //         }
        //     }
        // }

        // /// <summary>
        // /// Kontrollerar om ett bord är tillgängligt vid en viss tid
        // /// </summary>
        // private bool IsTableAvailableAtTime(Table table, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        // {
        //     // Kontrollera om det finns några bokningar för detta bord vid den tiden
        //     var conflictingBookings = table.Bookings?
        //         .Where(b => b.Date == date && 
        //                    b.Status == Booking.BookingStatus.Bekräftad &&
        //                    !(b.TimeSlot.AddHours(2) <= startTime || b.TimeSlot >= endTime))
        //         .ToList();

        //     return conflictingBookings == null || !conflictingBookings.Any();
        // }

        // /// <summary>
        // /// Command för att välja en tidsslot
        // /// </summary>
        // [RelayCommand]
        // private void SelectTimeSlot(TimeSlotViewModel? timeSlot)
        // {
        //     if (timeSlot == null)
        //         return;

        //     // Om samma tidsslot väljs igen, avmarkera den
        //     if (timeSlot == SelectedTimeSlot)
        //     {
        //         timeSlot.Deselect();
        //         SelectedTimeSlot = null;
        //         ShowBookingPanel = false;
        //         return;
        //     }

        //     // Avmarkera alla tidsslots
        //     foreach (TimeSlotViewModel slot in AvailableTimeSlots)
        //     {
        //         slot.Deselect();
        //     }

        //     // Markera den valda
        //     timeSlot.Select();
        //     SelectedTimeSlot = timeSlot;

        //     // Filtrera borden baserat på vald tidsslot
        //     FilterTablesByTimeSlot();
            
        //     // Dölj bokningspanelen om den är öppen
        //     ShowBookingPanel = false;
        // }

        // /// <summary>
        // /// Command för att skapa bokningen efter att bord valts
        // /// </summary>
        // [RelayCommand]
        // private void CreateBooking()
        // {
        //     // Validering
        //     if (string.IsNullOrWhiteSpace(CustomerPhoneNumber))
        //     {
        //         _messageService.ShowErrorMessage("Telefonnummer måste anges.");
        //         return;
        //     }

        //     if (string.IsNullOrWhiteSpace(CustomerFirstName))
        //     {
        //         _messageService.ShowErrorMessage("Förnamn måste anges.");
        //         return;
        //     }

        //     if (string.IsNullOrWhiteSpace(CustomerLastName))
        //     {
        //         _messageService.ShowErrorMessage("Efternamn måste anges.");
        //     }

        //     if (NumberOfGuests <= 0)
        //     {
        //         _messageService.ShowErrorMessage("Antal gäster måste vara minst 1.");
        //         return;
        //     }

        //     if (SelectedRestaurant == null)
        //     {
        //         _messageService.ShowErrorMessage("Välj en restaurang.");
        //         return;
        //     }

        //     if (SelectedTimeSlot == null)
        //     {
        //         _messageService.ShowErrorMessage("Välj en tidsslot.");
        //         return;
        //     }

        //     if (SelectedTable == null)
        //     {
        //         _messageService.ShowErrorMessage("Välj ett bord.");
        //         return;
        //     }

        //     try
        //     {
        //         int customerId;
        //         string? emailToUse = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;

        //         // Om kunden inte finns, skapa en ny
        //         if (ExistingCustomer == null)
        //         {
        //             Customer newCustomer = _dataLoaderService._customerController.CreateCustomer(
        //                 CustomerFirstName,
        //                 CustomerLastName,
        //                 CustomerPhoneNumber,
        //                 emailToUse,
        //                 SelectedRestaurant.RestaurantId,
        //                 SelectedRestaurant.RestaurantId
        //             );
        //             customerId = newCustomer.CustomerId;
        //         }
        //         else
        //         {
        //             customerId = ExistingCustomer.CustomerId;
        //         }

        //         // Skapa bokningen
        //         DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
        //         TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;

        //         string? specialRequestsToUse = string.IsNullOrWhiteSpace(SpecialRequests) ? null : SpecialRequests;

        //         Booking? booking = _dataLoaderService._bookingController.CreateBooking(
        //             customerId,
        //             SelectedRestaurant.RestaurantId,
        //             bookingDate,
        //             bookingTime,
        //             NumberOfGuests,
        //             specialRequestsToUse
        //         );

        //         if (booking == null)
        //         {
        //             _messageService.ShowErrorMessage("Kunde inte skapa bokningen. Inget ledigt bord hittades.");
        //             return;
        //         }

        //         // Notifiera genom IBookingService
        //         _bookingService.NotifyBookingCreated(booking);

        //         // Uppdatera status för det valda bordet (triggar CalculateStatus)
        //         if (SelectedTable != null)
        //         {
        //             SelectedTable.Refresh();
        //         }

        //         // Uppdatera hela listan om nödvändigt
        //         RefreshAllTables();
        //         RefreshActiveTables();

        //         // Rensa formuläret
        //         ClearBookingForm();
                
        //         _messageService.ShowSuccessMessage("Bokning skapad!");
        //     }
        //     catch (ArgumentException ex)
        //     {
        //         _messageService.ShowErrorMessage(ex.Message);
        //     }
        //     catch (Exception ex)
        //     {
        //         _messageService.ShowErrorMessage($"Ett fel uppstod: {ex.Message}");
        //     }
        // }

        // /// <summary>
        // /// Rensar bokningsformuläret
        // /// </summary>
        // private void ClearBookingForm()
        // {
        //     CustomerFirstName = string.Empty;
        //     CustomerLastName = string.Empty;
        //     CustomerPhoneNumber = string.Empty;
        //     CustomerEmail = string.Empty;
        //     SpecialRequests = string.Empty;
        //     HasExistingCustomer = false;
        //     ExistingCustomer = null;
        //     ShowBookingPanel = false;
        //     SelectedTable = null;
            
        //     // Avmarkera tidsslot
        //     if (SelectedTimeSlot != null)
        //     {
        //         SelectedTimeSlot.Deselect();
        //         SelectedTimeSlot = null;
        //     }
            
        //     // Ladda om alla bord
        //     RefreshAllTables();
        // }

        // /// <summary>
        // /// Command för att avbryta bokningen
        // /// </summary>
        // [RelayCommand]
        // private void CancelBooking()
        // {
        //     ClearBookingForm();
        // }

        // // Partial methods för property changes
        // partial void OnCustomerPhoneNumberChanged(string value)
        // {
        //     if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
        //     {
        //         HasExistingCustomer = false;
        //         ExistingCustomer = null;
        //         return;
        //     }

        //     Customer? customer = _dataLoaderService._customerController.FindCustomerByPhoneNumber(value);
            
        //     if (customer != null)
        //     {
        //         ExistingCustomer = customer;
        //         HasExistingCustomer = true;
        //         CustomerFirstName = customer.FirstName;
        //         CustomerLastName = customer.LastName;
        //         CustomerEmail = customer.Email ?? string.Empty;
        //     }
        //     else
        //     {
        //         HasExistingCustomer = false;
        //         ExistingCustomer = null;
        //     }
        // }

        // partial void OnSelectedDateChanged(DateTime value)
        // {
        //     LoadAvailableTimeSlots();
        // }

        // partial void OnNumberOfGuestsChanged(int value)
        // {
        //     LoadAvailableTimeSlots();
        // }

        // partial void OnSelectedRegionChanged(Region? value)
        // {
        //     if (value != null)
        //     {
        //         LoadRestaurantsForRegion(value.RegionId);
        //     }
        // }

        // partial void OnSelectedRestaurantChanged(Restaurant? value)
        // {
        //     if (value != null)
        //     {
        //         LoadAvailableTimeSlots();
        //     }
        // }

        #endregion
    }
}
