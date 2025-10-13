using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Model;

/// <summary>
/// Representerar ett bord på en restaurang
/// </summary>
public class Table
{
    [Key]
    public int TableId { get; set; }

    // * -> 1 (många Tables per Restaurant)
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;

    public required int NumberOfSeats { get; set; }
    [NotMapped]
    public TableStatus Status => CalculateStatus();

    // Position på bordskarta och bordsnummer (endast för UI)
    [NotMapped]
    public int TableNumber { get; set; } // UI-räknare för varje restaurang
    public int GridRow { get; set; }
    public int GridColumn { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    // 1 -> * (en Table kan ha flera Bookings över tid)
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    /// <summary>
    /// Beräknar bordets status baserat på bokningar, orders och aktuell tid.
    /// Prioriteringsordning: Aktivt > Betalt > Bokat > Ledigt.
    /// </summary>
    private TableStatus CalculateStatus()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
        
        // 1. Om det finns obetalda orders: Aktivt
        if (Orders?.Any(o => !o.IsPaid) == true)
            return TableStatus.Aktivt;
        
        // 2. Om det finns betalda orders: Betalt
        if (Orders?.Any(o => o.IsPaid) == true)
            return TableStatus.Betalt;
        
        // 3. Om det finns bekräftade bokningar idag som överlappar nuvarande tid: Bokat
        // (En bokning överlappar om TimeSlot <= now < TimeSlot + 2 timmar)
        bool hasOverlappingBooking = Bookings?.Any(b =>
            b.Date == today &&
            b.Status == Booking.BookingStatus.Bekräftad &&
            b.TimeSlot <= now &&
            now < b.TimeSlot.AddHours(2)) == true;
        
        if (hasOverlappingBooking)
            return TableStatus.Bokat;
        
        // 4. Annars: Ledigt
        return TableStatus.Ledigt;
    }

    public enum TableStatus
    {
        Ledigt, // Ingen bokning vid tillfället på bordet
        Bokat, // Bokning ligger på bordet
        Aktivt, // Kund sitter vid bordet
        Betalt // Kund har betalat, men har inte lämnat bordet än. Därmed inte ledigt.
    }

}
