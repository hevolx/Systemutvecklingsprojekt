using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        // * -> 1 (många Bookings per Customer)
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        // * -> 1 (många Bookings per Employee) - Anställd som skapade bokningen
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public required DateOnly Date { get; set; }
        public int NumberOfGuests { get; set; }
        public BookingType Type { get; set; }
        public DeliveryService? Delivery { get; set; }

        public enum BookingType
        {
            Dinner,
            Takeaway
        }
        public enum DeliveryService
        {
            Foodora,
            UberEats,
            Wolt
        }
    }
}
