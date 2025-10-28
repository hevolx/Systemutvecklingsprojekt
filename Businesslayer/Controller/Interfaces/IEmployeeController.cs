using Entities.Model;
using Entities.Model.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IEmployeeController
    {
        Employee GetEmployeeStandardRestaurant(int employeeId);
        
        void AddWaiter(Waiter waiter, string plainPassword, int createdByEmployeeId);
        
        IEnumerable<Waiter> GetAllWaiters();
       
        void DeleteWaiter(int employeeId, int deletedByEmployeeId);
            
        void UpdateWaiter(Waiter waiter, int updatedByEmployeeId);
        
        IEnumerable<Customer> GetAllCustomers();

        void DeleteCustomer(int customerId, int deletedByEmployeeId);

        IEnumerable<Booking> GetCompletedBookings();
        IEnumerable<Restaurant> GetAllRestaurants();
    }
}
