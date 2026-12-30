using Datalayer.Repositories.Interfaces;
using Entities.Model;

namespace Businesslayer.Controller.Interfaces
{
    /// <summary>
    /// Controller interface för statistikoperationer
    /// Följer Controller-principen (GRASP) - Koordinerar kommunikation mellan lager
    /// </summary>
    public interface IStatisticsController
    {
        // ==================== BOKNINGSSTATISTIK ====================
        
        int GetTotalBookings(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<int, int> GetBookingsPerEmployee(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date);
        Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date);
        Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date);

        // ==================== MENYSTATISTIK ====================
        
        Dictionary<string, int> GetMenuItemsByCategory(
            int restaurantId,
            MenuItem.MenuItemCategory category,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top);

        Dictionary<string, int> GetDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top);

        /// <summary>
        /// Hämtar detaljerad menystatistik med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedMenuItemsByCategory(
            int restaurantId,
            MenuItem.MenuItemCategory category,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top);

        /// <summary>
        /// Hämtar detaljerad dryckstatistik med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top);

        // ==================== FÖRSÄLJNINGSSTATISTIK PER DAG ====================
        
        Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
            int restaurantId,
            DateOnly? startDate,
            DateOnly? endDate,
            params MenuItem.MenuItemCategory[] categories);

        Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);
        Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        // ==================== FÖRSÄLJNINGSSTATISTIK PER TIMME ====================
        
        Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date);
        Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date);
        Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date);
        Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date);
        Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date);
        Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date);

        // ==================== SERVITÖRSSTATISTIK ====================
        
        Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar total försäljning och total dricks per servitör för en given tidsperiod
        /// </summary>
        Dictionary<string, (decimal TotalSales, decimal TotalTips)> GetSalesAndTipsPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate);
    }
}
