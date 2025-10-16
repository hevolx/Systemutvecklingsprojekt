using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Businesslayer.Controller;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för nota-dialogen som visar alla beställningar och totalsumman
    /// </summary>
    public partial class ReceiptDialogViewModel : ObservableObject
    {
        private readonly Table _table;
        private readonly Booking _booking;
        private readonly CustomerController _customerController;

        [ObservableProperty]
        private decimal totalAmount;

        [ObservableProperty]
        private string paymentMethod = "Kort"; // Standard: Betala med kort

        [ObservableProperty]
        private string emailAddress = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool hasError = false;

        [ObservableProperty]
        private bool? dialogResult;

        [ObservableProperty]
        private Customer? foundCustomer;

        public ReceiptDialogViewModel(Table table, Booking booking, CustomerController customerController)
        {
            _table = table;
            _booking = booking;
            _customerController = customerController;
            LoadOrderItems();
            
            // Förfyll e-postadress om kunden har en
            if (!string.IsNullOrWhiteSpace(_booking.Customer?.Email))
            {
                EmailAddress = _booking.Customer.Email;
                LookupCustomerByEmail(_booking.Customer.Email);
            }
        }

        public ObservableCollection<OrderItemViewModel> OrderItems { get; } = new();

        public string TableInfo => $"Bord {_table.TableNumber}";
        public string CustomerName => _booking.Customer?.FullName ?? "Okänd kund";
        public string GuestCount => $"{_booking.NumberOfGuests} {(_booking.NumberOfGuests == 1 ? "gäst" : "gäster")}";
        public string TotalAmountText => $"Total: {TotalAmount:F2} kr";

        /// <summary>
        /// Beräknar antalet lojalitetspoäng baserat på bokningstyp och maträtter
        /// Lunch: 10 poäng per maträtt
        /// Middag: 15 poäng per maträtt
        /// Takeaway: 0 poäng (inte implementerat än)
        /// </summary>
        public int CalculatedLoyaltyPoints
        {
            get
            {
                // Räkna antal maträtter (exkludera alla typer av drycker)
                int foodItemCount = OrderItems
                    .Where(oi => oi.Category != MenuItem.MenuItemCategory.Dryck && 
                                 oi.Category != MenuItem.MenuItemCategory.Alkoholdryck)
                    .Sum(oi => oi.Quantity);

                // Bestäm poäng per maträtt baserat på bokningstyp
                int pointsPerItem = _booking.Type switch
                {
                    Booking.BookingType.Lunch => 10,
                    Booking.BookingType.Dinner => 15,
                    Booking.BookingType.Takeaway => 0, // Inte implementerat än
                    _ => 0
                };

                return foodItemCount * pointsPerItem;
            }
        }

        /// <summary>
        /// Text som visar beräknade poäng baserat på beställning
        /// </summary>
        public string LoyaltyPointsEarnedText
        {
            get
            {
                int points = CalculatedLoyaltyPoints;
                if (points == 0)
                    return string.Empty;

                string bookingType = _booking.Type switch
                {
                    Booking.BookingType.Lunch => "lunch",
                    Booking.BookingType.Dinner => "middag",
                    _ => ""
                };

                return $"Tjänar {points} poäng från denna {bookingType}!";
            }
        }

        /// <summary>
        /// Kontrollerar om kunden är lojalitetsmedlem (baserat på e-postadressen)
        /// </summary>
        public bool IsLoyaltyMember => FoundCustomer?.IsLoyaltyMember ?? false;

        /// <summary>
        /// Kundens nuvarande lojalitetspoäng (från e-postadressen, inte bokningen)
        /// </summary>
        public int CustomerLoyaltyPoints => FoundCustomer != null ? (int)FoundCustomer.LoyaltyLevel : 0;

        /// <summary>
        /// Text som visar kundens poäng
        /// </summary>
        public string LoyaltyPointsInfo => $"Tillgängliga poäng: {CustomerLoyaltyPoints}";

        /// <summary>
        /// Kontrollerar om kunden har tillräckligt med poäng för att betala (100 poäng krävs)
        /// </summary>
        public bool HasEnoughPoints => CustomerLoyaltyPoints >= 100;

        /// <summary>
        /// Meddelande om otillräckliga poäng
        /// </summary>
        public string InsufficientPointsMessage => HasEnoughPoints ? string.Empty : "Minst 100 poäng krävs för att betala med poäng";

        /// <summary>
        /// Betalningsmetod är "Poäng"
        /// </summary>
        public bool IsPayingWithPoints => PaymentMethod == "Poäng";

        /// <summary>
        /// Betalningsmetod är "Kort"
        /// </summary>
        public bool IsPayingWithCard => PaymentMethod == "Kort";

        /// <summary>
        /// Visar e-postfält för poäng-betalning
        /// </summary>
        public bool ShowEmailFieldForPoints => IsPayingWithPoints;

        /// <summary>
        /// Visar e-postfält för kort-betalning
        /// </summary>
        public bool ShowEmailFieldForCard => IsPayingWithCard;

        /// <summary>
        /// Laddar alla orderitems från bordets obetalda orders för denna specifika bokning
        /// </summary>
        private void LoadOrderItems()
        {
            OrderItems.Clear();
            
            if (_table.Orders == null)
                return;

            // Filtrera endast på orders som tillhör denna bokning
            var unpaidOrders = _table.Orders
                .Where(o => !o.IsPaid && o.BookingId == _booking.BookingId);
            
            var allOrderItems = unpaidOrders.SelectMany(o => o.OrderItems);

            foreach (var orderItem in allOrderItems)
            {
                OrderItems.Add(new OrderItemViewModel(orderItem));
            }

            TotalAmount = unpaidOrders.Sum(o => o.TotalAmount);
            OnPropertyChanged(nameof(TotalAmountText));
        }

        /// <summary>
        /// Söker efter kund baserat på e-postadress och uppdaterar poäng
        /// </summary>
        private void LookupCustomerByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                FoundCustomer = null;
                UpdateLoyaltyDisplay();
                return;
            }

            // Sök i databasen efter kund med denna e-post
            FoundCustomer = _customerController.FindCustomerByEmail(email);
            UpdateLoyaltyDisplay();
        }

        /// <summary>
        /// Uppdaterar alla lojalitetsrelaterade properties
        /// </summary>
        private void UpdateLoyaltyDisplay()
        {
            OnPropertyChanged(nameof(IsLoyaltyMember));
            OnPropertyChanged(nameof(CustomerLoyaltyPoints));
            OnPropertyChanged(nameof(LoyaltyPointsInfo));
            OnPropertyChanged(nameof(HasEnoughPoints));
            OnPropertyChanged(nameof(InsufficientPointsMessage));
            OnPropertyChanged(nameof(CalculatedLoyaltyPoints));
            OnPropertyChanged(nameof(LoyaltyPointsEarnedText));
        }

        /// <summary>
        /// Anropas när EmailAddress ändras
        /// </summary>
        partial void OnEmailAddressChanged(string value)
        {
            // Sök automatiskt efter kund när e-postadressen ändras
            LookupCustomerByEmail(value);
        }

        /// <summary>
        /// Välj betalningsmetod: Poäng
        /// </summary>
        [RelayCommand]
        private void SelectPaymentPoints()
        {
            PaymentMethod = "Poäng";
            ClearError();
            OnPropertyChanged(nameof(IsPayingWithPoints));
            OnPropertyChanged(nameof(IsPayingWithCard));
            OnPropertyChanged(nameof(ShowEmailFieldForPoints));
            OnPropertyChanged(nameof(ShowEmailFieldForCard));
        }

        /// <summary>
        /// Välj betalningsmetod: Kort
        /// </summary>
        [RelayCommand]
        private void SelectPaymentCard()
        {
            PaymentMethod = "Kort";
            ClearError();
            OnPropertyChanged(nameof(IsPayingWithPoints));
            OnPropertyChanged(nameof(IsPayingWithCard));
            OnPropertyChanged(nameof(ShowEmailFieldForPoints));
            OnPropertyChanged(nameof(ShowEmailFieldForCard));
        }

        /// <summary>
        /// Validerar betalning innan bekräftelse
        /// </summary>
        private bool ValidatePayment()
        {
            ClearError();

            // Validering för poäng-betalning
            if (IsPayingWithPoints)
            {
                // Kontrollera att e-postadress är ifylld
                if (string.IsNullOrWhiteSpace(EmailAddress))
                {
                    SetError("E-postadress måste anges för att betala med poäng");
                    return false;
                }

                // Kontrollera att e-postadressen är giltig (enkel validering)
                if (!EmailAddress.Contains("@") || !EmailAddress.Contains("."))
                {
                    SetError("Ogiltig e-postadress");
                    return false;
                }

                // Kontrollera att kunden finns i systemet
                if (FoundCustomer == null)
                {
                    SetError("Ingen kund hittades med denna e-postadress");
                    return false;
                }

                // Kontrollera att kunden har tillräckligt med poäng
                if (!HasEnoughPoints)
                {
                    SetError("Kunden har inte tillräckligt med poäng (minst 100 poäng krävs)");
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Bekräfta och stäng dialogen
        /// </summary>
        [RelayCommand]
        private void Confirm()
        {
            if (ValidatePayment())
            {
                DialogResult = true;
            }
        }

        /// <summary>
        /// Avbryt och stäng dialogen
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            DialogResult = false;
        }

        private void SetError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }

        private void ClearError()
        {
            ErrorMessage = string.Empty;
            HasError = false;
        }
    }
}
