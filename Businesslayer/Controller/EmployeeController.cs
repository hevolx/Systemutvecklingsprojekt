using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class EmployeeController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LoggingController _loggingController;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeController"/> class.
        /// </summary>
        public EmployeeController()
        {
            _unitOfWork = new UnitOfWork();
            _loggingController = new LoggingController();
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
            _loggingController.SaveLog(createdByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public IEnumerable<Waiter> GetAllWaiters()
        {
            return _unitOfWork.Waiters.GetAll().OfType<Waiter>(); 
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
            _loggingController.SaveLog(deletedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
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
            _loggingController.SaveLog(updatedByEmployeeId, Logging.LoggingModule.Employee, logMessage);
        }

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _unitOfWork.Customers.GetAll().ToList();
        }




        // Tar bort reladerade bokningar innan kunden tas bort
        /*public void DeleteCustomer(int customerId)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null) return;

            // Delete all related bookings first
            var bookings = _unitOfWork.Bookings.GetAll().Where(b => b.CustomerId == customerId).ToList();
            foreach (var booking in bookings)
            {
                _unitOfWork.Bookings.Remove(booking);
            }

            _unitOfWork.Customers.Remove(customer);
            _unitOfWork.Save();
        }*/
        
        // Tar inte bort kunden om den har bokningar kopplade till sig
        public void DeleteCustomer(int customerId, int deletedByEmployeeId)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null) return;

            bool hasBookings = _unitOfWork.Bookings.GetAll().Any(b => b.CustomerId == customerId);
            if (hasBookings)
            {
                throw new InvalidOperationException("Kunden kan inte tas bort eftersom den har bokningar kopplade till sig.");
            }

            string customerName = $"{customer.FirstName} {customer.LastName}";

            _unitOfWork.Customers.Remove(customer);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(deletedByEmployeeId);
            string logMessage = $"Kund '{customerName}' (ID: {customerId}) borttagen av {employee?.FirstName} {employee?.LastName}";
            _loggingController.SaveLog(deletedByEmployeeId, Logging.LoggingModule.Customer, logMessage);
        }

    }
}