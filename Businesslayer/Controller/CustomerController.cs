using Businesslayer.Controller.Interfaces;
using Datalayer;
using Datalayer.Repositories.Interfaces;
using Entities.Model;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller för att hantera kunder (CRUD operationer)
    /// Följer Single Responsibility Principle - ansvarar endast för kundlogik
    /// </summary>
    public class CustomerController : ICustomerController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Konstruktor som skapar en ny UnitOfWork-instans
        /// </summary>
        public CustomerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Skapar en ny kund (CREATE)
        /// Automatiskt medlemskap vid registrerad e-postadress. 
        /// Anges ingen e-postadress skall poäng inte räknas för kunden
        /// </summary>
        /// <param name="newCustomer">Kunden som ska skapas</param>
        /// <param name="employeeId">ID för anställd som skapar kunden (obligatorisk för spårbarhet)</param>
        public void CreateCustomer(Customer? newCustomer, int employeeId)
        {
            // VIKTIGT: Beräkna och sätt LoyaltyLevel baserat på IsLoyaltyMember innan sparande
            if (newCustomer != null)
            {
                newCustomer.LoyaltyLevel = newCustomer.CalculateLoyaltyLevel();
            }

            // Automatiskt medlemskap endast om e-postadress finns
            _unitOfWork.Customers.Add(newCustomer);
            _unitOfWork.Save();

            // Logga händelsen med anställdnamn
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Kund '{newCustomer?.FirstName} {newCustomer?.LastName}' (ID: {newCustomer?.CustomerId}) skapad av {employee?.FirstName} {employee?.LastName}";
            
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.Customer, logMessage);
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
        /// Kunder kan samla obegränsat med poäng
        /// Uppdaterar även LoyaltyLevel automatiskt baserat på nya poängen
        /// </summary>
        public bool AddLoyaltyPoints(int customerId, int points)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null)
                return false;

            // Lägg till poäng till LoyaltyPoints (int), inte LoyaltyLevel (enum)
            int currentPoints = customer.LoyaltyPoints;
            int newPoints = currentPoints + points;
            
            // Kunder kan samla obegränsat med poäng (ingen max-gräns)
            customer.LoyaltyPoints = newPoints;
            
            // Markera som lojalitetsmedlem om inte redan
            if (!customer.IsLoyaltyMember)
                customer.IsLoyaltyMember = true;

            // VIKTIGT: Beräkna och uppdatera LoyaltyLevel automatiskt baserat på nya poängen
            customer.LoyaltyLevel = customer.CalculateLoyaltyLevel();

            _unitOfWork.Save();
            return true;
        }

        /// <summary>
        /// Drar av lojalitetspoäng från en kund (vid betalning med poäng)
        /// Uppdaterar även LoyaltyLevel automatiskt baserat på nya poängen
        /// </summary>
        public bool DeductLoyaltyPoints(int customerId, int points)
        {
            var customer = _unitOfWork.Customers.Get(customerId);
            if (customer == null)
                return false;

            int currentPoints = customer.LoyaltyPoints;
            
            // Kontrollera att kunden har tillräckligt med poäng
            if (currentPoints < points)
                return false;

            int newPoints = currentPoints - points;
            
            // Säkerställ att poängen inte blir negativa
            if (newPoints < 0)
                newPoints = 0;

            customer.LoyaltyPoints = newPoints;
            
            // VIKTIGT: Beräkna och uppdatera LoyaltyLevel automatiskt baserat på nya poängen
            customer.LoyaltyLevel = customer.CalculateLoyaltyLevel();

            _unitOfWork.Save();
            return true;
        }

        /// <summary>
        /// Uppdaterar en befintlig kund (UPDATE)
        /// Beräknar även LoyaltyLevel automatiskt baserat på aktuella poängen
        /// </summary>
        /// <param name="customer">Kunden som ska uppdateras</param>
        /// <param name="employeeId">ID för anställd som uppdaterar kunden (obligatorisk för spårbarhet)</param>
        public void UpdateCustomer(Customer? customer, int employeeId)
      {
          // VIKTIGT: Beräkna och uppdatera LoyaltyLevel baserat på aktuella poängen innan sparande
         if (customer != null)
      {
 customer.LoyaltyLevel = customer.CalculateLoyaltyLevel();
      }

     _unitOfWork.Customers.Update(customer);
   _unitOfWork.Save();

          // Logga händelsen med anställdnamn
    var employee = _unitOfWork.Employees.Get(employeeId);
        string logMessage = $"Kund '{customer?.FirstName} {customer?.LastName}' (ID: {customer?.CustomerId}) uppdaterad av {employee?.FirstName} {employee?.LastName}";
            
  _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.Customer, logMessage);
        }

        /// <summary>
        /// Tar bort en kund
        /// </summary>
        /// <param name="selectedCustomer">Kunden som ska tas bort</param>
        /// <param name="employeeId">ID för anställd som tar bort kunden (obligatorisk för spårbarhet)</param>
        public void RemoveCustomer(Customer? selectedCustomer, int employeeId)
        {
            _unitOfWork.Customers.Update(selectedCustomer);
            _unitOfWork.Save();

            // Logga händelsen med anställdnamn
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Kund '{selectedCustomer?.FirstName} {selectedCustomer?.LastName}' (ID: {selectedCustomer?.CustomerId}) borttagen av {employee?.FirstName} {employee?.LastName}";
            
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.Customer, logMessage);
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
