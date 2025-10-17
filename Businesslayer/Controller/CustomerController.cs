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
        /// Inkluderar Restaurant och Region för dynamisk uppdatering
        /// </summary>
        public Customer? GetCustomer(int customerId)
        {
            return _unitOfWork.Customers.GetCustomerWithRestaurantAndRegion(customerId);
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
        /// Hämtar alla kunder med Restaurant och Region-information
        /// </summary>
        public IEnumerable<Customer> GetAllCustomers()
        {
            return _unitOfWork.Customers.GetAllCustomersWithRestaurantAndRegion();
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
        /// Inkluderar Restaurant och Region
        /// </summary>
        public Customer? FindCustomerByPhoneNumber(string phoneNumber)
        {
            return _unitOfWork.Customers.FindCustomerByPhoneNumberWithRestaurantAndRegion(phoneNumber);
        }

        /// <summary>
        /// Söker efter kund baserat på e-postadress
        /// Inkluderar Restaurant och Region
        /// </summary>
        public Customer? FindCustomerByEmail(string email)
        {
            return _unitOfWork.Customers.FindCustomerByEmailWithRestaurantAndRegion(email);
        }

        /// <summary>
        /// Söker efter kunder baserat på telefonnummer eller e-postadress
        /// Inkluderar Restaurant och Region för alla resultat
        /// </summary>
        public IEnumerable<Customer> SearchCustomers(string searchTerm)
        {
            return _unitOfWork.Customers.SearchCustomersWithRestaurantAndRegion(searchTerm);
        }

        /// <summary>
        /// Lägger till lojalitetspoäng till en kund
        /// </summary>
        public bool AddLoyaltyPoints(int customerId, int points)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null)
                return false;

            // Lägg till poäng genom att öka LoyaltyLevel
            int currentPoints = (int)customer.LoyaltyLevel;
            int newPoints = currentPoints + points;
            
            // Begränsa till max 100 poäng (Gold-nivån)
            if (newPoints > 100)
                newPoints = 100;

            customer.LoyaltyLevel = (Customer.Loyalty)newPoints;
            
            // Markera som lojalitetsmedlem om inte redan
            if (!customer.IsLoyaltyMember)
                customer.IsLoyaltyMember = true;

            _unitOfWork.Save();
            return true;
        }

        /// <summary>
        /// Drar av lojalitetspoäng från en kund (vid betalning med poäng)
        /// </summary>
        public bool DeductLoyaltyPoints(int customerId, int points)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null)
                return false;

            int currentPoints = (int)customer.LoyaltyLevel;
            
            // Kontrollera att kunden har tillräckligt med poäng
            if (currentPoints < points)
                return false;

            int newPoints = currentPoints - points;
            
            // Säkerställ att poängen inte blir negativa
            if (newPoints < 0)
                newPoints = 0;

            customer.LoyaltyLevel = (Customer.Loyalty)newPoints;
            
            _unitOfWork.Save();
            return true;
        }

        /// <summary>
        /// Uppdaterar en befintlig kund (UPDATE)
        /// </summary>
        public void UpdateCustomer(Customer? customer)
        {
            _unitOfWork.Customers.Update(customer);
            _unitOfWork.Save();
        }

        public void RemoveCustomer(Customer? selectedCustomer)
        {
            _unitOfWork.Customers.Update(selectedCustomer);
            _unitOfWork.Save();
        }

        /// <summary>
        /// Hämtar endast kunder som är lojalitetsmedlemmar (LoyaltyLevel != None)
        /// Följer GDPR genom att endast visa kunder som aktivt valt att gå med i lojalitetsprogrammet
        /// </summary>
        public IEnumerable<Customer> GetCustomersWithLoyaltyLevel()
        {
            return _unitOfWork.Customers.GetCustomersWithLoyaltyLevel();
        }
    }
}
