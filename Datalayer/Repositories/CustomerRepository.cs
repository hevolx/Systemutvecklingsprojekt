using Datalayer.Repositories.Interfaces;
using Entities.Model;

using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datalayer;


namespace Datalayer.Repositories
{
    public class CustomerRepository : Repository<Customer, RestoNationContext>, ICustomerRepository
    {
        public CustomerRepository(RestoNationContext context)
            : base(context)
        {
        }

        public void Update(Customer customer)
        {
            var existingEntry = Context.ChangeTracker.Entries<Customer>().FirstOrDefault(e => e.Entity.CustomerId == customer.CustomerId);
            if (existingEntry != null)
            {
                existingEntry.State = EntityState.Detached;
            }
            Context.Customers.Update(customer);
        }

        /// <summary>
        /// Hämtar endast kunder som är lojalitetsmedlemmar (LoyaltyLevel != None)
        /// LINQ-sats filtrerar bort kunder med LoyaltyLevel = None (-1)
        /// Inkluderar Restaurant för att kunna visa restaurangens namn
        /// </summary>
        public IEnumerable<Customer> GetCustomersWithLoyaltyLevel()
        {
            return Context.Customers
                .Include(c => c.Restaurant)
                .Where(c => c.LoyaltyLevel != Customer.Loyalty.None)
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToList();
        }

        /// <summary>
        /// Hämtar en kund med inkluderad Restaurant och Region
        /// </summary>
        public Customer? GetCustomerWithRestaurantAndRegion(int customerId)
        {
            return Context.Customers
                .Include(c => c.Restaurant)
                    .ThenInclude(r => r.Region)
                .FirstOrDefault(c => c.CustomerId == customerId);
        }

        /// <summary>
        /// Hämtar alla kunder med inkluderad Restaurant och Region
        /// </summary>
        public IEnumerable<Customer> GetAllCustomersWithRestaurantAndRegion()
        {
            return Context.Customers
                .Include(c => c.Restaurant)
                    .ThenInclude(r => r.Region)
                .ToList();
        }

        /// <summary>
        /// Söker efter kund baserat på telefonnummer med inkluderad Restaurant och Region
        /// </summary>
        public Customer? FindCustomerByPhoneNumberWithRestaurantAndRegion(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return null;

            return Context.Customers
                .AsNoTracking()
                .Include(c => c.Restaurant)
                    .ThenInclude(r => r.Region)
                .FirstOrDefault(c => c.PhoneNumber == phoneNumber);
        }

        /// <summary>
        /// Söker efter kund baserat på e-postadress med inkluderad Restaurant och Region
        /// </summary>
        public Customer? FindCustomerByEmailWithRestaurantAndRegion(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return Context.Customers
                .AsNoTracking()
                .Include(c => c.Restaurant)
                    .ThenInclude(r => r.Region)
                .FirstOrDefault(c => c.Email != null && c.Email.ToLower() == email.ToLower());
        }

        /// <summary>
        /// Söker efter kunder baserat på telefonnummer eller e-postadress med inkluderad Restaurant och Region
        /// Filtrerar endast lojalitetsmedlemmar för GDPR-överensstämmelse
        /// </summary>
        public IEnumerable<Customer> SearchCustomersWithRestaurantAndRegion(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return Enumerable.Empty<Customer>();

            string lowerSearchTerm = searchTerm.ToLower();

            return Context.Customers
                .AsNoTracking()
                .Include(c => c.Restaurant)
                    .ThenInclude(r => r.Region)
                .Where(c => 
                    c.IsLoyaltyMember && // Filter only loyalty members
                    ((c.PhoneNumber != null && c.PhoneNumber.Contains(searchTerm)) ||
                    (c.Email != null && c.Email.ToLower().Contains(lowerSearchTerm))))
                .ToList();
        }
    }
}

