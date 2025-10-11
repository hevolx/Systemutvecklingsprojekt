using Datalayer;
using Entities.Model.Employees;
using Entities.Model;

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
        public Dictionary<string, int> GetBookingsPerStaff(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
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
                query = ApplyDateFilterBookings(query, dateRange);

                int bookingCount = query.Count();
                bookingsPerStaff[employee.FullName] = bookingCount;
            }

            return bookingsPerStaff;
        }

        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang med tidsfilter
        /// </summary>
        public int GetTotalBookingsForRestaurant(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var query = _unitOfWork.Bookings.GetAll()
                .Where(b => b.RestaurantId == restaurantId)
                .AsQueryable();

            // Tillämpa datumfilter
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            query = ApplyDateFilterBookings(query, dateRange);

            return query.Count();
        }

        /// <summary>
        /// Hämtar mest sålda maträtter för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetTopFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            return GetMenuItemsByCategory(restaurantId, MenuItem.MenuItemCategory.Middag, filter, year, month, topCount, true)
                .Concat(GetMenuItemsByCategory(restaurantId, MenuItem.MenuItemCategory.Lunch, filter, year, month, topCount, true))
                .GroupBy(x => x.Key)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Value))
                .OrderByDescending(x => x.Value)
                .Take(topCount)
                .ToDictionary(x => x.Key, x => x.Value);
        }

        /// <summary>
        /// Hämtar minst sålda maträtter för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetBottomFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            return GetMenuItemsByCategory(restaurantId, MenuItem.MenuItemCategory.Middag, filter, year, month, int.MaxValue, false)
                .Concat(GetMenuItemsByCategory(restaurantId, MenuItem.MenuItemCategory.Lunch, filter, year, month, int.MaxValue, false))
                .GroupBy(x => x.Key)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Value))
                .OrderBy(x => x.Value)
                .Take(bottomCount)
                .ToDictionary(x => x.Key, x => x.Value);
        }

        /// <summary>
        /// Hämtar mest sålda drycker för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetTopDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            return GetMenuItemsByCategory(restaurantId, MenuItem.MenuItemCategory.Dryck, filter, year, month, topCount, true);
        }

        /// <summary>
        /// Hämtar minst sålda drycker för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetBottomDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            return GetMenuItemsByCategory(restaurantId, MenuItem.MenuItemCategory.Dryck, filter, year, month, bottomCount, false);
        }

        /// <summary>
        /// Hämtar mest sålda alkoholfria drycker för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetTopNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            return GetDrinkItemsByAlcoholType(restaurantId, false, filter, year, month, topCount, true);
        }

        /// <summary>
        /// Hämtar minst sålda alkoholfria drycker för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetBottomNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            return GetDrinkItemsByAlcoholType(restaurantId, false, filter, year, month, bottomCount, false);
        }

        /// <summary>
        /// Hämtar mest sålda alkoholdrycker för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetTopAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            return GetDrinkItemsByAlcoholType(restaurantId, true, filter, year, month, topCount, true);
        }

        /// <summary>
        /// Hämtar minst sålda alkoholdrycker för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<string, int> GetBottomAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            return GetDrinkItemsByAlcoholType(restaurantId, true, filter, year, month, bottomCount, false);
        }

        /// <summary>
        /// Hjälpmetod för att hämta menyer baserat på kategori
        /// </summary>
        private Dictionary<string, int> GetMenuItemsByCategory(int restaurantId, MenuItem.MenuItemCategory category, TimeFilter filter, int? year, int? month, int count, bool top)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            // Hämta alla orders för restaurangen via Table med eager loading
            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            // Tillämpa datumfilter på orders
            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            // Hämta OrderItems för dessa orders med rätt kategori
            var menuItemStats = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == category)
                .GroupBy(oi => oi.MenuItem.Name)
                .Select(g => new { Name = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .ToList();

            // Sortera och ta top/bottom
            var result = top 
                ? menuItemStats.OrderByDescending(x => x.Count).Take(count)
                : menuItemStats.OrderBy(x => x.Count).Take(count);

            return result.ToDictionary(x => x.Name, x => x.Count);
        }

        /// <summary>
        /// Beräknar datumintervall baserat på valt filter
        /// </summary>
        private (DateOnly? StartDate, DateOnly? EndDate) GetDateRangeFromFilter(TimeFilter filter, int? year, int? month)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            switch (filter)
            {
                case TimeFilter.Today:
                    // Dagens statistik
                    return (today, today);

                case TimeFilter.ThisWeek:
                    // Innevarande vecka (måndag-söndag)
                    var dayOfWeek = today.DayOfWeek;
                    int daysToMonday = dayOfWeek == DayOfWeek.Sunday ? 6 : (int)dayOfWeek - 1;
                    var thisMonday = today.AddDays(-daysToMonday);
                    var thisSunday = thisMonday.AddDays(6);
                    return (thisMonday, thisSunday);

                case TimeFilter.ThisMonth:
                    // Innevarande månad
                    var firstDayOfMonth = new DateOnly(today.Year, today.Month, 1);
                    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    return (firstDayOfMonth, lastDayOfMonth);

                case TimeFilter.SpecificMonth:
                    // Specifik månad
                    if (year.HasValue && month.HasValue)
                    {
                        var startDate = new DateOnly(year.Value, month.Value, 1);
                        var endDate = startDate.AddMonths(1).AddDays(-1);
                        return (startDate, endDate);
                    }
                    return (null, null);

                default:
                    return (null, null);
            }
        }

        /// <summary>
        /// Tillämpar datumfilter på Booking query
        /// </summary>
        private IQueryable<Booking> ApplyDateFilterBookings(
            IQueryable<Booking> query, 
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

        /// <summary>
        /// Tillämpar datumfilter på Order query (baserat på CreatedAt)
        /// </summary>
        private IQueryable<Order> ApplyDateFilterOrders(
            IQueryable<Order> query, 
            (DateOnly? StartDate, DateOnly? EndDate) dateRange)
        {
            if (dateRange.StartDate.HasValue)
            {
                var startDateTime = dateRange.StartDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(o => o.CreatedAt >= startDateTime);
            }

            if (dateRange.EndDate.HasValue)
            {
                var endDateTime = dateRange.EndDate.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(o => o.CreatedAt <= endDateTime);
            }

            return query;
        }

        /// <summary>
        /// Hämtar antal bokningar per dag för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var query = _unitOfWork.Bookings.GetAll()
                .Where(b => b.RestaurantId == restaurantId)
                .AsQueryable();

            // Tillämpa datumfilter
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            query = ApplyDateFilterBookings(query, dateRange);

            // Gruppera efter datum och räkna
            var bookingsPerDay = query
                .GroupBy(b => b.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);

            // Om vi har ett datumintervall, fyll i saknade dagar med 0
            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, int>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = bookingsPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return bookingsPerDay;
        }

        /// <summary>
        /// Hämtar antal sålda maträtter per dag för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<DateOnly, int> GetFoodSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            return GetMenuItemSalesPerDay(restaurantId, filter, year, month, 
                MenuItem.MenuItemCategory.Middag, MenuItem.MenuItemCategory.Lunch);
        }

        /// <summary>
        /// Hämtar antal sålda drycker per dag för en restaurang med tidsfilter
        /// </summary>
        public Dictionary<DateOnly, int> GetDrinkSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            return GetMenuItemSalesPerDay(restaurantId, filter, year, month, 
                MenuItem.MenuItemCategory.Dryck);
        }

        /// <summary>
        /// Hjälpmetod för att hämta försäljning per dag baserat på kategori
        /// </summary>
        private Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
            int restaurantId, 
            TimeFilter filter, 
            int? year, 
            int? month, 
            params MenuItem.MenuItemCategory[] categories)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            // Hämta alla orders för restaurangen via Table med eager loading
            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            // Tillämpa datumfilter på orders
            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            // Gruppera efter datum och räkna antal sålda items per kategori
            var salesPerDay = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => categories.Contains(oi.MenuItem.Category))
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new { Date = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);

            // Om vi har ett datumintervall, fyll i saknade dagar med 0
            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, int>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = salesPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return salesPerDay;
        }

        /// <summary>
        /// Hämtar total försäljning i kronor per dag för en restaurang
        /// </summary>
        public Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            var salesPerDay = ordersQuery
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new { 
                    Date = g.Key, 
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price) 
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);

            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, decimal>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = salesPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return salesPerDay;
        }

        /// <summary>
        /// Hämtar total försäljning i kronor per timme för en specifik dag
        /// </summary>
        public Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var salesPerHour = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && 
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);

            // Fyll i saknade timmar med 0 (restaurangens öppettider 10-23)
            var result = new Dictionary<int, decimal>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = salesPerHour.GetValueOrDefault(hour, 0);
            }

            return result;
        }

        /// <summary>
        /// Hämtar antal bokningar per timme för en specifik dag
        /// </summary>
        public Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date)
        {
            // Bokningar har inte tidsinformation i databasen
            // Returnera 0 för alla öppettider
            var result = new Dictionary<int, int>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = 0;
            }

            return result;
        }

        /// <summary>
        /// Hämtar antal sålda maträtter per timme för en specifik dag
        /// </summary>
        public Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var salesPerHour = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                            oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Count);

            // Fyll i saknade timmar med 0 (restaurangens öppettider 10-23)
            var result = new Dictionary<int, int>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = salesPerHour.GetValueOrDefault(hour, 0);
            }

            return result;
        }

        /// <summary>
        /// Hämtar antal sålda drycker per timme för en specifik dag
        /// </summary>
        public Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var salesPerHour = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Count);

            // Fyll i saknade timmar med 0 (restaurangens öppettider 10-23)
            var result = new Dictionary<int, int>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = salesPerHour.GetValueOrDefault(hour, 0);
            }

            return result;
        }

        /// <summary>
        /// Hämtar försäljning av mat i kronor per timme för en specifik dag
        /// </summary>
        public Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var salesPerHour = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                            oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);

            // Fyll i saknade timmar med 0 (restaurangens öppettider 10-23)
            var result = new Dictionary<int, decimal>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = salesPerHour.GetValueOrDefault(hour, 0);
            }

            return result;
        }

        /// <summary>
        /// Hämtar försäljning av alkoholdrycker i kronor per timme för en specifik dag
        /// </summary>
        public Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var salesPerHour = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck && 
                            oi.MenuItem.IsAlcoholic)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);

            // Fyll i saknade timmar med 0 (restaurangens öppettider 10-23)
            var result = new Dictionary<int, decimal>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = salesPerHour.GetValueOrDefault(hour, 0);
            }

            return result;
        }

        /// <summary>
        /// Hämtar försäljning av alkoholfria drycker i kronor per timme för en specifik dag
        /// </summary>
        public Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            var salesPerHour = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck && 
                            !oi.MenuItem.IsAlcoholic)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);

            // Fyll i saknade timmar med 0 (restaurangens öppettider 10-23)
            var result = new Dictionary<int, decimal>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = salesPerHour.GetValueOrDefault(hour, 0);
            }

            return result;
        }

        /// <summary>
        /// Hjälpmetod för att hämta drycker baserat på alkoholhalt
        /// </summary>
        private Dictionary<string, int> GetDrinkItemsByAlcoholType(int restaurantId, bool isAlcoholic, TimeFilter filter, int? year, int? month, int count, bool top)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            // Hämta alla orders för restaurangen via Table med eager loading
            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            // Tillämpa datumfilter på orders
            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            // Hämta OrderItems för dessa orders med rätt kategori och alkoholhalt
            var menuItemStats = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck && 
                            oi.MenuItem.IsAlcoholic == isAlcoholic)
                .GroupBy(oi => oi.MenuItem.Name)
                .Select(g => new { Name = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .ToList();

            // Sortera och ta top/bottom
            var result = top 
                ? menuItemStats.OrderByDescending(x => x.Count).Take(count)
                : menuItemStats.OrderBy(x => x.Count).Take(count);

            return result.ToDictionary(x => x.Name, x => x.Count);
        }

        /// <summary>
        /// Hämtar försäljning av mat i kronor per dag
        /// </summary>
        public Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            var salesPerDay = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                            oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new { 
                    Date = g.Key, 
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price) 
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);

            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, decimal>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = salesPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return salesPerDay;
        }

        /// <summary>
        /// Hämtar försäljning av alkoholdrycker i kronor per dag
        /// </summary>
        public Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            var salesPerDay = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck && 
                            oi.MenuItem.IsAlcoholic)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new { 
                    Date = g.Key, 
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price) 
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);

            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, decimal>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = salesPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return salesPerDay;
        }

        /// <summary>
        /// Hämtar försäljning av alkoholfria drycker i kronor per dag
        /// </summary>
        public Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            var salesPerDay = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck && 
                            !oi.MenuItem.IsAlcoholic)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new { 
                    Date = g.Key, 
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price) 
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);

            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, decimal>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = salesPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return salesPerDay;
        }

        /// <summary>
        /// Hämtar antal gäster per dag baserat på bokningar
        /// </summary>
        public Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var query = _unitOfWork.Bookings.GetAll()
                .Where(b => b.RestaurantId == restaurantId)
                .AsQueryable();

            // Tillämpa datumfilter
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            query = ApplyDateFilterBookings(query, dateRange);

            // Gruppera efter datum och summera antal gäster
            var guestsPerDay = query
                .GroupBy(b => b.Date)
                .Select(g => new { Date = g.Key, Count = g.Sum(b => b.NumberOfGuests) })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);

            // Om vi har ett datumintervall, fyll i saknade dagar med 0
            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, int>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = guestsPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return guestsPerDay;
        }

        /// <summary>
        /// Hämtar antal bokade bord per dag baserat på bokningar
        /// </summary>
        public Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var query = _unitOfWork.Bookings.GetAll()
                .Where(b => b.RestaurantId == restaurantId)
                .AsQueryable();

            // Tillämpa datumfilter
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            query = ApplyDateFilterBookings(query, dateRange);

            // Gruppera efter datum och räkna antal bokade bord
            var tablesPerDay = query
                .GroupBy(b => b.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);

            // Om vi har ett datumintervall, fyll i saknade dagar med 0
            if (dateRange.StartDate.HasValue && dateRange.EndDate.HasValue)
            {
                var result = new Dictionary<DateOnly, int>();
                var currentDate = dateRange.StartDate.Value;
                
                while (currentDate <= dateRange.EndDate.Value)
                {
                    result[currentDate] = tablesPerDay.GetValueOrDefault(currentDate, 0);
                    currentDate = currentDate.AddDays(1);
                }
                
                return result;
            }

            return tablesPerDay;
        }

        /// <summary>
        /// Hämtar antal gäster per timme för en specifik dag
        /// </summary>
        public Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date)
        {
            // Bokningar har inte tidsinformation, returnera 0 för alla timmar
            var result = new Dictionary<int, int>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = 0;
            }
            return result;
        }

        /// <summary>
        /// Hämtar antal bokade bord per timme för en specifik dag
        /// </summary>
        public Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date)
        {
            // Bokningar har inte tidsinformation, returnera 0 för alla timmar
            var result = new Dictionary<int, int>();
            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = 0;
            }
            return result;
        }

        /// <summary>
        /// Hämtar försäljning per servitör/säljare för en restaurang med tidsfilter
        /// Endast Waiters visas då de är de som utför försäljning
        /// </summary>
        public Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);

            // Hämta alla orders för restaurangen
            var ordersQuery = _unitOfWork.Orders.GetAllWithRelations()
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            // Tillämpa datumfilter på orders
            ordersQuery = ApplyDateFilterOrders(ordersQuery, dateRange);

            // Materialisera data först med ToList() för att undvika EF-översättningsproblem
            var orders = ordersQuery
                .Where(o => o.Employee != null)
                .Select(o => new
                {
                    WaiterName = o.Employee!.FirstName + " " + o.Employee.LastName,
                    OrderItems = o.OrderItems.Select(oi => new
                    {
                        Quantity = oi.Quantity,
                        Price = oi.MenuItem.Price
                    }).ToList()
                })
                .ToList();

            // Gruppera och beräkna försäljning i minnet
            var salesPerWaiter = orders
                .GroupBy(o => o.WaiterName)
                .Select(g => new
                {
                    WaiterName = g.Key,
                    TotalSales = g.SelectMany(o => o.OrderItems)
                                  .Sum(oi => oi.Quantity * oi.Price)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToDictionary(x => x.WaiterName, x => x.TotalSales);

            return salesPerWaiter;
        }
    }
}

