using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }
        
        // * -> 1 (många OrderItem per Order)
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // * -> 1 (många OrderItem per MenuItem)
        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;

        public int Quantity { get; set; }

        [NotMapped] public decimal TotalExVat => MenuItem.Price * Quantity;
        [NotMapped] public decimal TotalIncVat => (MenuItem.Price + MenuItem.VAT) * Quantity;
    }
}
