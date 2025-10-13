using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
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

        public void Update(Booking booking)
        {
            Context.Bookings.Update(booking);
        }
    }
}
