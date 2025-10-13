using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för BookingPanel UserControl - hanterar bokningslogik
    /// </summary>
    public partial class BookingPanelViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly IBookingService _bookingService;
        private readonly MessageService _messageService;

        // Properties från WaiterWorkspaceViewModel som flyttas hit
        [ObservableProperty]
        private DateTime selectedDate = DateTime.Today;

        [ObservableProperty]
        private DateTime minDate = DateTime.Today;

        [ObservableProperty]
        private DateTime maxDate = DateTime.Today.AddMonths(3);

        [ObservableProperty]
        private int numberOfGuests = 2;

        [ObservableProperty]
        private TimeSlotViewModel? selectedTimeSlot;

        [ObservableProperty]
        private bool isLoadingTimeSlots = false;

        [ObservableProperty]
        private bool showBookingPanel = false;

        [ObservableProperty]
        private string customerFirstName = string.Empty;

        [ObservableProperty]
        private string customerLastName = string.Empty;

        [ObservableProperty]
        private string customerPhoneNumber = string.Empty;

        [ObservableProperty]
        private string customerEmail = string.Empty;

        [ObservableProperty]
        private string specialRequests = string.Empty;

        [ObservableProperty]
        private bool hasExistingCustomer = false;

        [ObservableProperty]
        private Customer? existingCustomer;

        [ObservableProperty]
        private Region? selectedRegion;

        [ObservableProperty]
        private Restaurant? selectedRestaurant;

        [ObservableProperty]
        private TableViewModel? selectedTable;

        public ObservableCollection<Region> AllRegions { get; } = new();
        public ObservableCollection<Restaurant> FilteredRestaurants { get; } = new();
        public ObservableCollection<TimeSlotViewModel> AvailableTimeSlots { get; } = new();

        public BookingPanelViewModel(DataLoaderService dataLoaderService, IBookingService bookingService, Restaurant restaurant)
        {
            _dataLoaderService = dataLoaderService;
            _bookingService = bookingService;
            _messageService = new MessageService();

            LoadAllRegions();
        }

        // Commands och metoder flyttas hit från WaiterWorkspaceViewModel

        [RelayCommand]
        private void SelectTimeSlot(TimeSlotViewModel? timeSlot)
        {
            if (timeSlot == null)
                return;

            // Om samma tidsslot väljs igen, avmarkera den
            if (timeSlot == SelectedTimeSlot)
            {
                timeSlot.Deselect();
                SelectedTimeSlot = null;
                ShowBookingPanel = false;
                return;
            }

            // Avmarkera alla tidsslots
            foreach (TimeSlotViewModel slot in AvailableTimeSlots)
            {
                slot.Deselect();
            }

            // Markera den valda
            timeSlot.Select();
            SelectedTimeSlot = timeSlot;

            // Dölj bokningspanelen om den är öppen
            ShowBookingPanel = false;
        }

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

            if (SelectedRestaurant == null)
            {
                _messageService.ShowErrorMessage("Välj en restaurang.");
                return;
            }

            if (SelectedTimeSlot == null)
            {
                _messageService.ShowErrorMessage("Välj en tidsslot.");
                return;
            }

            if (SelectedTable == null)
            {
                _messageService.ShowErrorMessage("Välj ett bord.");
                return;
            }

            try
            {
                int customerId;
                string? emailToUse = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;

                // Om kunden inte finns, skapa en ny
                if (ExistingCustomer == null)
                {
                    Customer newCustomer = _dataLoaderService._customerController.CreateCustomer(
                        CustomerFirstName,
                        CustomerLastName,
                        CustomerPhoneNumber,
                        emailToUse,
                        SelectedRestaurant.RestaurantId,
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

                string? specialRequestsToUse = string.IsNullOrWhiteSpace(SpecialRequests) ? null : SpecialRequests;

                Booking? booking = _dataLoaderService._bookingController.CreateBooking(
                    customerId,
                    SelectedRestaurant.RestaurantId,
                    bookingDate,
                    bookingTime,
                    NumberOfGuests,
                    specialRequestsToUse
                );

                if (booking == null)
                {
                    _messageService.ShowErrorMessage("Kunde inte skapa bokningen. Inget ledigt bord hittades.");
                    return;
                }

                // Notifiera genom IBookingService
                _bookingService.NotifyBookingCreated(booking);

                // Rensa formuläret
                ClearBookingForm();
                
                _messageService.ShowSuccessMessage("Bokning skapad!");
            }
            catch (ArgumentException ex)
            {
                _messageService.ShowErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Ett fel uppstod: {ex.Message}");
            }
        }

        [RelayCommand]
        private void CancelBooking()
        {
            ClearBookingForm();
        }

        private void ClearBookingForm()
        {
            CustomerFirstName = string.Empty;
            CustomerLastName = string.Empty;
            CustomerPhoneNumber = string.Empty;
            CustomerEmail = string.Empty;
            SpecialRequests = string.Empty;
            HasExistingCustomer = false;
            ExistingCustomer = null;
            ShowBookingPanel = false;
            SelectedTable = null;
            
            // Avmarkera tidsslot
            if (SelectedTimeSlot != null)
            {
                SelectedTimeSlot.Deselect();
                SelectedTimeSlot = null;
            }
        }

        private void LoadAllRegions()
        {
            try
            {
                IEnumerable<Region> regions = _dataLoaderService._regionController.GetAllRegions();
                
                AllRegions.Clear();
                foreach (Region region in regions)
                {
                    AllRegions.Add(region);
                    LoadRestaurantsForRegion(region.RegionId);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda regioner: {ex.Message}");
            }
        }

        private void LoadRestaurantsForRegion(int regionId)
        {
            try
            {
                IEnumerable<Restaurant> restaurants = _dataLoaderService._restaurantController.GetRestaurantsWithinRegion(regionId);
                
                FilteredRestaurants.Clear();
                foreach (var restaurant in restaurants)
                {
                    FilteredRestaurants.Add(restaurant);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Kunde inte ladda restauranger: {ex.Message}");
            }
        }

        private void LoadAvailableTimeSlots()
        {
            if (SelectedRestaurant == null)
                return;

            IsLoadingTimeSlots = true;
            AvailableTimeSlots.Clear();
            SelectedTimeSlot = null;

            try
            {
                DateOnly bookingDate = DateOnly.FromDateTime(SelectedDate);

                IEnumerable<TimeOnly> availableSlots = _dataLoaderService._bookingController
                    .GetAvailableTimeSlots(SelectedRestaurant.RestaurantId, bookingDate, NumberOfGuests);

                foreach (TimeOnly slot in availableSlots)
                {
                    TimeSlotViewModel slotViewModel = new TimeSlotViewModel(slot);
                    AvailableTimeSlots.Add(slotViewModel);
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

        public event Action<int>? RestaurantChanged;

        // Partial methods för property changes
        partial void OnCustomerPhoneNumberChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
                return;
            }

            Customer? customer = _dataLoaderService._customerController.FindCustomerByPhoneNumber(value);
            
            if (customer != null)
            {
                ExistingCustomer = customer;
                HasExistingCustomer = true;
                CustomerFirstName = customer.FirstName;
                CustomerLastName = customer.LastName;
                CustomerEmail = customer.Email ?? string.Empty;
            }
            else
            {
                HasExistingCustomer = false;
                ExistingCustomer = null;
            }
        }

        partial void OnSelectedDateChanged(DateTime value)
        {
            LoadAvailableTimeSlots();
        }

        partial void OnNumberOfGuestsChanged(int value)
        {
            LoadAvailableTimeSlots();
        }

        partial void OnSelectedRegionChanged(Region? value)
        {
            if (value != null)
            {
                LoadRestaurantsForRegion(value.RegionId);
            }
        }

        partial void OnSelectedRestaurantChanged(Restaurant? value)
        {
            if (value != null)
            {
                LoadAvailableTimeSlots();
                // Meddela att restaurang ändrats för att uppdatera bordskartan
                RestaurantChanged?.Invoke(value.RestaurantId);
            }
        }

        partial void OnSelectedTableChanged(TableViewModel? value)
        {
            if (value != null && SelectedTimeSlot != null)
            {
                ShowBookingPanel = true;
            }
        }

        private void SetDefaultRestaurant(Restaurant restaurant)
        {
            // Sätt region först för att ladda restauranger
            SelectedRegion = restaurant.Region;
            // SelectedRegion ändring triggar LoadRestaurantsForRegion, som fyller FilteredRestaurants

            // Hitta restaurangen i FilteredRestaurants (eftersom SelectedRegion har laddat rätt restauranger)
            Restaurant? foundRestaurant = null;
            foreach (var r in FilteredRestaurants)
            {
                if (r.RestaurantId == restaurant.RestaurantId)
                {
                    foundRestaurant = r;
                    break;
                }
            }

            if (foundRestaurant != null)
            {
                SelectedRestaurant = foundRestaurant;
                // Ladda tidsslots för standard restaurang
                LoadAvailableTimeSlots();
            }
        }
    }
}