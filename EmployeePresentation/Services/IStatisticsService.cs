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
}
