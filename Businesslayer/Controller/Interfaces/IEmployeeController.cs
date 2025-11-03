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
        
        #region RestaurantManager

        void AddRestaurantManager(RestaurantManager manager, string plainPassword, int createdByEmployeeId);

        IEnumerable<RestaurantManager> GetAllRestaurantManagers();

        void DeleteRestaurantManager(int employeeId, int deletedByEmployeeId);

        void UpdateRestaurantManager(RestaurantManager manager, int updatedByEmployeeId);

        #endregion

        #region Admin

        void AddAdmin(Admin admin, string plainPassword, int createdByEmployeeId);

        IEnumerable<Admin> GetAllAdmins();

        void DeleteAdmin(int employeeId, int deletedByEmployeeId);

        void UpdateAdmin(Admin admin, int updatedByEmployeeId);

        #endregion
        
        IEnumerable<Customer> GetAllCustomers();

        void DeleteCustomer(int customerId, int deletedByEmployeeId);

        IEnumerable<Booking> GetCompletedBookings();
        IEnumerable<Restaurant> GetAllRestaurants();
    }
}
