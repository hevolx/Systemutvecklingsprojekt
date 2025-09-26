using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Table
    {
        [Key]
        public int TableId { get; set; }

        // * -> 1 (många Tables per Restaurant)
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        // 1 -> * (en Table kan ha flera Orders över tid)
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        // 1 -> * (en Table kan ha flera Bookings över tid)
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public required int NumberOfSeats { get; set; }
        public TableStatus Status { get; set; }

        public enum TableStatus
        {
            Reserved, // reserverat eller bokat
            Available, // Ledigt
            Active, // Aktivt
            Paid // Betalt
        }

    }
}
