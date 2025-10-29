using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface för statistikrelaterade dataåtkomstoperationer
    /// Följer Information Expert (GRASP) - Repository har ansvaret för dataåtkomst
    /// </summary>
    public interface IStatisticsRepository
    {
        // ==================== BOKNINGSSTATISTIK ====================
        
        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang inom ett datumintervall
        /// </summary>
        int GetTotalBookings(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar bokningar per personal för en restaurang inom ett datumintervall
        /// </summary>
        Dictionary<int, int> GetBookingsPerEmployee(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar bokningar per dag för en restaurang inom ett datumintervall
        /// </summary>
        Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar antal gäster per dag baserat på bokningar
        /// </summary>
        Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar antal bokade bord per dag (räknar antal bokningar per dag)
        /// </summary>
        Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar antal bokningar per timme för en specifik dag baserat på TimeSlot
        /// </summary>
        Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal gäster per timme för en specifik dag baserat på bokningar
        /// </summary>
        Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal bokade bord per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date);

        // ==================== MENYSTATISTIK ====================

        /// <summary>
        /// Hämtar mest/minst sålda menyer baserat på kategori
        /// </summary>
        Dictionary<string, int> GetMenuItemsByCategory(
            int restaurantId, 
            MenuItem.MenuItemCategory category, 
            DateOnly? startDate, 
            DateOnly? endDate, 
            int count, 
            bool top);

        /// <summary>
        /// Hämtar mest/minst sålda drycker baserat på alkoholhalt
        /// </summary>
        Dictionary<string, int> GetDrinkItemsByAlcoholType(
            int restaurantId, 
            bool isAlcoholic, 
            DateOnly? startDate, 
            DateOnly? endDate, 
            int count, 
            bool top);

        /// <summary>
        /// Hämtar detaljerad menystatistik med pris och moms per kategori
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedMenuItemsByCategory(
            int restaurantId,
            MenuItem.MenuItemCategory category,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top);

        /// <summary>
        /// Hämtar detaljerad dryckstatistik med pris och moms baserat på alkoholhalt
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top);

        // ==================== FÖRSÄLJNINGSSTATISTIK PER DAG ====================

        /// <summary>
        /// Hämtar antal sålda menyer per dag baserat på kategori
        /// </summary>
        Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
            int restaurantId, 
            DateOnly? startDate, 
            DateOnly? endDate, 
            params MenuItem.MenuItemCategory[] categories);

        /// <summary>
        /// Hämtar total försäljning i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar försäljning av mat i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar försäljning av alkoholdrycker i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar försäljning av alkoholfria drycker i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        // ==================== FÖRSÄLJNINGSSTATISTIK PER TIMME ====================

        /// <summary>
        /// Hämtar total försäljning i kronor per timme för en specifik dag
        /// </summary>
        Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal sålda maträtter per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal sålda drycker per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar försäljning av mat i kronor per timme för en specifik dag
        /// </summary>
        Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar försäljning av alkoholdrycker i kronor per timme för en specifik dag
        /// </summary>
        Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar försäljning av alkoholfria drycker i kronor per timme för en specifik dag
        /// </summary>
        Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date);

        // ==================== SERVITÖRSSTATISTIK ====================

        /// <summary>
        /// Hämtar försäljning per servitör/säljare för en restaurang
        /// </summary>
        Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate);

        /// <summary>
        /// Hämtar total försäljning och total dricks per servitör för en restaurang inom ett datumintervall
        /// </summary>
        Dictionary<string, (decimal TotalSales, decimal TotalTips)> GetSalesAndTipsPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate);
    }

    /// <summary>
    /// Detaljerad statistik för menyobjekt med pris och moms
    /// </summary>
    public class MenuItemDetailedStatistic
    {
        public string ItemName { get; set; } = string.Empty;
        public int SoldCount { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal VATPerUnit { get; set; }
    }
}
