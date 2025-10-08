namespace EmployeePresentation.Services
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
        /// <param name="filter">Tidsfilter: All, Week, Month, SpecificMonth</param>
        /// <param name="year">År för specifik månad (om SpecificMonth valts)</param>
        /// <param name="month">Månad för specifik månad (om SpecificMonth valts)</param>
        /// <returns>Dictionary med anställdnamn som nyckel och antal bokningar som värde</returns>
        Dictionary<string, int> GetBookingsPerStaff(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter: All, Week, Month, SpecificMonth</param>
        /// <param name="year">År för specifik månad (om SpecificMonth valts)</param>
        /// <param name="month">Månad för specifik månad (om SpecificMonth valts)</param>
        /// <returns>Antal bokningar</returns>
        int GetTotalBookingsForRestaurant(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar mest sålda maträtter för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="topCount">Antal maträtter att visa</param>
        /// <returns>Dictionary med maträtt som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetTopFoodItems(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar minst sålda maträtter för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="bottomCount">Antal maträtter att visa</param>
        /// <returns>Dictionary med maträtt som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetBottomFoodItems(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar mest sålda drycker för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="topCount">Antal drycker att visa</param>
        /// <returns>Dictionary med dryck som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetTopDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null, int topCount = 5);

        /// <summary>
        /// Hämtar minst sålda drycker för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <param name="bottomCount">Antal drycker att visa</param>
        /// <returns>Dictionary med dryck som nyckel och antal sålda som värde</returns>
        Dictionary<string, int> GetBottomDrinkItems(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null, int bottomCount = 5);

        /// <summary>
        /// Hämtar antal bokningar per dag för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med datum som nyckel och antal bokningar som värde</returns>
        Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal sålda maträtter per dag för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med datum som nyckel och antal sålda maträtter som värde</returns>
        Dictionary<DateOnly, int> GetFoodSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null);

        /// <summary>
        /// Hämtar antal sålda drycker per dag för en restaurang med tidsfilter
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <param name="filter">Tidsfilter</param>
        /// <param name="year">År för specifik månad</param>
        /// <param name="month">Månad för specifik månad</param>
        /// <returns>Dictionary med datum som nyckel och antal sålda drycker som värde</returns>
        Dictionary<DateOnly, int> GetDrinkSalesPerDay(int restaurantId, TimeFilter filter = TimeFilter.All, int? year = null, int? month = null);
    }

    /// <summary>
    /// Filter för tidsperiod i statistik
    /// </summary>
    public enum TimeFilter
    {
        All,            // Alla bokningar
        Week,           // Senaste veckan
        Month,          // Senaste 30 dagarna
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
