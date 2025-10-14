using Datalayer;
using Datalayer.Repositories.Interfaces;
using Entities.Model;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller för att hantera kunder (CRUD operationer)
    /// Följer Single Responsibility Principle - ansvarar endast för kundlogik
    /// </summary>
    public class CustomerController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Konstruktor som skapar en ny UnitOfWork-instans
        /// </summary>
        public CustomerController()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Skapar en ny kund (CREATE)
        /// Automatiskt medlemskap vid registrerad e-postadress. 
        /// Anges ingen e-postadress skall poäng inte räknas för kunden
        /// </summary>
        public void CreateCustomer(Customer? newCustomer)
        {
            // Automatiskt medlemskap endast om e-postadress finns
            
            

            _unitOfWork.Customers.Add(newCustomer);
            _unitOfWork.Save();
        }

        /// <summary>
        /// Hämtar en kund baserat på ID (READ)
        /// </summary>
        public Customer? GetCustomer(int customerId)
        {
            return _unitOfWork.Customers.Get(customerId);
        }

        /// <summary>
        /// Hämtar en kund utan EF tracking (för uppdateringar)
        /// </summary>
        public Customer? GetCustomerNoTracking(int customerId)
        {
            var customers = _unitOfWork.Customers.Find(c => c.CustomerId == customerId);
            return customers.FirstOrDefault();
        }

        /// <summary>
        /// Hämtar alla kunder
        /// </summary>
        public IEnumerable<Customer> GetAllCustomers()
        {
            return _unitOfWork.Customers.GetAll();
        }

        /// <summary>
        /// Hämtar kunder för en specifik restaurang
        /// </summary>
        public IEnumerable<Customer> GetCustomersByRestaurant(int restaurantId)
        {
            return _unitOfWork.Customers.Find(c => c.RestaurantId == restaurantId);
        }

        /// <summary>
        /// Söker efter kund baserat på telefonnummer
        /// </summary>
        public Customer? FindCustomerByPhoneNumber(string phoneNumber)
        {
            IEnumerable<Customer> customers = _unitOfWork.Customers.Find(c => c.PhoneNumber == phoneNumber);
            
            // Returnera första kunden eller null
            foreach (Customer customer in customers)
            {
                return customer;
            }
            
            return null;
        }

        /// <summary>
        /// Uppdaterar en befintlig kund (UPDATE)
        /// </summary>
        public void UpdateCustomer(Customer? customer)
        {
            if (customer == null)
                return;

            _unitOfWork.Customers.Update(customer);
            _unitOfWork.Save();
        }
    }
}
