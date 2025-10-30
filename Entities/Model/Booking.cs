using System.ComponentModel.DataAnnotations;

namespace Entities.Model
{
    /// <summary>
    /// Representerar en bokning i systemet
    /// Innehåller information om kund, restaurang, datum, tid och antal gäster
    /// </summary>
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
      
        // * -> 1 (många Bookings per Table) - Nytt fält
        public int? TableId { get; set; }
        public Table? Table { get; set; } = null!;

        // 1 -> * (en Booking kan ha flera Orders)
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public required DateOnly Date { get; set; }

        /// <summary>
        /// Tidpunkt för bokningen (17:00, 17:30, 18:00, 18:30, 19:00, 19:30, 20:00)
        /// </summary>
        public required TimeOnly TimeSlot { get; set; }

        public int NumberOfGuests { get; set; }
        public BookingType Type { get; set; }
        public DeliveryService? Delivery { get; set; } = null;

        /// <summary>
        /// Textfält för specialkost eller annan information om bokningen
        /// </summary>
        public string? SpecialRequests { get; set; }

        /// <summary>
        /// Status för bokningen
        /// </summary>
        public BookingStatus Status { get; set; } = BookingStatus.Bokat;

        public enum BookingType
        {
            Dinner,
            Lunch,
            Takeaway
        }

        public enum DeliveryService
        {
            Avhämtning,
            Foodora,
            UberEats,
            Wolt
        }

        public enum BookingStatus
        {
            Bokat,        // Bokningen är bekräftad (Stadie 1)
            Aktivt,       // Kunden har anlänt (Stadie 2)
            Betald,       // Betalning är genomförd och sittningen är klar (Stadie 3)
            Avslutad,     // Bokningen är betald och gäster har lämnat
            Avbokad       // Bokningen är avbokad
        }
    }
}
