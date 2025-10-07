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
        /// </summary>
        public Customer CreateCustomer(string firstName, string lastName, string phoneNumber, string email, int restaurantId)
        {
            Customer newCustomer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = email,
                RestaurantId = restaurantId,
                LoyaltyLevel = Customer.Loyalty.Bronze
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

        /// <summary>
        /// Uppdaterar kundinformation (UPDATE)
        /// </summary>
        public bool UpdateCustomer(int customerId, string? firstName, string? lastName, string? phoneNumber, string? email)
        {
            Customer? customer = _customerRepository.Get(customerId);
            
            if (customer == null)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                customer.FirstName = firstName;
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                customer.LastName = lastName;
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                customer.PhoneNumber = phoneNumber;
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                customer.Email = email;
            }

            _unitOfWork.Save();
            return true;
        }

        /// <summary>
        /// Tar bort en kund (DELETE)
        /// OBS: Detta bör användas med försiktighet då det kan påverka historiska bokningar
        /// </summary>
        public bool DeleteCustomer(int customerId)
        {
            Customer? customer = _customerRepository.Get(customerId);
            
            if (customer == null)
            {
                return false;
            }

            _customerRepository.Remove(customer);
            _unitOfWork.Save();

            return true;
        }
    }
}
