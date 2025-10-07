using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class Table
    {
        [Key]
        public int TableId { get; set; }

        // * -> 1 (många Tables per Restaurant)
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        // 1 -> * (en Table kan ha flera Orders över tid)
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public required int NumberOfSeats { get; set; }
        public TableStatus Status { get; set; }

        // Position på bordskarta och bordsnummer (endast för UI)
        [NotMapped]
        public int TableNumber { get; set; } // UI-räknare för varje restaurang
        public int GridRow { get; set; }
        public int GridColumn { get; set; }

        public enum TableStatus
        {
            Ledigt, // Ingen bokning vid tillfället på bordet
            Bokat, // Bokning ligger på bordet
            Aktivt, // Kund sitter vid bordet
            Betalt // Kund har betalat, men har inte lämnat bordet än. Därmed inte ledigt.
        }

    }
}
