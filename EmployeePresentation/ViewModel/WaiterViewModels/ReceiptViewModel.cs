using Businesslayer.Controller;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Helpers;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för nota-dialogen som visar alla beställningar och totalsumman
    /// </summary>
    public partial class ReceiptViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly INavigationService _navigationService;
        private readonly ICustomerService _customerService;

        [ObservableProperty]
        private decimal totalAmount;

        [ObservableProperty]
        private decimal tipPercentage = 0;

        [ObservableProperty]
        private decimal tipAmount = 0;

        [ObservableProperty]
        private decimal orderSubtotal = 0;

        // Lägg till backing fields för de computed properties
        [ObservableProperty]
        private string totalAmountText = string.Empty;

        [ObservableProperty]
        private string orderSubtotalText = string.Empty;

        [ObservableProperty]
        private string tipAmountText = string.Empty;

        [ObservableProperty]
        private bool hasTip = false;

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
        private Booking? booking;

        [ObservableProperty]
        private Customer? foundCustomer;

        // Registreringsformulär
        [ObservableProperty]
        private bool showRegistrationFormPanel = false;

        [ObservableProperty]
        private string registrationFirstName = string.Empty;

        [ObservableProperty]
        private string registrationLastName = string.Empty;

        [ObservableProperty]
        private string registrationPhoneNumber = string.Empty;

        [ObservableProperty]
        private string registrationEmail = string.Empty;

        [ObservableProperty]
        private bool useLoyaltyPoints = true; // Standard: använd poäng automatiskt

        [ObservableProperty]
        private bool showRegisterButton = false; // Visar "Registrera kund"-knapp

        public ReceiptViewModel(INavigationService navigationService, IDataLoaderService dataLoaderService, Booking booking)
            : base(navigationService)
        {
            _dataLoaderService = dataLoaderService;
            _navigationService = navigationService;
            _customerService = App.ServiceProvider.GetRequiredService<ICustomerService>();
            Booking = booking;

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
            : $"Bord {Booking.Table?.TableNumber ?? 0}";
        public string CustomerName => Booking.Customer?.FullName ?? "Okänd kund";
        public string GuestCount => $"{Booking.NumberOfGuests} {(Booking.NumberOfGuests == 1 ? "gäst" : "gäster")}";
        public string DeliveryMethod => Booking.Delivery?.ToString() ?? "Ej valt";

        public bool IsTakeawayBooking => Booking.Type == Booking.BookingType.Takeaway;
        public bool ShowGuestCount => Booking.Type != Booking.BookingType.Takeaway;

        /// <summary>
        /// Beräknar antalet lojalitetspoäng baserat på maträtternas kategori
        /// Middag: 15 poäng per maträtt
        /// Lunch: 10 poäng per maträtt
        /// Dryck/Alkoholdryck: 0 poäng
        /// Poäng tjänas endast på maträtter som kunden faktiskt betalar för
        /// </summary>
        public int CalculatedLoyaltyPoints
        {
            get
            {
                if (FreeFoodItems == 0)
                {
                    // Ingen rabatt, beräknar poäng för alla maträtter
                    int totalPoints = 0;
                    foreach (var orderItem in OrderItems)
                    {
                        // Hoppa över drycker
                        if (orderItem.Category == MenuItem.MenuItemCategory.Dryck ||
                            orderItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                            continue;

                        // Beräkna poäng per maträtt baserat på kategori
                        int pointsPerItem = orderItem.Category switch
                        {
                            MenuItem.MenuItemCategory.Middag => 15,
                            MenuItem.MenuItemCategory.Lunch => 10,
                            _ => 0
                        };

                        totalPoints += pointsPerItem * orderItem.Quantity;
                    }
                    return totalPoints;
                }

                // Med rabatt: Skapa lista med alla maträtter och deras poäng
                var allFoodItemsWithPoints = new List<(decimal price, int points)>();
                foreach (var orderItem in OrderItems)
                {
                    // Hoppa över drycker
                    if (orderItem.Category == MenuItem.MenuItemCategory.Dryck ||
                        orderItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                        continue;

                    // Beräkna poäng per maträtt baserat på kategori
                    int pointsPerItem = orderItem.Category switch
                    {
                        MenuItem.MenuItemCategory.Middag => 15,
                        MenuItem.MenuItemCategory.Lunch => 10,
                        _ => 0
                    };

                    // Lägg till varje maträtt individuellt
                    decimal pricePerItem = orderItem.Price / orderItem.Quantity;
                    for (int i = 0; i < orderItem.Quantity; i++)
                    {
                        allFoodItemsWithPoints.Add((pricePerItem, pointsPerItem));
                    }
                }

                // Sortera från billigast till dyrast
                allFoodItemsWithPoints.Sort((a, b) => a.price.CompareTo(b.price));

                // Hoppa över de billigaste (gratis maträtter) och räkna poäng för resten
                int earnedPoints = 0;
                for (int i = FreeFoodItems; i < allFoodItemsWithPoints.Count; i++)
                {
                    earnedPoints += allFoodItemsWithPoints[i].points;
                }

                return earnedPoints;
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

                return $"Tjänar {points} poäng från denna beställning!";
            }
        }

        /// <summary>
        /// Kontrollerar om kunden är lojalitetsmedlem (baserat på e-postadressen)
        /// </summary>
        public bool IsLoyaltyMember => FoundCustomer?.IsLoyaltyMember ?? false;

        /// <summary>
        /// Kundens nuvarande lojalitetspoäng (från e-postadressen, inte bokningen)
        /// </summary>
        public int CustomerLoyaltyPoints
        {
            get
            {
                if (FoundCustomer == null)
                    return 0;

                return FoundCustomer.LoyaltyPoints;
            }
        }

        /// <summary>
        /// Text som visar kundens poäng
        /// </summary>
        public string LoyaltyPointsInfo => IsLoyaltyMember
            ? $"Tillgängliga poäng: {CustomerLoyaltyPoints}"
            : "Ej medlem";

        /// <summary>
        /// Kundens nuvarande lojalitetsnivå (beräknad dynamiskt från poängen, inte från enum)
        /// </summary>
        public Customer.Loyalty CustomerLoyaltyLevel
        {
            get
            {
                if (FoundCustomer == null)
                    return Customer.Loyalty.None;

                // VIKTIGT: Beräkna nivån dynamiskt baserat på de faktiska poängen!
                // Detta säkerställer att nivån uppdateras när poängen ändras
                return FoundCustomer.CalculateLoyaltyLevel();
            }
        }

        /// <summary>
        /// Text som visar kundens lojalitetsnivå
        /// </summary>
        public string LoyaltyLevelText => CustomerLoyaltyLevel switch
        {
            Customer.Loyalty.None => "INGEN",
            Customer.Loyalty.Bronze => "BRONS",
            Customer.Loyalty.Silver => "SILVER",
            Customer.Loyalty.Gold => "GULD",
            _ => "INGEN"
        };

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
        /// Visar e-postfält (döljs när registreringsformuläret visas)
        /// </summary>
        public bool ShowEmailField => !ShowRegistrationFormPanel;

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
        /// Antal maträtter på notan
        /// </summary>
        public int NumberOfFoodItems
        {
            get
            {
                return OrderItems
                    .Where(oi => oi.Category != MenuItem.MenuItemCategory.Dryck &&
                        oi.Category != MenuItem.MenuItemCategory.Alkoholdryck)
                    .Sum(oi => oi.Quantity);
            }
        }

        /// <summary>
        /// Antal gratis maträtter baserat på poäng (100 poäng per maträtt)
        /// </summary>
        public int FreeFoodItems
        {
            get
            {
                if (!UseLoyaltyPoints || !IsLoyaltyMember || CustomerLoyaltyPoints < 100)
                    return 0;

                // Maximalt antal maträtter som kan vara gratis
                int maxFreeMeals = CustomerLoyaltyPoints / 100;

                // Kan inte få fler gratis maträtter än vad som finns på notan
                return Math.Min(maxFreeMeals, NumberOfFoodItems);
            }
        }

        /// <summary>
        /// Antal poäng som kommer att användas
        /// </summary>
        public int PointsToBeUsed => FreeFoodItems * 100;

        /// <summary>
        /// Antal maträtter kunden betalar för (efter rabatt)
        /// </summary>
        public int NumberOfFoodItemsAfterDiscount => NumberOfFoodItems - FreeFoodItems;

        /// <summary>
        /// Rabatt från poäng (i kronor) - drar av de billigaste maträtterna
        /// </summary>
        public decimal PointsDiscount
        {
            get
            {
                if (FreeFoodItems == 0)
                    return 0;

                // Skapa en lista med alla enskilda maträtter (expandera quantity)
                var allFoodItems = new List<decimal>();
                foreach (var orderItem in OrderItems)
                {
                    // Hoppa över drycker
                    if (orderItem.Category == MenuItem.MenuItemCategory.Dryck ||
                        orderItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                        continue;

                    // Lägg till varje maträtt individuellt (pris per styck)
                    decimal pricePerItem = orderItem.Price / orderItem.Quantity;
                    for (int i = 0; i < orderItem.Quantity; i++)
                    {
                        allFoodItems.Add(pricePerItem);
                    }
                }

                // Sortera från billigast till dyrast
                allFoodItems.Sort();

                // Ta de billigaste maträtterna (upp till FreeFoodItems)
                decimal discount = 0;
                for (int i = 0; i < Math.Min(FreeFoodItems, allFoodItems.Count); i++)
                {
                    discount += allFoodItems[i];
                }

                return discount;
            }
        }

        /// <summary>
        /// Text som visar poängrabatt
        /// </summary>
        public string PointsDiscountText
        {
            get
            {
                if (FreeFoodItems == 0)
                    return string.Empty;

                string mealText = FreeFoodItems == 1 ? "maträtt" : "maträtter";
                return $"Poängrabatt ({FreeFoodItems} billigaste {mealText}): -{PointsDiscount:F2} kr";
            }
        }

        /// <summary>
        /// Visar information om poängrabatt
        /// </summary>
        public bool HasPointsDiscount => FreeFoodItems > 0;

        /// <summary>
        /// Text som förklarar hur många gratis maträtter kunden får
        /// </summary>
        public string PointsDiscountInfoText
        {
            get
            {
                if (FreeFoodItems == 0)
                    return string.Empty;

                string mealText = FreeFoodItems == 1 ? "maträtt" : "maträtter";
                return $"{FreeFoodItems} billigaste {mealText} gratis med dina poäng! ({PointsToBeUsed} poäng används)";
            }
        }

        /// <summary>
        /// Text som förklarar poäng-alternativet
        /// </summary>
        public string LoyaltyPointsUsageText
        {
            get
            {
                if (!IsLoyaltyMember)
                    return string.Empty;

                if (UseLoyaltyPoints && FreeFoodItems > 0)
                {
                    string mealText = FreeFoodItems == 1 ? "maträtt" : "maträtter";
                    return $"{FreeFoodItems} {mealText} blir gratis ({PointsToBeUsed} poäng används)";
                }
                else if (UseLoyaltyPoints && CustomerLoyaltyPoints >= 100)
                {
                    return "Poäng kommer att användas automatiskt för rabatt";
                }
                else if (!UseLoyaltyPoints)
                {
                    return "Poäng sparas till nästa gång";
                }

                return string.Empty;
            }
        }

        // NOTE: TotalAmountText, OrderSubtotalText, TipAmountText, HasTip är nu ObservableProperty backing fields
        // De uppdateras explicit i RecalculateTotal() istället för att vara computed properties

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
            // För vanliga bokningar: försök först från Booking.Orders, sedan från Table.Orders
            else
            {
                // Först försök hämta från Booking.Orders (vilket redan är inkluderat från databasen)
                if (Booking.Orders != null && Booking.Orders.Any(o => o.BookingId == Booking.BookingId))
                {
                    unpaidOrders = Booking.Orders
                        .Where(o => !o.IsPaid && o.BookingId == Booking.BookingId);
                }
                // Fallback: försök från Table.Orders
                else if (Booking.Table?.Orders != null)
                {
                    unpaidOrders = Booking.Table.Orders
                        .Where(o => !o.IsPaid && o.BookingId == Booking.BookingId);
                }
                else
                {
                    unpaidOrders = Enumerable.Empty<Order>();
                }
            }

            var allOrderItems = unpaidOrders.SelectMany(o => o.OrderItems);

            foreach (var orderItem in allOrderItems)
            {
                OrderItems.Add(new OrderItemViewModel(orderItem));
            }

            OrderSubtotal = unpaidOrders.Sum(o => o.TotalAmount);
            RecalculateTotal();
        }

        /// <summary>
        /// Beräknar om totalsumman med poängrabatt och dricks
        /// </summary>
        private void RecalculateTotal()
        {
            // Delsumma - Poängrabatt + Dricks
            decimal subtotalAfterDiscount = OrderSubtotal - PointsDiscount;

            TipAmount = subtotalAfterDiscount * (TipPercentage / 100);
            TotalAmount = subtotalAfterDiscount + TipAmount;

            // ? Uppdatera text-properties explicit (ObservableProperty auto-notifierar UI)
            OrderSubtotalText = $"Delsumma: {OrderSubtotal:F2} kr";
            TipAmountText = TipAmount > 0 ? $"Dricks ({TipPercentage}%): {TipAmount:F2} kr" : string.Empty;
            TotalAmountText = $"Total: {TotalAmount:F2} kr";
            HasTip = TipAmount > 0;
        }

        /// <summary>
        /// Söker efter kund baserat på e-postadress och uppdaterar poäng
        /// </summary>
        private void LookupCustomerByEmail(string email)
        {
            System.Diagnostics.Debug.WriteLine($"[LookupCustomerByEmail] Called with email: '{email}'");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                System.Diagnostics.Debug.WriteLine($"[LookupCustomerByEmail] Invalid email - setting FoundCustomer to null");
                FoundCustomer = null;
                UpdateLoyaltyDisplay();
                return;
            }

            // Sök i databasen efter kund med denna e-post
            System.Diagnostics.Debug.WriteLine($"[LookupCustomerByEmail] Searching database for email: '{email}'");
            FoundCustomer = _dataLoaderService.FindCustomerByEmail(email);
            System.Diagnostics.Debug.WriteLine($"[LookupCustomerByEmail] Search result: {(FoundCustomer != null ? $"Found customer ID {FoundCustomer.CustomerId}" : "NULL")}");

            UpdateLoyaltyDisplay();
        }

        /// <summary>
        /// Uppdaterar alla lojalitetsrelaterade properties
        /// </summary>
        private void UpdateLoyaltyDisplay()
        {
            System.Diagnostics.Debug.WriteLine($"[UpdateLoyaltyDisplay] Called - notifying all loyalty properties");

            OnPropertyChanged(nameof(IsLoyaltyMember));
            OnPropertyChanged(nameof(CustomerLoyaltyPoints));
            OnPropertyChanged(nameof(LoyaltyPointsInfo));
            OnPropertyChanged(nameof(CalculatedLoyaltyPoints));
            OnPropertyChanged(nameof(LoyaltyPointsEarnedText));
            OnPropertyChanged(nameof(CustomerLoyaltyLevel));
            OnPropertyChanged(nameof(LoyaltyLevelText));
            OnPropertyChanged(nameof(IsCustomerRegistered));
            OnPropertyChanged(nameof(UnregisteredCustomerMessage));

            System.Diagnostics.Debug.WriteLine($"[UpdateLoyaltyDisplay] About to UPDATE ShowRegisterButton");

            // ?? VIKTIGT: Uppdatera ShowRegisterButton EXPLICIT baserat på villkoren
            bool shouldShow = !string.IsNullOrWhiteSpace(EmailAddress) &&
                EmailAddress.Contains("@") &&
                !IsCustomerRegistered &&
                !ShowRegistrationFormPanel;

            System.Diagnostics.Debug.WriteLine($"[UpdateLoyaltyDisplay] ShowRegisterButton calculation:");
            System.Diagnostics.Debug.WriteLine($"  - EmailAddress: '{EmailAddress}'");
            System.Diagnostics.Debug.WriteLine($"  - Has @: {EmailAddress?.Contains("@")}");
            System.Diagnostics.Debug.WriteLine($"  - IsCustomerRegistered: {IsCustomerRegistered}");
            System.Diagnostics.Debug.WriteLine($"  - ShowRegistrationFormPanel: {ShowRegistrationFormPanel}");
            System.Diagnostics.Debug.WriteLine($"  ? SETTING ShowRegisterButton to: {shouldShow}");

            ShowRegisterButton = shouldShow;

            // Uppdatera poängrabatt
            OnPropertyChanged(nameof(FreeFoodItems));
            OnPropertyChanged(nameof(PointsToBeUsed));
            OnPropertyChanged(nameof(PointsDiscount));
            OnPropertyChanged(nameof(PointsDiscountText));
            OnPropertyChanged(nameof(HasPointsDiscount));
            OnPropertyChanged(nameof(PointsDiscountInfoText));
            OnPropertyChanged(nameof(LoyaltyPointsUsageText));
            OnPropertyChanged(nameof(NumberOfFoodItemsAfterDiscount));

            // Beräkna om totalen
            RecalculateTotal();

            System.Diagnostics.Debug.WriteLine($"[UpdateLoyaltyDisplay] Complete");
            System.Diagnostics.Debug.WriteLine("");
        }

        /// <summary>
        /// Anropas när EmailAddress ändras
        /// </summary>
        partial void OnEmailAddressChanged(string value)
        {
            System.Diagnostics.Debug.WriteLine($"[OnEmailAddressChanged] EmailAddress changed to: '{value}'");
            // Sök automatiskt efter kund när e-postadressen ändras
            LookupCustomerByEmail(value);
        }

        /// <summary>
        /// Anropas när ShowRegistrationFormPanel ändras
        /// </summary>
        partial void OnShowRegistrationFormPanelChanged(bool value)
        {
            System.Diagnostics.Debug.WriteLine($"[OnShowRegistrationFormPanelChanged] ShowRegistrationFormPanel changed to: {value}");

            // ?? VIKTIGT: Uppdatera ShowRegisterButton EXPLICIT
            bool shouldShow = !string.IsNullOrWhiteSpace(EmailAddress) &&
                EmailAddress.Contains("@") &&
                !IsCustomerRegistered &&
                !ShowRegistrationFormPanel;

            System.Diagnostics.Debug.WriteLine($"[OnShowRegistrationFormPanelChanged] SETTING ShowRegisterButton to: {shouldShow}");
            ShowRegisterButton = shouldShow;

            // Notifiera även ShowEmailField
            OnPropertyChanged(nameof(ShowEmailField));
        }

        /// <summary>
        /// Anropas när FoundCustomer ändras
        /// </summary>
        partial void OnFoundCustomerChanged(Customer? value)
        {
            System.Diagnostics.Debug.WriteLine($"[OnFoundCustomerChanged] FoundCustomer changed to: {(value != null ? $"Customer ID {value.CustomerId}" : "NULL")}");

            // Notifiera IsCustomerRegistered först (detta behövs för beräkningen)
            OnPropertyChanged(nameof(IsCustomerRegistered));

            // ?? VIKTIGT: Uppdatera ShowRegisterButton EXPLICIT
            bool shouldShow = !string.IsNullOrWhiteSpace(EmailAddress) &&
                EmailAddress.Contains("@") &&
                !IsCustomerRegistered &&
                !ShowRegistrationFormPanel;

            System.Diagnostics.Debug.WriteLine($"[OnFoundCustomerChanged] SETTING ShowRegisterButton to: {shouldShow}");
            ShowRegisterButton = shouldShow;
        }

        /// <summary>
        /// Anropas när UseLoyaltyPoints ändras
        /// </summary>
        partial void OnUseLoyaltyPointsChanged(bool value)
        {
            // Uppdatera alla ber?kningar n?r anv?ndaren ?ndrar po?ng-anv?ndning
            UpdateLoyaltyDisplay();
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
                RecalculateTotal();
            }
        }

        /// <summary>
        /// Tar bort dricks
        /// </summary>
        [RelayCommand]
        private void SelectNoTip()
        {
            TipPercentage = 0;
            RecalculateTotal();
        }

        /// <summary>
        /// Växlar användning av lojalitetspoäng
        /// </summary>
        [RelayCommand]
        private void ToggleLoyaltyPointsUsage()
        {
            UseLoyaltyPoints = !UseLoyaltyPoints;
        }

        /// <summary>
        /// Öppnar registreringsformuläret
        /// </summary>
        [RelayCommand]
        private void ShowRegistrationForm()
        {
            ShowRegistrationFormPanel = true;
            RegistrationEmail = EmailAddress;
            // FIX FEL 1: Förifylla registreringsformuläret med kundinformation från bokningen
            RegistrationFirstName = Booking?.Customer?.FirstName ?? string.Empty;
            RegistrationLastName = Booking?.Customer?.LastName ?? string.Empty;
            RegistrationPhoneNumber = Booking?.Customer?.PhoneNumber ?? string.Empty;
            ClearError();
            OnPropertyChanged(nameof(ShowEmailField));
        }

        /// <summary>
        /// Avbryter registrering och stänger formuläret
        /// </summary>
        [RelayCommand]
        private void CancelRegistration()
        {
            ShowRegistrationFormPanel = false; // Detta triggar OnShowRegistrationFormPanelChanged som uppdaterar ShowRegisterButton
            ClearRegistrationFields();
            ClearError();
            // OnPropertyChanged anropas automatiskt av OnShowRegistrationFormPanelChanged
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

            try
            {
                // Kontrollera om kund med telefonnummer redan finns
                // VIKTIGT: Ignorera den nuvarande bokningens kund - vi tillåter att samma telefonnummer
                // användes om det redan finns i bokningen (ej-registrerad kund)
                var existingCustomer = _dataLoaderService.FindCustomerByPhoneNumber(RegistrationPhoneNumber);

                if (existingCustomer != null && existingCustomer.CustomerId != Booking.Customer?.CustomerId)
                {
                    SetError("En kund med detta telefonnummer finns redan");
                    return;
                }

                // Kontrollera om kund med e-post redan finns
                // VIKTIGT: E-postadressen bör INTE finnas hos någon annan kund
                var existingEmailCustomer = _dataLoaderService.FindCustomerByEmail(RegistrationEmail);

                if (existingEmailCustomer != null && existingEmailCustomer.CustomerId != Booking.Customer?.CustomerId)
                {
                    SetError("En kund med denna e-postadress finns redan");
                    return;
                }

                // VIKTIGT: Olika strategi beroende på bokningstyp
                // För Middag & Takeaway: Uppdatera den befintliga kunden från bokningen
                // För Lunch (Drop-in): Skapa en helt ny kund

                if (Booking.Type == Booking.BookingType.Lunch)
                {
                    // LUNCH (Drop-in): Skapa en helt ny kund
                    // Logik: Drop-in gäster är kortare sittningar, vi vill kunna registrera dem
                    // som helt nya kunder utan att blanda ihop med drop-in instansen
                    var newCustomer = new Customer
                    {
                        FirstName = RegistrationFirstName.Trim(),
                        LastName = RegistrationLastName.Trim(),
                        PhoneNumber = RegistrationPhoneNumber.Trim(),
                        Email = RegistrationEmail.Trim(),
                        RestaurantId = Booking.RestaurantId,
                        LoyaltyPoints = 0,
                        IsLoyaltyMember = true
                    };

                    _dataLoaderService.CreateCustomer(newCustomer, LoggingHelper.GetCurrentEmployeeId());

                    // Hämta den nyskapade kunden från databasen
                    FoundCustomer = _dataLoaderService.FindCustomerByEmail(RegistrationEmail);

                    if (FoundCustomer == null)
                    {
                        FoundCustomer = _dataLoaderService.FindCustomerByPhoneNumber(RegistrationPhoneNumber);
                    }
                }
                else
                {
                    // MIDDAG & TAKEAWAY: Uppdatera den befintliga kunden från bokningen
                    // Logik: Längre sittningar, samma person - vi lägger bara till email och gör dem medlem
                    if (Booking.Customer != null)
                    {
                        // VIKTIGT: Hämta en DETACHAD kopia FÖRST innan vi modifierar
                        // Detta säkerställer att vi modifierar en ny instans, inte den tracked från Booking
                        var detachedCustomer = _dataLoaderService.GetCustomerNoTracking(Booking.Customer.CustomerId);

                        if (detachedCustomer == null)
                        {
                            SetError("KRITISKT FEL: Kunde inte ladda kunddata från databasen.");
                            return;
                        }

                        // Uppdatera DEN DETACHADE KOPIAN
                        detachedCustomer.FirstName = RegistrationFirstName.Trim();
                        detachedCustomer.LastName = RegistrationLastName.Trim();
                        detachedCustomer.PhoneNumber = RegistrationPhoneNumber.Trim();
                        detachedCustomer.Email = RegistrationEmail.Trim();
                        detachedCustomer.LoyaltyLevel = Customer.Loyalty.Bronze;
                        detachedCustomer.IsLoyaltyMember = true;

                        // VIKTIGT: Uppdatera kunden i databasen med DEN DETACHADE KOPIAN
                        _dataLoaderService.UpdateCustomer(detachedCustomer, LoggingHelper.GetCurrentEmployeeId());

                        // VIKTIGT: Efter uppdatering hämta IGEN från databasen för att confirmera ändringar
                        FoundCustomer = _dataLoaderService.GetCustomerNoTracking(detachedCustomer.CustomerId);
                    }
                }

                // Om båda sökningar misslyckas, logga ett kritiskt fel
                if (FoundCustomer == null)
                {
                    SetError("KRITISKT FEL: Kunden skapades/uppdaterades men kunde inte hämtas från databasen. Vänliga kontakt support.");
                    return;
                }

                // Sitt e-postadressen
                EmailAddress = RegistrationEmail;

                // Stäng formuläret
                ShowRegistrationFormPanel = false;
                ClearRegistrationFields();

                // Uppdatera UI
                UpdateLoyaltyDisplay();

                // Visa bekräftelse
                SetSuccessMessage("Kund registrerad! 10 poäng kommer att läggas till vid betalning.");

                // Notifiera prenumeranter om ny/uppdaterad kund
                if (FoundCustomer != null)
                {
                    if (Booking.Type == Booking.BookingType.Lunch)
                    {
                        _customerService.NotifyCustomerCreated(FoundCustomer);
                    }
                    else
                    {
                        _customerService.NotifyCustomerUpdated(FoundCustomer);
                    }
                }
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
                    // Hämta unpaid orders direkt från databasen för denna bokning
                    var unpaidOrders = _dataLoaderService.GetUnpaidOrdersByBooking(Booking.BookingId);

                    if (unpaidOrders != null && unpaidOrders.Any())
                    {
                        foreach (var order in unpaidOrders)
                        {
                            // Spara dricks på order
                            order.TipAmount = TipAmount;
                        }

                        // Markera orders som betalda
                        _dataLoaderService.MarkBookingOrdersAsPaid(Booking.BookingId);
                    }

                    // Uppdatera bokningsstatus till Betald
                    bool statusSuccess = _dataLoaderService.UpdateBookingStatus(Booking.BookingId, Booking.BookingStatus.Betald);

                    if (statusSuccess)
                    {
                        // ? POÄNGLOGIK: Lägg till/dra av lojalitetspoäng för registrerad kund
                        if (FoundCustomer != null && IsLoyaltyMember && IsCustomerRegistered)
                        {
                            // Dra av poäng som användes för rabatt (gratis maträtter)
                            if (PointsToBeUsed > 0)
                            {
                                _dataLoaderService.DeductLoyaltyPoints(FoundCustomer.CustomerId, PointsToBeUsed);
                            }

                            // Lägg till intjänade poäng från denna betalning
                            // CalculatedLoyaltyPoints beräknar redan rätt antal poäng med hänsyn till rabatten
                            int pointsToAdd = CalculatedLoyaltyPoints;
                            if (pointsToAdd > 0)
                            {
                                _dataLoaderService.AddLoyaltyPoints(FoundCustomer.CustomerId, pointsToAdd);
                            }
                        }

                        // VIKTIGT: Uppdatera bokningsobjektet lokalt så det reflekteras i UI
                        Booking.Status = Booking.BookingStatus.Betald;

                        // VIKTIGT: Notifiera prenumeranter om att bokningen har uppdaterats
                        // Detta triggrar automatisk UI-uppdatering i TableStatusViewModel
                        var bookingService = App.ServiceProvider.GetRequiredService<IBookingService>();
                        bookingService.NotifyBookingUpdated(Booking);

                        // Stäng dialogen
                        Cancel();
                    }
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
            _navigationService.CloseCurrentWindow();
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
