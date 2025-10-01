using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        // * -> 1 (många Orders per Employee)
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        // * -> 1 (många Orders per Table)
        public int TableId { get; set; }
        public Table Table { get; set; } = null!;

        // 1 -> * (Order har många OrderItems)
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAt { get; set; }
    }
}
