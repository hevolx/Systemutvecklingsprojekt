using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.View;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel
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

        /// <summary>
        /// Uppdaterar listan över aktiva bord och bekräftade bokningar baserat på bokningar
        /// </summary>
        public void RefreshActiveTables(IEnumerable<Booking> bookings, IEnumerable<Table> tables)
        {
            ConfirmedBookings.Clear();
            ActiveTables.Clear();
            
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

            OnPropertyChanged(nameof(HasNoConfirmedBookings));
            OnPropertyChanged(nameof(HasNoActiveTables));
        }

        /// <summary>
        /// Alternativ metod för att uppdatera baserat på TableViewModel
        /// </summary>
        public void RefreshActiveTablesFromTableViewModels(ObservableCollection<TableViewModel> allTables)
        {
            ConfirmedBookings.Clear();
            ActiveTables.Clear();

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
                }
            }

            OnPropertyChanged(nameof(HasNoConfirmedBookings));
            OnPropertyChanged(nameof(HasNoActiveTables));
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

            // TODO: Öppna dialog eller navigera till bokningsuppdatering
            // Detta kan öppna BookingPanel i redigeringsläge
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

            var dialog = new OrderDialog(_dataLoaderService, activeTable.Table.TableId, _currentEmployeeId);
            var result = dialog.ShowDialog();

            if (result == true)
            {
                // Order sparades, uppdatera bordet om nödvändigt
                RefreshTableMap();
            }
        }

        /// <summary>
        /// Markerar att betalning är genomförd
        /// </summary>
        [RelayCommand]
        private async Task Pay(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Öppna nota-dialog för att visa kvitto
            var receiptDialog = new ReceiptDialog(activeTable.Table, activeTable.Booking);
            var result = receiptDialog.ShowDialog();

            // Om användaren bekräftar betalningen
            if (result == true)
            {
                // Hämta vald betalningsmetod
                string paymentMethod = receiptDialog.PaymentMethod;

                // TODO: Hantera betalning baserat på vald metod
                // Om "Poäng" - lägg till lojalitetspoäng till kunden
                // Om "Kort" - standardbetalning

                // Uppdatera bokningsstatus till Nota i databasen
                bool success = _dataLoaderService._bookingController.UpdateBookingStatus(
                    activeTable.Booking.BookingId, 
                    Booking.BookingStatus.Nota);

                if (success)
                {
                    // Uppdatera lokal status
                    activeTable.Booking.Status = Booking.BookingStatus.Nota;
                    activeTable.Refresh();

                    // Ta bort från aktiva bord
                    ActiveTables.Remove(activeTable);
                    OnPropertyChanged(nameof(HasNoActiveTables));

                    // Uppdatera bordskartan
                    RefreshTableMap();

                    // TODO: Markera order som betald
                }
            }
        }

        /// <summary>
        /// Markerar att gästerna har lämnat och stänger bokningen
        /// </summary>
        [RelayCommand]
        private async Task GuestsLeft(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Uppdatera bokningens status till Betald i databasen
            bool success = _dataLoaderService._bookingController.UpdateBookingStatus(
                activeTable.Booking.BookingId, 
                Booking.BookingStatus.Betald);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.Booking.Status = Booking.BookingStatus.Betald;
                activeTable.Refresh();

                // Ta bort bokningen från aktiva bord
                ActiveTables.Remove(activeTable);
                OnPropertyChanged(nameof(HasNoActiveTables));

                // Uppdatera bordskartan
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