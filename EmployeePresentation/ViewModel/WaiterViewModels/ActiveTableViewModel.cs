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
        private Booking _booking;
        private Table _table;

        [ObservableProperty]
        private bool isExpanded;

        public ActiveTableViewModel(Booking booking, Table table)
        {
            _booking = booking;
            _table = table;
        }

        // Exponera underliggande objekt med setter för att kunna uppdatera
        public Booking Booking 
        { 
            get => _booking;
            set
            {
                _booking = value;
                Refresh(); // Uppdatera alla properties automatiskt
            }
        }
        
        public Table Table 
        { 
            get => _table;
            set
            {
                _table = value;
                OnPropertyChanged(nameof(Table));
                OnPropertyChanged(nameof(TableName));
            }
        }

        // ============ MINIMAL VY - Alltid synlig ============
        
        public string TableName => $"Bord {_table.TableNumber}";

        public string BookingStatusText => _booking.Status switch
        {
            Booking.BookingStatus.Bokat => "BOKAT",
            Booking.BookingStatus.Anlände => "ANLÄNDE",
            Booking.BookingStatus.Nota => "NOTA",
            Booking.BookingStatus.Betald => "BETALD",
            Booking.BookingStatus.Avbokad => "AVBOKAD",
            _ => "OKÄND"
        };

        public Brush BookingStatusColor => _booking.Status switch
        {
            Booking.BookingStatus.Bokat => new SolidColorBrush(Color.FromRgb(52, 152, 219)),       // Blå
            Booking.BookingStatus.Anlände => new SolidColorBrush(Color.FromRgb(230, 126, 34)),     // Orange
            Booking.BookingStatus.Nota => new SolidColorBrush(Color.FromRgb(39, 174, 96)),         // Grön
            Booking.BookingStatus.Betald => new SolidColorBrush(Color.FromRgb(149, 165, 166)),     // Grå
            Booking.BookingStatus.Avbokad => new SolidColorBrush(Color.FromRgb(192, 57, 43)),      // Röd
            _ => new SolidColorBrush(Color.FromRgb(127, 140, 141))
        };

        public string ArrivalTimeText
        {
            get
            {
                // För lunch: visa alltid tiden (i alla stadier)
                if (_booking.Type == Booking.BookingType.Lunch)
                {
                    return _booking.Status switch
                    {
                        Booking.BookingStatus.Bokat => $"Ankomst: {_booking.TimeSlot:HH:mm} (1h)",
                        Booking.BookingStatus.Anlände => $"Drop-in: {_booking.TimeSlot:HH:mm} (1h)",
                        Booking.BookingStatus.Nota => $"Sittning: {_booking.TimeSlot:HH:mm} (1h)",
                        _ => string.Empty
                    };
                }
                
                // För middag: visa endast när status är Bokat
                return _booking.Status == Booking.BookingStatus.Bokat 
                    ? $"Ankomst: {_booking.TimeSlot:HH:mm} (2h)" 
                    : string.Empty;
            }
        }

        public bool HasArrivalTime => _booking.Type == Booking.BookingType.Lunch || _booking.Status == Booking.BookingStatus.Bokat;

        public string CustomerName => _booking.Customer?.FullName ?? "Okänd kund";

        public string GuestCountText => $"{_booking.NumberOfGuests} {(_booking.NumberOfGuests == 1 ? "gäst" : "gäster")}";

        // ============ EXPANDERAD VY - Stadie 1: Bokat ============
        
        public bool IsStatusConfirmed => _booking.Status == Booking.BookingStatus.Bokat;

        public string LoyaltyPointsText
        {
            get
            {
                if (_booking.Customer == null || !_booking.Customer.IsLoyaltyMember)
                    return "Ej medlem";

                int points = (int)_booking.Customer.LoyaltyLevel;
                return $"{points} poäng";
            }
        }

        public string LoyaltyLevelText => _booking.Customer?.LoyaltyLevel switch
        {
            Customer.Loyalty.Bronze => "BRONS",
            Customer.Loyalty.Silver => "SILVER",
            Customer.Loyalty.Gold => "GULD",
            _ => "INGEN"
        };

        public Brush LoyaltyLevelColor => _booking.Customer?.LoyaltyLevel switch
        {
            Customer.Loyalty.Bronze => new SolidColorBrush(Color.FromRgb(205, 127, 50)),   // Brons
            Customer.Loyalty.Silver => new SolidColorBrush(Color.FromRgb(192, 192, 192)),  // Silver
            Customer.Loyalty.Gold => new SolidColorBrush(Color.FromRgb(255, 215, 0)),      // Guld
            _ => new SolidColorBrush(Color.FromRgb(149, 165, 166))                          // Grå för ingen
        };

        public bool HasSpecialRequests => !string.IsNullOrWhiteSpace(_booking.SpecialRequests);

        public string SpecialRequestsText => _booking.SpecialRequests ?? string.Empty;

        // ============ EXPANDERAD VY - Stadie 2: Anlände ============
        
        public bool IsStatusArrived => _booking.Status == Booking.BookingStatus.Anlände;

        /// <summary>
        /// Hämtar alla obetalda orders för bordet och denna specifika bokning
        /// </summary>
        private IEnumerable<Order> GetUnpaidOrders()
        {
            return _table.Orders?.Where(o => !o.IsPaid && o.BookingId == _booking.BookingId) 
                ?? Enumerable.Empty<Order>();
        }

        /// <summary>
        /// Totalsumma för alla obetalda orders
        /// </summary>
        public decimal TotalOrderAmount
        {
            get
            {
                var unpaidOrders = GetUnpaidOrders();
                return unpaidOrders.Sum(o => o.TotalAmount);
            }
        }

        /// <summary>
        /// Formaterad totalsumma som text
        /// </summary>
        public string TotalOrderAmountText => $"Total: {TotalOrderAmount:F2} kr";

        /// <summary>
        /// Kontrollerar om bordet har någon order
        /// </summary>
        public bool HasOrders => GetUnpaidOrders().Any();

        /// <summary>
        /// Kontrollerar om bordet inte har någon order
        /// </summary>
        public bool HasNoOrders => !HasOrders;

        /// <summary>
        /// Lista över alla orderitems från alla obetalda orders
        /// </summary>
        public IEnumerable<OrderItemViewModel> OrderItems
        {
            get
            {
                var unpaidOrders = GetUnpaidOrders();
                var allOrderItems = unpaidOrders.SelectMany(o => o.OrderItems);
                return allOrderItems.Select(oi => new OrderItemViewModel(oi));
            }
        }

        // ============ EXPANDERAD VY - Stadie 3: Nota ============
        
        public bool IsStatusCompleted => _booking.Status == Booking.BookingStatus.Nota;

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
        }
    }
}
