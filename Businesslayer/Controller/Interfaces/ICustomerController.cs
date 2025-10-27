using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface ICustomerController
    {

        void CreateCustomer(Customer? newCustomer, int employeeId);


         Customer? GetCustomer(int customerId);


         Customer? GetCustomerNoTracking(int customerId);


         IEnumerable<Customer> GetAllCustomers();


         IEnumerable<Customer> GetCustomersByRestaurant(int restaurantId);


         Customer? FindCustomerByPhoneNumber(string phoneNumber);


         Customer? FindCustomerByEmail(string email);


         IEnumerable<Customer> SearchCustomers(string searchTerm);


         bool AddLoyaltyPoints(int customerId, int points);


         bool DeductLoyaltyPoints(int customerId, int points);


         void UpdateCustomer(Customer? customer, int employeeId);


         void RemoveCustomer(Customer? selectedCustomer, int employeeId);


         IEnumerable<Customer> GetCustomersWithLoyaltyLevel();
    }
}
