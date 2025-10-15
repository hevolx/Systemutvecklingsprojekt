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

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeController"/> class.
        /// </summary>
        public EmployeeController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public Employee GetEmployeeStandardRestaurant(int employeeId)
        {
            return _unitOfWork.Employees.GetEmployeeStandardRestaurant(employeeId);
        }

        public void AddWaiter(Waiter waiter, string plainPassword)
        {
            if (waiter is null) throw new ArgumentNullException(nameof(waiter));
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new ArgumentException("Lösenord måste anges.", nameof(plainPassword));

            // Let the entity handle hashing & salt (from your Employee base class)
            waiter.SetPassword(plainPassword);

            // Persist
            _unitOfWork.Employees.Add(waiter);
            _unitOfWork.Save();
        }

        public IEnumerable<Waiter> GetAllWaiters()
        {
            return _unitOfWork.Waiters.GetAll().OfType<Waiter>(); 
        }

        public void DeleteWaiter(int employeeId)
        {
            // Prefer the Waiters repository if you have it
            var waiter = _unitOfWork.Waiters.Get(employeeId);
            if (waiter == null)
                throw new InvalidOperationException($"Servitör med id {employeeId} hittades inte.");

            _unitOfWork.Waiters.Remove(waiter);
            _unitOfWork.Save();
        }

        public void UpdateWaiter(Waiter waiter)
        {
            if (waiter == null)
                throw new ArgumentNullException(nameof(waiter));

            _unitOfWork.Admins.UpdateWaiter(waiter); 
            _unitOfWork.Save();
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
        public void DeleteCustomer(int customerId)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null) return;

            bool hasBookings = _unitOfWork.Bookings.GetAll().Any(b => b.CustomerId == customerId);
            if (hasBookings)
            {
                throw new InvalidOperationException("Kunden kan inte tas bort eftersom den har bokningar kopplade till sig.");
            }

            _unitOfWork.Customers.Remove(customer);
            _unitOfWork.Save();
        }

    }
}