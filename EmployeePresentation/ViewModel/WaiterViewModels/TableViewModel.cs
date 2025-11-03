using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using System.Windows.Media;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel wrapper för Table med UI-specifika egenskaper
    /// </summary>
    public partial class TableViewModel : ObservableObject
    {
        private readonly Table _table;

        // UI-specifika properties för filtrering
        [ObservableProperty]
        private bool? isAvailableForSlot;

        [ObservableProperty]
        private bool isMatchingCapacity;

        [ObservableProperty]
        private bool isSelectedForBooking;

        public TableViewModel(Table table)
        {
            _table = table;
        }

        // Exponera underliggande Table för kommandoparametrar
        public Table Table => _table;

        // Delegera alla Table-properties
        public int TableId => _table.TableId;
        public int NumberOfSeats => _table.NumberOfSeats;
        public Table.TableStatus Status => _table.Status;
        public int TableNumber => _table.TableNumber;
        public int GridRow => _table.GridRow;
        public int GridColumn => _table.GridColumn;
        public ICollection<Order> Orders => _table.Orders;
        public ICollection<Booking> Bookings => _table.Bookings;

        // UI-specifika computed properties
        public string Name => $"Bord {_table.TableNumber}";

        public string StatusText => IsSelectedForBooking ? "Valt" :
            IsAvailableForSlot switch
            {
                true when IsMatchingCapacity => "Tillgänglig ✓",
                true when !IsMatchingCapacity => "För litet −",
                false => "Upptagen ✕",
                _ => _table.Status switch
                {
                    Table.TableStatus.Ledigt => "Ledigt",
                    Table.TableStatus.Bokat => "Bokat⏳",
                    Table.TableStatus.Aktivt => "Aktivt⚡",
                    Table.TableStatus.Betalt => "Betalt $",
                    _ => "Okänd"
                }
            };

        public Brush StatusColor => IsSelectedForBooking ? new SolidColorBrush(Color.FromRgb(163, 177, 138)) : // Olivgrön för valt bord
            IsAvailableForSlot switch
            {
                true when IsMatchingCapacity => new SolidColorBrush(Color.FromRgb(163, 177, 138)),    // Grön för tillgänglig och rätt storlek
                true when !IsMatchingCapacity => new SolidColorBrush(Color.FromRgb(230, 126, 34)), // Gul för tillgänglig men fel storlek
                false => new SolidColorBrush(Color.FromRgb(192, 57, 43)),                         // Röd för upptagen
                _ => _table.Status switch                                                        // Annars, visa normal status
                {
                    Table.TableStatus.Ledigt => new SolidColorBrush(Color.FromRgb(163, 177, 138)), // Olivgrön
                    Table.TableStatus.Bokat => new SolidColorBrush(Color.FromRgb(16, 44, 72)), // Mörkblå
                    Table.TableStatus.Aktivt => new SolidColorBrush(Color.FromRgb(230, 126, 34)), // Mörk orange
                    Table.TableStatus.Betalt => new SolidColorBrush(Color.FromRgb(85, 85, 110)), // Grå med blåton
                    _ => new SolidColorBrush(Color.FromRgb(85, 85, 110))
                }
            };

        public Brush BorderBrush => IsSelectedForBooking ? new SolidColorBrush(Color.FromRgb(46, 46, 46)) : Brushes.Transparent;

        public string SeatsInfo => $"Platser: {_table.NumberOfSeats}";

        public string GuestInfo
        {
            get
            {
                var activeOrder = _table.Orders?.FirstOrDefault(o => !o.IsPaid);
                if (activeOrder == null) return string.Empty;

                // Om det finns en aktiv order, visa gästinformation
                return "Gäster närvarande";
            }
        }

        public bool HasGuest => _table.Orders?.Any(o => !o.IsPaid) ?? false;

        public string TimeInfo
        {
            get
            {
                var activeOrder = _table.Orders?.FirstOrDefault(o => !o.IsPaid);
                if (activeOrder == null) return "Ingen aktiv beställning";

                var elapsed = DateTime.UtcNow - activeOrder.CreatedAt;
                return $"Tid: {elapsed.Hours:D2}:{elapsed.Minutes:D2}";
            }
        }

        public string StatusDetails
        {
            get
            {
                return _table.Status switch
                {
                    Entities.Model.Table.TableStatus.Ledigt => "Redo för gäster",
                    Entities.Model.Table.TableStatus.Bokat => GetBookingDetails(),
                    Entities.Model.Table.TableStatus.Aktivt => $"Order total: {(_table.Orders?.Where(o => !o.IsPaid).Sum(o => o.TotalAmount) ?? 0):C}",
                    Entities.Model.Table.TableStatus.Betalt => "Väntar på att lämna",
                    _ => string.Empty
                };
            }
        }

        /// <summary>
        /// Hämtar bokningsdetaljer för bordet
        /// </summary>
        private string GetBookingDetails()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            
            var todaysBookings = _table.Bookings?
                .Where(b => b.Date == today && b.Status == Booking.BookingStatus.Bokat)
                .OrderBy(b => b.TimeSlot)
                .ToList();

            if (todaysBookings == null || !todaysBookings.Any())
                return "Reservation aktiv";

            // Hitta nästa bokning
            TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
            var nextBooking = todaysBookings.FirstOrDefault(b => b.TimeSlot > now);

            if (nextBooking != null)
            {
                return $"Bokad kl {nextBooking.TimeSlot:HH:mm} ({nextBooking.NumberOfGuests} gäster)";
            }

            return "Reservation aktiv";
        }

        public string AllergyInfo
        {
            get
            {
                // Detta är en placeholder - du kan implementera logik
                // för att hitta allergiinformation från kundens bokning/order
                // Returerar tom sträng om ingen allergi finns
                return string.Empty;
            }
        }

        public bool HasAllergy => !string.IsNullOrEmpty(AllergyInfo);

        /// <summary>
        /// Indikerar om bordet är klickbart för bokning (endast tillgängliga bord med rätt kapacitet)
        /// </summary>
        public bool IsClickableForBooking => IsAvailableForSlot switch
        {
            true when IsMatchingCapacity => true,
            _ => false
        };

        /// <summary>
        /// Uppdaterar status för bordet baserat på tillgänglighet för en tidsslot
        /// </summary>
        public void UpdateAvailabilityStatus(bool isAvailable, int requiredSeats)
        {
            IsAvailableForSlot = isAvailable;
            IsMatchingCapacity = _table.NumberOfSeats >= requiredSeats;
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(IsClickableForBooking));
        }

        /// <summary>
        /// Uppdatera alla properties när underliggande Table ändras
        /// </summary>
        public void Refresh()
        {
            // Återställ filtreringsstatus
            IsAvailableForSlot = null;
            IsMatchingCapacity = false;
            IsSelectedForBooking = false; // Återställ valstatus

            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(HasGuest));
            OnPropertyChanged(nameof(GuestInfo));
            OnPropertyChanged(nameof(TimeInfo));
            OnPropertyChanged(nameof(StatusDetails));
            OnPropertyChanged(nameof(AllergyInfo));
            OnPropertyChanged(nameof(HasAllergy));
            OnPropertyChanged(nameof(IsClickableForBooking));
        }

        partial void OnIsSelectedForBookingChanged(bool value)
        {
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(BorderBrush));
        }
    }
}
