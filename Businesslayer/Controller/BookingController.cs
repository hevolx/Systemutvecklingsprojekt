using Datalayer;
using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller för att hantera bokningar (CRUD operationer)
    /// Följer Single Responsibility Principle - ansvarar endast för bokningslogik
    /// </summary>
    public class BookingController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LoggingController _loggingController;

        /// <summary>
        /// Max antal månader framåt i tiden som bokning kan göras
        /// </summary>
        private const int MAX_BOOKING_MONTHS = 3;

        /// <summary>
        /// Konstruktor som skapar en ny UnitOfWork-instans
        /// Följer Dependency Inversion Principle - beror på abstraktioner (interfaces)
        /// </summary>
        public BookingController()
        {
            _unitOfWork = new UnitOfWork();
            _loggingController = new LoggingController();
        }

        public void AddBooking(Booking? booking, int employeeId)
        {
            _unitOfWork.Bookings.Add(booking);
            
            // Spara ändringar
            _unitOfWork.Save();

            // Logga händelsen
            var customer = _unitOfWork.Customers.Get(booking.CustomerId);
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Bokning (ID: {booking.BookingId}) skapad för kund '{customer?.FirstName} {customer?.LastName}' den {booking.Date} kl {booking.TimeSlot} av {employee?.FirstName} {employee?.LastName}";
            _loggingController.SaveLog(employeeId, Logging.LoggingModule.Booking, logMessage);
        }

        public void UpdateBooking(Booking? updateBooking, int employeeId)
        {
            _unitOfWork.Bookings.Update(updateBooking);
            _unitOfWork.Save();

            // Logga händelsen
            var customer = _unitOfWork.Customers.Get(updateBooking.CustomerId);
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Bokning (ID: {updateBooking.BookingId}) uppdaterad för kund '{customer?.FirstName} {customer?.LastName}' av {employee?.FirstName} {employee?.LastName}";
            _loggingController.SaveLog(employeeId, Logging.LoggingModule.Booking, logMessage);
        }

        public void RemoveBooking(Booking? booking, int employeeId)
        {
            var customer = _unitOfWork.Customers.Get(booking.CustomerId);
            string customerInfo = $"'{customer?.FirstName} {customer?.LastName}'";
            
            _unitOfWork.Bookings.Remove(booking);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Bokning (ID: {booking.BookingId}) borttagen för kund {customerInfo} av {employee?.FirstName} {employee?.LastName}";
            _loggingController.SaveLog(employeeId, Logging.LoggingModule.Booking, logMessage);
        }

        /// <summary>
        /// Hämtar en bokning baserat på ID (READ)
        /// </summary>
        public Booking? GetBooking(int bookingId)
        {
            return _unitOfWork.Bookings.Get(bookingId);
        }

        /// <summary>
        /// Hämtar en bokning utan EF tracking (för uppdateringar)
        /// </summary>
        public Booking? GetBookingNoTracking(int bookingId)
        {
            return _unitOfWork.Bookings.GetNoTracking(bookingId);
        }

        /// <summary>
        /// Hämtar en bokning med Customer och Table inkluderade
        /// </summary>
        public Booking? GetBookingWithCustomer(int bookingId)
        {
            return _unitOfWork.Bookings.GetWithCustomer(bookingId);
        }
        

        /// <summary>
        /// Hämtar alla bokningar för en restaurang på ett specifikt datum (READ)
        /// Inkluderar alla relaterade entiteter (Customer, Employee, Restaurant, Table, Orders)
        /// </summary>
        public IEnumerable<Booking> GetBookingsByRestaurantAndDate(int restaurantId, DateOnly date)
        {
            // Använd den nya metoden som inkluderar alla relaterade entiteter
            return _unitOfWork.Bookings.GetBookingsWithRelatedData(restaurantId, date);
        }

        /// <summary>
        /// Uppdaterar endast status för en bokning
        /// </summary>
        /// <param name="bookingId">ID för bokningen</param>
        /// <param name="newStatus">Ny status</param>
        /// <returns>True om uppdateringen lyckades, annars false</returns>
        public bool UpdateBookingStatus(int bookingId, Booking.BookingStatus newStatus)
        {
            Booking? booking = _unitOfWork.Bookings.Get(bookingId);
            
            if (booking == null)
            {
                return false;
            }

            booking.Status = newStatus;
            _unitOfWork.Save();

            return true;
        }

        /// <summary>
        /// Hittar ett ledigt bord för en bokning
        /// Följer High Cohesion (GRASP) - metoden har ett tydligt syfte
        /// </summary>
        private Table? FindAvailableTable(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests)
        {
            // Hämta alla bord för restaurangen
            IEnumerable<Table> allTables = _unitOfWork.Tables.Find(t => t.RestaurantId == restaurantId);

            // Filtrera bord som har tillräckligt med platser
            List<Table> suitableTables = new List<Table>();
            foreach (Table table in allTables)
            {
                if (table.NumberOfSeats >= numberOfGuests)
                {
                    suitableTables.Add(table);
                }
            }

            // Beräkna sluttid för bokningen (2 timmar senare)
            TimeOnly endTime = timeSlot.AddHours(2);

            // Hitta bord som inte är bokade under den tidsperioden
            foreach (Table table in suitableTables)
            {
                bool isAvailable = IsTableAvailable(table.TableId, date, timeSlot, endTime);
                
                if (isAvailable)
                {
                    return table;
                }
            }

            return null; // Inget ledigt bord hittades
        }

        /// <summary>
        /// Hittar ett ledigt bord för lunchbokning (offentlig metod)
        /// Används för automatisk bordstilldelning vid lunch
        /// </summary>
        public Table? FindAvailableTableForLunch(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests)
        {
            return FindAvailableTable(restaurantId, date, timeSlot, numberOfGuests);
        }

        /// <summary>
        /// Kontrollerar om ett bord är tillgängligt under en viss tidsperiod
        /// En bokning blockerar endast tider som BÖRJAR inom dess 2-timmars fönster
        /// </summary>
        private bool IsTableAvailable(int tableId, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            // Hämta alla bokningar för bordet på det datumet
            IEnumerable<Booking> existingBookings = _unitOfWork.Bookings.Find(
                b => b.TableId == tableId && 
                     b.Date == date && 
                     b.Status != Booking.BookingStatus.Avbokad &&
                     b.Status != Booking.BookingStatus.Betald
            );

            // Kontrollera om någon bokning blockerar den nya tiden
            foreach (Booking booking in existingBookings)
            {
                TimeOnly bookingStart = booking.TimeSlot;
                // Dynamisk sittningslängd baserat på bokningstyp
                int duration = booking.Type == Booking.BookingType.Lunch ? 1 : 2;
                TimeOnly bookingEnd = bookingStart.AddHours(duration);

                // Konflikt sker endast om den nya bokningen BÖRJAR inom den befintliga bokningens tidsperiod
                // Detta tillåter bokningar som slutar strax innan eller precis när en ny börjar
                bool startsWithinBooking = startTime >= bookingStart && startTime < bookingEnd;
                
                if (startsWithinBooking)
                {
                    return false; // Bordet är upptaget
                }
            }

            return true; // Bordet är ledigt
        }

        /// <summary>
        /// Hämtar alla tillgängliga tidslots för en restaurang på ett datum
        /// </summary>
        public IEnumerable<TimeOnly> GetAvailableTimeSlots(int restaurantId, DateOnly date, int numberOfGuests)
        {
            // Definiera alla möjliga tidslots (17:00 - 20:00, var 30:e minut)
            List<TimeOnly> allTimeSlots = new List<TimeOnly>
            {
                new TimeOnly(16, 0),  // 16:00
                new TimeOnly(16, 30), // 16:30
                new TimeOnly(17, 0),  // 17:00
                new TimeOnly(17, 30), // 17:30
                new TimeOnly(18, 0),  // 18:00
                new TimeOnly(18, 30), // 18:30
                new TimeOnly(19, 0),  // 19:00
                new TimeOnly(19, 30), // 19:30
                new TimeOnly(20, 0)   // 20:00
            };

            List<TimeOnly> availableSlots = new List<TimeOnly>();

            // Kontrollera varje tidslot
            foreach (TimeOnly timeSlot in allTimeSlots)
            {
                Table? availableTable = FindAvailableTable(restaurantId, date, timeSlot, numberOfGuests);
                
                if (availableTable != null)
                {
                    availableSlots.Add(timeSlot);
                }
            }

            return availableSlots;
        }

        /// <summary>
        /// Hämtar alla bokningar för en specifik kund
        /// </summary>
        public IEnumerable<Booking> GetBookingsByCustomer(int customerId)
        {
            return _unitOfWork.Bookings.Find(b => b.CustomerId == customerId);
        }
    }
}
