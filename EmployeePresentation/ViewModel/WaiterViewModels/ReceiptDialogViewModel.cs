using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Businesslayer.Controller;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.Helpers;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för nota-dialogen som visar alla beställningar och totalsumman
    /// </summary>
    public partial class ReceiptDialogViewModel : ObservableObject
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private decimal totalAmount;

        [ObservableProperty]
        private decimal tipPercentage = 0;

        [ObservableProperty]
        private decimal tipAmount = 0;

        [ObservableProperty]
        private decimal orderSubtotal = 0;

        [ObservableProperty]
        private string paymentMethod = "Kort";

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
        private Table? table;

        [ObservableProperty]
        private Booking? booking;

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

        public ReceiptDialogViewModel(IDataLoaderService dataLoaderService, IDialogService dialogService, Table? table, Booking booking)
        {
            _dataLoaderService = dataLoaderService ?? throw new ArgumentNullException(nameof(dataLoaderService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            Table = table;
            Booking = booking ?? throw new ArgumentNullException(nameof(booking));
            
            LoadOrderItems();
		
			if (!string.IsNullOrWhiteSpace(Booking.Customer?.Email))
			{
				EmailAddress = Booking.Customer.Email;
				LookupCustomerByEmail(Booking.Customer.Email);
			}
        }

        public ObservableCollection<OrderItemViewModel> OrderItems { get; } = new();

        public string TableInfo => Booking.Type == Booking.BookingType.Takeaway 
            ? "Takeaway" 
            : $"Bord {Table?.TableNumber ?? 0}";
        public string CustomerName => Booking.Customer?.FullName ?? "Okänd kund";
        public string GuestCount => $"{Booking.NumberOfGuests} {(Booking.NumberOfGuests == 1 ? "gäst" : "gäster")}";
        public string TotalAmountText => $"Total: {TotalAmount:F2} kr";
        public string OrderSubtotalText => $"Delsumma: {OrderSubtotal:F2} kr";
        public string TipAmountText => TipAmount > 0 ? $"Dricks ({TipPercentage}%): {TipAmount:F2} kr" : string.Empty;
        public bool HasTip => TipAmount > 0;
        public string DeliveryMethod => Booking.Delivery?.ToString() ?? "Ej valt";

        public bool IsTakeawayBooking => Booking.Type == Booking.BookingType.Takeaway;
        public bool ShowGuestCount => Booking.Type != Booking.BookingType.Takeaway;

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
                int pointsPerItem = Booking.Type switch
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

                string bookingType = Booking.Type switch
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
        /// Beräknar beloppet för drycker (både alkohol och alkoholfritt)
        /// </summary>
        public decimal BeverageAmount
        {
      get
 {
         return OrderItems
       .Where(oi => oi.Category == MenuItem.MenuItemCategory.Dryck || 
      oi.Category == MenuItem.MenuItemCategory.Alkoholdryck)
   .Sum(oi => oi.Price);
   }
        }

        /// <summary>
     /// Beräknar beloppet för mat (exkluderar alla drycker)
        /// </summary>
        public decimal FoodAmount
        {
          get
  {
     return OrderItems
         .Where(oi => oi.Category != MenuItem.MenuItemCategory.Dryck && 
       oi.Category != MenuItem.MenuItemCategory.Alkoholdryck)
           .Sum(oi => oi.Price);
     }
 }

        /// <summary>
        /// Kontrollerar om notan innehåller några drycker
        /// </summary>
        public bool HasBeverages => BeverageAmount > 0;

        /// <summary>
        /// Kontrollerar om notan endast innehåller mat (inga drycker)
        /// </summary>
        public bool HasOnlyFood => !HasBeverages;

        /// <summary>
        /// Meddelande som visas när användaren försöker betala drycker med poäng
        /// </summary>
        public string BeverageWarningMessage => HasBeverages 
       ? $"Notan innehåller drycker ({BeverageAmount:F2} kr) som inte kan betalas med poäng. Endast mat kan betalas med poäng."
        : string.Empty;

        /// <summary>
        /// Kontrollerar om poängbetalning är tillåten (endast mat på notan)
        /// </summary>
        public bool CanPayWithPoints => HasOnlyFood && HasEnoughPoints;

        /// <summary>
        /// Meddelande om varför poängbetalning inte är tillåten
        /// </summary>
        public string PointsPaymentRestrictionMessage
        {
       get
   {
        if (HasBeverages)
   return "Poäng kan endast användas för mat, ej drycker eller alkohol";
        
     if (!HasEnoughPoints)
return InsufficientPointsMessage;
     
             return string.Empty;
            }
        }

        /// <summary>
        /// Laddar alla orderitems från bordets obetalda orders för denna specifika bokning
        /// För Takeaway-bokningar hämtas orders från bokningen istället för bordet
        /// </summary>
        private void LoadOrderItems()
        {
            OrderItems.Clear();
            
            IEnumerable<Order> unpaidOrders;

            // För Takeaway: hämta orders från bokningen
            if (Booking.Type == Booking.BookingType.Takeaway)
            {
                unpaidOrders = Booking.Orders?
                    .Where(o => !o.IsPaid && o.BookingId == Booking.BookingId) 
                    ?? Enumerable.Empty<Order>();
            }
            // För vanliga bokningar: hämta från bordet
            else
            {
                if (Table.Orders == null)
                    return;

                unpaidOrders = Table.Orders
                    .Where(o => !o.IsPaid && o.BookingId == Booking.BookingId);
            }
            
            var allOrderItems = unpaidOrders.SelectMany(o => o.OrderItems);

            foreach (var orderItem in allOrderItems)
            {
                OrderItems.Add(new OrderItemViewModel(orderItem));
            }

            OrderSubtotal = unpaidOrders.Sum(o => o.TotalAmount);
            TotalAmount = OrderSubtotal; // Initialt utan dricks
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
            FoundCustomer = _dataLoaderService.FindCustomerByEmail(email);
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
          // Uppdatera nya properties för drycker
       OnPropertyChanged(nameof(BeverageAmount));
            OnPropertyChanged(nameof(FoodAmount));
     OnPropertyChanged(nameof(HasBeverages));
OnPropertyChanged(nameof(HasOnlyFood));
    OnPropertyChanged(nameof(BeverageWarningMessage));
    OnPropertyChanged(nameof(CanPayWithPoints));
   OnPropertyChanged(nameof(PointsPaymentRestrictionMessage));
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
                TipPercentage = tipPercent;
                CalculateTotalWithTip();
            }
        }

        /// <summary>
        /// Tar bort dricks
        /// </summary>
        [RelayCommand]
        private void SelectNoTip()
        {
            TipPercentage = 0;
            CalculateTotalWithTip();
        }

        /// <summary>
        /// Beräknar totalsumman inklusive dricks
        /// </summary>
        private void CalculateTotalWithTip()
        {
            TipAmount = OrderSubtotal * (TipPercentage / 100);
            TotalAmount = OrderSubtotal + TipAmount;
            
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
            var existingCustomer = _dataLoaderService.FindCustomerByPhoneNumber(RegistrationPhoneNumber);
            if (existingCustomer != null)
            {
                SetError("En kund med detta telefonnummer finns redan");
                return;
            }

            // Kontrollera om kund med e-post redan finns
            var existingEmailCustomer = _dataLoaderService.FindCustomerByEmail(RegistrationEmail);
            if (existingEmailCustomer != null)
            {
                SetError("En kund med denna e-postadress finns redan");
                return;
            }

            try
            {
                // Skapa ny kund
                var newCustomer = new Customer
                {
                    FirstName = RegistrationFirstName.Trim(),
                    LastName = RegistrationLastName.Trim(),
                    PhoneNumber = RegistrationPhoneNumber.Trim(),
                    Email = RegistrationEmail.Trim(),
                    RestaurantId = Booking.RestaurantId,
                    LoyaltyLevel = Customer.Loyalty.Bronze,
                    IsLoyaltyMember = true
                };

                _dataLoaderService.CreateCustomer(newCustomer, LoggingHelper.GetCurrentEmployeeId());

                // Hämta kunden från databasen
                FoundCustomer = _dataLoaderService.FindCustomerByEmail(RegistrationEmail);
                
                // Om sökning misslyckades, prova med telefonnummer
                if (FoundCustomer == null)
                {
                    FoundCustomer = _dataLoaderService.FindCustomerByPhoneNumber(RegistrationPhoneNumber);
                }

                // Fallback: använd nyskapad kund om databassökning misslyckas
                if (FoundCustomer == null)
                {
                    FoundCustomer = newCustomer;
                }

                // Sätt e-postadressen
                EmailAddress = RegistrationEmail;
                
                // Stäng formuläret
                ShowRegistrationForm = false;
                ClearRegistrationFields();
                
                // Uppdatera UI
                UpdateLoyaltyDisplay();
                
                // Visa bekräftelse
                SetSuccessMessage("Kund registrerad! 10 poäng kommer att läggas till vid betalning.");
            }
            catch (Exception ex)
            {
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
          // Rensa tidigare fel
            ClearError();

            // Validering för poäng-betalning
 if (IsPayingWithPoints)
   {
       if (string.IsNullOrWhiteSpace(EmailAddress))
      {
  SetError("E-postadress måste anges för att betala med poäng");
 return false;
      }

   if (!IsValidEmail(EmailAddress))
       {
           SetError("Ogiltig e-postadress (t.ex. namn@example.com)");
        return false;
   }

    if (FoundCustomer == null)
            {
     SetError("Ingen kund hittades med denna e-postadress");
          return false;
             }

           if (!IsCustomerRegistered)
                {
         SetError("Kunden måste vara registrerad för att betala med poäng");
           return false;
       }

     if (!HasEnoughPoints)
   {
     SetError("Kunden har inte tillräckligt med poäng (minst 100 poäng krävs)");
   return false;
 }

              // NY VALIDERING: Kontrollera att notan endast innehåller mat
            if (HasBeverages)
         {
        SetError($"Poäng kan endast användas för mat. Notan innehåller drycker för {BeverageAmount:F2} kr som måste betalas med kort.");
     return false;
          }

  return true;
            }

       // Validering för kort-betalning med poängsamling
  if (IsPayingWithCard)
            {
    // Om ingen e-postadress angetts, tillåt betalning utan poäng
                if (string.IsNullOrWhiteSpace(EmailAddress))
         {
        return true;
       }

     if (!IsValidEmail(EmailAddress))
                {
             SetError("Ogiltig e-postadress (t.ex. namn@example.com)");
  return false;
                }

    // Om ingen kund hittades, försök söka igen (t.ex. om kunden just registrerades)
            if (FoundCustomer == null)
 {
       LookupCustomerByEmail(EmailAddress);
    }

    // Om kunden fortfarande inte hittades, blockera betalningen
  if (FoundCustomer == null)
           {
        SetError("Ingen kund med denna e-postadress finns registrerad. Vänligen registrera kunden först för att samla poäng.");
         return false;
        }

    // Kontrollera att kunden är registrerad
           if (!IsCustomerRegistered)
       {
             SetError("Endast registrerade kunder kan samla poäng. Vänligen registrera kunden först.");
         return false;
                }

return true;
          }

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
                ClearError();

                if (ValidatePayment())
                {
                    DialogResult = true;
                    _dialogService.NotifyDialogResult(true);
                }
            }
            catch (Exception ex)
            {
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
            _dialogService.NotifyDialogResult(false);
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
