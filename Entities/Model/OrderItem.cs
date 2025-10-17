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

        /// <summary>
        /// Totalpris exklusive moms (beräknas från Price som inkluderar moms)
        /// </summary>
        [NotMapped] 
        public decimal TotalExVat => (MenuItem.Price / (1 + (MenuItem.VAT / 100m))) * Quantity;

        /// <summary>
        /// Totalpris inklusive moms
        /// Eftersom Price redan inkluderar moms, multiplicerar vi bara med Quantity
        /// </summary>
        [NotMapped] 
        public decimal TotalIncVat => MenuItem.Price * Quantity;
    }
}
