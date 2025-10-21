using EmployeePresentation.Helpers;
using Entities.Model;
using Entities.Model.Employees;
using System.Security;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IDataLoaderService
    {
        /// <summary>
		/// Lägger till servitör med explicit employeeId
		/// </summary>
		void AddWaiter(Waiter waiter, string plainPassword, int createdByEmployeeId);

        /// <summary>
        /// Lägger till servitör (använder inloggad användare automatiskt)
        /// </summary>
        void AddWaiter(Waiter waiter, string plainPassword);

        IEnumerable<Waiter> GetAllWaiters();

        /// <summary>
        /// Tar bort servitör med explicit employeeId
        /// </summary>
        void DeleteWaiter(int employeeId, int deletedByEmployeeId);

        /// <summary>
        /// Tar bort servitör (använder inloggad användare automatiskt)
        /// </summary>
        void DeleteWaiter(int employeeId);

        /// <summary>
        /// Uppdaterar servitör med explicit employeeId
        /// </summary>
        void UpdateWaiter(Waiter waiter, int updatedByEmployeeId);

        /// <summary>
        /// Uppdaterar servitör (använder inloggad användare automatiskt)
        /// </summary>
        void UpdateWaiter(Waiter waiter);

        IEnumerable<Customer> GetAllCustomers();

        /// <summary>
        /// Hämtar endast kunder som är lojalitetsmedlemmar (LoyaltyLevel != None)
        /// Används för att visa kunder i kundregistret (GDPR-kompatibel)
        /// </summary>
        IEnumerable<Customer> GetCustomersWithLoyaltyLevel();

        /// <summary>
        /// Skapar kund med explicit employeeId
        /// </summary>
        void CreateCustomer(Customer customer, int employeeId);

        /// <summary>
        /// Skapar kund (använder inloggad användare automatiskt)
        /// </summary>
        void CreateCustomer(Customer customer);

        /// <summary>
        /// Uppdaterar kund med explicit employeeId
        /// </summary>
        void UpdateCustomer(Customer customer, int employeeId);

        /// <summary>
        /// Uppdaterar kund (använder inloggad användare automatiskt)
        /// </summary>
        void UpdateCustomer(Customer customer);

        /// <summary>
        /// Tar bort kund med explicit employeeId
        /// </summary>
        void RemoveCustomer(Customer customer, int employeeId);
        
        /// <summary>
        /// Tar bort kund (använder inloggad användare automatiskt)
        /// </summary>
        void RemoveCustomer(Customer customer);

        /// <summary>
        /// Tar bort kund med explicit employeeId
        /// </summary>
        void DeleteCustomer(int customerId, int deletedByEmployeeId);
            
        /// <summary>
        /// Tar bort kund (använder inloggad användare automatiskt)
        /// </summary>
        void DeleteCustomer(int customerId);

        /// <summary>
        /// Lägger till bokning med explicit employeeId
        /// </summary>
        void AddBooking(Booking booking, int employeeId);

        /// <summary>
        /// Lägger till bokning (använder inloggad användare automatiskt)
        /// </summary>
        void AddBooking(Booking booking);

        /// <summary>
        /// Uppdaterar bokning med explicit employeeId
        /// </summary>
        void UpdateBooking(Booking booking, int employeeId);

        /// <summary>
        /// Uppdaterar bokning (använder inloggad användare automatiskt)
        /// </summary>
        void UpdateBooking(Booking booking);

        /// <summary>
        /// Hämtar en restaurang med alla dess bord
        /// </summary>
        Restaurant? GetRestaurantWithTables(int restaurantId);

        /// <summary>
        /// Hämtar alla bord för en restaurang
        /// </summary>
        IEnumerable<Table> GetTablesForRestaurant(int restaurantId);

        /// <summary>
        /// Kontrollerar om borden behöver få positioner tilldelade
        /// </summary>
        bool TablesNeedPositioning(IEnumerable<Table> tables);

        /* CRUD-metoder igen: */

        /// <summary>
        /// Lägger till menyobjekt med explicit employeeId
        /// </summary>
        void AddMenuItem(MenuItem item, int employeeId);

        /// <summary>
        /// Lägger till menyobjekt (använder inloggad användare automatiskt)
        /// </summary>
        void AddMenuItem(MenuItem item);

        IEnumerable<MenuItem> GetMenuItems();

        /// <summary>
        /// Uppdaterar menyobjekt med explicit employeeId
        /// </summary>
        void UpdateMenuItem(MenuItem item, int employeeId);

        /// <summary>
        /// Uppdaterar menyobjekt (använder inloggad användare automatiskt)
        /// </summary>
        void UpdateMenuItem(MenuItem item);

        /// <summary>
        /// Tar bort menyobjekt (soft delete) med explicit employeeId
        /// </summary>
        void DeleteMenuItem(MenuItem item, int employeeId);

        /// <summary>
        /// Tar bort menyobjekt (soft delete) - använder inloggad användare automatiskt
        /// </summary>
        void DeleteMenuItem(MenuItem item);

        /// <summary>
        /// Hittar ett ledigt bord för lunchbokning
        /// </summary>
        Table? FindAvailableTableForLunch(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests);

        /// <summary>
        /// Hämtar alla regioner
        /// </summary>
        IEnumerable<Region> GetAllRegions();

        /// <summary>
        /// Hämtar restauranger inom en region
        /// </summary>
        IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId);

        /// <summary>
        /// Hämtar tillgängliga tidslots för en restaurang
        /// </summary>
        IEnumerable<TimeOnly> GetAvailableTimeSlots(int restaurantId, DateOnly date, int numberOfGuests);

        /// <summary>
        /// Söker efter kund baserat på telefonnummer
        /// </summary>
        Customer? FindCustomerByPhoneNumber(string phoneNumber);

        /// <summary>
        /// Hämtar en anställd med standardrestaurang
        /// </summary>
        Employee? GetEmployeeStandardRestaurant(int employeeId);

        /// <summary>
        /// Autentiserar en användare med SecureString password
        /// </summary>
        Employee? AuthenticateUser(int employeeId, SecureString securePassword);
    }
}
