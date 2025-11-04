using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using System.Windows.Media;
using System.Linq;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för ett aktivt bord i TableStatus-vyn
    /// Hanterar expandering och visar bokningsdetaljer baserat på status
    /// </summary>
    public partial class ActiveTableViewModel : ObservableObject
    {

        [ObservableProperty]
        private bool isExpanded;

        [ObservableProperty]
        public Booking currentBooking;

        public ActiveTableViewModel(Booking booking)
        {
            CurrentBooking = booking;
        }

        
   
        // ============ MINIMAL VY - Alltid synlig ============
        
        public string TableName => CurrentBooking.Type == Booking.BookingType.Takeaway 
            ? "Takeaway" 
            : $"Bord {CurrentBooking.Table?.TableNumber ?? 0}";

        public string BookingStatusText => CurrentBooking.Status switch
        {
            Booking.BookingStatus.Bokat => CurrentBooking.Type == Booking.BookingType.Takeaway ? "BEKRÄFTAD" : "BOKAT",
            Booking.BookingStatus.Aktivt => "AKTIVT",
            Booking.BookingStatus.Betald => CurrentBooking.Type == Booking.BookingType.Takeaway ? "VÄNTAR PÅ UPPHÄMTNING" : "BETALD",
            Booking.BookingStatus.Avbokad => "AVBOKAD",
            _ => "OKÄND"
        };

        public Brush BookingStatusColor => CurrentBooking.Status switch
        {
            Booking.BookingStatus.Bokat => new SolidColorBrush(Color.FromRgb(16, 44, 72)),       // Mörkblå (Bokat)
            Booking.BookingStatus.Aktivt => new SolidColorBrush(Color.FromRgb(230, 126, 34)),      // Gul (Aktivt | Synlig för alla färgblindhetstyper, även tritanopi)
            Booking.BookingStatus.Betald => new SolidColorBrush(Color.FromRgb(85, 85, 110)),     // Grå med blåton (Gäster har betalt och lämnat | Neutralt "tomt", ingen färgförväxling)
            _ => new SolidColorBrush(Color.FromRgb(85, 85, 110))                                 // Grå med blåton (Gäster sitter kvar vid bordet | Tydlig status utan färgberoende)
        };
      
        public string ArrivalTimeText
        {
            get
            {
                // För takeaway: visa alltid tiden (i alla stadier) + leveranssätt
                if (CurrentBooking.Type == Booking.BookingType.Takeaway)
                {
                    string deliveryText = CurrentBooking.Delivery.HasValue 
                        ? $" ({CurrentBooking.Delivery.Value})" 
                        : "";
                    
                    return CurrentBooking.Status switch
                    {
                        Booking.BookingStatus.Bokat => $"Upphämtning: {CurrentBooking.TimeSlot:HH:mm}{deliveryText}",
                        Booking.BookingStatus.Betald => $"Betald vid: {CurrentBooking.TimeSlot:HH:mm}{deliveryText}",
                        _ => $"Tid: {CurrentBooking.TimeSlot:HH:mm}{deliveryText}"
                    };
                }
                
                // För lunch: visa alltid tiden (i alla stadier)
                if (CurrentBooking.Type == Booking.BookingType.Lunch)
                {
                    return CurrentBooking.Status switch
                    {
                        Booking.BookingStatus.Bokat => $"Ankomst: {CurrentBooking.TimeSlot:HH:mm} (1h)",
                        Booking.BookingStatus.Aktivt => $"Drop-in: {CurrentBooking.TimeSlot:HH:mm} (1h)",
                        Booking.BookingStatus.Betald => $"Sittning: {CurrentBooking.TimeSlot:HH:mm} (1h)",
                        _ => string.Empty
                    };
                }

                // För lunch: visa alltid tiden (i alla stadier)
                if (CurrentBooking.Type == Booking.BookingType.Dinner)
                {
                    return CurrentBooking.Status switch
                    {
                        Booking.BookingStatus.Bokat => $"Ankomst: {CurrentBooking.TimeSlot:HH:mm} (2h)",
                        Booking.BookingStatus.Aktivt => $"Sittning: {CurrentBooking.TimeSlot:HH:mm} (2h)",
                        Booking.BookingStatus.Betald => $"Sittning: {CurrentBooking.TimeSlot:HH:mm} (2h)",
                        _ => string.Empty
                    };
                }

                // Lägg till en default return för att hantera oväntade typer
                return string.Empty;
            }
        }

        public bool HasArrivalTime => CurrentBooking.Type == Booking.BookingType.Lunch || CurrentBooking.Type == Booking.BookingType.Dinner || CurrentBooking.Type == Booking.BookingType.Takeaway;

        public string CustomerName => CurrentBooking.Customer?.FullName ?? "Okänd kund";

        public string GuestCountText
        {
            get
            {
                // För takeaway: visa inget gästantal
                if (CurrentBooking.Type == Booking.BookingType.Takeaway)
                    return string.Empty;
                    
                return $"{CurrentBooking.NumberOfGuests} {(CurrentBooking.NumberOfGuests == 1 ? "gäst" : "gäster")}";
            }
        }

        // ============ EXPANDERAD VY - Stadie 1: Bokat ============
        
        public bool IsStatusConfirmed => CurrentBooking.Status == Booking.BookingStatus.Bokat;

        public string LoyaltyPointsText
        {
            get
            {
                if (CurrentBooking.Customer == null || !CurrentBooking.Customer.IsLoyaltyMember)
                    return "Ej medlem";

                return $"{CurrentBooking.Customer.LoyaltyPoints} poäng";
            }
        }

        public string LoyaltyLevelText => CurrentBooking.Customer?.CalculateLoyaltyLevel() switch
        {
            Customer.Loyalty.None => "INGEN",
            Customer.Loyalty.Bronze => "BRONS",
            Customer.Loyalty.Silver => "SILVER",
            Customer.Loyalty.Gold => "GULD",
            _ => "INGEN" // Default case för att hantera oväntade värden
        };

        public Brush LoyaltyLevelColor => CurrentBooking.Customer?.CalculateLoyaltyLevel() switch
        {
            Customer.Loyalty.Bronze => new SolidColorBrush(Color.FromRgb(205, 127, 50)),   // Brons
            Customer.Loyalty.Silver => new SolidColorBrush(Color.FromRgb(192, 192, 192)),  // Silver
            Customer.Loyalty.Gold => new SolidColorBrush(Color.FromRgb(255, 193, 7)),      // Guld
            _ => new SolidColorBrush(Color.FromRgb(149, 165, 166))                          // Grå för ingen
        };

        public bool HasSpecialRequests => !string.IsNullOrWhiteSpace(CurrentBooking.SpecialRequests);

        public string SpecialRequestsText => CurrentBooking.SpecialRequests ?? string.Empty;

        // ============ EXPANDERAD VY - Stadie 2: Anlände ============
        
        public bool IsStatusArrived => CurrentBooking.Status == Booking.BookingStatus.Aktivt;

        /// <summary>
        /// Hämtar alla orders för bordet och denna specifika bokning
        /// För status Betald: Visa alla orders (betalningen är redan genomförd)
        /// För status Anlände: Visa endast obetalda orders
        /// För Takeaway: Hämta orders via bokningen direkt
        /// </summary>
        private IEnumerable<Order> GetRelevantOrders()
        {
            if (CurrentBooking.Status == Booking.BookingStatus.Betald)
            {
                // För Betald-status: visa alla orders (betalningen är redan genomförd)
                if (CurrentBooking.Table != null)
                {
                    return CurrentBooking.Table.Orders?.Where(o => o.BookingId == CurrentBooking.BookingId) 
                        ?? Enumerable.Empty<Order>();
                }
                else
                {
                    // För Takeaway: hämta orders från bokningen
                    return CurrentBooking.Orders ?? Enumerable.Empty<Order>();
                }
            }
            else
            {
                // För andra statuser: visa endast obetalda orders
                if (CurrentBooking.Table != null)
                {
                    return CurrentBooking.Table.Orders?.Where(o => !o.IsPaid && o.BookingId == CurrentBooking.BookingId) 
                        ?? Enumerable.Empty<Order>();
                }
                else
                {
                    // För Takeaway: hämta obetalda orders från bokningen
                    return CurrentBooking.Orders?.Where(o => !o.IsPaid) ?? Enumerable.Empty<Order>();
                }
            }
        }

        /// <summary>
        /// Totalsumma för alla relevanta orders
        /// </summary>
        public decimal TotalOrderAmount
        {
            get
            {
                var relevantOrders = GetRelevantOrders();
                return relevantOrders.Sum(o => o.TotalAmount);
            }
        }

        /// <summary>
        /// Formaterad totalsumma som text
        /// </summary>
        public string TotalOrderAmountText => $"Total: {TotalOrderAmount:F2} kr";

        /// <summary>
        /// Kontrollerar om bordet har någon order
        /// </summary>
        public bool HasOrders => GetRelevantOrders().Any();

        /// <summary>
        /// Kontrollerar om bordet inte har någon order
        /// </summary>
        public bool HasNoOrders => !HasOrders;

        /// <summary>
        /// Lista över alla orderitems från alla relevanta orders
        /// </summary>
        public IEnumerable<OrderItemViewModel> OrderItems
        {
            get
            {
                var relevantOrders = GetRelevantOrders();
                var allOrderItems = relevantOrders.SelectMany(o => o.OrderItems);
                return allOrderItems.Select(oi => new OrderItemViewModel(oi));
            }
        }

        // ============ EXPANDERAD VY - Stadie 3: Betald ============
        
        public bool IsStatusCompleted => CurrentBooking.Status == Booking.BookingStatus.Betald;

        public bool IsTakeawayBooking => CurrentBooking.Type == Booking.BookingType.Takeaway;

        public bool IsNotTakeawayBooking => CurrentBooking.Type != Booking.BookingType.Takeaway;

        /// <summary>
        /// Kontrollerar om lojalitetsnivån ska visas
        /// Visas endast när status är Bokat eller Anlände (inte Betald)
        /// </summary>
        public bool ShouldShowLoyaltyLevel => 
            CurrentBooking.Status == Booking.BookingStatus.Bokat || 
            CurrentBooking.Status == Booking.BookingStatus.Aktivt;

        public string PaymentTimeText
        {
            get
            {
                if (CurrentBooking.Status != Booking.BookingStatus.Betald || CurrentBooking.Type == Booking.BookingType.Takeaway)
                    return string.Empty;

                var relevantOrders = GetRelevantOrders();
                var paymentTime = relevantOrders.Where(o => o.ClosedAt.HasValue).Select(o => o.ClosedAt.Value).DefaultIfEmpty().Max();
                
                if (paymentTime != default(DateTime))
                {
                    return $"Betald: {paymentTime:HH:mm}";
                }
                else
                {
                    return $"Betald: {CurrentBooking.TimeSlot:HH:mm}";
                }
            }
        }

        public string EndTimeText
        {
            get
            {
                if (CurrentBooking.Status != Booking.BookingStatus.Betald || CurrentBooking.Type == Booking.BookingType.Takeaway)
                    return string.Empty;

                int hours = CurrentBooking.Type == Booking.BookingType.Dinner ? 2 : 1;
                return $"Slut: {CurrentBooking.TimeSlot.AddHours(hours):HH:mm}";
            }
        }

        // ============ METODER ============

        /// <summary>
        /// Uppdaterar alla properties när bokningen ändras
        /// </summary>
        public void Refresh()
        {
            OnPropertyChanged(nameof(BookingStatusText));
            OnPropertyChanged(nameof(BookingStatusColor));
            OnPropertyChanged(nameof(ArrivalTimeText));
            OnPropertyChanged(nameof(HasArrivalTime));
            OnPropertyChanged(nameof(CustomerName));
            OnPropertyChanged(nameof(GuestCountText));
            OnPropertyChanged(nameof(IsStatusConfirmed));
            OnPropertyChanged(nameof(IsStatusArrived));
            OnPropertyChanged(nameof(IsStatusCompleted));
            OnPropertyChanged(nameof(LoyaltyPointsText));
            OnPropertyChanged(nameof(LoyaltyLevelText));
            OnPropertyChanged(nameof(LoyaltyLevelColor));
            OnPropertyChanged(nameof(HasSpecialRequests));
            OnPropertyChanged(nameof(SpecialRequestsText));
     
            // Nya properties för Stadie 2
            OnPropertyChanged(nameof(TotalOrderAmount));
            OnPropertyChanged(nameof(TotalOrderAmountText));
            OnPropertyChanged(nameof(HasOrders));
            OnPropertyChanged(nameof(HasNoOrders));
            OnPropertyChanged(nameof(OrderItems));
    
            // Properties för Takeaway
            OnPropertyChanged(nameof(IsTakeawayBooking));
            OnPropertyChanged(nameof(IsNotTakeawayBooking));
            
            // Property för att visa/dölja lojalitetsnivå
            OnPropertyChanged(nameof(ShouldShowLoyaltyLevel));

            // Nya properties för betalning och slut
            OnPropertyChanged(nameof(PaymentTimeText));
            OnPropertyChanged(nameof(EndTimeText));
     
            // Extra notifiering för computed properties som kan vara cachade
            OnPropertyChanged(nameof(TableName));
        }
    }
}