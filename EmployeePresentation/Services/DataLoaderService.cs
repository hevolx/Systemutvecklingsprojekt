using Businesslayer;
using Businesslayer.Controller;
using Entities.Model;
using Entities.Model.Employees;
using EmployeePresentation.Helpers;
using System.Windows;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att ladda data från controllers
    /// Följer Facade pattern - förenklar åtkomst till olika controllers
    /// Använder LoggingHelper för att automatiskt hämta inloggad användare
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
            _menuItemController = ControllerLoaderService._menuItemController;
            _tableController = ControllerLoaderService._tableController;
            _bookingController = ControllerLoaderService._bookingController;
            _customerController = ControllerLoaderService._customerController;
            _orderController = ControllerLoaderService._orderController;
            _restaurantMenuItemController = new RestaurantMenuItemController();
        }

        #region Waiter Management

        /// <summary>
        /// Lägger till servitör med explicit employeeId
        /// </summary>
        public void AddWaiter(Waiter waiter, string plainPassword, int createdByEmployeeId)
        {
            _employeeController.AddWaiter(waiter, plainPassword, createdByEmployeeId);
        }

        /// <summary>
        /// Lägger till servitör (använder inloggad användare automatiskt)
        /// </summary>
        public void AddWaiter(Waiter waiter, string plainPassword)
        {
            _employeeController.AddWaiter(waiter, plainPassword, LoggingHelper.GetCurrentEmployeeId());
        }

        public IEnumerable<Waiter> GetAllWaiters()
        {
            return _employeeController.GetAllWaiters();  
        }

        /// <summary>
        /// Tar bort servitör med explicit employeeId
        /// </summary>
        public void DeleteWaiter(int employeeId, int deletedByEmployeeId)
        {
            _employeeController.DeleteWaiter(employeeId, deletedByEmployeeId);
        }

        /// <summary>
        /// Tar bort servitör (använder inloggad användare automatiskt)
        /// </summary>
        public void DeleteWaiter(int employeeId)
        {
            _employeeController.DeleteWaiter(employeeId, LoggingHelper.GetCurrentEmployeeId());
        }

        /// <summary>
        /// Uppdaterar servitör med explicit employeeId
        /// </summary>
        public void UpdateWaiter(Waiter waiter, int updatedByEmployeeId)
        {
            _employeeController.UpdateWaiter(waiter, updatedByEmployeeId);
        }

        /// <summary>
        /// Uppdaterar servitör (använder inloggad användare automatiskt)
        /// </summary>
        public void UpdateWaiter(Waiter waiter)
        {
            _employeeController.UpdateWaiter(waiter, LoggingHelper.GetCurrentEmployeeId());
        }

        #endregion

        

        

        #region Customer Management

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _employeeController.GetAllCustomers();
        }

        /// <summary>
        /// Hämtar endast kunder som är lojalitetsmedlemmar (LoyaltyLevel != None)
        /// Används för att visa kunder i kundregistret (GDPR-kompatibel)
        /// </summary>
        public IEnumerable<Customer> GetCustomersWithLoyaltyLevel()
        {
            return _customerController.GetCustomersWithLoyaltyLevel();
        }

        /// <summary>
        /// Skapar kund med explicit employeeId
        /// </summary>
        public void CreateCustomer(Customer customer, int employeeId)
        {
            _customerController.CreateCustomer(customer, employeeId);
        }

        /// <summary>
        /// Skapar kund (använder inloggad användare automatiskt)
        /// </summary>
        public void CreateCustomer(Customer customer)
        {
            _customerController.CreateCustomer(customer, LoggingHelper.GetCurrentEmployeeId());
        }

        /// <summary>
        /// Uppdaterar kund med explicit employeeId
        /// </summary>
        public void UpdateCustomer(Customer customer, int employeeId)
        {
            _customerController.UpdateCustomer(customer, employeeId);
        }

        /// <summary>
        /// Uppdaterar kund (använder inloggad användare automatiskt)
        /// </summary>
        public void UpdateCustomer(Customer customer)
        {
            _customerController.UpdateCustomer(customer, LoggingHelper.GetCurrentEmployeeId());
        }

        /// <summary>
        /// Tar bort kund med explicit employeeId
        /// </summary>
        public void RemoveCustomer(Customer customer, int employeeId)
        {
            _customerController.RemoveCustomer(customer, employeeId);
        }

        /// <summary>
        /// Tar bort kund (använder inloggad användare automatiskt)
        /// </summary>
        public void RemoveCustomer(Customer customer)
        {
            _customerController.RemoveCustomer(customer, LoggingHelper.GetCurrentEmployeeId());
        }

        /// <summary>
        /// Tar bort kund med explicit employeeId
        /// </summary>
        public void DeleteCustomer(int customerId, int deletedByEmployeeId)
        {
            _employeeController.DeleteCustomer(customerId, deletedByEmployeeId);
        }

        /// <summary>
        /// Tar bort kund (använder inloggad användare automatiskt)
        /// </summary>
        public void DeleteCustomer(int customerId)
        {
            _employeeController.DeleteCustomer(customerId, LoggingHelper.GetCurrentEmployeeId());
        }

        #endregion

        #region Booking Management

        /// <summary>
        /// Lägger till bokning med explicit employeeId
        /// </summary>
        public void AddBooking(Booking booking, int employeeId)
        {
            _bookingController.AddBooking(booking, employeeId);
        }

        /// <summary>
        /// Lägger till bokning (använder inloggad användare automatiskt)
        /// </summary>
        public void AddBooking(Booking booking)
        {
            _bookingController.AddBooking(booking, LoggingHelper.GetCurrentEmployeeId());
        }

        /// <summary>
        /// Uppdaterar bokning med explicit employeeId
        /// </summary>
        public void UpdateBooking(Booking booking, int employeeId)
        {
            _bookingController.UpdateBooking(booking, employeeId);
        }

        /// <summary>
        /// Uppdaterar bokning (använder inloggad användare automatiskt)
        /// </summary>
        public void UpdateBooking(Booking booking)
        {
            _bookingController.UpdateBooking(booking, LoggingHelper.GetCurrentEmployeeId());
        }

        #endregion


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
        /// <summary>
        /// Lägger till menyobjekt med explicit employeeId
        /// </summary>
        public void AddMenuItem(MenuItem item, int employeeId)
        {
            _menuItemController.AddMenuItem(item, employeeId);
        }

        /// <summary>
        /// Lägger till menyobjekt (använder inloggad användare automatiskt)
        /// </summary>
        public void AddMenuItem(MenuItem item)
        {
            _menuItemController.AddMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
        }
        #endregion

        #region READ
        public IEnumerable<MenuItem> GetMenuItems() 
        {
            return _menuItemController.GetActiveMenuItems();
        }
        #endregion

        #region UPDATE
        /// <summary>
        /// Uppdaterar menyobjekt med explicit employeeId
        /// </summary>
        public void UpdateMenuItem(MenuItem item, int employeeId)
        {
            _menuItemController.UpdateMenuItem(item, employeeId);
        }

        /// <summary>
        /// Uppdaterar menyobjekt (använder inloggad användare automatiskt)
        /// </summary>
        public void UpdateMenuItem(MenuItem item)
        {
            _menuItemController.UpdateMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
        }
        #endregion

        #region DELETE
        /// <summary>
        /// Tar bort menyobjekt (soft delete) med explicit employeeId
        /// </summary>
        public void DeleteMenuItem(MenuItem item, int employeeId)
        {
            _menuItemController.SoftDeleteMenuItem(item, employeeId);
        }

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
        /// Tar bort menyobjekt (soft delete) - använder inloggad användare automatiskt
        /// </summary>
        public void DeleteMenuItem(MenuItem item)
        {
            _menuItemController.SoftDeleteMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
        }
        #endregion

    }
}
