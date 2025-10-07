using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using System.Windows.Media;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel wrapper för Table med UI-specifika egenskaper
    /// </summary>
    public partial class TableViewModel : ObservableObject
    {
        private readonly Table _table;

        public TableViewModel(Table table)
        {
            _table = table;
        }

        // Exponera underliggande Table för kommandoparametrar
        public Table Table => _table;

        // Delegera alla Table-properties
        public int TableId => _table.TableId;
        public int NumberOfSeats => _table.NumberOfSeats;
        public Entities.Model.Table.TableStatus Status => _table.Status;
        public int TableNumber => _table.TableNumber;
        public int GridRow => _table.GridRow;
        public int GridColumn => _table.GridColumn;
        public ICollection<Order> Orders => _table.Orders;

        // UI-specifika computed properties
        public string Name => $"Bord {_table.TableNumber}";

        public string StatusText => _table.Status switch
        {
            Entities.Model.Table.TableStatus.Ledigt => "Ledigt",
            Entities.Model.Table.TableStatus.Bokat => "Bokat",
            Entities.Model.Table.TableStatus.Aktivt => "Aktivt",
            Entities.Model.Table.TableStatus.Betalt => "Betalt",
            _ => "Okänd"
        };

        public Brush StatusColor => _table.Status switch
        {
            Entities.Model.Table.TableStatus.Ledigt => new SolidColorBrush(Color.FromRgb(39, 174, 96)), // Grönt
            Entities.Model.Table.TableStatus.Bokat => new SolidColorBrush(Color.FromRgb(52, 152, 219)), // Blått
            Entities.Model.Table.TableStatus.Aktivt => new SolidColorBrush(Color.FromRgb(230, 126, 34)), // Orange
            Entities.Model.Table.TableStatus.Betalt => new SolidColorBrush(Color.FromRgb(149, 165, 166)), // Grått
            _ => new SolidColorBrush(Color.FromRgb(127, 140, 141))
        };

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
                .Where(b => b.Date == today && b.Status == Booking.BookingStatus.Bekräftad)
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
        /// Uppdatera alla properties när underliggande Table ändras
        /// </summary>
        public void Refresh()
        {
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(HasGuest));
            OnPropertyChanged(nameof(GuestInfo));
            OnPropertyChanged(nameof(TimeInfo));
            OnPropertyChanged(nameof(StatusDetails));
            OnPropertyChanged(nameof(AllergyInfo));
            OnPropertyChanged(nameof(HasAllergy));
        }
    }
}
