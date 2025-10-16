using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.View;
using EmployeePresentation.View.Dialogs;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för TableStatus UserControl - hanterar listan av aktiva bord och bekräftade bokningar
    /// </summary>
    public partial class TableStatusViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private BookingPanelViewModel? _bookingPanelViewModel;
        private int _currentEmployeeId;

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> confirmedBookings = new();

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> activeTables = new();

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> paidTables = new();

        public TableStatusViewModel(DataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
        }

        /// <summary>
        /// Sätter aktuell employeeId för att kunna skapa orders
        /// </summary>
        public void SetCurrentEmployee(int employeeId)
        {
            _currentEmployeeId = employeeId;
        }

        /// <summary>
        /// Kopplar BookingPanelViewModel för att möjliggöra bordskarta-refresh
        /// </summary>
        public void SetBookingPanelViewModel(BookingPanelViewModel bookingPanelViewModel)
        {
            _bookingPanelViewModel = bookingPanelViewModel;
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
            
            // Filtrera bekräftade bokningar
            var confirmedBookings = bookings
                .Where(b => b.Status == Booking.BookingStatus.Bokat && b.Table != null)
                .OrderBy(b => b.TimeSlot);

            foreach (var booking in confirmedBookings)
            {
                var table = tables.FirstOrDefault(t => t.TableId == booking.TableId);
                if (table != null)
                {
                    ConfirmedBookings.Add(new ActiveTableViewModel(booking, table));
                }
            }

            // Filtrera anlända bokningar (aktiva bord)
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

            // Filtrera betalda bokningar (gäster sitter kvar men har betalat)
            var paidBookings = bookings
                .Where(b => b.Status == Booking.BookingStatus.Betald && b.Table != null)
                .OrderBy(b => b.TimeSlot);

            foreach (var booking in paidBookings)
            {
                var table = tables.FirstOrDefault(t => t.TableId == booking.TableId);
                if (table != null)
                {
                    PaidTables.Add(new ActiveTableViewModel(booking, table));
                }
            }

            OnPropertyChanged(nameof(HasNoConfirmedBookings));
            OnPropertyChanged(nameof(HasNoActiveTables));
            OnPropertyChanged(nameof(HasNoPaidTables));
        }

        /// <summary>
        /// Alternativ metod för att uppdatera baserat på TableViewModel
        /// </summary>
        public void RefreshActiveTablesFromTableViewModels(ObservableCollection<TableViewModel> allTables)
        {
            ConfirmedBookings.Clear();
            ActiveTables.Clear();
            PaidTables.Clear();

            foreach (var tableVm in allTables)
            {
                // Hämta bokningar för varje bord
                if (tableVm.Table.Bookings != null)
                {
                    var confirmedBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Bokat
                                 && b.Date == DateOnly.FromDateTime(DateTime.Today))
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in confirmedBookings)
                    {
                        ConfirmedBookings.Add(new ActiveTableViewModel(booking, tableVm.Table));
                    }

                    var arrivedBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Anlände
                                 && b.Date == DateOnly.FromDateTime(DateTime.Today))
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in arrivedBookings)
                    {
                        ActiveTables.Add(new ActiveTableViewModel(booking, tableVm.Table));
                    }

                    var paidBookings = tableVm.Table.Bookings
                        .Where(b => b.Status == Booking.BookingStatus.Betald
                                 && b.Date == DateOnly.FromDateTime(DateTime.Today))
                        .OrderBy(b => b.TimeSlot);

                    foreach (var booking in paidBookings)
                    {
                        PaidTables.Add(new ActiveTableViewModel(booking, tableVm.Table));
                    }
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
            bool success = _dataLoaderService._bookingController.UpdateBookingStatus(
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
            var booking = _dataLoaderService._bookingController.GetBookingNoTracking(activeTable.Booking.BookingId);
            if (booking == null)
            {
                // Visa felmeddelande om bokningen inte hittas
                return;
            }

            // Hämta kunden utan tracking för att undvika EF-konflikter
            var customer = _dataLoaderService._customerController.GetCustomerNoTracking(booking.CustomerId);
            if (customer == null)
            {
                // Visa felmeddelande om kunden inte hittas
                return;
            }

            // Skapa ViewModel för dialogen
            var dialogViewModel = new UpdateBookingDialogViewModel(
                _dataLoaderService,
                booking,
                customer);

            // Öppna dialogen
            var dialog = new UpdateBookingDialog(dialogViewModel);
            bool? result = dialog.ShowDialog();

            // Om användaren sparat ändringar, uppdatera UI
            if (result == true)
            {
                // Hämta den uppdaterade bokningen från databasen MED Customer och Table
                var updatedBooking = _dataLoaderService._bookingController.GetBookingWithCustomer(activeTable.Booking.BookingId);
                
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
            bool success = _dataLoaderService._bookingController.UpdateBookingStatus(
                activeTable.Booking.BookingId, 
                Booking.BookingStatus.Anlände);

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
        /// </summary>
        [RelayCommand]
        private void AddToOrder(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null || activeTable.Table == null)
                return;

            var dialog = new OrderDialog(_dataLoaderService, activeTable.Table.TableId, _currentEmployeeId, activeTable.Booking.BookingId);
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

            // Öppna nota-dialog för att visa kvitto
            var receiptDialog = new ReceiptDialog(activeTable.Table, activeTable.Booking, _dataLoaderService._customerController);
            var result = receiptDialog.ShowDialog();

            // Om användaren bekräftar betalningen
            if (result == true)
            {
                // Hämta vald betalningsmetod, e-postadress och hittad kund
                string paymentMethod = receiptDialog.PaymentMethod;
                string emailAddress = receiptDialog.EmailAddress;
                Customer? payingCustomer = receiptDialog.FoundCustomer;

                bool paymentSuccess = false;

                // Hantera betalning baserat påvald metod
                if (paymentMethod == "Poäng")
                {
                    // Betalning med poäng - Dra av 100 poäng från kunden (baserat på e-post)
                    if (payingCustomer != null)
                    {
                        paymentSuccess = _dataLoaderService._customerController.DeductLoyaltyPoints(
                            payingCustomer.CustomerId, 100);
                    }
                }
                else if (paymentMethod == "Kort")
                {
                    // Betalning med kort - Lägg till 10 poäng om e-postadress är ifylld
                    paymentSuccess = true; // Kortbetalning lyckas alltid

                    if (!string.IsNullOrWhiteSpace(emailAddress))
                    {
                        // Om kunden finns, uppdatera den
                        if (payingCustomer != null)
                        {
                            // Uppdatera kundens e-postadress om den har ändrats
                            if (string.IsNullOrWhiteSpace(payingCustomer.Email) || 
                                payingCustomer.Email != emailAddress)
                            {
                                _dataLoaderService._customerController.UpdateCustomerEmail(
                                    payingCustomer.CustomerId, emailAddress);
                            }

                            // Lägg till 10 lojalitetspoäng
                            _dataLoaderService._customerController.AddLoyaltyPoints(
                                payingCustomer.CustomerId, 10);
                        }
                        else
                        {
                            // Om ingen kund hittades via e-post, använd bokningens kund
                            if (activeTable.Booking.Customer != null)
                            {
                                _dataLoaderService._customerController.UpdateCustomerEmail(
                                    activeTable.Booking.Customer.CustomerId, emailAddress);
                                
                                _dataLoaderService._customerController.AddLoyaltyPoints(
                                    activeTable.Booking.Customer.CustomerId, 10);
                            }
                        }
                    }
                }

                if (paymentSuccess)
                {
                    // Markera alla orders för denna bokning som betalda
                    _dataLoaderService._orderController.MarkBookingOrdersAsPaid(activeTable.Booking.BookingId);

                    // Uppdatera bokningsstatus till Betald i databasen
                    bool statusSuccess = _dataLoaderService._bookingController.UpdateBookingStatus(
                        activeTable.Booking.BookingId, 
                        Booking.BookingStatus.Betald);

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
            bool success = _dataLoaderService._bookingController.UpdateBookingStatus(
                activeTable.Booking.BookingId, 
                Booking.BookingStatus.Avslutad);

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
        /// Uppdaterar bordskartan efter statusändringar genom att ladda om alla bord från databasen
        /// </summary>
        private void RefreshTableMap()
        {
            _bookingPanelViewModel?.RefreshTablesAfterBooking();
        }
    }
}