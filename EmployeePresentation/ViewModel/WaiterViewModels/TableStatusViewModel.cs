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
        private readonly IPaymentDialogService _paymentDialogService;
        private readonly IBookingService _bookingService;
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
            INavigationService navigationService,
            IPaymentDialogService paymentDialogService,
            IBookingService bookingService)
            : base (navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _navigationService = navigationService;
            _paymentDialogService = paymentDialogService;
            _bookingService = bookingService;

            // Prenumerera på BookingUpdated eventet
            _bookingService.BookingUpdated += OnBookingUpdated;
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
                    
                ConfirmedBookings.Add(new ActiveTableViewModel(booking, table));
            }

            // Filtrera anlända bokningar (aktiva bord) - Takeaway hoppar över detta steg
            var arrivedBookings = bookings
                .Where(b => b.Status == Booking.BookingStatus.Anlände && b.Table != null)
                .OrderBy(b => b.TimeSlot);

            foreach (var booking in arrivedBookings)
            {
                var table = tables.FirstOrDefault(t => t.TableId == booking.TableId);
                if (table != null)
                {
                    ActiveTables.Add(new ActiveTableViewModel(booking, table));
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
                    
                PaidTables.Add(new ActiveTableViewModel(booking, table));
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
                        ConfirmedBookings.Add(new ActiveTableViewModel(booking, tableVm.Table));
                    }

                    var arrivedBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Anlände
                                 && b.Date == selectedDateOnly)
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in arrivedBookings)
                    {
                        ActiveTables.Add(new ActiveTableViewModel(booking, tableVm.Table));
                    }

                    var paidBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Betald
                                 && b.Date == selectedDateOnly)
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in paidBookings)
                    {
                        PaidTables.Add(new ActiveTableViewModel(booking, tableVm.Table));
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
                    ConfirmedBookings.Add(new ActiveTableViewModel(booking, null));
                }

                var takeawayPaid = allBookings
                    .Where(b => b.Type == Booking.BookingType.Takeaway 
                             && b.Status == Booking.BookingStatus.Betald)
                    .OrderBy(b => b.TimeSlot);

                foreach (var booking in takeawayPaid)
                {
                    PaidTables.Add(new ActiveTableViewModel(booking, null));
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
                activeTable.Booking.BookingId, 
                Booking.BookingStatus.Avbokad);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.Booking.Status = Booking.BookingStatus.Avbokad;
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
            var booking = _dataLoaderService.GetBookingNoTracking(activeTable.Booking.BookingId);
            if (booking == null)
            {
                // Visa felmeddelande om bokningen inte hittas
                return;
            }

            // Hämta kunden utan tracking för att undvika EF-konflikter
            var customer = _dataLoaderService.GetCustomerNoTracking(booking.CustomerId);
            if (customer == null)
            {
                // Visa felmeddelande om kunden inte hittas
                return;
            }

            // Öppna dialogen via navigation service
            bool result = _navigationService.NavigateToUpdateBookingView(booking, customer);

            // Om användaren sparat ändringar, uppdatera UI
            if (result == true)
            {
                // Hämta den uppdaterade bokningen från databasen MED Customer och Table
                var updatedBooking = _dataLoaderService.GetBookingWithCustomer(activeTable.Booking.BookingId);
                
                if (updatedBooking != null)
                {
                    // Uppdatera ActiveTableViewModel med den nya bokningen
                    // Detta triggar automatiskt Refresh() i ActiveTableViewModel
                    activeTable.Booking = updatedBooking;
                    
                    // Uppdatera Table om det har ändrats
                    if (updatedBooking.Table != null)
                    {
                        activeTable.Table = updatedBooking.Table;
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

            // Uppdatera bokningsstatus till Anlände i databasen
            bool success = _dataLoaderService.UpdateBookingStatus(activeTable.Booking.BookingId, Booking.BookingStatus.Anlände);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.Booking.Status = Booking.BookingStatus.Anlände;
                activeTable.Refresh();

                // Flytta från bekräftade bokningar till aktiva bord
                ConfirmedBookings.Remove(activeTable);
                ActiveTables.Add(activeTable);
                
                OnPropertyChanged(nameof(HasNoConfirmedBookings));
                OnPropertyChanged(nameof(HasNoActiveTables));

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

            // För Takeaway-bokningar: skicka null istället för tableId
            int? tableId = activeTable.Table?.TableId;
            
            var dialog = new OrderDialog(_dataLoaderService, tableId, _currentEmployeeId, activeTable.Booking.BookingId);
            var result = dialog.ShowDialog();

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

            // Hämta bokningen från databasen med alla Orders och OrderItems
            var bookingWithOrders = _dataLoaderService.GetBookingsByRestaurantAndDate(
                activeTable.Booking.RestaurantId,
                activeTable.Booking.Date)
                .FirstOrDefault(b => b.BookingId == activeTable.Booking.BookingId);

            if (bookingWithOrders == null)
            {
                // Fallback till original booking om något gick fel
                bookingWithOrders = activeTable.Booking;
            }

            // Öppna nota-dialog via PaymentDialogService (följer MVVM och Single Responsibility)
            var receiptResult = _paymentDialogService.ShowReceiptDialog(activeTable.Table, bookingWithOrders);

            // Om användaren bekräftar betalningen
            if (receiptResult != null)
            {
                // Hämta vald betalningsmetod, e-postadress och hittad kund
                string paymentMethod = receiptResult.PaymentMethod;
                string emailAddress = receiptResult.EmailAddress;
                Customer? payingCustomer = receiptResult.FoundCustomer;

                // Leveranssättet finns redan sparat i bokningen (valt vid skapandet)
                bool paymentSuccess = false;

                // Hantera betalning baserat på vald metod
                if (paymentMethod == "Poäng")
                {
                    // Betalning med poäng - Dra av 100 poäng från kunden (baserat på e-post)
                    if (payingCustomer != null)
                    {
                        paymentSuccess = _dataLoaderService.DeductLoyaltyPoints(payingCustomer.CustomerId, 100);
                    }
                }
                else if (paymentMethod == "Kort")
                {
                    // Betalning med kort - Lägg till dynamiska poäng om kunden är registrerad
                    paymentSuccess = true; // Kortbetalning lyckas alltid

                    if (!string.IsNullOrWhiteSpace(emailAddress) && payingCustomer != null)
                    {
                        // Beräkna poäng baserat på bokningstyp och maträtter
                        // Använd samma instans av DialogService för konsistens
                        var dialogService = App.ServiceProvider.GetRequiredService<IDialogService>();
                        var tempViewModel = new ReceiptDialogViewModel(
                            _dataLoaderService,
                            dialogService,
                            activeTable.Table,
                            bookingWithOrders);

                        int pointsToAdd = tempViewModel.CalculatedLoyaltyPoints;

                        // Lägg till beräknade lojalitetspoäng
                        if (pointsToAdd > 0)
                        {
                            _dataLoaderService.AddLoyaltyPoints(payingCustomer.CustomerId, pointsToAdd);
                        }
                    }
                }

                if (paymentSuccess)
                {
                    // Markera alla orders för denna bokning som betalda
                    _dataLoaderService.MarkBookingOrdersAsPaid(activeTable.Booking.BookingId);

                    // Uppdatera bokningsstatus till Betald i databasen
                    bool statusSuccess = _dataLoaderService.UpdateBookingStatus(activeTable.Booking.BookingId, Booking.BookingStatus.Betald);

                    if (statusSuccess)
                    {
                        // Uppdatera lokal status
                        activeTable.Booking.Status = Booking.BookingStatus.Betald;
                        activeTable.Refresh();

                        // Flytta från aktiva bord till betald-fliken
                        ActiveTables.Remove(activeTable);
                        PaidTables.Add(activeTable);

                        OnPropertyChanged(nameof(HasNoActiveTables));
                        OnPropertyChanged(nameof(HasNoPaidTables));

                        // Uppdatera bordskartan
                        RefreshTableMap();
                    }
                }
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
            bool success = _dataLoaderService.UpdateBookingStatus(activeTable.Booking.BookingId, Booking.BookingStatus.Avslutad);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.Booking.Status = Booking.BookingStatus.Avslutad;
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
            if (activeTable == null || activeTable.Booking.Type != Booking.BookingType.Takeaway)
                return;

            // Uppdatera bokningsstatus till Avslutad i databasen
            bool success = _dataLoaderService.UpdateBookingStatus(activeTable.Booking.BookingId, Booking.BookingStatus.Avslutad);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.Booking.Status = Booking.BookingStatus.Avslutad;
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
            // Uppdatera bordskartan och bokningslistan när en bokning uppdateras
            if (_bookingPanelViewModel != null)
            {
                // Trigga fullständig uppdatering av tabeller och aktiva bokningar
                RefreshTableMap();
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