using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Windows;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för UpdateBookingDialog - hanterar redigering av befintlig bokning
    /// </summary>
    public partial class UpdateBookingDialogViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly MessageService _messageService;
        private readonly Booking _originalBooking;
        private readonly Customer _originalCustomer;

        [ObservableProperty]
        private string customerFirstName = string.Empty;

        [ObservableProperty]
        private string customerLastName = string.Empty;

        [ObservableProperty]
        private string customerPhoneNumber = string.Empty;

        [ObservableProperty]
        private string customerEmail = string.Empty;

        [ObservableProperty]
        private DateTime selectedDate;

        [ObservableProperty]
        private DateTime minDate = DateTime.Today;

        [ObservableProperty]
        private DateTime maxDate = DateTime.Today.AddMonths(3);

        [ObservableProperty]
        private int numberOfGuests;

        [ObservableProperty]
        private string specialRequests = string.Empty;

        [ObservableProperty]
        private ObservableCollection<TableWithTimeSlotsViewModel> tablesWithTimeSlots = new();

        [ObservableProperty]
        private TableWithTimeSlotsViewModel? selectedTable;

        [ObservableProperty]
        private TimeSlotsViewModel? selectedTimeSlot;

        [ObservableProperty]
        private bool isLoadingTables = false;

        public bool DialogResult { get; private set; } = false;

        public UpdateBookingDialogViewModel(
            DataLoaderService dataLoaderService, 
            Booking booking, 
            Customer customer)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = new MessageService();
            _originalBooking = booking;
            _originalCustomer = customer;

            // Fyll i befintlig information
            CustomerFirstName = customer.FirstName;
            CustomerLastName = customer.LastName;
            CustomerPhoneNumber = customer.PhoneNumber;
            CustomerEmail = customer.Email ?? string.Empty;
            SelectedDate = booking.Date.ToDateTime(TimeOnly.MinValue);
            NumberOfGuests = booking.NumberOfGuests;
            SpecialRequests = booking.SpecialRequests ?? string.Empty;

            // Ladda tillgängliga bord och tider
            LoadTablesWithAvailableTimeSlots();
        }

        /// <summary>
        /// Laddar alla bord för restaurangen och deras tillgängliga tider
        /// </summary>
        private void LoadTablesWithAvailableTimeSlots()
        {
            IsLoadingTables = true;
            TablesWithTimeSlots.Clear();

            try
            {
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

                // Hämta alla bord för restaurangen
                var allTables = _dataLoaderService._tableController
                    .GetTablesByRestaurantId(_originalBooking.RestaurantId)
                    .OrderBy(t => t.GridRow)
                    .ThenBy(t => t.GridColumn)
                    .ToList();

                // Tilldela bordsnummer baserat på position
                int tableNumber = 1;
                foreach (var table in allTables)
                {
                    table.TableNumber = tableNumber++;
                }

                foreach (var table in allTables)
                {
                    var tableVm = new TableWithTimeSlotsViewModel(table);

                    // Markera om detta är det nuvarande bordet
                    if (table.TableId == _originalBooking.TableId)
                    {
                        tableVm.IsCurrentBooking = true;
                        tableVm.CurrentBookingTime = _originalBooking.TimeSlot;
                    }

                    // Hämta tillgängliga tidslots för detta bord (skicka table-objektet direkt)
                    var availableSlots = GetAvailableTimeSlotsForTable(
                        table, 
                        bookingDate, 
                        NumberOfGuests);

                    foreach (var slot in availableSlots)
                    {
                        var timeSlotVm = new TimeSlotsViewModel(slot);
                        
                        // Markera den nuvarande tiden om det är det nuvarande bordet
                        if (tableVm.IsCurrentBooking && slot == _originalBooking.TimeSlot)
                        {
                            timeSlotVm.Select();
                        }

                        tableVm.AvailableTimeSlots.Add(timeSlotVm);
                    }

                    // Lägg bara till bord som har tillgängliga tider (eller är det nuvarande bordet)
                    if (tableVm.HasAvailableSlots || tableVm.IsCurrentBooking)
                    {
                        TablesWithTimeSlots.Add(tableVm);

                        // Sätt det nuvarande bordet som valt
                        if (tableVm.IsCurrentBooking)
                        {
                            SelectedTable = tableVm;
                            
                            // Hitta och sätt den nuvarande tidsloten som vald
                            foreach (var timeSlot in tableVm.AvailableTimeSlots)
                            {
                                if (timeSlot.TimeSlot == _originalBooking.TimeSlot)
                                {
                                    SelectedTimeSlot = timeSlot;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda bord: {ex.Message}");
            }
            finally
            {
                IsLoadingTables = false;
            }
        }

        /// <summary>
        /// Hämtar tillgängliga tidslots för ett specifikt bord
        /// </summary>
        private List<TimeOnly> GetAvailableTimeSlotsForTable(Table table, DateOnly date, int numberOfGuests)
        {
            // Definiera alla möjliga tidslots
            List<TimeOnly> allTimeSlots = new List<TimeOnly>
            {
                new TimeOnly(16, 0),
                new TimeOnly(16, 30),
                new TimeOnly(17, 0),
                new TimeOnly(17, 30),
                new TimeOnly(18, 0),
                new TimeOnly(18, 30),
                new TimeOnly(19, 0),
                new TimeOnly(19, 30),
                new TimeOnly(20, 0)
            };

            List<TimeOnly> availableSlots = new List<TimeOnly>();

            // Kontrollera bordets kapacitet
            if (table.NumberOfSeats < numberOfGuests)
            {
                return availableSlots;
            }

            // Kontrollera varje tidslot
            foreach (TimeOnly timeSlot in allTimeSlots)
            {
                TimeOnly endTime = timeSlot.AddHours(2);

                // Kontrollera om bordet är tillgängligt
                bool isAvailable = IsTableAvailableAtTime(table, date, timeSlot, endTime);

                if (isAvailable)
                {
                    availableSlots.Add(timeSlot);
                }
            }

            return availableSlots;
        }

        /// <summary>
        /// Kontrollerar om ett bord är tillgängligt vid en viss tid
        /// Tar hänsyn till att den nuvarande bokningen ska ignoreras
        /// En bokning blockerar endast tider som BÖRJAR inom dess 2-timmars fönster
        /// </summary>
        private bool IsTableAvailableAtTime(Table table, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            if (table.Bookings == null)
                return true;

            // Hämta alla relevanta bokningar
            var relevantBookings = table.Bookings
                .Where(b => b.Date == date &&
                           b.BookingId != _originalBooking.BookingId && // Ignorera den nuvarande bokningen
                           (b.Status == Booking.BookingStatus.Bokat ||
                            b.Status == Booking.BookingStatus.Anlände ||
                            b.Status == Booking.BookingStatus.Nota))
                .ToList();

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

        /// <summary>
        /// Kommando för att välja en tidslot
        /// </summary>
        [RelayCommand]
        private void SelectTimeSlot(TimeSlotsViewModel? timeSlot)
        {
            if (timeSlot == null)
                return;

            // Hitta vilket bord denna tidslot tillhör
            TableWithTimeSlotsViewModel? parentTable = null;
            foreach (var tableVm in TablesWithTimeSlots)
            {
                if (tableVm.AvailableTimeSlots.Contains(timeSlot))
                {
                    parentTable = tableVm;
                    break;
                }
            }

            if (parentTable == null)
                return;

            // Avmarkera alla tidslots i ALLA bord
            foreach (var tableVm in TablesWithTimeSlots)
            {
                foreach (var slot in tableVm.AvailableTimeSlots)
                {
                    slot.Deselect();
                }
            }

            // Markera den valda tidsloten
            timeSlot.Select();
            SelectedTimeSlot = timeSlot;
            
            // Sätt det valda bordet
            SelectedTable = parentTable;
        }

        /// <summary>
        /// Kommando för att spara ändringar
        /// </summary>
        [RelayCommand]
        private void SaveChanges()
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

            if (SelectedTable == null || SelectedTimeSlot == null)
            {
                _messageService.ShowErrorMessage("Välj ett bord och en tid.");
                return;
            }

            try
            {
                // Uppdatera kundinformation
                bool customerChanged = 
                    _originalCustomer.FirstName != CustomerFirstName ||
                    _originalCustomer.LastName != CustomerLastName ||
                    _originalCustomer.PhoneNumber != CustomerPhoneNumber ||
                    _originalCustomer.Email != (string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail);

                if (customerChanged)
                {
                    // Kontrollera om telefonnumret har ändrats
                    if (_originalCustomer.PhoneNumber != CustomerPhoneNumber)
                    {
                        // Kolla om det finns en annan kund med det nya numret
                        var existingCustomer = _dataLoaderService._customerController
                            .FindCustomerByPhoneNumber(CustomerPhoneNumber);

                        if (existingCustomer != null && existingCustomer.CustomerId != _originalCustomer.CustomerId)
                        {
                            _messageService.ShowErrorMessage(
                                "En annan kund har redan detta telefonnummer. " +
                                "Bokningen kommer att kopplas till den befintliga kunden.");
                            
                            // Uppdatera bokningen att peka på den befintliga kunden
                            _originalBooking.CustomerId = existingCustomer.CustomerId;
                        }
                        else
                        {
                            // Uppdatera den befintliga kunden
                            _originalCustomer.PhoneNumber = CustomerPhoneNumber;
                        }
                    }

                    // Uppdatera övriga kundfält
                    _originalCustomer.FirstName = CustomerFirstName;
                    _originalCustomer.LastName = CustomerLastName;
                    _originalCustomer.Email = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;
                    _originalCustomer.IsLoyaltyMember = !string.IsNullOrWhiteSpace(_originalCustomer.Email);

                    // Spara kundändringar
                    _dataLoaderService._customerController.UpdateCustomer(_originalCustomer);
                }

                // Uppdatera bokningsinformation
                _originalBooking.Date = DateOnly.FromDateTime(SelectedDate);
                _originalBooking.TimeSlot = SelectedTimeSlot.TimeSlot;
                _originalBooking.TableId = SelectedTable.Table.TableId;
                _originalBooking.NumberOfGuests = NumberOfGuests;
                _originalBooking.SpecialRequests = string.IsNullOrWhiteSpace(SpecialRequests) ? null : SpecialRequests;

                // Spara bokningen via controller
                _dataLoaderService._bookingController.UpdateBooking(_originalBooking);

                DialogResult = true;
                _messageService.ShowSuccessMessage("Bokningen har uppdaterats!");

                // Stäng dialogen (måste hanteras av den anropande koden)
                CloseDialog();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Ett fel uppstod vid uppdatering: {ex.Message}");
            }
        }

        /// <summary>
        /// Kommando för att avbryta ändringar
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            DialogResult = false;
            CloseDialog();
        }

        /// <summary>
        /// Event för att signalera att dialogen ska stängas
        /// </summary>
        public event Action? RequestClose;

        private void CloseDialog()
        {
            RequestClose?.Invoke();
        }

        /// <summary>
        /// Uppdaterar tillgängliga bord när datum eller antal gäster ändras
        /// </summary>
        partial void OnSelectedDateChanged(DateTime value)
        {
            LoadTablesWithAvailableTimeSlots();
        }

        partial void OnNumberOfGuestsChanged(int value)
        {
            LoadTablesWithAvailableTimeSlots();
        }
    }
}
