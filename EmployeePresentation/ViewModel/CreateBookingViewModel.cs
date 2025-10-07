using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för att skapa en ny bokning
    /// Foljer MVVM-monstret och Single Responsibility Principle
    /// Ansvarar endast for logiken kring att skapa bokningar
    /// </summary>
    public partial class CreateBookingViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly MessageService _messageService;
        private readonly int _defaultRestaurantId;

        #region "Observable Properties"
        /// <summary>
        /// Kundens förnamn
        /// </summary>
        [ObservableProperty]
        private string customerFirstName = string.Empty;

        /// <summary>
        /// Kundens efternamn
        /// </summary>
        [ObservableProperty]
        private string customerLastName = string.Empty;

        /// <summary>
        /// Kundens telefonnummer
        /// </summary>
        [ObservableProperty]
        private string customerPhoneNumber = string.Empty;

        /// <summary>
        /// Kundens email
        /// </summary>
        [ObservableProperty]
        private string customerEmail = string.Empty;

        /// <summary>
        /// Valt datum for bokningen
        /// </summary>
        [ObservableProperty]
        private DateTime selectedDate = DateTime.Today;

        /// <summary>
        /// Antal gäster
        /// </summary>
        [ObservableProperty]
        private int numberOfGuests = 2;

        /// <summary>
        /// Vald tidsslot
        /// </summary>
        [ObservableProperty]
        private TimeSlotViewModel? selectedTimeSlot;

        /// <summary>
        /// Om tidsslots laddas
        /// </summary>
        [ObservableProperty]
        private bool isLoadingTimeSlots = false;

        /// <summary>
        /// Om det finns befintlig kund
        /// </summary>
        [ObservableProperty]
        private bool hasExistingCustomer = false;

        /// <summary>
        /// Befintlig kund (om den hittades)
        /// </summary>
        [ObservableProperty]
        private Customer? existingCustomer;

        [ObservableProperty]
        private Restaurant selectedRestaurant;
        #endregion

        #region "Collections"
        /// <summary>
        /// Lista med tillgangliga tidsslots
        /// </summary>
        public ObservableCollection<TimeSlotViewModel> AvailableTimeSlots { get; } = new();

        #endregion

        /// <summary>
        /// Konstruktor
        /// </summary>
        public CreateBookingViewModel(int defaultRestaurantId)
        {
            _dataLoaderService = new DataLoaderService();
            _messageService = new MessageService();
            _defaultRestaurantId = defaultRestaurantId;
        }

        #region "Partial Methods - Property Changed"

        /// <summary>
        /// När telefonnumret ändras, försök hitta befintlig kund
        /// </summary>
        partial void OnCustomerPhoneNumberChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
                return;
            }

            // Försök hitta kunden
            Customer? customer = _dataLoaderService._customerController.FindCustomerByPhoneNumber(value);
            
            if (customer != null)
            {
                ExistingCustomer = customer;
                HasExistingCustomer = true;
                
                // Fyll i kundens information automatiskt
                CustomerFirstName = customer.FirstName;
                CustomerLastName = customer.LastName;
                CustomerEmail = customer.Email;
            }
            else
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
            }
        }

        /// <summary>
        /// När datum ändras, ladda om tillgängliga tidsslots
        /// </summary>
        partial void OnSelectedDateChanged(DateTime value)
        {
            LoadAvailableTimeSlots();
        }

        /// <summary>
        /// När antal gäster ändras, ladda om tillgängliga tidsslots
        /// </summary>
        partial void OnNumberOfGuestsChanged(int value)
        {
            LoadAvailableTimeSlots();
        }
        #endregion

        #region "Private Methods"
        /// <summary>
        /// Laddar tillgängliga tidsslots for valt datum och antal gäster
        /// Följer Information Expert (GRASP) - frågar BookingController om lediga tider
        /// </summary>
        private void LoadAvailableTimeSlots()
        {
            IsLoadingTimeSlots = true;
            AvailableTimeSlots.Clear();
            SelectedTimeSlot = null;

            // Kontrollera att en restaurang är vald
            if (SelectedRestaurant == null)
            {
                IsLoadingTimeSlots = false;
                return;
            }

            try
            {
                // Konvertera DateTime till DateOnly
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

                // Hamta tillgangliga tidsslots fran controller
                IEnumerable<TimeOnly> availableSlots = _dataLoaderService._bookingController
                    .GetAvailableTimeSlots(SelectedRestaurant.RestaurantId, bookingDate, NumberOfGuests);

                // Skapa ViewModels for varje tidsslot
                foreach (TimeOnly slot in availableSlots)
                {
                    TimeSlotViewModel slotViewModel = new TimeSlotViewModel(slot);
                    AvailableTimeSlots.Add(slotViewModel);
                }

                // Om inga tidsslots ar tillgangliga
                if (AvailableTimeSlots.Count == 0)
                {
                    _messageService.ShowErrorMessage(
                        $"Inga lediga tider for {NumberOfGuests} gaster den {bookingDate:yyyy-MM-dd} pa {SelectedRestaurant.Name}"
                    );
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

        #endregion

        #region "Commands"

        /// <summary>
        /// Command for att välja en tidsslot
        /// </summary>
        [RelayCommand]
        private void SelectTimeSlot(TimeSlotViewModel? timeSlot)
        {
            if (timeSlot == null)
                return;

            // Avmarkera alla tidsslots
            foreach (TimeSlotViewModel slot in AvailableTimeSlots)
            {
                slot.Deselect();
            }

            // Markera den valda
            timeSlot.Select();
            SelectedTimeSlot = timeSlot;
        }

        /// <summary>
        /// Command for att skapa bokningen
        /// Fäljer Command pattern - inkapslar en åtgard
        /// </summary>
        [RelayCommand]
        private void CreateBooking()
        {
            // Validering
            if (string.IsNullOrWhiteSpace(CustomerPhoneNumber))
            {
                _messageService.ShowErrorMessage("Telefonnummer maste anges.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CustomerFirstName))
            {
                _messageService.ShowErrorMessage("Fornamn maste anges.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CustomerLastName))
            {
                _messageService.ShowErrorMessage("Efternamn maste anges.");
                return;
            }

            if (NumberOfGuests <= 0)
            {
                _messageService.ShowErrorMessage("Antal gaster maste vara minst 1.");
                return;
            }

            if (SelectedRestaurant == null)
            {
                _messageService.ShowErrorMessage("Valj en restaurang.");
                return;
            }

            if (SelectedTimeSlot == null)
            {
                _messageService.ShowErrorMessage("Valj en tidsslot.");
                return;
            }

            try
            {
                int customerId;

                // Om kunden inte finns, skapa en ny
                if (ExistingCustomer == null)
                {
                    Customer newCustomer = _dataLoaderService._customerController.CreateCustomer(
                        CustomerFirstName,
                        CustomerLastName,
                        CustomerPhoneNumber,
                        CustomerEmail,
                        SelectedRestaurant.RestaurantId
                    );
                    customerId = newCustomer.CustomerId;
                }
                else
                {
                    customerId = ExistingCustomer.CustomerId;
                }

                // Skapa bokningen
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
                TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;

                Booking? booking = _dataLoaderService._bookingController.CreateBooking(
                    customerId,
                    SelectedRestaurant.RestaurantId,
                    bookingDate,
                    bookingTime,
                    NumberOfGuests
                );

                if (booking == null)
                {
                    _messageService.ShowErrorMessage("Kunde inte skapa bokningen. Inget ledigt bord hittades.");
                    return;
                }

                // Framgång!
                _messageService.ShowSuccessMessage(
                    $"Bokning skapad for {CustomerFirstName} {CustomerLastName}\n" +
                    $"Restaurang: {SelectedRestaurant.Name}\n" +
                    $"Datum: {bookingDate:yyyy-MM-dd}\n" +
                    $"Tid: {bookingTime:HH:mm}\n" +

                    $"Antal gäster: {NumberOfGuests}\n" +
                    $"Bord: {booking.Table?.TableNumber ?? 0}"
                );

                // Trigga en event för att uppdatera bordsvyn
                OnBookingCreated?.Invoke(this, EventArgs.Empty);

                // Stäng fönstret via NavigationService
                NavigationService.CloseWindow(this);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Ett fel uppstod: {ex.Message}");
            }
        }

        /// <summary>
        /// Event som triggas när en bokning har skapats
        /// </summary>
        public event EventHandler? OnBookingCreated;

        /// <summary>
        /// Command for att avbryta och stänga fönstret
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            // Stäng fönstret via NavigationService
            NavigationService.CloseWindow(this);
        }
        #endregion
    }
}
