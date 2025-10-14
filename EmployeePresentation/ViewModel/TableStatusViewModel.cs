using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för TableStatus UserControl - hanterar listan av aktiva bord
    /// </summary>
    public partial class TableStatusViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private BookingPanelViewModel? _bookingPanelViewModel;

        [ObservableProperty]
        private ObservableCollection<ActiveTableViewModel> activeTables = new();

        public TableStatusViewModel(DataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
        }

        /// <summary>
        /// Kopplar BookingPanelViewModel för att möjliggöra bordskarta-refresh
        /// </summary>
        public void SetBookingPanelViewModel(BookingPanelViewModel bookingPanelViewModel)
        {
            _bookingPanelViewModel = bookingPanelViewModel;
        }

        public bool HasNoActiveTables => ActiveTables.Count == 0;

        /// <summary>
        /// Uppdaterar listan över aktiva bord baserat på bokningar
        /// </summary>
        public void RefreshActiveTables(IEnumerable<Booking> bookings, IEnumerable<Table> tables)
        {
            ActiveTables.Clear();
            
            // Filtrera bokningar som är aktiva (inte avbokade eller betalda)
            var activeBookings = bookings
                .Where(b => b.Status != Booking.BookingStatus.Avbokad 
                         && b.Status != Booking.BookingStatus.Betald 
                         && b.Table != null)
                .OrderBy(b => b.Status) // Sortera efter status
                .ThenBy(b => b.TimeSlot); // Sedan efter tid

            foreach (var booking in activeBookings)
            {
                var table = tables.FirstOrDefault(t => t.TableId == booking.TableId);
                if (table != null)
                {
                    ActiveTables.Add(new ActiveTableViewModel(booking, table));
                }
            }

            OnPropertyChanged(nameof(HasNoActiveTables));
        }

        /// <summary>
        /// Alternativ metod för att uppdatera baserat på TableViewModel
        /// </summary>
        public void RefreshActiveTablesFromTableViewModels(ObservableCollection<TableViewModel> allTables)
        {
            ActiveTables.Clear();

            foreach (var tableVm in allTables)
            {
                // Hämta aktiva bokningar för varje bord
                if (tableVm.Table.Bookings != null)
                {
                    var activeBookings = tableVm.Table.Bookings
                        .Where(b => b.Status != Booking.BookingStatus.Avbokad 
                                 && b.Status != Booking.BookingStatus.Betald
                                 && b.Date == DateOnly.FromDateTime(DateTime.Today))
                        .OrderBy(b => b.Status)
                        .ThenBy(b => b.TimeSlot);

                    foreach (var booking in activeBookings)
                    {
                        ActiveTables.Add(new ActiveTableViewModel(booking, tableVm.Table));
                    }
                }
            }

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
                ActiveTables.Remove(activeTable);
                OnPropertyChanged(nameof(HasNoActiveTables));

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
            var dialog = new View.Dialogs.UpdateBookingDialog(dialogViewModel);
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
            if (activeTable == null)
                return;

            // TODO: Öppna meny/nota-vy för att lägga till beställningar
            // Detta kan öppna en separat dialog eller navigera till nota-vyn
        }

        /// <summary>
        /// Markerar att betalning är genomförd
        /// </summary>
        [RelayCommand]
        private async Task Pay(ActiveTableViewModel? activeTable)
        {
            if (activeTable == null)
                return;

            // Uppdatera bokningsstatus till Nota i databasen
            bool success = _dataLoaderService._bookingController.UpdateBookingStatus(
                activeTable.Booking.BookingId, 
                Booking.BookingStatus.Nota);

            if (success)
            {
                // Uppdatera lokal status
                activeTable.Booking.Status = Booking.BookingStatus.Nota;
                activeTable.Refresh();

                // Uppdatera bordskartan
                RefreshTableMap();

                // TODO: Hantera betalning via OrderController
                // Skapa eller uppdatera Order och markera som betald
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