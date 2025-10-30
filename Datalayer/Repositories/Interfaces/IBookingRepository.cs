using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Booking? GetNoTracking(int bookingId);
        Booking? GetWithCustomer(int bookingId);
        void Update(Booking booking);
        IEnumerable<Booking> GetBookingsWithRelatedData(int restaurantId, DateOnly date);

        IEnumerable<Booking> GetCompletedBookings();


    }
}
