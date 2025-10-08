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
        private readonly IBookingRepository _bookingRepository;
        private readonly ITableRepository _tableRepository;
        private readonly ICustomerRepository _customerRepository;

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
            _bookingRepository = _unitOfWork.Bookings;
            _tableRepository = _unitOfWork.Tables;
            _customerRepository = _unitOfWork.Customers;
        }

        /// <summary>
        /// Skapar en ny bokning (CREATE)
        /// Följer Information Expert (GRASP) - BookingController vet hur man skapar bokningar
        /// </summary>
        /// <param name="customerId">ID för kunden</param>
        /// <param name="restaurantId">ID för restaurangen</param>
        /// <param name="date">Datum för bokningen</param>
        /// <param name="timeSlot">Tidslot för bokningen</param>
        /// <param name="numberOfGuests">Antal gäster</param>
        /// <param name="specialRequests">Specialkost eller annan information (valfritt)</param>
        /// <returns>Den skapade bokningen eller null om ingen lämplig plats finns</returns>
        public Booking? CreateBooking(int customerId, int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests, string? specialRequests = null)
        {
            // Validera att kunden finns
            Customer? customer = _customerRepository.Get(customerId);
            if (customer == null)
            {
                throw new ArgumentException($"Kund med ID {customerId} finns inte.");
            }

            // Validera att bokningen inte är mer än 3 månader framåt
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly maxDate = today.AddMonths(MAX_BOOKING_MONTHS);
            
            if (date > maxDate)
            {
                throw new ArgumentException($"Bokningar kan endast göras max {MAX_BOOKING_MONTHS} månader framåt i tiden.");
            }

            if (date < today)
            {
                throw new ArgumentException("Bokningar kan inte göras för datum i det förflutna.");
            }

            // Hitta ett lämpligt bord
            Table? availableTable = FindAvailableTable(restaurantId, date, timeSlot, numberOfGuests);
            
            if (availableTable == null)
            {
                return null; // Inget bord tillgängligt
            }

            // Skapa bokningen
            Booking newBooking = new Booking
            {
                CustomerId = customerId,
                RestaurantId = restaurantId,
                TableId = availableTable.TableId,
                Date = date,
                TimeSlot = timeSlot,
                NumberOfGuests = numberOfGuests,
                SpecialRequests = specialRequests,
                Type = Booking.BookingType.Dinner,
                Status = Booking.BookingStatus.Bekräftad
            };

            // Lägg till i repository
            _bookingRepository.Add(newBooking);
            
            // Uppdatera bordets status till Bokat om bokningen är för idag eller framtiden
            UpdateTableStatusForBooking(availableTable, date);
            
            // Spara ändringar
            _unitOfWork.Save();

            return newBooking;
        }

        /// <summary>
        /// Uppdaterar bordets status baserat på bokning
        /// </summary>
        private void UpdateTableStatusForBooking(Table table, DateOnly bookingDate)
        {
            // Om bokningen är för idag eller framtiden, sätt status till Bokat
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            
            if (bookingDate >= today && table.Status == Table.TableStatus.Ledigt)
            {
                table.Status = Table.TableStatus.Bokat;
            }
        }

        /// <summary>
        /// Hämtar en bokning baserat på ID (READ)
        /// </summary>
        public Booking? GetBooking(int bookingId)
        {
            return _bookingRepository.Get(bookingId);
        }

        /// <summary>
        /// Hämtar alla bokningar för en restaurang på ett specifikt datum (READ)
        /// </summary>
        public IEnumerable<Booking> GetBookingsByRestaurantAndDate(int restaurantId, DateOnly date)
        {
            // Använd Find-metoden för att filtrera
            IEnumerable<Booking> bookings = _bookingRepository.Find(
                b => b.RestaurantId == restaurantId && b.Date == date
            );

            return bookings;
        }

        /// <summary>
        /// Uppdaterar en befintlig bokning (UPDATE)
        /// Stödjer av- och ombokningar som sker via telefon eller på plats i restauranger
        /// </summary>
        public bool UpdateBooking(int bookingId, DateOnly? newDate, TimeOnly? newTimeSlot, int? newNumberOfGuests, Booking.BookingStatus? newStatus, string? specialRequests = null)
        {
            Booking? booking = _bookingRepository.Get(bookingId);
            
            if (booking == null)
            {
                return false;
            }

            // Validera datum om det ändras
            if (newDate.HasValue)
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                DateOnly maxDate = today.AddMonths(MAX_BOOKING_MONTHS);
                
                if (newDate.Value > maxDate)
                {
                    throw new ArgumentException($"Bokningar kan endast göras max {MAX_BOOKING_MONTHS} månader framåt i tiden.");
                }
                
                booking.Date = newDate.Value;
            }

            if (newTimeSlot.HasValue)
            {
                booking.TimeSlot = newTimeSlot.Value;
            }

            if (newNumberOfGuests.HasValue)
            {
                booking.NumberOfGuests = newNumberOfGuests.Value;
                
                // Kolla om vi behöver hitta ett nytt bord
                Table? newTable = FindAvailableTable(booking.RestaurantId, booking.Date, booking.TimeSlot, booking.NumberOfGuests);
                if (newTable != null)
                {
                    booking.TableId = newTable.TableId;
                }
            }

            if (newStatus.HasValue)
            {
                booking.Status = newStatus.Value;
            }

            if (specialRequests != null)
            {
                booking.SpecialRequests = specialRequests;
            }

            // Spara ändringar
            _unitOfWork.Save();

            return true;
        }

        /// <summary>
        /// Tar bort en bokning (DELETE)
        /// </summary>
        public bool DeleteBooking(int bookingId)
        {
            Booking? booking = _bookingRepository.Get(bookingId);
            
            if (booking == null)
            {
                return false;
            }

            _bookingRepository.Remove(booking);
            _unitOfWork.Save();

            return true;
        }

        /// <summary>
        /// Avbokar en bokning (ändrar status till Avbokad)
        /// Av- och ombokningar sker via telefon eller på plats i restauranger
        /// </summary>
        public bool CancelBooking(int bookingId)
        {
            return UpdateBooking(bookingId, null, null, null, Booking.BookingStatus.Avbokad);
        }

        /// <summary>
        /// Hittar ett ledigt bord för en bokning
        /// Följer High Cohesion (GRASP) - metoden har ett tydligt syfte
        /// </summary>
        private Table? FindAvailableTable(int restaurantId, DateOnly date, TimeOnly timeSlot, int numberOfGuests)
        {
            // Hämta alla bord för restaurangen
            IEnumerable<Table> allTables = _tableRepository.Find(t => t.RestaurantId == restaurantId);

            // Filtrera bord som har tillräckligt med platser
            IEnumerable<Table> suitableTables = new List<Table>();
            foreach (Table table in allTables)
            {
                if (table.NumberOfSeats >= numberOfGuests)
                {
                    ((List<Table>)suitableTables).Add(table);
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
        /// Kontrollerar om ett bord är tillgängligt under en viss tidsperiod
        /// </summary>
        private bool IsTableAvailable(int tableId, DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            // Hämta alla bokningar för bordet på det datumet
            IEnumerable<Booking> existingBookings = _bookingRepository.Find(
                b => b.TableId == tableId && 
                     b.Date == date && 
                     b.Status != Booking.BookingStatus.Avbokad
            );

            // Kontrollera om någon bokning överlappar med den nya tiden
            foreach (Booking booking in existingBookings)
            {
                TimeOnly bookingStart = booking.TimeSlot;
                TimeOnly bookingEnd = booking.TimeSlot.AddHours(2);

                // Kontrollera överlappning
                // En överlappning sker om:
                // - Nya bokningens starttid är innan befintlig bokning slutar OCH
                // - Nya bokningens sluttid är efter befintlig bokning börjar
                bool overlaps = startTime < bookingEnd && endTime > bookingStart;
                
                if (overlaps)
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
            return _bookingRepository.Find(b => b.CustomerId == customerId);
        }
    }
}
