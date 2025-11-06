using EmployeePresentation.Helpers;
using Entities.Model;
using Entities.Model.Employees;
using System.Security;
using System.Windows;
using Datalayer.Repositories.Interfaces;

namespace EmployeePresentation.Services.Interfaces
{
	public interface IDataLoaderService
	{
		#region Waiter

		void AddWaiter(Waiter waiter, string plainPassword, int createdByEmployeeId);
		void AddWaiter(Waiter waiter, string plainPassword);
		IEnumerable<Waiter> GetAllWaiters();
		void DeleteWaiter(int employeeId, int deletedByEmployeeId);
		void DeleteWaiter(int employeeId);
		void UpdateWaiter(Waiter waiter, int updatedByEmployeeId);
		void UpdateWaiter(Waiter waiter);

		#endregion

		#region Employee

		Employee? GetEmployeeStandardRestaurant(int employeeId);
		Employee? AuthenticateUser(int employeeId, SecureString securePassword);

		#endregion

		#region Customer

		IEnumerable<Customer> GetAllCustomers();
		IEnumerable<Customer> GetCustomersWithLoyaltyLevel();
		Customer? GetCustomerNoTracking(int customerId);
		Customer? FindCustomerByPhoneNumber(string phoneNumber);
		Customer? FindCustomerByEmail(string email);
		void CreateCustomer(Customer customer, int employeeId);
		void CreateCustomer(Customer customer);
		void UpdateCustomer(Customer customer, int employeeId);
		void UpdateCustomer(Customer customer);
		void RemoveCustomer(Customer customer, int employeeId);
		void RemoveCustomer(Customer customer);
		void DeleteCustomer(int customerId, int deletedByEmployeeId);
		void DeleteCustomer(int customerId);
		void AddLoyaltyPoints(int customerId, int pointsToAdd);
		bool DeductLoyaltyPoints(int customerId, int points);

		#endregion

		#region Booking

		Dictionary<int, int> GetBookingsPerEmployee(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Booking? GetBooking(int bookingId);
		IEnumerable<Booking> GetBookingsByRestaurantAndDate(int restaurantId, DateOnly today);
		Table? FindAvailableTableForLunch(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests);
		IEnumerable<TimeOnly> GetAvailableTimeSlots(int restaurantId, DateOnly date, int numberOfGuests);
		void AddBooking(Booking booking, int employeeId);
		void AddBooking(Booking booking);
		void UpdateBooking(Booking booking, int employeeId);
		void UpdateBooking(Booking booking);
		bool UpdateBookingStatus(int bookingId, Booking.BookingStatus avbokad);
		void MarkBookingOrdersAsPaid(int bookingId);
        
        IEnumerable<Booking> LoadCompletedBookings();


        #endregion

        #region Table

        IEnumerable<Table> GetTablesForRestaurant(int restaurantId);
		IEnumerable<Table> GetTablesByRestaurantId(int restaurantId);
		bool TablesNeedPositioning(IEnumerable<Table> tables);
		bool CheckIfTableHasOrders(int tableId);

		#endregion

		#region Restaurant

		Restaurant? GetRestaurantWithTables(int restaurantId);
		IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId);
        IEnumerable<Restaurant> LoadAllRestaurants();
        

        #endregion

        #region Region

        IEnumerable<Region> GetAllRegions();

		#endregion

		#region MenuItem

		IEnumerable<MenuItem> GetAllMenuItems();
		IEnumerable<MenuItem> GetMenuItems();
		void AddMenuItem(MenuItem item, int employeeId);
		void AddMenuItem(MenuItem item);
		void UpdateMenuItem(MenuItem item, int employeeId);
		void UpdateMenuItem(MenuItem item);
		void DeleteMenuItem(MenuItem item, int employeeId);
		void DeleteMenuItem(MenuItem item);

		#endregion

		#region Order

		Order GetOrCreateActiveOrder(Booking booking);
		void AddOrderItem(int orderId, int menuItemId, int quantity);
		IEnumerable<Order> GetUnpaidOrdersByTable(int tableId);
		decimal CalculateTotalAmount(IEnumerable<Order> unpaidOrders);

		/// <summary>
		/// Hämtar alla obetalda orders för en specifik bokning
		/// </summary>
		IEnumerable<Order> GetUnpaidOrdersByBooking(int bookingId);

		/// <summary>
		/// Hämtar en order med alla dess OrderItems
		/// </summary>
		Order? GetOrderById(int orderId);

		#endregion

		#region Statistics - Bokningsstatistik

		int GetTotalBookings(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date);
		Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date);
		Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date);

		#endregion

		#region Statistics - Menystatistik

		Dictionary<string, int> GetMenuItemsByCategory(
			int restaurantId,
			MenuItem.MenuItemCategory category,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top);

		Dictionary<string, int> GetDrinkItemsByAlcoholType(
			int restaurantId,
			bool isAlcoholic,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top);

		List<MenuItemDetailedStatistic> GetDetailedMenuItemsByCategory(
			int restaurantId,
			MenuItem.MenuItemCategory category,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top);

		List<MenuItemDetailedStatistic> GetDetailedDrinkItemsByAlcoholType(
			int restaurantId,
			bool isAlcoholic,
			DateOnly? startDate,
			DateOnly? endDate,
			int count,
			bool top);

		#endregion

		#region Statistics - Försäljning per dag

		Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
			int restaurantId,
			DateOnly? startDate,
			DateOnly? endDate,
			params MenuItem.MenuItemCategory[] categories);

		Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
		Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

		#endregion

		#region Statistics - Försäljning per timme

		Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date);
		Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date);
		Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date);
		Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date);
		Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date);
		Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date);

		#endregion

		#region Statistics - Servitörsstatistik

		Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate);

		/// <summary>
		/// Hämtar total försäljning och total dricks per servitör för en given tidsperiod
		/// </summary>
		Dictionary<string, (decimal TotalSales, decimal TotalTips)> GetSalesAndTipsPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate);

		#endregion

		#region Logging

		/// <summary>
		/// Hämtar alla loggar från systemet
		/// </summary>
		List<Logging> GetAllLogs();

		/// <summary>
		/// Hämtar filtrerade loggar baserat på datum, modul och anställd
		/// </summary>
		List<Logging> GetLogsFiltered(DateTime? startDate, DateTime? endDate, Logging.LoggingModule? module, int? employeeId);

		#endregion

		#region RestaurantMenuItem

		IEnumerable<Restaurant> GetAllRestaurants();
		IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId);
		void AddLocalMenuItem(MenuItem newMenuItem);
		void AddRestaurantMenuItem(RestaurantMenuItem restaurantMenuItem);
		void UpdateRestaurantMenuItem(RestaurantMenuItem selectedItem);
		void DeleteLocalMenuItem(MenuItem menuItem);
		void DeleteRestaurantMenuItem(RestaurantMenuItem selectedItem);

		#endregion

		#region RestaurantManager

		void AddRestaurantManager(RestaurantManager manager, string plainPassword, int createdByEmployeeId);
		void AddRestaurantManager(RestaurantManager manager, string plainPassword);
		IEnumerable<RestaurantManager> GetAllRestaurantManagers();
		void DeleteRestaurantManager(int employeeId, int deletedByEmployeeId);
		void DeleteRestaurantManager(int employeeId);
		void UpdateRestaurantManager(RestaurantManager manager, int updatedByEmployeeId);
		void UpdateRestaurantManager(RestaurantManager manager);

		#endregion

		#region Admin

		void AddAdmin(Admin admin, string plainPassword, int createdByEmployeeId);
		void AddAdmin(Admin admin, string plainPassword);
		IEnumerable<Admin> GetAllAdmins();
		void DeleteAdmin(int employeeId, int deletedByEmployeeId);
		void DeleteAdmin(int employeeId);
		void UpdateAdmin(Admin admin, int updatedByEmployeeId);
		void UpdateAdmin(Admin admin);

		#endregion
    }
}
