using Datalayer;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att hantera statistik och rapporter
    /// </summary>
    public class StatisticsService : IStatisticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StatisticsService()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Hämtar antal bokningar per personal för en specifik restaurang
        /// </summary>
        public Dictionary<string, int> GetBookingsPerStaff(int restaurantId)
        {
            // Hämta alla bokningar för restaurangen
            var allBookings = _unitOfWork.Bookings.GetAll()
                .Where(b => b.RestaurantId == restaurantId)
                .ToList();

            // Hämta alla anställda för restaurangen
            var employees = _unitOfWork.Employees.GetAll()
                .Where(e => e.RestaurantId == restaurantId)
                .ToList();

            // Skapa dictionary med anställda och deras bokningar
            var bookingsPerStaff = new Dictionary<string, int>();

            foreach (var employee in employees)
            {
                // Hämta alla loggningar för bokningar av denna anställd
                var employeeBookingLogs = _unitOfWork.Loggings.GetAll()
                    .Where(l => l.EmployeeId == employee.EmployeeId && 
                                l.Module == Entities.Model.Logging.LoggingModule.Booking)
                    .ToList();

                // Räkna antal bokningsrelaterade händelser för denna anställd
                bookingsPerStaff[employee.FullName] = employeeBookingLogs.Count;
            }

            return bookingsPerStaff;
        }

        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang
        /// </summary>
        public int GetTotalBookingsForRestaurant(int restaurantId)
        {
            return _unitOfWork.Bookings.GetAll()
                .Count(b => b.RestaurantId == restaurantId);
        }
    }
}
