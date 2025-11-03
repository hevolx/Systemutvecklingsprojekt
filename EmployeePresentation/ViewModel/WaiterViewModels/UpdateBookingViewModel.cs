using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.View.UserControls;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Windows;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för UpdateBookingDialog - hanterar redigering av befintlig bokning
    /// </summary>
    public partial class UpdateBookingViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly IBookingService _bookingService;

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
        private Customer originalCustomer;

        [ObservableProperty]
        private Booking originalBooking;

        [ObservableProperty]
        private ObservableCollection<TableWithTimeSlotsViewModel> tablesWithTimeSlots = new();

        [ObservableProperty]
        private TableWithTimeSlotsViewModel? selectedTable;

        [ObservableProperty]
        private TimeSlotsViewModel? selectedTimeSlot;

        [ObservableProperty]
        private bool isLoadingTables = false;

        public bool DialogResult { get; private set; } = false;

        public UpdateBookingViewModel(
            INavigationService navigationService,
            IDataLoaderService dataLoaderService,
            IMessageService messageService,
            IBookingService bookingService,
            Booking booking)
            : base(navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;
            _bookingService = bookingService;
            OriginalBooking = booking;
            OriginalCustomer = OriginalBooking.Customer;

            // Fyll i befintlig information
            CustomerFirstName = OriginalCustomer.FirstName;
            CustomerLastName = OriginalCustomer.LastName;
            CustomerPhoneNumber = OriginalCustomer.PhoneNumber;
            CustomerEmail = OriginalCustomer.Email ?? string.Empty;
            SelectedDate = OriginalBooking.Date.ToDateTime(TimeOnly.MinValue);
            NumberOfGuests = OriginalBooking.NumberOfGuests;
            SpecialRequests = OriginalBooking.SpecialRequests ?? string.Empty;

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
                var allTables = _dataLoaderService.GetTablesByRestaurantId(OriginalBooking.RestaurantId)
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
                    if (table.TableId == OriginalBooking.TableId)
                    {
                        tableVm.IsCurrentBooking = true;
                        tableVm.CurrentBookingTime = OriginalBooking.TimeSlot;
                    }

                    // Hämta tillgängliga tidslots för detta bord (skicka table-objektet direkt)
                    var availableSlots = GetAvailableTimeSlotsForTable(table, bookingDate, NumberOfGuests);

                    foreach (var slot in availableSlots)
                    {
                        var timeSlotVm = new TimeSlotsViewModel(slot);
                        
                        // Markera den nuvarande tiden om det är det nuvarande bordet
                        if (tableVm.IsCurrentBooking && slot == OriginalBooking.TimeSlot)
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
                                if (timeSlot.TimeSlot == OriginalBooking.TimeSlot)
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
                           b.BookingId != OriginalBooking.BookingId && // Ignorera den nuvarande bokningen
                           (b.Status == Booking.BookingStatus.Bokat ||
                            b.Status == Booking.BookingStatus.Aktivt))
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
            // DEBUG: Logga start av SaveChanges
            System.Diagnostics.Debug.WriteLine("SaveChanges: Starting save process");

            // Validering - grundläggande fält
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

            if (string.IsNullOrWhiteSpace(CustomerPhoneNumber))
            {
                _messageService.ShowErrorMessage("Telefonnummer måste anges.");
                return;
            }

            // Validera e-postformat
            if (!IsValidEmail(CustomerEmail))
            {
                _messageService.ShowErrorMessage("Ogiltig e-postadress (t.ex. namn@example.com)");
                return;
            }

            // Kontrollera om NÅGON ANNAN kund med samma telefonnummer redan finns
            // (ignorera den nuvarande kunden)
            if (CustomerPhoneNumber != OriginalCustomer.PhoneNumber)
            {
                var existingCustomer = _dataLoaderService.FindCustomerByPhoneNumber(CustomerPhoneNumber);
                if (existingCustomer != null && existingCustomer.CustomerId != OriginalCustomer.CustomerId)
                {
                    _messageService.ShowErrorMessage("En annan kund med detta telefonnummer finns redan");
                    return;
                }
                // Kontrollera om kund med e-post redan finns (ignorera den nuvarande kunden)
                var existingEmailCustomer = _dataLoaderService.FindCustomerByEmail(CustomerEmail);
                if (existingEmailCustomer != null && existingEmailCustomer.CustomerId != OriginalCustomer.CustomerId)
                {
                    _messageService.ShowErrorMessage("En annan kund med denna e-postadress finns redan");
                    return;
                }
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
                // DEBUG: Logga innan kunduppdatering
                System.Diagnostics.Debug.WriteLine("SaveChanges: Checking if customer changed");

                // Kontrollera om kundinformation har ändrats
                bool customerChanged =
                    OriginalCustomer.FirstName != CustomerFirstName ||
                    OriginalCustomer.LastName != CustomerLastName ||
                    OriginalCustomer.PhoneNumber != CustomerPhoneNumber ||
                    OriginalCustomer.Email != (string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail);

                if (customerChanged)
                {
                    // DEBUG: Logga kunduppdatering
                    System.Diagnostics.Debug.WriteLine("SaveChanges: Customer changed, updating customer");

                    // VIKTIGT: Hämta en DETACHAD kopia för att undvika tracking-konflikter
                    var detachedCustomer = _dataLoaderService.GetCustomerNoTracking(OriginalCustomer.CustomerId);

                    if (detachedCustomer == null)
                    {
                        _messageService.ShowErrorMessage("Kunde inte ladda kunddata från databasen.");
                        return;
                    }

                    // Spara ursprunglig e-poststatus
                    bool hadEmailBefore = !string.IsNullOrWhiteSpace(detachedCustomer.Email);
                    bool hasEmailNow = !string.IsNullOrWhiteSpace(CustomerEmail);

                    // Uppdatera den DETACHADE kopian
                    detachedCustomer.FirstName = CustomerFirstName;
                    detachedCustomer.LastName = CustomerLastName;
                    detachedCustomer.PhoneNumber = CustomerPhoneNumber;
                    detachedCustomer.Email = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;
                    detachedCustomer.IsLoyaltyMember = hasEmailNow;

                    // DYNAMISK UPPDATERING AV LOJALITETSSTATUS
                    // Om kunden INTE hade e-post tidigare men har det nu ? Uppgradera till Bronze
                    if (!hadEmailBefore && hasEmailNow)
                    {
                        detachedCustomer.LoyaltyLevel = Customer.Loyalty.Bronze;
                    }
                    // Om kunden HAR e-post tidigare men tar bort den ? Sätt tillbaka till None
                    else if (hadEmailBefore && !hasEmailNow)
                    {
                        detachedCustomer.LoyaltyLevel = Customer.Loyalty.None;
                    }
                    // Om kunden redan hade e-post och fortfarande har det, behåll nuvarande nivå
                    // men säkerställ att nivån är giltig
                    else if (hadEmailBefore && hasEmailNow)
                    {
                        // Beräkna nivån dynamiskt baserat på poängen
                        detachedCustomer.LoyaltyLevel = detachedCustomer.CalculateLoyaltyLevel();
                    }

                    // Spara kundändringar med den DETACHADE kopian
                    _dataLoaderService.UpdateCustomer(detachedCustomer); // Använder LoggingHelper

                    // DEBUG: Logga efter kunduppdatering
                    System.Diagnostics.Debug.WriteLine("SaveChanges: Customer updated successfully");
                }

                // DEBUG: Logga innan bokningsuppdatering
                System.Diagnostics.Debug.WriteLine("SaveChanges: Preparing to update booking");

                // VIKTIGT: Hämta en DETACHAD kopia av bokningen för att undvika tracking-konflikter
                var detachedBooking = _dataLoaderService.GetBooking(OriginalBooking.BookingId);

                if (detachedBooking == null)
                {
                    _messageService.ShowErrorMessage("Kunde inte ladda bokningsdata från databasen.");
                    return;
                }

                // DEBUG: Logga detachedBooking info
                System.Diagnostics.Debug.WriteLine($"SaveChanges: Detached booking loaded - ID: {detachedBooking.BookingId}, TableId: {detachedBooking.TableId}");

                // För att undvika tracking-konflikter, nollställ navigation properties innan uppdatering
                detachedBooking.Customer = null;
                detachedBooking.Table = null;
                detachedBooking.Employee = null;
                detachedBooking.Orders = null;

                // Uppdatera den DETACHADE kopian av bokningen
                detachedBooking.Date = DateOnly.FromDateTime(SelectedDate);
                detachedBooking.TimeSlot = SelectedTimeSlot.TimeSlot;
                detachedBooking.TableId = SelectedTable.Table.TableId;
                detachedBooking.NumberOfGuests = NumberOfGuests;
                detachedBooking.SpecialRequests = string.IsNullOrWhiteSpace(SpecialRequests) ? null : SpecialRequests;

                // DEBUG: Logga uppdaterade värden
                System.Diagnostics.Debug.WriteLine($"SaveChanges: Updated booking - Date: {detachedBooking.Date}, TimeSlot: {detachedBooking.TimeSlot}, TableId: {detachedBooking.TableId}");

                // Spara bokningen via controller
                _dataLoaderService.UpdateBooking(detachedBooking); // Använder LoggingHelper

                // DEBUG: Logga efter bokningsuppdatering
                System.Diagnostics.Debug.WriteLine("SaveChanges: Booking updated successfully");

                // Ladda om bokningen med alla relationer för att säkerställa att navigation properties är korrekta
                detachedBooking = _dataLoaderService.GetBooking(detachedBooking.BookingId);

                // DEBUG: Logga efter reload
                System.Diagnostics.Debug.WriteLine("SaveChanges: Booking reloaded with relations");

                DialogResult = true;
                _messageService.ShowSuccessMessage("Bokningen har uppdaterats!");

                // Notifiera prenumeranter om uppdateringen via BookingService
                _bookingService.NotifyBookingUpdated(detachedBooking);

                // Stäng dialogen (måste hanteras av den anropande koden)
                Cancel();
            }
            catch (Exception ex)
            {
                // DEBUG: Logga exception
                System.Diagnostics.Debug.WriteLine($"SaveChanges: Exception occurred - {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"SaveChanges: StackTrace - {ex.StackTrace}");

                _messageService.ShowErrorMessage($"Ett fel uppstod vid uppdatering: {ex.Message}");
            }
        }

        /// <summary>
        /// Kommando för att avbryta ändringar
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            _navigationService.CloseCurrentWindow();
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
