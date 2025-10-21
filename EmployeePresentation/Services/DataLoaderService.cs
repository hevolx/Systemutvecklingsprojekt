using Businesslayer;
using Businesslayer.Controller;
using Businesslayer.Controller.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using EmployeePresentation.Helpers;
using System.Security;
using System.Windows;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.Services
{
	/// <summary>
	/// Service för att ladda data från controllers
	/// Följer Facade pattern - förenklar åtkomst till olika controllers
	/// Använder LoggingHelper för att automatiskt hämta inloggad användare
	/// Uppdaterad för att använda Dependency Injection istället för static service locator
	/// </summary>
	public partial class DataLoaderService : IDataLoaderService
	{
		private readonly ILoginController _loginController;
		private readonly IEmployeeController _employeeController;
		private readonly IRegionController _regionController;
		private readonly IRestaurantController _restaurantController;
		private readonly IMenuItemController _menuItemController; 
		private readonly ITableController _tableController;
		private readonly IBookingController _bookingController;
		private readonly ICustomerController _customerController;
		private readonly IOrderController _orderController;

		public DataLoaderService(
			ILoginController loginController,
			IEmployeeController employeeController,
			IRegionController regionController,
			IRestaurantController restaurantController,
			IMenuItemController menuItemController,
			ITableController tableController,
			IBookingController bookingController,
			ICustomerController customerController,
			IOrderController orderController)
		{
			_loginController = loginController;
			_employeeController = employeeController;
			_regionController = regionController;
			_restaurantController = restaurantController;
			_menuItemController = menuItemController;
			_tableController = tableController;
			_bookingController = bookingController;
			_customerController = customerController;
			_orderController = orderController;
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

		/// <summary>
		/// Tar bort menyobjekt (soft delete) - använder inloggad användare automatiskt
		/// </summary>
		public void DeleteMenuItem(MenuItem item)
		{
			_menuItemController.SoftDeleteMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
		}
		#endregion

		#region Public Wrapper Methods for Direct Controller Access
		// Dessa metoder exponerar controller-funktionalitet som används direkt av ViewModels
		
		/// <summary>
		/// Hittar ett ledigt bord för lunchbokning
		/// </summary>
		public Table? FindAvailableTableForLunch(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests)
		{
			return _bookingController.FindAvailableTableForLunch(restaurantId, date, timeSlot, numberOfGuests);
		}

		/// <summary>
		/// Hämtar alla regioner
		/// </summary>
		public IEnumerable<Region> GetAllRegions()
		{
			return _regionController.GetAllRegions();
		}

		/// <summary>
		/// Hämtar restauranger inom en region
		/// </summary>
		public IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId)
		{
			return _restaurantController.GetRestaurantsWithinRegion(regionId);
		}

		/// <summary>
		/// Hämtar tillgängliga tidslots för en restaurang
		/// </summary>
		public IEnumerable<TimeOnly> GetAvailableTimeSlots(int restaurantId, DateOnly date, int numberOfGuests)
		{
			return _bookingController.GetAvailableTimeSlots(restaurantId, date, numberOfGuests);
		}

		/// <summary>
		/// Söker efter kund baserat på telefonnummer
		/// </summary>
		public Customer? FindCustomerByPhoneNumber(string phoneNumber)
		{
			return _customerController.FindCustomerByPhoneNumber(phoneNumber);
		}

		/// <summary>
		/// Hämtar en anställd med standardrestaurang
		/// </summary>
		public Employee? GetEmployeeStandardRestaurant(int employeeId)
		{
			return _employeeController.GetEmployeeStandardRestaurant(employeeId);
		}

		/// <summary>
		/// Autentiserar en användare med SecureString password
		/// </summary>
		public Employee? AuthenticateUser(int employeeId, SecureString securePassword)
		{
			return _loginController.AuthenticateUser(employeeId, securePassword);
		}

		#endregion
	}
}
