using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.View;
using Entities.Model;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för TableStatus UserControl - hanterar listan av aktiva bord och bekräftade bokningar
    /// </summary>
    public partial class TableStatusViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly INavigationService _navigationService;
        private readonly IMessageService _messageService;
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService;
        private BookingPanelViewModel? _bookingPanelViewModel;
        private int _currentEmployeeId;

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> confirmedBookings = new();

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> activeTables = new();

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> paidTables = new();

        [ObservableProperty]
        private DateTime selectedDate = DateTime.Today;

        public TableStatusViewModel(
            IDataLoaderService dataLoaderService,
            IMessageService messageService,
            INavigationService navigationService,
            IBookingService bookingService,
            ICustomerService customerService)
            : base(navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;
            _navigationService = navigationService;
            _bookingService = bookingService;
            _customerService = customerService;

            // Prenumerera på BookingUpdated eventet
            _bookingService.BookingUpdated += OnBookingUpdated;

            // Prenumerera på CustomerUpdated eventet
            _customerService.CustomerUpdated += OnCustomerUpdated;

            // Prenumerera på CustomerCreated eventet
            //_customerService.CustomerCreated += OnCustomerCreated;
        }

        /// <summary>
        /// Sätter aktuell employeeId för att kunna skapa orders
        /// </summary>
        public void SetCurrentEmployee(int employeeId)
        {
            _currentEmployeeId = employeeId;
        }

        /// <summary>
        /// Kopplar BookingPanelViewModel för att möjliggöra bordskarta-refresh och datumsynkronisering
        /// </summary>
        public void SetBookingPanelViewModel(BookingPanelViewModel bookingPanelViewModel)
        {
            _bookingPanelViewModel = bookingPanelViewModel;

            // Synka initialt datum från BookingPanelViewModel
            if (_bookingPanelViewModel != null)
            {
                SelectedDate = _bookingPanelViewModel.SelectedDate;
            }
        }

        public bool HasNoConfirmedBookings => ConfirmedBookings.Count == 0;
        public bool HasNoActiveTables => ActiveTables.Count == 0;
        public bool HasNoPaidTables => PaidTables.Count == 0;

        /// <summary>
        /// Uppdaterar listan över aktiva bord och bekräftade bokningar baserat på bokningar
        /// </summary>
        public void RefreshActiveTables(IEnumerable<Booking> bookings, IEnumerable<Table> tables)
        {
            ConfirmedBookings.Clear();
            ActiveTables.Clear();
            PaidTables.Clear();

            // Filtrera bekräftade bokningar (inkluderar Takeaway)
            var confirmedBookings = bookings
                .Where(b => b.Status == Booking.BookingStatus.Bokat)
                .OrderBy(b => b.TimeSlot);

            foreach (var booking in confirmedBookings)
            {
                // För Takeaway (inget bord) eller vanliga bokningar med bord
                var table = booking.TableId.HasValue
                    ? tables.FirstOrDefault(t => t.TableId == booking.TableId)
                    : null;

                ConfirmedBookings.Add(new ActiveTableViewModel(booking));
            }

            // Filtrera anlända bokningar (aktiva bord) - Takeaway hoppar över detta steg
            var arrivedBookings = bookings
                .Where(b => b.Status == Booking.BookingStatus.Aktivt && b.Table != null)
                .OrderBy(b => b.TimeSlot);

            foreach (var booking in arrivedBookings)
            {
                var table = tables.FirstOrDefault(t => t.TableId == booking.TableId);
                if (table != null)
                {
                    ActiveTables.Add(new ActiveTableViewModel(booking));
                }
            }

            // Filtrera betalda bokningar (inkluderar Takeaway)
            var paidBookings = bookings
                .Where(b => b.Status == Booking.BookingStatus.Betald)
                .OrderBy(b => b.TimeSlot);

            foreach (var booking in paidBookings)
            {
                var table = booking.TableId.HasValue
                    ? tables.FirstOrDefault(t => t.TableId == booking.TableId)
                    : null;

                PaidTables.Add(new ActiveTableViewModel(booking));
            }

            OnPropertyChanged(nameof(HasNoConfirmedBookings));
            OnPropertyChanged(nameof(HasNoActiveTables));
            OnPropertyChanged(nameof(HasNoPaidTables));
        }

        /// <summary>
        /// Alternativ metod för att uppdatera baserat på TableViewModel
        /// Filtrerar bokningar baserat på det valda datumet (SelectedDate)
        /// </summary>
        public void RefreshActiveTablesFromTableViewModels(ObservableCollection<TableViewModel> allTables)
        {
            ConfirmedBookings.Clear();
            ActiveTables.Clear();
            PaidTables.Clear();

            // Använd SelectedDate istället för DateTime.Today
            DateOnly selectedDateOnly = DateOnly.FromDateTime(SelectedDate);

            // Hämta alla bokningar från borden
            foreach (var tableVm in allTables)
            {
                // Hämta bokningar för varje bord
                if (tableVm.Table.Bookings != null)
                {
                    var confirmedBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Bokat
                                 && b.Date == selectedDateOnly)
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in confirmedBookings)
                    {
                        ConfirmedBookings.Add(new ActiveTableViewModel(booking));
                    }

                    var arrivedBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Aktivt
                                 && b.Date == selectedDateOnly)
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in arrivedBookings)
                    {
                        ActiveTables.Add(new ActiveTableViewModel(booking));
                    }

                    var paidBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Betald
                                 && b.Date == selectedDateOnly)
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in paidBookings)
                    {
                        PaidTables.Add(new ActiveTableViewModel(booking));
                    }
                }
            }

            // Hämta också Takeaway-bokningar (de har inget bord)
            // Hämta restaurantId från första bordet, annars använd BookingPanelViewModel's CurrentRestaurantId
            int restaurantId = allTables.FirstOrDefault()?.Table.RestaurantId ?? 0;

            if (restaurantId > 0)
            {
                var allBookings = _dataLoaderService.GetBookingsByRestaurantAndDate(
                    restaurantId,
                    selectedDateOnly);

                // Lägg till Takeaway-bokningar
                var takeawayConfirmed = allBookings
                    .Where(b => b.Type == Booking.BookingType.Takeaway
                             && b.Status == Booking.BookingStatus.Bokat)
                    .OrderBy(b => b.TimeSlot);

                foreach (var booking in takeawayConfirmed)
                {
                    ConfirmedBookings.Add(new ActiveTableViewModel(booking));
                }

                var takeawayPaid = allBookings
                    .Where(b => b.Type == Booking.BookingType.Takeaway
                             && b.Status == Booking.BookingStatus.Betald)
                    .OrderBy(b => b.TimeSlot);

                foreach (var booking in takeawayPaid)
                {
                    PaidTables.Add(new ActiveTableViewModel(booking));
                }
            }

            OnPropertyChanged(nameof(HasNoConfirmedBookings));
            OnPropertyChanged(nameof(HasNoActiveTables));
            OnPropertyChanged(nameof(HasNoPaidTables));
        }

        /// <summary>
        /// Toggles expandering av ett bord
        /// </summary>
        [RelayCommand]
        private void ToggleExpand(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            activeTable.IsExpanded = !activeTable.IsExpanded;
        }

        /// <summary>
        /// Avbokar en bokning
        /// </summary>
        [RelayCommand]
        private async Task CancelBooking(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Uppdatera bokningens status till Avbokad i databasen
            bool success = _dataLoaderService.UpdateBookingStatus(
                activeTable.CurrentBooking.BookingId,
                Booking.BookingStatus.Avbokad);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.CurrentBooking.Status = Booking.BookingStatus.Avbokad;
                activeTable.Refresh();

                // Ta bort från listan
                ConfirmedBookings.Remove(activeTable);
                OnPropertyChanged(nameof(HasNoConfirmedBookings));

                // Uppdatera bordskartan
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Öppnar dialog för att uppdatera bokning
        /// </summary>
        [RelayCommand]
        private void UpdateBooking(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Hämta bokningen utan tracking för att undvika EF-konflikter
            var booking = _dataLoaderService.GetBooking(activeTable.CurrentBooking.BookingId);
            if (booking == null)
            {
                // Visa felmeddelande om bokningen inte hittas
                return;
            }


            // Öppna dialogen via navigation service
            bool result = _navigationService.NavigateToUpdateBookingView(booking);

            // Om användaren sparat ändringar, uppdatera UI
            if (result == true)
            {
                // Hämta den uppdaterade bokningen från databasen MED Customer och Table
                var updatedBooking = _dataLoaderService.GetBooking(activeTable.CurrentBooking.BookingId);

                if (updatedBooking != null)
                {
                    // Uppdatera ActiveTableViewModel med den nya bokningen
                    // Detta triggar automatiskt Refresh() i ActiveTableViewModel
                    activeTable.CurrentBooking = updatedBooking;

                    // Uppdatera Table om det har ändrats
                    if (updatedBooking.Table != null)
                    {
                        activeTable.CurrentBooking.Table = updatedBooking.Table;
                    }
                }

                // Uppdatera bordskartan (detta laddar om alla bord från databasen)
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Markerar att gästen har anlänt
        /// </summary>
        [RelayCommand]
        private async Task MarkAsArrived(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Uppdatera bokningsstatus till Aktivt i databasen
            bool success = _dataLoaderService.UpdateBookingStatus(activeTable.CurrentBooking.BookingId, Booking.BookingStatus.Aktivt);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.CurrentBooking.Status = Booking.BookingStatus.Aktivt;
                activeTable.Refresh();

                // Flytta från bekräftade bokningar till aktiva bord
                ConfirmedBookings.Remove(activeTable);
                ActiveTables.Add(activeTable);

                OnPropertyChanged(nameof(HasNoConfirmedBookings));
                OnPropertyChanged(nameof(HasNoActiveTables));

                // Trigga bokninguppdaterings-event för att uppdatera övriga UI:n
                _bookingService.NotifyBookingUpdated(activeTable.CurrentBooking);

                // Uppdatera bordskartan
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Öppnar vy för att lägga till menyobjekt på notan
        /// För Takeaway-bokningar skickas null istället för tableId
        /// </summary>
        [RelayCommand]
        private void AddToOrder(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            var result = _navigationService.NavigateToOrderView(activeTable.CurrentBooking);

            if (result == true)
            {
                // Order sparades, uppdatera bordet om nödvändigt
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Markerar betalning är genomförd
        /// </summary>
        [RelayCommand]
        private async Task Pay(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Öppna ReceiptView - ReceiptViewModel hanterar resten
            _navigationService.NavigateToReceiptView(activeTable.CurrentBooking);

            // Efter att ReceiptDialog är stängd, hämta den uppdaterade bokningen från databasen
            var updatedBooking = _dataLoaderService.GetBooking(activeTable.CurrentBooking.BookingId);

            if (updatedBooking != null && updatedBooking.Status == Booking.BookingStatus.Betald)
            {
                // Uppdatera lokal status
                activeTable.CurrentBooking = updatedBooking;
                activeTable.Refresh();

                // Flytta från bekräftade bokningar eller aktiva bord till betald-fliken
                if (ConfirmedBookings.Contains(activeTable))
                {
                    ConfirmedBookings.Remove(activeTable);
                    OnPropertyChanged(nameof(HasNoConfirmedBookings));
                }

                if (ActiveTables.Contains(activeTable))
                {
                    ActiveTables.Remove(activeTable);
                    OnPropertyChanged(nameof(HasNoActiveTables));
                }

                // Lägg till i PaidTables
                PaidTables.Add(activeTable);
                OnPropertyChanged(nameof(HasNoPaidTables));

                // Uppdatera bordskartan
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Markerar att gästerna har lämnat och stänger bokningen (från Betald-fliken)
        /// </summary>
        [RelayCommand]
        private async Task GuestsLeft(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Uppdatera bokningsstatus till Avslutad i databasen
            bool success = _dataLoaderService.UpdateBookingStatus(activeTable.CurrentBooking.BookingId, Booking.BookingStatus.Avslutad);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.CurrentBooking.Status = Booking.BookingStatus.Avslutad;
                activeTable.Refresh();

                // Ta bort från betalda bord - bordet blir nu ledigt
                PaidTables.Remove(activeTable);
                OnPropertyChanged(nameof(HasNoPaidTables));

                // Uppdatera bordskartan så att bordet blir tillgängligt
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Markerar att takeaway-ordern har hämtats upp (används för Betald-statusen)
        /// </summary>
        [RelayCommand]
        private async Task TakeawayPickedUp(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null || activeTable.CurrentBooking.Type != Booking.BookingType.Takeaway)
                return;

            // Uppdatera bokningsstatus till Avslutad i databasen
            bool success = _dataLoaderService.UpdateBookingStatus(activeTable.CurrentBooking.BookingId, Booking.BookingStatus.Avslutad);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.CurrentBooking.Status = Booking.BookingStatus.Avslutad;
                activeTable.Refresh();

                // Ta bort från betalda bord
                PaidTables.Remove(activeTable);
                OnPropertyChanged(nameof(HasNoPaidTables));

                // Ingen bordsuppdatering behövs för takeaway (inget bord involverat)
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Uppdateras när SelectedDate ändras - triggrar omfiltrering av bokningar
        /// </summary>
        partial void OnSelectedDateChanged(DateTime value)
        {
            if (_bookingPanelViewModel != null)
            {
                RefreshActiveTablesFromTableViewModels(
                    new ObservableCollection<TableViewModel>(
                        _bookingPanelViewModel.GetAllTables()));
            }
        }

        /// <summary>
        /// Hanterar event när en bokning har uppdaterats från UpdateBookingViewModel
        /// Triggar omfiltrering av bokningslistan för att reflektera ändringar
        /// </summary>
        private void OnBookingUpdated(object? sender, BookingUpdatedEventArgs e)
        {
            // Hitta den uppdaterade bokningen i ActiveTables
            var activeTableVm = ActiveTables.FirstOrDefault(t => t.CurrentBooking.BookingId == e.Booking.BookingId);
            if (activeTableVm != null)
            {
                // Uppdatera det lokala objektet
                activeTableVm.CurrentBooking = e.Booking;
                activeTableVm.Refresh();
            }

            // Hitta i ConfirmedBookings
            var confirmedTableVm = ConfirmedBookings.FirstOrDefault(t => t.CurrentBooking.BookingId == e.Booking.BookingId);
            if (confirmedTableVm != null)
            {
                // Om status ändrats till Betald, flytta från ConfirmedBookings
                if (e.Booking.Status == Booking.BookingStatus.Betald)
                {
                    ConfirmedBookings.Remove(confirmedTableVm);
                    OnPropertyChanged(nameof(HasNoConfirmedBookings));

                    PaidTables.Add(confirmedTableVm);
                    confirmedTableVm.CurrentBooking = e.Booking;
                    confirmedTableVm.Refresh();
                    OnPropertyChanged(nameof(HasNoPaidTables));
                }
                else
                {
                    // Uppdatera det lokala objektet för andra ändringar (e.g., nya orders)
                    confirmedTableVm.CurrentBooking = e.Booking;
                    confirmedTableVm.Refresh();
                }
            }

            // Hitta i PaidTables
            var paidTableVm = PaidTables.FirstOrDefault(t => t.CurrentBooking.BookingId == e.Booking.BookingId);
            if (paidTableVm != null)
            {
                // Uppdatera det lokala objektet
                paidTableVm.CurrentBooking = e.Booking;
                paidTableVm.Refresh();
            }

            // Uppdatera bordskartan
            RefreshTableMap();
        }

        /// <summary>
        /// Hanterar event när en kund har uppdaterats
        /// </summary>
        private void OnCustomerUpdated(object? sender, CustomerUpdatedEventArgs e)
        {
            UpdateAffectedTables(e.Customer);
        }

        /// <summary>
        /// Uppdaterar alla tabeller som är kopplade till den uppdaterade kunden
        /// </summary>
        private void UpdateAffectedTables(Customer updatedCustomer)
        {
            // Kontrollera betalda bokningar
            var affectedPaidTable = PaidTables
                .FirstOrDefault(t => t.CurrentBooking.CustomerId == updatedCustomer.CustomerId);

            if (affectedPaidTable != null)
            {
                // Uppdatera kundobjektet i bokningen
                affectedPaidTable.CurrentBooking.Customer = updatedCustomer;
                affectedPaidTable.Refresh();
            }
            else
            {
            }

            // Kontrollera aktiva bord
            var affectedActiveTable = ActiveTables
                .FirstOrDefault(t => t.CurrentBooking.CustomerId == updatedCustomer.CustomerId);

            if (affectedActiveTable != null)
            {
                // Uppdatera kundobjektet i bokningen (även om det var null innan)
                affectedActiveTable.CurrentBooking.Customer = updatedCustomer;
                affectedActiveTable.Refresh();
            }
            else
            {
            }

            // Kontrollera bekräftade bokningar
            var affectedConfirmedTable = ConfirmedBookings
                .FirstOrDefault(t => t.CurrentBooking.CustomerId == updatedCustomer.CustomerId);

            if (affectedConfirmedTable != null)
            {
                // Uppdatera kundobjektet i bokningen (även om det var null innan)
                affectedConfirmedTable.CurrentBooking.Customer = updatedCustomer;
                affectedConfirmedTable.Refresh();
            }
            else
            {
            }
        }

        /// <summary>
        /// Uppdaterar bordskartan efter statusändringar genom att ladda om alla bord från databasen
        /// </summary>
        private void RefreshTableMap()
        {
            _bookingPanelViewModel?.RefreshTablesAfterBooking();
        }
    }
}