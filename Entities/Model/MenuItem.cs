using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }

        // * -> 1 (många MenuItems per Restaurant)
        //public int RestaurantId { get; set; }
        //public Restaurant Restaurant { get; set; } = null!;

        public required string Name { get; set; }
        public required decimal Price { get; set; }
        public required decimal VAT { get; set; }
        public MenuItemCategory Category { get; set; }
        
        /// <summary>
        /// Indikerar om drycken innehåller alkohol (endast för Dryck-kategori)
        /// </summary>
        public bool IsAlcoholic { get; set; } = false;

        public enum MenuItemCategory
        {
            Middag,
            Lunch,
            Dryck,
            Alkoholdryck
        }

        // 1 -> * (MenuItem har många OrderItems)
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
