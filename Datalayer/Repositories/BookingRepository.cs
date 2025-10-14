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
    }
}
