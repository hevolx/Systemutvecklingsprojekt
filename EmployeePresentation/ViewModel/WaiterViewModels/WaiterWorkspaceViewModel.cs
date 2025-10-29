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
using System.Windows.Threading;
using static CommunityToolkit.Mvvm.ComponentModel.__Internals.__TaskExtensions.TaskAwaitableWithoutEndValidation;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för servitörens arbetsyta - koordinerar bordskarta, bordslista och betalning
    /// </summary>
    public partial class WaiterWorkspaceViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IBookingService _bookingService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        private readonly IPaymentDialogService _paymentDialogService;
        private readonly ICustomerService _customerService;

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

        [ObservableProperty]
        private TableMapViewModel? tableMapViewModel;

        public WaiterWorkspaceViewModel(IDataLoaderService dataLoaderService, IBookingService bookingService, INavigationService navigationService, IPaymentDialogService paymentDialogService, ICustomerService customerService, Waiter waiter)
            : base (navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _bookingService = bookingService;
            _navigationService = navigationService;
            _paymentDialogService = paymentDialogService;
            _customerService = customerService;
            _messageService = new MessageService();
            
            // Starta en timer för att uppdatera tiden varje minut
            StartTimeUpdater();


            // Skapa sub-ViewModels
            TableMapViewModel = new TableMapViewModel(dataLoaderService);
            TableStatusViewModel = new TableStatusViewModel(_dataLoaderService, _messageService, _navigationService, _paymentDialogService, _bookingService, _customerService);
            BookingPanelViewModel = new BookingPanelViewModel(_dataLoaderService, _bookingService, TableMapViewModel, AllTables, TableStatusViewModel, waiter.RestaurantId, waiter.EmployeeId);

            // Koppla TableStatusViewModel till BookingPanelViewModel för att möjliggöra bordskarta-refresh
            TableStatusViewModel.SetBookingPanelViewModel(BookingPanelViewModel);
            
            // Sätt aktuell employee för orders
            TableStatusViewModel.SetCurrentEmployee(waiter.EmployeeId);

            // Prenumerera på restaurangändring
            BookingPanelViewModel.RestaurantChanged += OnRestaurantChanged;

            // Ladda initial data för servitörens restaurang
            CurrentRestaurantId = waiter.RestaurantId;
            CurrentRestaurant = _dataLoaderService.GetRestaurantWithTables(waiter.RestaurantId);
            BookingPanelViewModel.LoadRestaurant(CurrentRestaurantId);

            // Prenumerera på BookingCreated event från IBookingService
            _bookingService.BookingCreated += BookingPanelViewModel.OnBookingCreated;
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
        /// Command för att välja ett bord från kartan eller listan
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanSelectTable))]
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

            // Om en tidsslot är vald i BookingPanelViewModel, hantera bokningsflödet
            if (BookingPanelViewModel?.SelectedTimeSlot != null)
            {
                // Kontrollera om bordet är tillgängligt för bokning
                if (!tableViewModel.IsClickableForBooking)
                {
                    _messageService.ShowErrorMessage("Detta bord är inte tillgängligt för den valda tiden eller har för få platser.");
                    return;
                }
                
                BookingPanelViewModel.SelectedTable = tableViewModel;
            }
            else
            {
                // Annars, hantera vanligt val av bord för att se orderdetaljer
                SelectedTable = tableViewModel;
                UpdateSelectedTableInfo();
                LoadOrdersForSelectedTable();
            }
        }

        /// <summary>
        /// Kontrollerar om ett bord kan väljas
        /// </summary>
        private bool CanSelectTable(object? parameter)
        {
            TableViewModel? tableViewModel = parameter as TableViewModel;
            
            if (tableViewModel == null && parameter is Table table)
            {
                tableViewModel = FindTableViewModelById(table.TableId);
            }

            if (tableViewModel == null)
                return false;

            // Om en tidsslot är vald, tillåt endast klick på tillgängliga bord
            if (BookingPanelViewModel?.SelectedTimeSlot != null)
            {
                return tableViewModel.IsClickableForBooking;
            }

            // Annars tillåt alltid val (för att visa orderdetaljer)
            return true;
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
            bool hasOrders = _dataLoaderService.CheckIfTableHasOrders(SelectedTable.TableId);
            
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
            IEnumerable<Order> unpaidOrders = _dataLoaderService.GetUnpaidOrdersByTable(SelectedTable.TableId);

            foreach (Order order in unpaidOrders)
            {
                foreach (OrderItem item in order.OrderItems)
                {
                    OrderItems.Add(new OrderItemViewModel(item));
                }
            }

            // Beräkna totalsumma via OrderController
            TotalAmount = _dataLoaderService.CalculateTotalAmount(unpaidOrders);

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
            
            //RefreshActiveTables();
        }

        /// <summary>
        /// Uppdaterar alla aktiva bokningar för ett bord idag till Betald
        /// </summary>
        private void UpdateBookingsToCompleted(int tableId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            var bookingsToComplete = _dataLoaderService.GetBookingsByRestaurantAndDate(CurrentRestaurantId, today)
                .Where(b => b.TableId == tableId && b.Status == Booking.BookingStatus.Bokat);

            foreach (var booking in bookingsToComplete)
            {
                _dataLoaderService.UpdateBookingStatus(booking.BookingId, Booking.BookingStatus.Betald);
            }
        }

        private void OnRestaurantChanged(int restaurantId)
        {
            // Anropa BookingPanelViewModel's OnRestaurantChanged
            CurrentRestaurantId = restaurantId;
            BookingPanelViewModel?.OnRestaurantChanged(restaurantId);
        }
    }
}
