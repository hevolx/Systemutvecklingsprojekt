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
        private decimal tipPercentage = 0; // Vald dricks i procent

        [ObservableProperty]
        private decimal tipAmount = 0; // Beräknat dricks-belopp

        [ObservableProperty]
        private decimal orderSubtotal = 0; // Ursprungligt belopp (utan dricks)

        [ObservableProperty]
        private string paymentMethod = "Kort"; // Standard: Betala med kort

        [ObservableProperty]
        private string emailAddress = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool hasError = false;

        [ObservableProperty]
        private bool isSuccessMessage = false;

        [ObservableProperty]
        private bool? dialogResult;

        [ObservableProperty]
        private Customer? foundCustomer;

        // Registreringsformulär
        [ObservableProperty]
        private bool showRegistrationForm = false;

        [ObservableProperty]
        private string registrationFirstName = string.Empty;

        [ObservableProperty]
        private string registrationLastName = string.Empty;

        [ObservableProperty]
        private string registrationPhoneNumber = string.Empty;

        [ObservableProperty]
        private string registrationEmail = string.Empty;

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

        public string TableInfo => _booking.Type == Booking.BookingType.Takeaway 
            ? "Takeaway" 
            : $"Bord {_table?.TableNumber ?? 0}";
        public string CustomerName => _booking.Customer?.FullName ?? "Okänd kund";
        public string GuestCount => $"{_booking.NumberOfGuests} {(_booking.NumberOfGuests == 1 ? "gäst" : "gäster")}";
        public string TotalAmountText => $"Total: {TotalAmount:F2} kr";
        public string OrderSubtotalText => $"Delsumma: {orderSubtotal:F2} kr";
        public string TipAmountText => tipAmount > 0 ? $"Dricks ({tipPercentage}%): {tipAmount:F2} kr" : string.Empty;
        public bool HasTip => tipAmount > 0;
        public string DeliveryMethod => _booking.Delivery?.ToString() ?? "Ej valt";

        public bool IsTakeawayBooking => _booking.Type == Booking.BookingType.Takeaway;
        public bool ShowGuestCount => _booking.Type != Booking.BookingType.Takeaway;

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
                    Booking.BookingType.Takeaway => 10, // Takeaway ger 10 poäng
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
                    Booking.BookingType.Takeaway => "takeaway",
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
        /// Visar e-postfält för kort-betalning (döljs när registreringsformuläret visas)
        /// </summary>
        public bool ShowEmailFieldForCard => IsPayingWithCard && !ShowRegistrationForm;

        /// <summary>
        /// Kontrollerar om kunden är registrerad (har telefonnummer, namn och efternamn)
        /// </summary>
        public bool IsCustomerRegistered => FoundCustomer != null &&
                                            !string.IsNullOrWhiteSpace(FoundCustomer.PhoneNumber) &&
                                            !string.IsNullOrWhiteSpace(FoundCustomer.FirstName) &&
                                            !string.IsNullOrWhiteSpace(FoundCustomer.LastName);

        /// <summary>
        /// Meddelande om oregistrerad kund
        /// </summary>
        public string UnregisteredCustomerMessage => FoundCustomer != null && !IsCustomerRegistered
            ? "Kunden måste vara registrerad för att samla poäng"
            : string.Empty;

        /// <summary>
        /// Visar "Registrera kund"-knapp
        /// </summary>
        public bool ShowRegisterButton => !string.IsNullOrWhiteSpace(EmailAddress) &&
                                          EmailAddress.Contains("@") &&
                                          !IsCustomerRegistered &&
                                          !ShowRegistrationForm &&
                                          IsPayingWithCard;

        /// <summary>
        /// Laddar alla orderitems från bordets obetalda orders för denna specifika bokning
        /// För Takeaway-bokningar hämtas orders från bokningen istället för bordet
        /// </summary>
        private void LoadOrderItems()
        {
            OrderItems.Clear();
            
            IEnumerable<Order> unpaidOrders;

            // För Takeaway: hämta orders från bokningen
            if (_booking.Type == Booking.BookingType.Takeaway)
            {
                unpaidOrders = _booking.Orders?
                    .Where(o => !o.IsPaid && o.BookingId == _booking.BookingId) 
                    ?? Enumerable.Empty<Order>();
            }
            // För vanliga bokningar: hämta från bordet
            else
            {
                if (_table.Orders == null)
                    return;

                unpaidOrders = _table.Orders
                    .Where(o => !o.IsPaid && o.BookingId == _booking.BookingId);
            }
            
            var allOrderItems = unpaidOrders.SelectMany(o => o.OrderItems);

            foreach (var orderItem in allOrderItems)
            {
                OrderItems.Add(new OrderItemViewModel(orderItem));
            }

            orderSubtotal = unpaidOrders.Sum(o => o.TotalAmount);
            TotalAmount = orderSubtotal; // Initialt utan dricks
            OnPropertyChanged(nameof(TotalAmountText));
            OnPropertyChanged(nameof(OrderSubtotalText));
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
            OnPropertyChanged(nameof(IsCustomerRegistered));
            OnPropertyChanged(nameof(UnregisteredCustomerMessage));
            OnPropertyChanged(nameof(ShowRegisterButton));
            OnPropertyChanged(nameof(ShowEmailFieldForCard));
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
            OnPropertyChanged(nameof(ShowRegisterButton));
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
            OnPropertyChanged(nameof(ShowRegisterButton));
        }

        /// <summary>
        /// Väljer dricks i procent och beräknar totalsumma
        /// </summary>
        [RelayCommand]
        private void SelectTipPercentage(string percentage)
        {
            if (decimal.TryParse(percentage, out decimal tipPercent))
            {
                tipPercentage = tipPercent;
                CalculateTotalWithTip();
            }
        }

        /// <summary>
        /// Tar bort dricks
        /// </summary>
        [RelayCommand]
        private void SelectNoTip()
        {
            tipPercentage = 0;
            CalculateTotalWithTip();
        }

        /// <summary>
        /// Beräknar totalsumman inklusive dricks
        /// </summary>
        private void CalculateTotalWithTip()
        {
            tipAmount = orderSubtotal * (tipPercentage / 100);
            TotalAmount = orderSubtotal + tipAmount;
            
            OnPropertyChanged(nameof(TipAmountText));
            OnPropertyChanged(nameof(TotalAmountText));
            OnPropertyChanged(nameof(HasTip));
        }

        /// <summary>
        /// Öppnar registreringsformuläret
        /// </summary>
        [RelayCommand]
        private void ShowRegistrationFormCommand()
        {
            ShowRegistrationForm = true;
            RegistrationEmail = EmailAddress;
            ClearError();
            OnPropertyChanged(nameof(ShowEmailFieldForCard));
        }

        /// <summary>
        /// Avbryter registrering och stänger formuläret
        /// </summary>
        [RelayCommand]
        private void CancelRegistration()
        {
            ShowRegistrationForm = false;
            ClearRegistrationFields();
            ClearError();
            OnPropertyChanged(nameof(ShowEmailFieldForCard));
            OnPropertyChanged(nameof(ShowRegisterButton));
        }

        /// <summary>
        /// Registrerar en ny kund (följer Single Responsibility - delegerar till CustomerController)
        /// </summary>
        [RelayCommand]
        private void RegisterCustomer()
        {
            ClearError();

            // Validering
            if (string.IsNullOrWhiteSpace(RegistrationFirstName))
            {
                SetError("Förnamn måste anges");
                return;
            }

            if (string.IsNullOrWhiteSpace(RegistrationLastName))
            {
                SetError("Efternamn måste anges");
                return;
            }

            if (string.IsNullOrWhiteSpace(RegistrationPhoneNumber))
            {
                SetError("Telefonnummer måste anges");
                return;
            }

            if (RegistrationPhoneNumber.Length < 10)
            {
                SetError("Telefonnummer måste vara minst 10 siffror");
                return;
            }

            if (string.IsNullOrWhiteSpace(RegistrationEmail) || !RegistrationEmail.Contains("@"))
            {
                SetError("Giltig e-postadress måste anges");
                return;
            }

            // Validera e-postformat
            if (!IsValidEmail(RegistrationEmail))
            {
                SetError("Ogiltig e-postadress (t.ex. namn@example.com)");
                return;
            }

            // Kontrollera om kund med telefonnummer redan finns
            var existingCustomer = _customerController.FindCustomerByPhoneNumber(RegistrationPhoneNumber);
            if (existingCustomer != null)
            {
                SetError("En kund med detta telefonnummer finns redan");
                return;
            }

            // Kontrollera om kund med e-post redan finns
            var existingEmailCustomer = _customerController.FindCustomerByEmail(RegistrationEmail);
            if (existingEmailCustomer != null)
            {
                SetError("En kund med denna e-postadress finns redan");
                return;
            }

            try
            {
                System.Diagnostics.Debug.WriteLine("=== REGISTER CUSTOMER START ===");
                System.Diagnostics.Debug.WriteLine($"FirstName: '{RegistrationFirstName}'");
                System.Diagnostics.Debug.WriteLine($"LastName: '{RegistrationLastName}'");
                System.Diagnostics.Debug.WriteLine($"PhoneNumber: '{RegistrationPhoneNumber}'");
                System.Diagnostics.Debug.WriteLine($"Email: '{RegistrationEmail}'");
                
                // Skapa ny kund (Information Expert - CustomerController vet hur man skapar kunder)
                var newCustomer = new Customer
                {
                    FirstName = RegistrationFirstName.Trim(),
                    LastName = RegistrationLastName.Trim(),
                    PhoneNumber = RegistrationPhoneNumber.Trim(),
                    Email = RegistrationEmail.Trim(),
                    RestaurantId = _booking.RestaurantId,
                    LoyaltyLevel = Customer.Loyalty.Bronze,
                    IsLoyaltyMember = true
                };

                System.Diagnostics.Debug.WriteLine("Calling CreateCustomer...");
                _customerController.CreateCustomer(newCustomer, EmployeePresentation.Helpers.LoggingHelper.GetCurrentEmployeeId());
                System.Diagnostics.Debug.WriteLine($"Customer created - CustomerId: {newCustomer.CustomerId}");

                // Skapa en NY CustomerController-instans för att säkerställa fresh data från DB
                var freshController = new CustomerController();
                
                System.Diagnostics.Debug.WriteLine("Looking up customer by email...");
                // Hämta kunden från databasen med den nya controllern
                FoundCustomer = freshController.FindCustomerByEmail(RegistrationEmail);
                System.Diagnostics.Debug.WriteLine($"After FindCustomerByEmail: {(FoundCustomer == null ? "NULL" : $"Found - {FoundCustomer.FullName}")}");
                
                // Om kunden inte hittades via e-post, prova telefonnummer
                if (FoundCustomer == null)
                {
                    System.Diagnostics.Debug.WriteLine("Trying FindCustomerByPhoneNumber...");
                    FoundCustomer = freshController.FindCustomerByPhoneNumber(RegistrationPhoneNumber);
                    System.Diagnostics.Debug.WriteLine($"After FindCustomerByPhoneNumber: {(FoundCustomer == null ? "NULL" : $"Found - {FoundCustomer.FullName}")}");
                }

                // Fallback: Använd den nyskapade kunden om databas-sökning misslyckas
                if (FoundCustomer == null)
                {
                    System.Diagnostics.Debug.WriteLine("WARNING: Could not find customer in DB, using newCustomer instance");
                    FoundCustomer = newCustomer;
                }

                System.Diagnostics.Debug.WriteLine($"Final FoundCustomer:");
                System.Diagnostics.Debug.WriteLine($"  - CustomerId: {FoundCustomer.CustomerId}");
                System.Diagnostics.Debug.WriteLine($"  - Email: {FoundCustomer.Email}");
                System.Diagnostics.Debug.WriteLine($"  - Phone: {FoundCustomer.PhoneNumber}");
                System.Diagnostics.Debug.WriteLine($"  - FirstName: {FoundCustomer.FirstName}");
                System.Diagnostics.Debug.WriteLine($"  - LastName: {FoundCustomer.LastName}");
                System.Diagnostics.Debug.WriteLine($"  - IsLoyaltyMember: {FoundCustomer.IsLoyaltyMember}");

                // Sätt e-postadressen
                EmailAddress = RegistrationEmail;
                
                // Stäng formuläret
                ShowRegistrationForm = false;
                ClearRegistrationFields();
                
                // Uppdatera alla displays
                UpdateLoyaltyDisplay();
                
                System.Diagnostics.Debug.WriteLine($"After UpdateLoyaltyDisplay - IsCustomerRegistered: {IsCustomerRegistered}");
                
                // Visa bekräftelse (grönt meddelande)
                SetSuccessMessage("Kund registrerad! 10 poang kommer att laggas till vid betalning.");
                
                System.Diagnostics.Debug.WriteLine("=== REGISTER CUSTOMER END - SUCCESS ===");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== REGISTER CUSTOMER ERROR ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                SetError($"Kunde inte registrera kund: {ex.Message}");
            }
        }

        /// <summary>
        /// Rensar registreringsformulär
        /// </summary>
        private void ClearRegistrationFields()
        {
            RegistrationFirstName = string.Empty;
            RegistrationLastName = string.Empty;
            RegistrationPhoneNumber = string.Empty;
            RegistrationEmail = string.Empty;
        }

        /// <summary>
        /// Validerar att e-postadressen är giltig
        /// </summary>
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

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
        /// Validerar betalning innan bekräftelse
        /// </summary>
        private bool ValidatePayment()
        {
            // Rensa ALLA tidigare fel först
            ClearError();

            System.Diagnostics.Debug.WriteLine($"=== VALIDATE PAYMENT ===");
            System.Diagnostics.Debug.WriteLine($"IsPayingWithPoints: {IsPayingWithPoints}");
            System.Diagnostics.Debug.WriteLine($"IsPayingWithCard: {IsPayingWithCard}");
            System.Diagnostics.Debug.WriteLine($"EmailAddress: '{EmailAddress}'");

            // Validering för poäng-betalning
            if (IsPayingWithPoints)
            {
                System.Diagnostics.Debug.WriteLine("Validating POINTS payment...");
                
                // Kontrollera att e-postadress är ifylld
                if (string.IsNullOrWhiteSpace(EmailAddress))
                {
                    SetError("E-postadress måste anges för att betala med poäng");
                    return false;
                }

                // Kontrollera att e-postadressen är giltig
                if (!IsValidEmail(EmailAddress))
                {
                    SetError("Ogiltig e-postadress (t.ex. namn@example.com)");
                    return false;
                }

                // Kontrollera att kunden finns i systemet
                if (FoundCustomer == null)
                {
                    SetError("Ingen kund hittades med denna e-postadress");
                    return false;
                }

                // Kontrollera att kunden är registrerad
                if (!IsCustomerRegistered)
                {
                    SetError("Kunden måste vara registrerad för att betala med poäng");
                    return false;
                }

                // Kontrollera att kunden har tillräckligt med poäng
                if (!HasEnoughPoints)
                {
                    SetError("Kunden har inte tillräckligt med poäng (minst 100 poäng krävs)");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine("Points payment validation PASSED");
                ClearError(); // Rensa eventuella gamla fel
            }

            // Validering för kort-betalning med poängsamling
            if (IsPayingWithCard)
            {
                System.Diagnostics.Debug.WriteLine("Validating CARD payment...");
                
                // Om ingen e-postadress angetts, tillåt betalning utan poäng
                if (string.IsNullOrWhiteSpace(EmailAddress))
                {
                    System.Diagnostics.Debug.WriteLine("No email provided - payment allowed without points");
                    ClearError(); // Rensa eventuella gamla fel
                    return true;
                }

                // Kontrollera att e-postadressen är giltig
                if (!IsValidEmail(EmailAddress))
                {
                    SetError("Ogiltig e-postadress (t.ex. namn@example.com)");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"FoundCustomer before lookup: {(FoundCustomer == null ? "NULL" : "EXISTS")}");

                // Om ingen kund hittades med e-posten, försök söka igen i databasen
                // Detta hjälper om kunden just registrerades
                if (FoundCustomer == null)
                {
                    System.Diagnostics.Debug.WriteLine("FoundCustomer is NULL - looking up again...");
                    LookupCustomerByEmail(EmailAddress);
                    System.Diagnostics.Debug.WriteLine($"After lookup: {(FoundCustomer == null ? "STILL NULL" : "NOW FOUND")}");
                }

                // Om kunden FORTFARANDE inte hittades, BLOCKERA betalningen
                if (FoundCustomer == null)
                {
                    SetError("Ingen kund med denna e-postadress finns registrerad. Vänligen registrera kunden först för att samla poäng.");
                    return false;
                }

                // Om kunden hittades, kontrollera att den är registrerad
                System.Diagnostics.Debug.WriteLine($"Customer found - IsCustomerRegistered: {IsCustomerRegistered}");
                
                if (!IsCustomerRegistered)
                {
                    SetError("Endast registrerade kunder kan samla poäng. Vänligen registrera kunden först.");
                    return false;
                }
                
                System.Diagnostics.Debug.WriteLine("Customer is registered - validation PASSED");
                ClearError(); // Rensa eventuella gamla fel
            }

            System.Diagnostics.Debug.WriteLine("=== VALIDATION COMPLETE - PASSED ===");
            return true;
        }

        /// <summary>
        /// Bekräfta och stäng dialogen
        /// </summary>
        [RelayCommand]
        private void Confirm()
        {
            try
            {
                // Rensa eventuella success-meddelanden från tidigare åtgärder (t.ex. registrering)
                ClearError();

                // Debug: Logga aktuell status
                System.Diagnostics.Debug.WriteLine($"=== CONFIRM CLICKED ===");
                System.Diagnostics.Debug.WriteLine($"PaymentMethod: {PaymentMethod}");
                System.Diagnostics.Debug.WriteLine($"EmailAddress: {EmailAddress}");
                System.Diagnostics.Debug.WriteLine($"FoundCustomer: {(FoundCustomer == null ? "NULL" : FoundCustomer.FullName)}");
                System.Diagnostics.Debug.WriteLine($"IsCustomerRegistered: {IsCustomerRegistered}");
                
                if (FoundCustomer != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Customer Details:");
                    System.Diagnostics.Debug.WriteLine($"  - CustomerId: {FoundCustomer.CustomerId}");
                    System.Diagnostics.Debug.WriteLine($"  - Email: {FoundCustomer.Email}");
                    System.Diagnostics.Debug.WriteLine($"  - Phone: {FoundCustomer.PhoneNumber}");
                    System.Diagnostics.Debug.WriteLine($"  - FirstName: {FoundCustomer.FirstName}");
                    System.Diagnostics.Debug.WriteLine($"  - LastName: {FoundCustomer.LastName}");
                }

                if (ValidatePayment())
                {
                    System.Diagnostics.Debug.WriteLine("Validation passed - setting DialogResult to true");
                    DialogResult = true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Validation failed - ErrorMessage: {ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in Confirm: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                SetError($"Ett fel uppstod: {ex.Message}");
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
            IsSuccessMessage = false;
        }

        private void SetSuccessMessage(string message)
        {
            ErrorMessage = message;
            HasError = true;
            IsSuccessMessage = true;
        }

        private void ClearError()
        {
            ErrorMessage = string.Empty;
            HasError = false;
            IsSuccessMessage = false;
        }
    }
}
