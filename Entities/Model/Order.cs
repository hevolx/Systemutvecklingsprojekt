using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Entities.Model
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        // * -> 1 (många Orders per Employee)
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; } = null!; // Navigation property laddas via Include()

        // * -> 1 (många Orders per Table)
        public int? TableId { get; set; }
        public Table? Table { get; set; } = null!;

        // * -> 1 (många Orders per Booking) - NY RELATION
        public int? BookingId { get; set; }
        public Booking? Booking { get; set; }

        // 1 -> * (Order har många OrderItems)
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAt { get; set; }
        public bool IsPaid { get; set; } = false;

        /// <summary>
        /// Beräknad property för totalsumma
        /// </summary>
        public decimal TotalAmount => OrderItems?.Sum(oi => oi.TotalIncVat) ?? 0;

        /// <summary>
        /// Dricks som lagts till på denna order (sparas när order är betald)
        /// </summary>
        public decimal TipAmount { get; set; } = 0;

        /// <summary>
        /// Totalpris inklusive dricks
        /// </summary>
        public decimal TotalWithTip => TotalAmount + TipAmount;
    }
}
