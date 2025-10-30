using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class BookingRepository : Repository<Booking, RestoNationContext>, IBookingRepository
    {
        public BookingRepository(RestoNationContext context)
            : base(context)
        {
        }

        public Booking? GetNoTracking(int bookingId)
        {
            return Context.Bookings
                .AsNoTracking()
                .FirstOrDefault(b => b.BookingId == bookingId);
        }

        public Booking? GetWithCustomer(int bookingId)
        {
            return Context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Table)
                .FirstOrDefault(b => b.BookingId == bookingId);
        }

        public void Update(Booking booking)
        {
            // Detach any existing tracked entity with the same key
            var existingEntry = Context.ChangeTracker.Entries<Booking>()
                .FirstOrDefault(e => e.Entity.BookingId == booking.BookingId);
            
            if (existingEntry != null)
            {
                existingEntry.State = EntityState.Detached;
            }

            Context.Bookings.Update(booking);
        }

        /// <summary>
        /// Hämtar bokningar för en restaurang och datum med alla relaterade entiteter
        /// Inkluderar Customer, Employee, Restaurant, Table och Orders för komplett data
        /// Använder AsNoTracking() för att alltid hämta färsk data från databasen
        /// </summary>
        public IEnumerable<Booking> GetBookingsWithRelatedData(int restaurantId, DateOnly date)
        {
            return Context.Bookings
                .AsNoTracking()                     // Hämta färsk data utan EF-cachning
                .Include(b => b.Customer)           // Inkludera kund
                .Include(b => b.Employee)           // Inkludera servitör som skapade bokningen
                .Include(b => b.Restaurant)         // Inkludera restaurang
                .Include(b => b.Table)              // Inkludera bord
                .Include(b => b.Orders)             // Inkludera orders
                    .ThenInclude(o => o.OrderItems) // Inkludera orderitems
                        .ThenInclude(oi => oi.MenuItem) // Inkludera menyobjekt
                .Where(b => b.RestaurantId == restaurantId && b.Date == date)
                .ToList();
        }

        
        // Hämta alla aktiva och betalda(genomförda) bokningar för admin
        public IEnumerable<Booking> GetCompletedBookings()
        {
            /*return Context.Bookings
                .Where(b => b.Status == Booking.BookingStatus.Avslutad)
                .Include(b => b.Customer)
                .Include(b => b.Restaurant)
                .Include(b => b.Table)
                .ToList();*/

            return Context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Restaurant)
                .Include(b => b.Table)
                .ToList();

        }
    }
}
