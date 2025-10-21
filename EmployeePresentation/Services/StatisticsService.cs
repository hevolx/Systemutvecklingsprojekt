using Businesslayer.Controller;
using Businesslayer.Controller.Interfaces;
using Datalayer.Repositories.Interfaces;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att hantera statistik och rapporter
    /// Följer Layered Architecture - Använder StatisticsController för att kommunicera med affärslagret
    /// Ansvarar för affärslogik (filter-konvertering, datum-fyllning)
    /// </summary>
    public class StatisticsService : IStatisticsService
    {
        private readonly IStatisticsController _controller;

        public StatisticsService()
        {
            _controller = new StatisticsController();
        }

        public StatisticsService(IStatisticsController controller)
        {
            _controller = controller;
        }

        // ==================== BOKNINGSSTATISTIK ====================

        public Dictionary<string, int> GetBookingsPerStaff(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            
            // Hämta bokningar per employee från controller
            var bookingsPerEmployeeId = _controller.GetBookingsPerEmployee(
                restaurantId, 
                dateRange.StartDate, 
                dateRange.EndDate);

            // Konvertera EmployeeId till FullName (använd controller för att hämta employees)
            var result = new Dictionary<string, int>();
            
            // TODO: Skapa GetEmployeeById i controller för att följa arkitekturen bättre
            // För nu hårdkodar vi eller så kan vi injicera UnitOfWork temporärt
            using (var unitOfWork = new Datalayer.UnitOfWork())
            {
                foreach (var kvp in bookingsPerEmployeeId)
                {
                    var employee = unitOfWork.Employees.GetAll()
                        .FirstOrDefault(e => e.EmployeeId == kvp.Key);
                    
                    if (employee != null)
                    {
                        result[employee.FullName] = kvp.Value;
                    }
                }
            }

            return result.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        }

        public int GetTotalBookingsForRestaurant(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetTotalBookings(restaurantId, dateRange.StartDate, dateRange.EndDate);
        }

        // ==================== MENYSTATISTIK ====================

        public Dictionary<string, int> GetTopFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            
            var middag = _controller.GetMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Middag, 
                dateRange.StartDate, dateRange.EndDate, topCount, true);
            
            var lunch = _controller.GetMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Lunch, 
                dateRange.StartDate, dateRange.EndDate, topCount, true);

            return middag.Concat(lunch)
                .GroupBy(x => x.Key)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Value))
                .OrderByDescending(x => x.Value)
                .Take(topCount)
                .ToDictionary(x => x.Key, x => x.Value);
        }

        public Dictionary<string, int> GetBottomFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            
            var middag = _controller.GetMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Middag, 
                dateRange.StartDate, dateRange.EndDate, int.MaxValue, false);
            
            var lunch = _controller.GetMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Lunch, 
                dateRange.StartDate, dateRange.EndDate, int.MaxValue, false);

            return middag.Concat(lunch)
                .GroupBy(x => x.Key)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Value))
                .OrderBy(x => x.Value)
                .Take(bottomCount)
                .ToDictionary(x => x.Key, x => x.Value);
        }

        public Dictionary<string, int> GetTopDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Dryck, 
                dateRange.StartDate, dateRange.EndDate, topCount, true);
        }

        public Dictionary<string, int> GetBottomDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Dryck, 
                dateRange.StartDate, dateRange.EndDate, bottomCount, false);
        }

        public Dictionary<string, int> GetTopNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDrinkItemsByAlcoholType(
                restaurantId, false, dateRange.StartDate, dateRange.EndDate, topCount, true);
        }

        public Dictionary<string, int> GetBottomNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDrinkItemsByAlcoholType(
                restaurantId, false, dateRange.StartDate, dateRange.EndDate, bottomCount, false);
        }

        public Dictionary<string, int> GetTopAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDrinkItemsByAlcoholType(
                restaurantId, true, dateRange.StartDate, dateRange.EndDate, topCount, true);
        }

        public Dictionary<string, int> GetBottomAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDrinkItemsByAlcoholType(
                restaurantId, true, dateRange.StartDate, dateRange.EndDate, bottomCount, false);
        }

        // ==================== FÖRSÄLJNINGSSTATISTIK PER DAG ====================

        public Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetBookingsPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, int> GetFoodSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetMenuItemSalesPerDay(
                restaurantId, dateRange.StartDate, dateRange.EndDate, 
                MenuItem.MenuItemCategory.Middag, MenuItem.MenuItemCategory.Lunch);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, int> GetDrinkSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetMenuItemSalesPerDay(
                restaurantId, dateRange.StartDate, dateRange.EndDate, 
                MenuItem.MenuItemCategory.Dryck);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetTotalSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetFoodSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetAlcoholicDrinkSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetNonAlcoholicDrinkSalesAmountPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetGuestsPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        public Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            var data = _controller.GetTablesPerDay(restaurantId, dateRange.StartDate, dateRange.EndDate);
            return FillMissingDates(data, dateRange);
        }

        // ==================== FÖRSÄLJNINGSSTATISTIK PER TIMME ====================

        public Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetTotalSalesAmountPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetBookingsPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetFoodSalesPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetDrinkSalesPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetFoodSalesAmountPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetAlcoholicDrinkSalesAmountPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetNonAlcoholicDrinkSalesAmountPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetGuestsPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        public Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date)
        {
            var data = _controller.GetTablesPerHour(restaurantId, date);
            return FillMissingHours(data);
        }

        // ==================== SERVITÖRSSTATISTIK ====================

        public Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetSalesPerWaiter(restaurantId, dateRange.StartDate, dateRange.EndDate);
        }

        // ==================== DETALJERAD MENYSTATISTIK MED PRIS & MOMS ====================

        public List<MenuItemDetailedStatistic> GetDetailedTopFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            
            var middag = _controller.GetDetailedMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Middag, 
                dateRange.StartDate, dateRange.EndDate, topCount, true);
            
            var lunch = _controller.GetDetailedMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Lunch, 
                dateRange.StartDate, dateRange.EndDate, topCount, true);

            return middag.Concat(lunch)
                .GroupBy(x => x.ItemName)
                .Select(g => new MenuItemDetailedStatistic
                {
                    ItemName = g.Key,
                    SoldCount = g.Sum(x => x.SoldCount),
                    PricePerUnit = g.First().PricePerUnit,
                    VATPerUnit = g.First().VATPerUnit
                })
                .OrderByDescending(x => x.SoldCount)
                .Take(topCount)
                .ToList();
        }

        public List<MenuItemDetailedStatistic> GetDetailedBottomFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            
            var middag = _controller.GetDetailedMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Middag, 
                dateRange.StartDate, dateRange.EndDate, int.MaxValue, false);
            
            var lunch = _controller.GetDetailedMenuItemsByCategory(
                restaurantId, MenuItem.MenuItemCategory.Lunch, 
                dateRange.StartDate, dateRange.EndDate, int.MaxValue, false);

            return middag.Concat(lunch)
                .GroupBy(x => x.ItemName)
                .Select(g => new MenuItemDetailedStatistic
                {
                    ItemName = g.Key,
                    SoldCount = g.Sum(x => x.SoldCount),
                    PricePerUnit = g.First().PricePerUnit,
                    VATPerUnit = g.First().VATPerUnit
                })
                .OrderBy(x => x.SoldCount)
                .Take(bottomCount)
                .ToList();
        }

        public List<MenuItemDetailedStatistic> GetDetailedTopAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, true, dateRange.StartDate, dateRange.EndDate, topCount, true);
        }

        public List<MenuItemDetailedStatistic> GetDetailedBottomAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, true, dateRange.StartDate, dateRange.EndDate, bottomCount, false);
        }

        public List<MenuItemDetailedStatistic> GetDetailedTopNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, false, dateRange.StartDate, dateRange.EndDate, topCount, true);
        }

        public List<MenuItemDetailedStatistic> GetDetailedBottomNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5)
        {
            var dateRange = GetDateRangeFromFilter(filter, year, month);
            return _controller.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, false, dateRange.StartDate, dateRange.EndDate, bottomCount, false);
        }

        // ==================== HJÄLPMETODER (AFFÄRSLOGIK) ====================

        /// <summary>
        /// Konverterar TimeFilter till datumintervall
        /// Affärslogik - hör hemma i Service-lagret
        /// </summary>
        private (DateOnly? StartDate, DateOnly? EndDate) GetDateRangeFromFilter(TimeFilter filter, int? year, int? month)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            switch (filter)
            {
                case TimeFilter.Today:
                    return (today, today);

                case TimeFilter.ThisWeek:
                    var dayOfWeek = today.DayOfWeek;
                    int daysToMonday = dayOfWeek == DayOfWeek.Sunday ? 6 : (int)dayOfWeek - 1;
                    var thisMonday = today.AddDays(-daysToMonday);
                    var thisSunday = thisMonday.AddDays(6);
                    return (thisMonday, thisSunday);

                case TimeFilter.ThisMonth:
                    var firstDayOfMonth = new DateOnly(today.Year, today.Month, 1);
                    var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    return (firstDayOfMonth, lastDayOfMonth);

                case TimeFilter.SpecificMonth:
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
        /// Fyller i saknade datum med 0-värden
        /// </summary>
        private Dictionary<DateOnly, T> FillMissingDates<T>(Dictionary<DateOnly, T> data, (DateOnly? StartDate, DateOnly? EndDate) dateRange)
        {
            if (!dateRange.StartDate.HasValue || !dateRange.EndDate.HasValue)
                return data;

            var result = new Dictionary<DateOnly, T>();
            var currentDate = dateRange.StartDate.Value;
            var defaultValue = typeof(T) == typeof(int) ? (T)(object)0 : (T)(object)0m;

            while (currentDate <= dateRange.EndDate.Value)
            {
                result[currentDate] = data.GetValueOrDefault(currentDate, defaultValue);
                currentDate = currentDate.AddDays(1);
            }

            return result;
        }

        /// <summary>
        /// Fyller i saknade timmar med 0-värden (öppettider 10-23)
        /// </summary>
        private Dictionary<int, T> FillMissingHours<T>(Dictionary<int, T> data)
        {
            var result = new Dictionary<int, T>();
            var defaultValue = typeof(T) == typeof(int) ? (T)(object)0 : (T)(object)0m;

            for (int hour = 10; hour <= 23; hour++)
            {
                result[hour] = data.GetValueOrDefault(hour, defaultValue);
            }

            return result;
        }
    }
}

