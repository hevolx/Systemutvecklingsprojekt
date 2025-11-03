using Businesslayer.Controller.Interfaces;
using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;
using static Entities.Model.Booking;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class EmployeeController : IEmployeeController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeController"/> class.
        /// </summary>
        public EmployeeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Employee GetEmployeeStandardRestaurant(int employeeId)
        {
            return _unitOfWork.Employees.GetEmployeeStandardRestaurant(employeeId);
        }

        public void AddWaiter(Waiter waiter, string plainPassword, int createdByEmployeeId)
        {
            if (waiter is null) throw new ArgumentNullException(nameof(waiter));
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Lösenord måste anges.", nameof(plainPassword));

            // Let the entity handle hashing & salt (from your Employee base class)
            waiter.SetPassword(plainPassword);

            // Persist
            _unitOfWork.Employees.Add(waiter);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(createdByEmployeeId);
            string logMessage = $"Servitör '{waiter.FirstName} {waiter.LastName}' (ID: {waiter.EmployeeId}) skapad av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(createdByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public IEnumerable<Waiter> GetAllWaiters()
        {
            return _unitOfWork.Waiters.GetAllWithRestaurant().OfType<Waiter>();
        }

        public void DeleteWaiter(int employeeId, int deletedByEmployeeId)
        {
            // Prefer the Waiters repository if you have it
            var waiter = _unitOfWork.Waiters.Get(employeeId);
            if (waiter == null)
                throw new InvalidOperationException($"Servitör med id {employeeId} hittades inte.");

            string waiterName = $"{waiter.FirstName} {waiter.LastName}";
            
            _unitOfWork.Waiters.Remove(waiter);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(deletedByEmployeeId);
            string logMessage = $"Servitör '{waiterName}' (ID: {employeeId}) borttagen av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(deletedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public void UpdateWaiter(Waiter waiter, int updatedByEmployeeId)
        {
            if (waiter == null)
                throw new ArgumentNullException(nameof(waiter));

            _unitOfWork.Admins.UpdateWaiter(waiter); 
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(updatedByEmployeeId);
            string logMessage = $"Servitör '{waiter.FirstName} {waiter.LastName}' (ID: {waiter.EmployeeId}) uppdaterad av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(updatedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        #region RestaurantManager

        public void AddRestaurantManager(RestaurantManager manager, string plainPassword, int createdByEmployeeId)
        {
            if (manager is null) throw new ArgumentNullException(nameof(manager));
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Lösenord måste anges.", nameof(plainPassword));

            // Hasha lösenordet
            manager.SetPassword(plainPassword);

            // Spara restaurangchefen
            _unitOfWork.Employees.Add(manager);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(createdByEmployeeId);
            string logMessage = $"Restaurangchef '{manager.FirstName} {manager.LastName}' (ID: {manager.EmployeeId}) skapad av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(createdByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public IEnumerable<RestaurantManager> GetAllRestaurantManagers()
        {
            return _unitOfWork.RestaurantManagers.GetAllWithRestaurant().OfType<RestaurantManager>();
        }

        public void DeleteRestaurantManager(int employeeId, int deletedByEmployeeId)
        {
            var manager = _unitOfWork.Employees.Get(employeeId) as RestaurantManager;
            if (manager == null)
                throw new InvalidOperationException($"Restaurangchef med id {employeeId} hittades inte.");

            string managerName = $"{manager.FirstName} {manager.LastName}";
            
            _unitOfWork.Employees.Remove(manager);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(deletedByEmployeeId);
            string logMessage = $"Restaurangchef '{managerName}' (ID: {employeeId}) borttagen av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(deletedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public void UpdateRestaurantManager(RestaurantManager manager, int updatedByEmployeeId)
        {
            if (manager == null)
                throw new ArgumentNullException(nameof(manager));

            // Använd repository-metoden istället för direkt Context-användning
            _unitOfWork.RestaurantManagers.UpdateRestaurantManager(manager);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(updatedByEmployeeId);
            string logMessage = $"Restaurangchef '{manager.FirstName} {manager.LastName}' (ID: {manager.EmployeeId}) uppdaterad av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(updatedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        #endregion

        #region Admin

        public void AddAdmin(Admin admin, string plainPassword, int createdByEmployeeId)
        {
            if (admin is null) throw new ArgumentNullException(nameof(admin));
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Lösenord måste anges.", nameof(plainPassword));

            // Hasha lösenordet
            admin.SetPassword(plainPassword);

            // Spara admin
            _unitOfWork.Employees.Add(admin);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(createdByEmployeeId);
            string logMessage = $"Admin '{admin.FirstName} {admin.LastName}' (ID: {admin.EmployeeId}) skapad av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(createdByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public IEnumerable<Admin> GetAllAdmins()
        {
            return _unitOfWork.Admins.GetAllWithRestaurant().OfType<Admin>();
        }

        public void DeleteAdmin(int employeeId, int deletedByEmployeeId)
        {
            var admin = _unitOfWork.Employees.Get(employeeId) as Admin;
            if (admin == null)
                throw new InvalidOperationException($"Admin med id {employeeId} hittades inte.");

            string adminName = $"{admin.FirstName} {admin.LastName}";
            
            _unitOfWork.Employees.Remove(admin);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(deletedByEmployeeId);
            string logMessage = $"Admin '{adminName}' (ID: {employeeId}) borttagen av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(deletedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public void UpdateAdmin(Admin admin, int updatedByEmployeeId)
        {
            if (admin == null)
                throw new ArgumentNullException(nameof(admin));

            // Använd repository-metoden istället för direkt Context-användning
            _unitOfWork.Admins.UpdateAdmin(admin);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(updatedByEmployeeId);
            string logMessage = $"Admin '{admin.FirstName} {admin.LastName}' (ID: {admin.EmployeeId}) uppdaterad av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(updatedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        #endregion

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _unitOfWork.Customers.GetAll().ToList();
        }

        public void DeleteCustomer(int customerId, int deletedByEmployeeId)
        {
            _unitOfWork.Admins.DeleteCustomer(customerId, deletedByEmployeeId);
        }

        public IEnumerable<Booking> GetCompletedBookings()
        {
            return _unitOfWork.Bookings.GetCompletedBookings();
        }

        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return _unitOfWork.Restaurants.GetAll();
        }
    }
}