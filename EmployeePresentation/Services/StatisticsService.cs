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
        /// Hämtar antal bokningar per personal för en specifik restaurang med tidsfilter
        /// Visar endast Waiter och RestaurantManager då de är de som genomför bokningar
        /// </summary>
        public Dictionary<string, int> GetBookingsPerStaff(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null)
        {
            // Hämta endast Waiters och RestaurantManagers för restaurangen
            var employees = _unitOfWork.Employees.GetAll()
                .Where(e => e.RestaurantId == restaurantId && 
                           (e is Waiter || e is RestaurantManager))
                .ToList();

            // Beräkna datumgräns baserat på filter
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            // Skapa dictionary med anställda och deras bokningar
            var bookingsPerStaff = new Dictionary<string, int>();

            foreach (var employee in employees)
            {
                // Räkna bokningar direkt från Booking-tabellen med EmployeeId och datumfilter
                var query = _unitOfWork.Bookings.GetAll()
                    .Where(b => b.RestaurantId == restaurantId && 
                                b.EmployeeId == employee.EmployeeId)
                    .AsQueryable();

                // Tillämpa datumfilter
                query = ApplyDateFilter(query, dateRange);

                int bookingCount = query.Count();
                bookingsPerStaff[employee.FullName] = bookingCount;
            }

            return bookingsPerStaff;
        }

        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang med tidsfilter
        /// </summary>
        public int GetTotalBookingsForRestaurant(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null)
        {
            var query = _unitOfWork.Bookings.GetAll()
                .Where(b => b.RestaurantId == restaurantId)
                .AsQueryable();

            // Tillämpa datumfilter
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            query = ApplyDateFilter(query, dateRange);

            return query.Count();
        }

        /// <summary>
        /// Beräknar datumintervall baserat på valt filter
        /// </summary>
        private (DateOnly? StartDate, DateOnly? EndDate) GetDateRangeFromFilter(TimeFilter filter, int? year, int? month)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (filter == TimeFilter.Week)
            {
                // Beräkna senaste kalenderveckan (måndag-söndag)
                var dayOfWeek = today.DayOfWeek;
                
                // Beräkna hur många dagar tillbaka till föregående måndag
                int daysToMonday = dayOfWeek == DayOfWeek.Sunday 
                    ? 6  // Om söndag, gå tillbaka 6 dagar till måndag
                    : (int)dayOfWeek - 1;  // Annars, gå tillbaka till senaste måndag
                
                var lastMonday = today.AddDays(-daysToMonday - 7);  // Föregående veckas måndag
                var lastSunday = lastMonday.AddDays(6);  // Föregående veckas söndag
                
                return (lastMonday, lastSunday);
            }
            else if (filter == TimeFilter.Month)
            {
                return (today.AddMonths(-1), null);
            }
            else if (filter == TimeFilter.SpecificMonth && year.HasValue && month.HasValue)
            {
                var startDate = new DateOnly(year.Value, month.Value, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                return (startDate, endDate);
            }
            else
            {
                return (null, null);
            }
        }

        /// <summary>
        /// Tillämpar datumfilter på query
        /// </summary>
        private IQueryable<Entities.Model.Booking> ApplyDateFilter(
            IQueryable<Entities.Model.Booking> query, 
            (DateOnly? StartDate, DateOnly? EndDate) dateRange)
        {
            if (dateRange.StartDate.HasValue)
            {
                query = query.Where(b => b.Date >= dateRange.StartDate.Value);
            }

            if (dateRange.EndDate.HasValue)
            {
                query = query.Where(b => b.Date <= dateRange.EndDate.Value);
            }

            return query;
        }
    }
}
