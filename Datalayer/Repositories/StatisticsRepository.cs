using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;

namespace Datalayer.Repositories
{
    /// <summary>
    /// Repository för statistikrelaterade dataåtkomstoperationer
    /// Följer Information Expert (GRASP) och Single Responsibility (SOLID)
    /// Ansvarar endast för dataåtkomst, ingen affärslogik
    /// </summary>
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly RestoNationContext _context;

        public StatisticsRepository(RestoNationContext context)
        {
            _context = context;
        }

        // ==================== BOKNINGSSTATISTIK ====================

        public int GetTotalBookings(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var query = _context.Bookings
                .Where(b => b.RestaurantId == restaurantId);

            query = ApplyDateFilterBookings(query, startDate, endDate);

            return query.Count();
        }

        public Dictionary<int, int> GetBookingsPerEmployee(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var query = _context.Bookings
                .Where(b => b.RestaurantId == restaurantId && b.EmployeeId != null);

            query = ApplyDateFilterBookings(query, startDate, endDate);

            return query
                .GroupBy(b => b.EmployeeId!.Value)
                .Select(g => new { EmployeeId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.EmployeeId, x => x.Count);
        }

        public Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var query = _context.Bookings
                .Where(b => b.RestaurantId == restaurantId);

            query = ApplyDateFilterBookings(query, startDate, endDate);

            return query
                .GroupBy(b => b.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);
        }

        public Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var query = _context.Bookings
                .Where(b => b.RestaurantId == restaurantId);

            query = ApplyDateFilterBookings(query, startDate, endDate);

            return query
                .GroupBy(b => b.Date)
                .Select(g => new { Date = g.Key, Count = g.Sum(b => b.NumberOfGuests) })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);
        }

        public Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var query = _context.Bookings
                .Where(b => b.RestaurantId == restaurantId);

            query = ApplyDateFilterBookings(query, startDate, endDate);

            return query
                .GroupBy(b => b.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);
        }

        public Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date)
        {
            return _context.Bookings
                .Where(b => b.RestaurantId == restaurantId && b.Date == date)
                .GroupBy(b => b.TimeSlot.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Count() })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Count);
        }

        public Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date)
        {
            return _context.Bookings
                .Where(b => b.RestaurantId == restaurantId && b.Date == date)
                .GroupBy(b => b.TimeSlot.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Sum(b => b.NumberOfGuests) })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Count);
        }

        public Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date)
        {
            return _context.Bookings
                .Where(b => b.RestaurantId == restaurantId && b.Date == date)
                .GroupBy(b => b.TimeSlot.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Count() })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Count);
        }

        // ==================== MENYSTATISTIK ====================

        public Dictionary<string, int> GetMenuItemsByCategory(
            int restaurantId,
            MenuItem.MenuItemCategory category,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            var menuItemStats = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == category)
                .GroupBy(oi => oi.MenuItem.Name)
                .Select(g => new { Name = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .ToList();

            var result = top
                ? menuItemStats.OrderByDescending(x => x.Count).Take(count)
                : menuItemStats.OrderBy(x => x.Count).Take(count);

            return result.ToDictionary(x => x.Name, x => x.Count);
        }

        public Dictionary<string, int> GetDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            var category = isAlcoholic 
                ? MenuItem.MenuItemCategory.Alkoholdryck 
                : MenuItem.MenuItemCategory.Dryck;

            var menuItemStats = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == category)
                .GroupBy(oi => oi.MenuItem.Name)
                .Select(g => new { Name = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .ToList();

            var result = top
                ? menuItemStats.OrderByDescending(x => x.Count).Take(count)
                : menuItemStats.OrderBy(x => x.Count).Take(count);

            return result.ToDictionary(x => x.Name, x => x.Count);
        }

        /// <summary>
        /// Hämtar detaljerad menystatistik med pris och moms per kategori
        /// </summary>
        public List<MenuItemDetailedStatistic> GetDetailedMenuItemsByCategory(
            int restaurantId,
            MenuItem.MenuItemCategory category,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            var menuItemStats = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == category)
                .GroupBy(oi => new { oi.MenuItem.Name, oi.MenuItem.Price, oi.MenuItem.VAT })
                .Select(g => new MenuItemDetailedStatistic
                {
                    ItemName = g.Key.Name,
                    SoldCount = g.Sum(oi => oi.Quantity),
                    PricePerUnit = g.Key.Price,
                    VATPerUnit = g.Key.VAT
                })
                .ToList();

            var result = top
                ? menuItemStats.OrderByDescending(x => x.SoldCount).Take(count).ToList()
                : menuItemStats.OrderBy(x => x.SoldCount).Take(count).ToList();

            return result;
        }

        /// <summary>
        /// Hämtar detaljerad dryckstatistik med pris och moms baserat på alkoholhalt
        /// </summary>
        public List<MenuItemDetailedStatistic> GetDetailedDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            var category = isAlcoholic 
                ? MenuItem.MenuItemCategory.Alkoholdryck 
                : MenuItem.MenuItemCategory.Dryck;

            var menuItemStats = ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == category)
                .GroupBy(oi => new { oi.MenuItem.Name, oi.MenuItem.Price, oi.MenuItem.VAT })
                .Select(g => new MenuItemDetailedStatistic
                {
                    ItemName = g.Key.Name,
                    SoldCount = g.Sum(oi => oi.Quantity),
                    PricePerUnit = g.Key.Price,
                    VATPerUnit = g.Key.VAT
                })
                .ToList();

            var result = top
                ? menuItemStats.OrderByDescending(x => x.SoldCount).Take(count).ToList()
                : menuItemStats.OrderBy(x => x.SoldCount).Take(count).ToList();

            return result;
        }

        // ==================== FÖRSÄLJNINGSSTATISTIK PER DAG ====================

        public Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
            int restaurantId,
            DateOnly? startDate,
            DateOnly? endDate,
            params MenuItem.MenuItemCategory[] categories)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            return ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => categories.Contains(oi.MenuItem.Category))
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new { Date = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Count);
        }

        public Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            return ordersQuery
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new
                {
                    Date = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);
        }

        public Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            return ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                            oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new
                {
                    Date = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);
        }

        public Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            return ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new
                {
                    Date = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);
        }

        public Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var ordersQuery = GetOrdersQuery(restaurantId, startDate, endDate);

            return ordersQuery
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck)
                .GroupBy(oi => DateOnly.FromDateTime(oi.Order.CreatedAt))
                .Select(g => new
                {
                    Date = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Date)
                .ToDictionary(x => x.Date, x => x.Amount);
        }

        // ==================== FÖRSÄLJNINGSSTATISTIK PER TIMME ====================

        public Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            return _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);
        }

        public Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            return _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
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
        }

        public Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            return _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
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
        }

        public Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            return _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Middag ||
                            oi.MenuItem.Category == MenuItem.MenuItemCategory.Lunch)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);
        }

        public Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            return _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Alkoholdryck)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);
        }

        public Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            var startDateTime = date.ToDateTime(TimeOnly.MinValue);
            var endDateTime = date.ToDateTime(TimeOnly.MaxValue);

            return _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Table != null &&
                           o.Table.RestaurantId == restaurantId &&
                           o.CreatedAt >= startDateTime &&
                           o.CreatedAt <= endDateTime)
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.MenuItem.Category == MenuItem.MenuItemCategory.Dryck)
                .GroupBy(oi => oi.Order.CreatedAt.Hour)
                .Select(g => new
                {
                    Hour = g.Key,
                    Amount = g.Sum(oi => oi.Quantity * oi.MenuItem.Price)
                })
                .OrderBy(x => x.Hour)
                .ToDictionary(x => x.Hour, x => x.Amount);
        }

        // ==================== SERVITÖRSSTATISTIK ====================

        public Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var ordersQuery = _context.Orders
                .Include(o => o.Table)
                .Include(o => o.Employee)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            ordersQuery = ApplyDateFilterOrders(ordersQuery, startDate, endDate);

            // Materialisera data först för att undvika EF-översättningsproblem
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

            // Gruppera och beräkna i minnet
            return orders
                .GroupBy(o => o.WaiterName)
                .Select(g => new
                {
                    WaiterName = g.Key,
                    TotalSales = g.SelectMany(o => o.OrderItems)
                                  .Sum(oi => oi.Quantity * oi.Price)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToDictionary(x => x.WaiterName, x => x.TotalSales);
        }

        /// <summary>
        /// Hämtar total försäljning och total dricks per servitör
        /// </summary>
        public Dictionary<string, (decimal TotalSales, decimal TotalTips)> GetSalesAndTipsPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var ordersQuery = _context.Orders
                 .Include(o => o.Table)
                .Include(o => o.Employee)
                .Include(o => o.OrderItems)
              .ThenInclude(oi => oi.MenuItem)
                 .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId && o.IsPaid);

            ordersQuery = ApplyDateFilterOrders(ordersQuery, startDate, endDate);

            // Materialisera data först för att undvika EF-översättningsproblem
            var orders = ordersQuery
                .Where(o => o.Employee != null)
                .Select(o => new
                {
                    WaiterName = o.Employee!.FirstName + " " + o.Employee.LastName,
                    TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.MenuItem.Price),
                    TipAmount = o.TipAmount
                })
                .ToList();

            // Gruppera och beräkna i minnet
            return orders
                .GroupBy(o => o.WaiterName)
                .Select(g => new
                {
                    WaiterName = g.Key,
                    TotalSales = g.Sum(o => o.TotalAmount),
                    TotalTips = g.Sum(o => o.TipAmount)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToDictionary(
                    x => x.WaiterName,
                    x => (x.TotalSales, x.TotalTips)
                );
        }

        // ==================== HJÄLPMETODER ====================

        /// <summary>
        /// Hämtar orders för en restaurang med eager loading av relationer
        /// </summary>
        private IQueryable<Order> GetOrdersQuery(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            var query = _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Where(o => o.Table != null && o.Table.RestaurantId == restaurantId);

            return ApplyDateFilterOrders(query, startDate, endDate);
        }

        /// <summary>
        /// Tillämpar datumfilter på bokningsquery
        /// </summary>
        private IQueryable<Booking> ApplyDateFilterBookings(IQueryable<Booking> query, DateOnly? startDate, DateOnly? endDate)
        {
            if (startDate.HasValue)
            {
                query = query.Where(b => b.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(b => b.Date <= endDate.Value);
            }

            return query;
        }

        /// <summary>
        /// Tillämpar datumfilter på orderquery (baserat på CreatedAt)
        /// </summary>
        private IQueryable<Order> ApplyDateFilterOrders(IQueryable<Order> query, DateOnly? startDate, DateOnly? endDate)
        {
            if (startDate.HasValue)
            {
                var startDateTime = startDate.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(o => o.CreatedAt >= startDateTime);
            }

            if (endDate.HasValue)
            {
                var endDateTime = endDate.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(o => o.CreatedAt <= endDateTime);
            }

            return query;
        }
    }
}
