using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        void Update(Customer customer);
        
        /// <summary>
        /// Hämtar endast kunder som är lojalitetsmedlemmar (LoyaltyLevel != None)
        /// Följer GDPR genom att endast hämta kunder som aktivt valt att gå med i lojalitetsprogrammet
        /// </summary>
        IEnumerable<Customer> GetCustomersWithLoyaltyLevel();
        
        /// <summary>
        /// Hämtar en kund med inkluderad Restaurant och Region
        /// </summary>
        Customer? GetCustomerWithRestaurantAndRegion(int customerId);
        
        /// <summary>
        /// Hämtar alla kunder med inkluderad Restaurant och Region
        /// </summary>
        IEnumerable<Customer> GetAllCustomersWithRestaurantAndRegion();
        
        /// <summary>
        /// Söker efter kund baserat på telefonnummer med inkluderad Restaurant och Region
        /// </summary>
        Customer? FindCustomerByPhoneNumberWithRestaurantAndRegion(string phoneNumber);
        
        /// <summary>
        /// Söker efter kund baserat på e-postadress med inkluderad Restaurant och Region
        /// </summary>
        Customer? FindCustomerByEmailWithRestaurantAndRegion(string email);
        
        /// <summary>
        /// Söker efter kunder baserat på telefonnummer eller e-postadress med inkluderad Restaurant och Region
        /// </summary>
        IEnumerable<Customer> SearchCustomersWithRestaurantAndRegion(string searchTerm);
    }
}
