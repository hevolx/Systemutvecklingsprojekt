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
    /// Ny prioriteringsordning: Bokningsstatus är primär källa → Orders som backup → Ledigt
    /// </summary>
    private TableStatus CalculateStatus()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
        
        // Hitta aktiv bokning (inom 2-timmars fönster idag)
        var activeBooking = Bookings?.FirstOrDefault(b =>
            b.Date == today &&
            b.TimeSlot <= now &&
            now < b.TimeSlot.AddHours(2) &&
            b.Status != Booking.BookingStatus.Avbokad &&
            b.Status != Booking.BookingStatus.Avslutad);
        
        // 1. PRIORITET: Bokning med Betald-status → Gäster har betalat men sitter kvar
        if (activeBooking?.Status == Booking.BookingStatus.Betald)
        {
            return TableStatus.Betalt;
        }
        
        // 2. PRIORITET: Aktiv bokning med Anlände-status → Gäster sitter vid bordet
        if (activeBooking?.Status == Booking.BookingStatus.Anlände)
        {
            // Kolla endast orders för DENNA aktiva bokning
            var hasUnpaidOrders = Orders?.Any(o => !o.IsPaid && o.BookingId == activeBooking.BookingId) == true;
            var hasPaidOrders = Orders?.Any(o => o.IsPaid && o.BookingId == activeBooking.BookingId) == true;
            
            // Om det finns betalda orders för denna bokning → Visa som Betalt
            if (hasPaidOrders)
                return TableStatus.Betalt;
            
            // Annars är bordet aktivt (oavsett om det finns orders eller inte)
            return TableStatus.Aktivt;
        }
        
        // 3. PRIORITET: Orders (backup om bokningsstatus inte är uppdaterad)
        // Endast kolla orders för aktiva bokningar idag (ej Avslutad/Avbokad)
        var activeBookingIds = Bookings?
            .Where(b => b.Date == today && 
                       b.Status != Booking.BookingStatus.Avbokad && 
                       b.Status != Booking.BookingStatus.Avslutad)
            .Select(b => b.BookingId)
            .ToHashSet();
        
        // Om det finns betalda orders för aktiva bokningar → Nota är klar
        if (Orders?.Any(o => o.IsPaid && activeBookingIds?.Contains(o.BookingId ?? -1) == true) == true)
            return TableStatus.Betalt;
        
        // Om det finns obetalda orders för aktiva bokningar → Gäster är aktiva
        if (Orders?.Any(o => !o.IsPaid && activeBookingIds?.Contains(o.BookingId ?? -1) == true) == true)
            return TableStatus.Aktivt;
        
        // 4. PRIORITET: Framtida/väntande bokning (Bokat-status)
        if (activeBooking?.Status == Booking.BookingStatus.Bokat)
            return TableStatus.Bokat;
        
        // 5. Standard: Ledigt
        return TableStatus.Ledigt;
    }

    public enum TableStatus
    {
        Ledigt, // Ingen bokning vid tillfället på bordet
        Bokat,  // Bokning ligger på bordet
        Aktivt, // Kund sitter vid bordet
        Betalt  // Kund har betalat, men har inte lämnat bordet än. Därmed inte ledigt.
    }

}
