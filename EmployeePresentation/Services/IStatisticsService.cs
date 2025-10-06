namespace EmployeePresentation.Services
{
    /// <summary>
    /// Interface för statistiktjänsten som hanterar bokningsstatistik
    /// </summary>
    public interface IStatisticsService
    {
        /// <summary>
        /// Hämtar antal bokningar per personal för en specifik restaurang
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <returns>Dictionary med anställdnamn som nyckel och antal bokningar som värde</returns>
        Dictionary<string, int> GetBookingsPerStaff(int restaurantId);

        /// <summary>
        /// Hämtar totalt antal bokningar för en restaurang
        /// </summary>
        /// <param name="restaurantId">Restaurang ID</param>
        /// <returns>Antal bokningar</returns>
        int GetTotalBookingsForRestaurant(int restaurantId);
    }
}
