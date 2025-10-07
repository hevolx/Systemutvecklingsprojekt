using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Windows;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för att skapa en ny bokning
    /// Följer MVVM-mönstret och Single Responsibility Principle
    /// Ansvarar endast för logiken kring att skapa bokningar
    /// </summary>
    public partial class CreateBookingViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly MessageService _messageService;
        private readonly int _restaurantId;

        #region "Private Fields"

        private string _customerFirstName = string.Empty;
        private string _customerLastName = string.Empty;
        private string _customerPhoneNumber = string.Empty;
        private string _customerEmail = string.Empty;
        private DateTime _selectedDate = DateTime.Today;
        private int _numberOfGuests = 2;
        private TimeSlotViewModel? _selectedTimeSlot;
        private bool _isLoadingTimeSlots = false;
        private bool _hasExistingCustomer = false;
        private Customer? _existingCustomer;

        #endregion

        #region "Properties"

        /// <summary>
        /// Kundens förnamn
        /// </summary>
        public string CustomerFirstName
        {
            get => _customerFirstName;
            set => SetProperty(ref _customerFirstName, value);
        }

        /// <summary>
        /// Kundens efternamn
        /// </summary>
        public string CustomerLastName
        {
            get => _customerLastName;
            set => SetProperty(ref _customerLastName, value);
        }

        /// <summary>
        /// Kundens telefonnummer
        /// </summary>
        public string CustomerPhoneNumber
        {
            get => _customerPhoneNumber;
            set
            {
                if (SetProperty(ref _customerPhoneNumber, value))
                {
                    // När telefonnumret ändras, försök hitta befintlig kund
                    HandlePhoneNumberChanged(value);
                }
            }
        }

        /// <summary>
        /// Kundens email
        /// </summary>
        public string CustomerEmail
        {
            get => _customerEmail;
            set => SetProperty(ref _customerEmail, value);
        }

        /// <summary>
        /// Valt datum för bokningen
        /// </summary>
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (SetProperty(ref _selectedDate, value))
                {
                    // När datumet ändras, ladda om tillgängliga tidsslots
                    LoadAvailableTimeSlots();
                }
            }
        }

        /// <summary>
        /// Antal gäster
        /// </summary>
        public int NumberOfGuests
        {
            get => _numberOfGuests;
            set
            {
                if (SetProperty(ref _numberOfGuests, value))
                {
                    // När antal gäster ändras, ladda om tillgängliga tidsslots
                    LoadAvailableTimeSlots();
                }
            }
        }

        /// <summary>
        /// Lista med tillgängliga tidsslots
        /// </summary>
        public ObservableCollection<TimeSlotViewModel> AvailableTimeSlots { get; } = new();

        /// <summary>
        /// Vald tidsslot
        /// </summary>
        public TimeSlotViewModel? SelectedTimeSlot
        {
            get => _selectedTimeSlot;
            set => SetProperty(ref _selectedTimeSlot, value);
        }

        /// <summary>
        /// Om tidsslots laddas
        /// </summary>
        public bool IsLoadingTimeSlots
        {
            get => _isLoadingTimeSlots;
            set => SetProperty(ref _isLoadingTimeSlots, value);
        }

        /// <summary>
        /// Om det finns befintlig kund
        /// </summary>
        public bool HasExistingCustomer
        {
            get => _hasExistingCustomer;
            set => SetProperty(ref _hasExistingCustomer, value);
        }

        #endregion

        /// <summary>
        /// Konstruktor
        /// </summary>
        public CreateBookingViewModel(int restaurantId)
        {
            _dataLoaderService = new DataLoaderService();
            _messageService = new MessageService();
            _restaurantId = restaurantId;

            // Ladda tillgängliga tidsslots för dagens datum
            LoadAvailableTimeSlots();
        }

        #region "Private Methods"

        /// <summary>
        /// Hanterar ändring av telefonnummer
        /// Försöker hitta befintlig kund
        /// </summary>
        private void HandlePhoneNumberChanged(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length < 10)
            {
                HasExistingCustomer = false;
                _existingCustomer = null;
                return;
            }

            // Försök hitta kunden
            Customer? customer = _dataLoaderService._customerController.FindCustomerByPhoneNumber(phoneNumber);
            
            if (customer != null)
            {
                _existingCustomer = customer;
                HasExistingCustomer = true;
                
                // Fyll i kundens information automatiskt
                CustomerFirstName = customer.FirstName;
                CustomerLastName = customer.LastName;
                CustomerEmail = customer.Email;
            }
            else
            {
                HasExistingCustomer = false;
                _existingCustomer = null;
            }
        }

        /// <summary>
        /// Laddar tillgängliga tidsslots för valt datum och antal gäster
        /// Följer Information Expert (GRASP) - frågar BookingController om lediga tider
        /// </summary>
        private void LoadAvailableTimeSlots()
        {
            IsLoadingTimeSlots = true;
            AvailableTimeSlots.Clear();
            SelectedTimeSlot = null;

            try
            {
                // Konvertera DateTime till DateOnly
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

                // Hämta tillgängliga tidsslots från controller
                IEnumerable<TimeOnly> availableSlots = _dataLoaderService._bookingController
                    .GetAvailableTimeSlots(_restaurantId, bookingDate, NumberOfGuests);

                // Skapa ViewModels för varje tidsslot
                foreach (TimeOnly slot in availableSlots)
                {
                    TimeSlotViewModel slotViewModel = new TimeSlotViewModel(slot);
                    AvailableTimeSlots.Add(slotViewModel);
                }

                // Om inga tidsslots är tillgängliga
                if (AvailableTimeSlots.Count == 0)
                {
                    _messageService.ShowErrorMessage(
                        $"Inga lediga tider för {NumberOfGuests} gäster den {bookingDate:yyyy-MM-dd}"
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
        /// Command för att välja en tidsslot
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
        /// Command för att skapa bokningen
        /// Följer Command pattern - inkapslar en åtgärd
        /// </summary>
        [RelayCommand]
        private void CreateBooking()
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

            if (SelectedTimeSlot == null)
            {
                _messageService.ShowErrorMessage("Välj en tidsslot.");
                return;
            }

            try
            {
                int customerId;

                // Om kunden inte finns, skapa en ny
                if (_existingCustomer == null)
                {
                    Customer newCustomer = _dataLoaderService._customerController.CreateCustomer(
                        CustomerFirstName,
                        CustomerLastName,
                        CustomerPhoneNumber,
                        CustomerEmail,
                        _restaurantId
                    );
                    customerId = newCustomer.CustomerId;
                }
                else
                {
                    customerId = _existingCustomer.CustomerId;
                }

                // Skapa bokningen
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);
                TimeOnly bookingTime = SelectedTimeSlot.TimeSlot;

                Booking? booking = _dataLoaderService._bookingController.CreateBooking(
                    customerId,
                    _restaurantId,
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
                    $"Bokning skapad för {CustomerFirstName} {CustomerLastName}\n" +
                    $"Datum: {bookingDate:yyyy-MM-dd}\n" +
                    $"Tid: {bookingTime:HH:mm}\n" +
                    $"Antal gäster: {NumberOfGuests}\n" +
                    $"Bord: {booking.Table?.TableNumber ?? 0}"
                );

                // Trigga en event för att uppdatera bordsvyn
                OnBookingCreated?.Invoke(this, EventArgs.Empty);

                // Stäng fönstret
                CloseWindow();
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
        /// Command för att avbryta och stänga fönstret
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            CloseWindow();
        }

        /// <summary>
        /// Stänger fönstret
        /// </summary>
        private void CloseWindow()
        {
            // Hitta och stäng fönstret
            Window? window = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this);

            if (window != null)
            {
                window.Close();
            }
        }

        #endregion
    }
}
