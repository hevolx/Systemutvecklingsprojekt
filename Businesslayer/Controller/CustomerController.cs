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
        private readonly ICustomerRepository _customerRepository;

        /// <summary>
        /// Konstruktor som skapar en ny UnitOfWork-instans
        /// </summary>
        public CustomerController()
        {
            _unitOfWork = new UnitOfWork();
            _customerRepository = _unitOfWork.Customers;
        }

        /// <summary>
        /// Skapar en ny kund (CREATE)
        /// Automatiskt medlemskap vid registrerad e-postadress. 
        /// Anges ingen e-postadress skall poäng inte räknas för kunden
        /// </summary>
        public Customer CreateCustomer(string firstName, string lastName, string phoneNumber, string? email, int restaurantId, int? homeRestaurantId = null)
        {
            // Automatiskt medlemskap endast om e-postadress finns
            bool isLoyaltyMember = !string.IsNullOrWhiteSpace(email);
            
            Customer newCustomer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = email,
                RestaurantId = restaurantId,
                LoyaltyLevel = Customer.Loyalty.Bronze,
                IsLoyaltyMember = isLoyaltyMember
            };

            _customerRepository.Add(newCustomer);
            _unitOfWork.Save();

            return newCustomer;
        }

        /// <summary>
        /// Hämtar en kund baserat på ID (READ)
        /// </summary>
        public Customer? GetCustomer(int customerId)
        {
            return _customerRepository.Get(customerId);
        }

        /// <summary>
        /// Hämtar alla kunder
        /// </summary>
        public IEnumerable<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAll();
        }

        /// <summary>
        /// Hämtar kunder för en specifik restaurang
        /// </summary>
        public IEnumerable<Customer> GetCustomersByRestaurant(int restaurantId)
        {
            return _customerRepository.Find(c => c.RestaurantId == restaurantId);
        }

        /// <summary>
        /// Söker efter kund baserat på telefonnummer
        /// </summary>
        public Customer? FindCustomerByPhoneNumber(string phoneNumber)
        {
            IEnumerable<Customer> customers = _customerRepository.Find(c => c.PhoneNumber == phoneNumber);
            
            // Returnera första kunden eller null
            foreach (Customer customer in customers)
            {
                return customer;
            }
            
            return null;
        }
    }
}
