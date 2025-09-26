using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Customer : User
    {
        [Key]
        public int CustomerId { get; set; }
        public Loyalty LoyaltyLevel { get; set; }
        public enum Loyalty
        {
            Bronze = 0,
            Silver = 40,
            Gold = 75
        }
        // 1 -> * (många Bookings per Customer)
        public ICollection<Booking> Bookings { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

    }
}
