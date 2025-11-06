using Businesslayer;
using Businesslayer.Controller;
using Businesslayer.Controller.Interfaces;
using Datalayer.Repositories.Interfaces;
using EmployeePresentation.Helpers;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using System.Security;
using System.Windows;
using static Entities.Model.Logging;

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
		private readonly IStatisticsController _statisticsController;
		private readonly ILoggingController _loggingController;
		private readonly IRestaurantMenuItemController _restaurantMenuItemController;

		public DataLoaderService(
			ILoginController loginController,
			IEmployeeController employeeController,
			IRegionController regionController,
			IRestaurantController restaurantController,
			IMenuItemController menuItemController,
			ITableController tableController,
			IBookingController bookingController,
			ICustomerController customerController,
			IOrderController orderController,
			IStatisticsController statisticsController,
			ILoggingController loggingController,
			IRestaurantMenuItemController restaurantMenuItemController)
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
			_statisticsController = statisticsController;
			_loggingController = loggingController;
			_restaurantMenuItemController = restaurantMenuItemController;
        }

        // Empty constructor for cases where controllers aren’t needed (like AdminViewModel)
        public DataLoaderService()
        {
            // Leave empty intentionally
        }


        #region Waiter Management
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
			DeleteWaiter(employeeId, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Uppdaterar servitör with explicit employeeId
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
			UpdateWaiter(waiter, LoggingHelper.GetCurrentEmployeeId());
		}

		#endregion

		#region RestaurantManager Management
		/// <summary>
		/// Lägger till restaurangchef med explicit employeeId
		/// </summary>
		public void AddRestaurantManager(RestaurantManager manager, string plainPassword, int createdByEmployeeId)
		{
			_employeeController.AddRestaurantManager(manager, plainPassword, createdByEmployeeId);
		}

		/// <summary>
		/// Lägger till restaurangchef (använder inloggad användare automatiskt)
		/// </summary>
		public void AddRestaurantManager(RestaurantManager manager, string plainPassword)
		{
			_employeeController.AddRestaurantManager(manager, plainPassword, LoggingHelper.GetCurrentEmployeeId());
		}

		public IEnumerable<RestaurantManager> GetAllRestaurantManagers()
		{
			return _employeeController.GetAllRestaurantManagers();
		}

		/// <summary>
		/// Tar bort restaurangchef med explicit employeeId
		/// </summary>
		public void DeleteRestaurantManager(int employeeId, int deletedByEmployeeId)
		{
			_employeeController.DeleteRestaurantManager(employeeId, deletedByEmployeeId);
		}

		/// <summary>
		/// Tar bort restaurangchef (använder inloggad användare automatiskt)
		/// </summary>
		public void DeleteRestaurantManager(int employeeId)
		{
			DeleteRestaurantManager(employeeId, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Uppdaterar restaurangchef med explicit employeeId
		/// </summary>
		public void UpdateRestaurantManager(RestaurantManager manager, int updatedByEmployeeId)
		{
			_employeeController.UpdateRestaurantManager(manager, updatedByEmployeeId);
		}

		/// <summary>
		/// Uppdaterar restaurangchef (använder inloggad användare automatiskt)
		/// </summary>
		public void UpdateRestaurantManager(RestaurantManager manager)
		{
			UpdateRestaurantManager(manager, LoggingHelper.GetCurrentEmployeeId());
		}

		#endregion

		#region Admin Management
		/// <summary>
		/// Lägger till admin med explicit employeeId
		/// </summary>
		public void AddAdmin(Admin admin, string plainPassword, int createdByEmployeeId)
		{
			_employeeController.AddAdmin(admin, plainPassword, createdByEmployeeId);
		}

		/// <summary>
		/// Lägger till admin (använder inloggad användare automatiskt)
		/// </summary>
		public void AddAdmin(Admin admin, string plainPassword)
		{
			_employeeController.AddAdmin(admin, plainPassword, LoggingHelper.GetCurrentEmployeeId());
		}

		public IEnumerable<Admin> GetAllAdmins()
		{
			return _employeeController.GetAllAdmins();
		}

		/// <summary>
		/// Tar bort admin med explicit employeeId
		/// </summary>
		public void DeleteAdmin(int employeeId, int deletedByEmployeeId)
		{
			_employeeController.DeleteAdmin(employeeId, deletedByEmployeeId);
		}

		/// <summary>
		/// Tar bort admin (använder inloggad användare automatiskt)
		/// </summary>
		public void DeleteAdmin(int employeeId)
		{
			DeleteAdmin(employeeId, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Uppdaterar admin med explicit employeeId
		/// </summary>
		public void UpdateAdmin(Admin admin, int updatedByEmployeeId)
		{
			_employeeController.UpdateAdmin(admin, updatedByEmployeeId);
		}

		/// <summary>
		/// Uppdaterar admin (använder inloggad användare automatiskt)
		/// </summary>
		public void UpdateAdmin(Admin admin)
		{
			UpdateAdmin(admin, LoggingHelper.GetCurrentEmployeeId());
		}

		#endregion

		#region Employee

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

		#region Customer

		/// <summary>
		/// Hämtar alla kunder
		/// </summary>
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
		/// Hämtar kund utan tracking (för redigering)
		/// </summary>
		public Customer? GetCustomerNoTracking(int customerId)
		{
			return _customerController.GetCustomerNoTracking(customerId);
		}

		/// <summary>
		/// Söker efter kund baserat på telefonnummer
		/// </summary>
		public Customer? FindCustomerByPhoneNumber(string phoneNumber)
		{
			return _customerController.FindCustomerByPhoneNumber(phoneNumber);
		}

		/// <summary>
		/// Söker efter kund baserat på e-postadress
		/// </summary>
		public Customer? FindCustomerByEmail(string email)
		{
			return _customerController.FindCustomerByEmail(email);
		}

        public void AddWaiter(Waiter waiter, string password, int restaurantId)
        {
            
            _employeeController.AddWaiter(waiter, password, restaurantId);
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
			CreateCustomer(customer, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Uppdaterar kund with explicit employeeId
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
			UpdateCustomer(customer, LoggingHelper.GetCurrentEmployeeId());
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
			RemoveCustomer(customer, LoggingHelper.GetCurrentEmployeeId());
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
			DeleteCustomer(customerId, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Lägger till lojalitetspoäng till kund
		/// </summary>
		public void AddLoyaltyPoints(int customerId, int pointsToAdd)
		{
			_customerController.AddLoyaltyPoints(customerId, pointsToAdd);
		}

		/// <summary>
		/// Drar av lojalitetspoäng från kund
		/// </summary>
		public bool DeductLoyaltyPoints(int customerId, int points)
		{
			return _customerController.DeductLoyaltyPoints(customerId, points);
		}

        #endregion

        #region Booking
        /// <summary>
        /// Hämtar bokningar för en restaurang per anställd och inom ett datumintervall
        /// </summary>

        public Dictionary<int, int> GetBookingsPerEmployee(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
            return _statisticsController.GetBookingsPerEmployee(restaurantId, startDate, endDate);
        }

		/// <summary>
		/// Hämtar bokning med kund-information
		/// </summary>
		public Booking? GetBooking(int bookingId)
		{
			return _bookingController.GetBooking(bookingId);
		}

		/// <summary>
		/// Hämtar bokningar för restaurang och datum
		/// </summary>
		public IEnumerable<Booking> GetBookingsByRestaurantAndDate(int restaurantId, DateOnly date)
		{
			return _bookingController.GetBookingsByRestaurantAndDate(restaurantId, date);
		}

		/// <summary>
		/// Hittar ett ledigt bord för lunchbokning
		/// </summary>
		public Table? FindAvailableTableForLunch(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests)
		{
			return _bookingController.FindAvailableTableForLunch(restaurantId, date, timeSlot, numberOfGuests);
		}

		/// <summary>
		/// Hämtar tillgängliga tidslots för en restaurang
		/// </summary>
		public IEnumerable<TimeOnly> GetAvailableTimeSlots(int restaurantId, DateOnly date, int numberOfGuests)
		{
			return _bookingController.GetAvailableTimeSlots(restaurantId, date, numberOfGuests);
		}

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
			AddBooking(booking, LoggingHelper.GetCurrentEmployeeId());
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
			UpdateBooking(booking, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Uppdaterar bokningsstatus
		/// </summary>
		public bool UpdateBookingStatus(int bookingId, Booking.BookingStatus newStatus)
		{
			return _bookingController.UpdateBookingStatus(bookingId, newStatus);
		}

		/// <summary>
		/// Markerar alla orders för en bokning som betalda
		/// </summary>
		public void MarkBookingOrdersAsPaid(int bookingId)
		{
			_orderController.MarkBookingOrdersAsPaid(bookingId);
		}

		#endregion

		#region Table

		/// <summary>
		/// Hämtar alla bord för en restaurang
		/// </summary>
		public IEnumerable<Table> GetTablesForRestaurant(int restaurantId)
		{
			return _tableController.GetTablesByRestaurant(restaurantId);
		}

		/// <summary>
		/// Hämtar alla bord för en restaurang (alias)
		/// </summary>
		public IEnumerable<Table> GetTablesByRestaurantId(int restaurantId)
		{
			return _tableController.GetTablesByRestaurantId(restaurantId);
		}

		/// <summary>
		/// Kontrollerar om borden behöver få positioner tilldelade
		/// </summary>
		public bool TablesNeedPositioning(IEnumerable<Table> tables)
		{
			return _tableController.TablesNeedPositioning(tables);
		}

		/// <summary>
		/// Kontrollerar om ett bord har orders
		/// </summary>
		public bool CheckIfTableHasOrders(int tableId)
		{
			return _orderController.CheckIfTableHasOrders(tableId);
		}

		#endregion

		#region Restaurant

		/// <summary>
		/// Hämtar en restaurang med alla dess bord
		/// </summary>
		public Restaurant? GetRestaurantWithTables(int restaurantId)
		{
			return _restaurantController.GetRestaurantWithTables(restaurantId);
		}

		/// <summary>
		/// Hämtar restauranger inom en region
		/// </summary>
		public IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId)
		{
			return _restaurantController.GetRestaurantsWithinRegion(regionId);
		}

		#endregion

		#region Region Management

		/// <summary>
		/// Hämtar alla regioner
		/// </summary>
		public IEnumerable<Region> GetAllRegions()
		{
			return _regionController.GetAllRegions();
		}

		#endregion

		#region MenuItem

		/// <summary>
		/// Hämtar alla menyobjekt (aktiva och inaktiva)
		/// </summary>
		public IEnumerable<MenuItem> GetAllMenuItems()
		{
			return _menuItemController.GetAllMenuItems();
		}

		/// <summary>
		/// Hämtar endast aktiva menyobjekt
		/// </summary>
		public IEnumerable<MenuItem> GetMenuItems()
		{
			return _menuItemController.GetActiveMenuItems();
		}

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
			AddMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
		}

		/// <summary>
		/// Uppdaterar menyobjekt with explicit employeeId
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
			UpdateMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
		}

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
			DeleteMenuItem(item, LoggingHelper.GetCurrentEmployeeId());
		}

		#endregion

		#region RestaurantMenuItem

		/// <summary>
		/// Hämtar alla restauranger
		/// </summary>
		public IEnumerable<Restaurant> GetAllRestaurants()
		{
			return _restaurantMenuItemController.GetAllRestaurants();
		}

		/// <summary>
		/// Hämtar menyobjekt för en restaurang
		/// </summary>
		public IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId)
		{
			return _restaurantMenuItemController.GetMenuForRestaurant(restaurantId);
		}

		/// <summary>
		/// Lägger till lokalt menyobjekt (global MenuItem)
		/// </summary>
		public void AddLocalMenuItem(MenuItem newMenuItem)
		{
			_restaurantMenuItemController.AddLocalMenuItem(newMenuItem);
		}

		/// <summary>
		/// Lägger till restaurang-specifikt menyobjekt
		/// </summary>
		public void AddRestaurantMenuItem(RestaurantMenuItem restaurantMenuItem)
		{
			_restaurantMenuItemController.AddRestaurantMenuItem(restaurantMenuItem);
		}

		/// <summary>
		/// Uppdaterar restaurang-specifikt menyobjekt
		/// </summary>
		public void UpdateRestaurantMenuItem(RestaurantMenuItem selectedItem)
		{
			_restaurantMenuItemController.UpdateRestaurantMenuItem(selectedItem);
		}

		/// <summary>
		/// Tar bort lokalt menyobjekt
		/// </summary>
		public void DeleteLocalMenuItem(MenuItem menuItem)
		{
			_restaurantMenuItemController.DeleteLocalMenuItem(menuItem);
		}

		/// <summary>
		/// Tar bort restaurang-specifikt menyobjekt
		/// </summary>
		public void DeleteRestaurantMenuItem(RestaurantMenuItem selectedItem)
		{
			_restaurantMenuItemController.DeleteRestaurantMenuItem(selectedItem);
		}

		#endregion

		#region Order

		/// <summary>
        /// Hämtar eller skapar en aktiv order
		/// </summary>
        public Order GetOrCreateActiveOrder(Booking booking)
		{
			return _orderController.GetOrCreateActiveOrder(booking);
		}

		/// <summary>
		/// Lägger till orderrad
		/// </summary>
		public void AddOrderItem(int orderId, int menuItemId, int quantity)
		{
			_orderController.AddOrderItem(orderId, menuItemId, quantity);
		}

		/// <summary>
		/// Hämtar obetalda orders för ett bord
		/// </summary>
		public IEnumerable<Order> GetUnpaidOrdersByTable(int tableId)
		{
			return _orderController.GetUnpaidOrdersByTable(tableId);
		}

		/// <summary>
		/// Beräknar totalsumma för orders
		/// </summary>
		public decimal CalculateTotalAmount(IEnumerable<Order> unpaidOrders)
		{
			// Implementera beräkning av totalsumma
			return unpaidOrders.Sum(o => o.OrderItems.Sum(oi => oi.Quantity * oi.MenuItem.Price));
		}

		/// <summary>
		/// Hämtar alla obetalda orders för en specifik bokning direkt från databasen
		/// </summary>
		public IEnumerable<Order> GetUnpaidOrdersByBooking(int bookingId)
		{
			return _orderController.GetUnpaidOrdersByBooking(bookingId);
		}

		/// <summary>
		/// Hämtar en order med alla dess OrderItems
		/// </summary>
		public Order? GetOrderById(int orderId)
		{
			return _orderController.GetOrderById(orderId);
		}

		#endregion

		#region Statistics - Bokningsstatistik

		public int GetTotalBookings(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetTotalBookings(restaurantId, startDate, endDate);
		}

		public Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetBookingsPerDay(restaurantId, startDate, endDate);
		}

		public Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetGuestsPerDay(restaurantId, startDate, endDate);
		}

		public Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetTablesPerDay(restaurantId, startDate, endDate);
		}

		public Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetBookingsPerHour(restaurantId, date);
		}

		public Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetGuestsPerHour(restaurantId, date);
		}

		public Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetTablesPerHour(restaurantId, date);
		}

		#endregion

		#region Statistics - Menystatistik

		public Dictionary<string, int> GetMenuItemsByCategory(
			int restaurantId,
			MenuItem.MenuItemCategory category,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top)
		{
			return _statisticsController.GetMenuItemsByCategory(restaurantId, category, startDate, endDate, count, top);
		}

		public Dictionary<string, int> GetDrinkItemsByAlcoholType(
			int restaurantId,
			bool isAlcoholic,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top)
		{
			return _statisticsController.GetDrinkItemsByAlcoholType(restaurantId, isAlcoholic, startDate, endDate, count, top);
		}

		public List<MenuItemDetailedStatistic> GetDetailedMenuItemsByCategory(
			int restaurantId,
			MenuItem.MenuItemCategory category,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top)
		{
			return _statisticsController.GetDetailedMenuItemsByCategory(restaurantId, category, startDate, endDate, count, top);
		}

		public List<MenuItemDetailedStatistic> GetDetailedDrinkItemsByAlcoholType(
			int restaurantId,
			bool isAlcoholic,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top)
		{
			return _statisticsController.GetDetailedDrinkItemsByAlcoholType(restaurantId, isAlcoholic, startDate, endDate, count, top);
		}

		#endregion

		#region Statistics - Försäljning per dag

		public Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
			int restaurantId,
			DateOnly? startDate,
			DateOnly? endDate,
			params MenuItem.MenuItemCategory[] categories)
		{
			return _statisticsController.GetMenuItemSalesPerDay(restaurantId, startDate, endDate, categories);
		}

		public Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetTotalSalesAmountPerDay(restaurantId, startDate, endDate);
		}

		public Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetFoodSalesAmountPerDay(restaurantId, startDate, endDate);
		}

		public Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetAlcoholicDrinkSalesAmountPerDay(restaurantId, startDate, endDate);
		}

		public Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetNonAlcoholicDrinkSalesAmountPerDay(restaurantId, startDate, endDate);
		}

		#endregion

		#region Statistics - Försäljning per timme

		public Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetTotalSalesAmountPerHour(restaurantId, date);
		}

		public Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetFoodSalesPerHour(restaurantId, date);
		}

		public Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetDrinkSalesPerHour(restaurantId, date);
		}

		public Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetFoodSalesAmountPerHour(restaurantId, date);
		}

		public Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetAlcoholicDrinkSalesAmountPerHour(restaurantId, date);
		}

		public Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
		{
			return _statisticsController.GetNonAlcoholicDrinkSalesAmountPerHour(restaurantId, date);
		}

		#endregion

		#region Statistics - Servitörsstatistik

		public Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetSalesPerWaiter(restaurantId, startDate, endDate);
		}

		public Dictionary<string, (decimal TotalSales, decimal TotalTips)> GetSalesAndTipsPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate)
		{
			return _statisticsController.GetSalesAndTipsPerWaiter(restaurantId, startDate, endDate);
		}

		#endregion

        public IEnumerable<Booking> LoadCompletedBookings()
        {
            return _employeeController.GetCompletedBookings();
        }

        public IEnumerable<Restaurant> LoadAllRestaurants()
        {
            return _employeeController.GetAllRestaurants();
        }

        public List<Logging> GetAllLogs()
        {
            return _loggingController.GetAllLogs();
        }

        public List<Logging> GetLogsFiltered(DateTime? startDate, DateTime? endDate, Logging.LoggingModule? module, int? employeeId)
        {
            return _loggingController.GetLogsFiltered(startDate, endDate, module, employeeId);
        }
    }
}
