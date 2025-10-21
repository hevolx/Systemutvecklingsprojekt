using Datalayer.Repositories.Interfaces;

namespace EmployeePresentation.Services.Interfaces
{
    /// <summary>
    /// Interface för statistiktjänsten som hanterar bokningsstatistik
    /// </summary>
    public interface IStatisticsService
    {
        /// <summary>
        /// Hämtar antal bokningar per personal för en specifik restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter: Today, ThisWeek, ThisMonth, SpecificMonth</param>
        /// <param name="year">År för specifik månad (om SpecificMonth valts)</param>
        /// <param name="month">Månad för specifik månad (om SpecificMonth valts)</param>
        /// <returns>Dictionary med anställdnamn som nyckel och antal bokningar som värde</returns>
        Dictionary<string, int> GetBookingsPerStaff(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter: Today, ThisWeek, ThisMonth, SpecificMonth</param>
        /// <param name="year">År för specifik månad (om SpecificMonth valts)</param>
        /// <param name="month">Månad för specifik månad (om SpecificMonth valts)</param>
        /// <returns>Antal bokningar</returns>
        int GetTotalBookingsForRestaurant(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar mest sålda maträtter för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="topCount">Antal maträtter att visa</param>
        /// <returns>Dictionary med maträtt som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetTopFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar minst sålda maträtter för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="bottomCount">Antal maträtter att visa</param>
        /// <returns>Dictionary med maträtt som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetBottomFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar mest sålda drycker för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="topCount">Antal drycker att visa</param>
        /// <returns>Dictionary med dryck som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetTopDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar minst sålda drycker för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="bottomCount">Antal drycker att visa</param>
        /// <returns>Dictionary med dryck som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetBottomDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar mest sålda alkoholfria drycker för en restaurang med tidsfilter
        /// </summary>
        Dictionary<string, int> GetTopNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar minst sålda alkoholfria drycker för en restaurang med tidsfilter
        /// </summary>
        Dictionary<string, int> GetBottomNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar mest sålda alkoholdrycker för en restaurang med tidsfilter
        /// </summary>
        Dictionary<string, int> GetTopAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar minst sålda alkoholdrycker för en restaurang med tidsfilter
        /// </summary>
        Dictionary<string, int> GetBottomAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar antal bokningar per dag för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med datum som nyckel och antal bokningar som värde</returns>
        Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal sålda maträtter per dag för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med datum som nyckel och antal sålda maträtter som värde</returns>
        Dictionary<DateOnly, int> GetFoodSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal sålda drycker per dag för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med datum som nyckel och antal sålda drycker som värde</returns>
        Dictionary<DateOnly, int> GetDrinkSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar total försäljning i kronor per dag för en restaurang
        /// </summary>
        Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar försäljning av mat i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar försäljning av alkoholdrycker i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar försäljning av alkoholfria drycker i kronor per dag
        /// </summary>
        Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal gäster per dag baserat på bokningar
        /// </summary>
        Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal bokade bord per dag baserat på bokningar
        /// </summary>
        Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal bokningar per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal gäster per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal bokade bord per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal sålda maträtter per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar antal sålda drycker per timme för en specifik dag
        /// </summary>
        Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date);

        /// <summary>
        /// Hämtar total försäljning i kronor per timme för en specifik dag
        /// </summary>
        Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date);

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

        /// <summary>
        /// Hämtar försäljning per servitör/säljare för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med servitörens namn som nyckel och total försäljning i SEK som värde</returns>
        Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null);

        // ==================== DETALJERAD MENYSTATISTIK MED PRIS & MOMS ====================

        /// <summary>
        /// Hämtar detaljerad statistik för mest sålda maträtter med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedTopFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar detaljerad statistik för minst sålda maträtter med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedBottomFoodItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar detaljerad statistik för mest sålda alkoholdrycker med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedTopAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar detaljerad statistik för minst sålda alkoholdrycker med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedBottomAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar detaljerad statistik för mest sålda alkoholfria drycker med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedTopNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar detaljerad statistik för minst sålda alkoholfria drycker med pris och moms
        /// </summary>
        List<MenuItemDetailedStatistic> GetDetailedBottomNonAlcoholicDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.Today, int? year = null, int? month = null, int bottomCount = 5);
    }

    /// <summary>
    /// Filter för tidsperiod i statistik
    /// </summary>
    public enum TimeFilter
    {
        Today,          // Dagens statistik
        ThisWeek,       // Innevarande vecka
        ThisMonth,      // Innevarande månad
        SpecificMonth   // Specifik månad (kräver year och month)
    }

    /// <summary>
    /// Typ av data att visa i diagram
    /// </summary>
    public enum ChartDataType
    {
        Bookings,      // Bokningar per dag
        FoodSales,     // Mat sålda per dag
        DrinkSales     // Dryck sålda per dag
    }
}
