using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Entities.Model.Booking;
using static Entities.Model.Logging;

namespace Datalayer.Repositories
{
    public class AdminRepository : Repository<Admin, RestoNationContext>, IAdminRepository
    {
        public AdminRepository(RestoNationContext context)
            : base(context)
        {
        }
        // Add Admin specific query methods here if needed, using strongly typed Context.
        // Example:
        // public IEnumerable<Admin> GetActiveAdmins() => Context.Set<Admin>().Where(a => a.IsActive);

        public IEnumerable<Admin> GetAllWithRestaurant()
        {
            return Context.Set<Admin>()
                .Include(a => a.Restaurant)
                .ThenInclude(r => r.Region)
                .ToList();
        }

        // Only Admins can update waiters
        public void UpdateWaiter(Waiter waiter)
        {
            if (waiter == null)
                throw new ArgumentNullException(nameof(waiter));

            var keyName = Context.Model.FindEntityType(typeof(Waiter))?
                .FindPrimaryKey()?
                .Properties
                .Select(x => x.Name)
                .SingleOrDefault();

            if (keyName != null)
            {
                var keyValue = typeof(Waiter).GetProperty(keyName)?.GetValue(waiter);

                var existingEntity = Context.Set<Waiter>().Local
                    .FirstOrDefault(e =>
                    {
                        var existingKey = typeof(Waiter).GetProperty(keyName)?.GetValue(e);
                        return existingKey != null && existingKey.Equals(keyValue);
                    });

                if (existingEntity != null)
                    Context.Entry(existingEntity).State = EntityState.Detached;
            }

            Context.Attach(waiter);
            Context.Entry(waiter).State = EntityState.Modified;
        }

        public void DeleteCustomer(int customerId, int deletedByEmployeeId)
        {
            var customer = Context.Customers
                .Include(c => c.Bookings)
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (customer == null)
                return;

            // Hämta alla bokningar kopplade till kunden
            var bookings = customer.Bookings.ToList();

            // Kolla om det finns aktiva bokningar (alla utom avbokade)
            bool hasActiveBookings = bookings.Any(b => b.Status != BookingStatus.Avbokad);

            if (hasActiveBookings)
            {
                throw new InvalidOperationException("Kunden kan inte tas bort eftersom den har bokningar kopplade till sig.");
            }

            // Ta bort alla avbokade bokningar
            foreach (var booking in bookings.Where(b => b.Status == BookingStatus.Avbokad).ToList())
            {
                Context.Bookings.Remove(booking);
            }

            // Ta bort kunden
            Context.Customers.Remove(customer);
            Context.SaveChanges();

            // Logga händelsen
            var employee = Context.Employees.FirstOrDefault(e => e.EmployeeId == deletedByEmployeeId);
            string logMessage = $"Kund '{customer.FirstName} {customer.LastName}' (ID: {customerId}) borttagen av {employee?.FirstName} {employee?.LastName}";
            Context.Loggings.Add(new Logging
            {
                EmployeeId = deletedByEmployeeId,
                Module = LoggingModule.Customer,
                Event = logMessage, 
                DateTime = DateTime.Now 
            });
            Context.SaveChanges();
        }

        public void UpdateAdmin(Admin admin)
        {
            if (admin == null)
                throw new ArgumentNullException(nameof(admin));

            // Detach any existing tracked entity with the same key
            var existingEntity = Context.Set<Admin>().Local
                .FirstOrDefault(e => e.EmployeeId == admin.EmployeeId);

            if (existingEntity != null)
                Context.Entry(existingEntity).State = EntityState.Detached;

            // Attach and mark as modified
            Context.Attach(admin);
            Context.Entry(admin).State = EntityState.Modified;
        }
    }
}
