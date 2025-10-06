using Datalayer;
using Entities.Model.Employees;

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
        /// Visar endast Waiter och RestaurantManager då de är de som genomför bokningar
        /// </summary>
        public Dictionary<string, int> GetBookingsPerStaff(int restaurantId)
        {
            // Hämta endast Waiters och RestaurantManagers för restaurangen
            var employees = _unitOfWork.Employees.GetAll()
                .Where(e => e.RestaurantId == restaurantId && 
                           (e is Waiter || e is RestaurantManager))
                .ToList();

            // Skapa dictionary med anställda och deras bokningar
            var bookingsPerStaff = new Dictionary<string, int>();

            foreach (var employee in employees)
            {
                // Räkna bokningar direkt från Booking-tabellen med EmployeeId
                int bookingCount = _unitOfWork.Bookings.GetAll()
                    .Count(b => b.RestaurantId == restaurantId && 
                                b.EmployeeId == employee.EmployeeId);
                
                bookingsPerStaff[employee.FullName] = bookingCount;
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
