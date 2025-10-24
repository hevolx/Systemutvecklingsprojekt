using Businesslayer;
using Businesslayer.Controller;
using Entities.Model;
using Entities.Model.Employees;
using System.Windows;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att ladda data från controllers
    /// Följer Facade pattern - förenklar åtkomst till olika controllers
    /// </summary>
    public partial class DataLoaderService
    {
        public readonly LoginController _loginController;
        public readonly EmployeeController _employeeController;
        public readonly RegionController _regionController;
        public readonly RestaurantController _restaurantController;
        public readonly MenuItemController _menuItemController; 
        public readonly TableController _tableController;
        public readonly BookingController _bookingController;
        public readonly CustomerController _customerController;
        public readonly OrderController _orderController;
        public readonly RestaurantMenuItemController _restaurantMenuItemController;


        public DataLoaderService()
        {
            _loginController = ControllerLoaderService._loginController;
            _employeeController = ControllerLoaderService._employeeController;
            _regionController = ControllerLoaderService._regionController;
            _restaurantController = ControllerLoaderService._restaurantController;
            _menuItemController = new MenuItemController();
            _tableController = ControllerLoaderService._tableController;
            _bookingController = ControllerLoaderService._bookingController;
            _customerController = ControllerLoaderService._customerController;
            _orderController = ControllerLoaderService._orderController;
            _restaurantMenuItemController = new RestaurantMenuItemController();
        }

        public void AddWaiter(Waiter waiter, string plainPassword)
        {
            _employeeController.AddWaiter(waiter, plainPassword);
        }

        public IEnumerable<Waiter> GetAllWaiters()
        {
            // through your controller ? repository ? EF
            return _employeeController.GetAllWaiters();  
        }

        public void DeleteWaiter(int employeeId)
        {
            _employeeController.DeleteWaiter(employeeId);
        }

        public void UpdateWaiter(Waiter waiter)
        {
            _employeeController.UpdateWaiter(waiter);
        }

        

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _employeeController.GetAllCustomers();
        }

        public void DeleteCustomer(int customerId)
        {
            _employeeController.DeleteCustomer(customerId);
        }




        /// <summary>
        /// Hämtar en restaurang med alla dess bord
        /// </summary>
        public Restaurant? GetRestaurantWithTables(int restaurantId)
        {
            return _restaurantController.GetRestaurantWithTables(restaurantId);
        }

        /// <summary>
        /// Hämtar alla bord för en restaurang
        /// </summary>
        public IEnumerable<Table> GetTablesForRestaurant(int restaurantId)
        {
            return _tableController.GetTablesByRestaurant(restaurantId);
        }

        /// <summary>
        /// Kontrollerar om borden behöver få positioner tilldelade
        /// </summary>
        public bool TablesNeedPositioning(IEnumerable<Table> tables)
        {
            return _tableController.TablesNeedPositioning(tables);
        }

        /* CRUD-metoder igen: */

        #region CREATE
        public void AddMenuItem(MenuItem item)
        {
            _menuItemController.AddMenuItem(item);
        }
        #endregion

        #region READ
        public IEnumerable<MenuItem> GetMenuItems() 
        {
            return _menuItemController.GetActiveMenuItems();
        }
        #endregion

        #region UPDATE
        public void UpdateMenuItem(MenuItem item)
        {
            _menuItemController.UpdateMenuItem(item);
        }
        #endregion

        #region DELETE
        public void DeleteMenuItem(MenuItem item)
        {
            _menuItemController.SoftDeleteMenuItem(item);
        }
        #endregion

        #region Restaurangspecifika menyer

        public IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId)
        {
            return _restaurantMenuItemController.GetMenuForRestaurant(restaurantId);
        }

        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return _restaurantMenuItemController.GetAllRestaurants();
        }

        public void AddRestaurantMenuItem(RestaurantMenuItem item)
        {
            _restaurantMenuItemController.AddRestaurantMenuItem(item);
        }

        public void AddLocalMenuItem(MenuItem item)
        {
            _restaurantMenuItemController.AddLocalMenuItem(item);
        }

        public void UpdateRestaurantMenuItem(RestaurantMenuItem item)
        {
            _restaurantMenuItemController.UpdateRestaurantMenuItem(item);
        }

        public void DeleteRestaurantMenuItem(RestaurantMenuItem item)
        {
            _restaurantMenuItemController.DeleteRestaurantMenuItem(item);
        }

        public void DeleteLocalMenuItem(MenuItem item)
        {
            _restaurantMenuItemController.DeleteLocalMenuItem(item);
        }

        #endregion


        /// <summary>
        /// Sparar bordpositioner till databasen
        /// </summary>
        public void SaveTablePositions(IEnumerable<Table> tables)
        {
            _tableController.UpdateTablePositions(tables);
        }
    }
}
