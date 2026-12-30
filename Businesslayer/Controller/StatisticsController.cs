using Businesslayer.Controller.Interfaces;
using Datalayer;
using Datalayer.Repositories.Interfaces;
using Entities.Model;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller för statistikoperationer
    /// Följer Controller-principen (GRASP) och Layered Architecture
    /// Ansvarar för att koordinera kommunikation mellan Presentationslager och Datalager
    /// </summary>
    public class StatisticsController : IStatisticsController
    {
        private readonly IUnitOfWork _unitOfWork;

        public StatisticsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ==================== BOKNINGSSTATISTIK ====================

        public int GetTotalBookings(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetTotalBookings(restaurantId, startDate, endDate);
        }

        public Dictionary<int, int> GetBookingsPerEmployee(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetBookingsPerEmployee(restaurantId, startDate, endDate);
        }

        public Dictionary<DateOnly, int> GetBookingsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetBookingsPerDay(restaurantId, startDate, endDate);
        }

        public Dictionary<DateOnly, int> GetGuestsPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetGuestsPerDay(restaurantId, startDate, endDate);
        }

        public Dictionary<DateOnly, int> GetTablesPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetTablesPerDay(restaurantId, startDate, endDate);
        }

        public Dictionary<int, int> GetBookingsPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetBookingsPerHour(restaurantId, date);
        }

        public Dictionary<int, int> GetGuestsPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetGuestsPerHour(restaurantId, date);
        }

        public Dictionary<int, int> GetTablesPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetTablesPerHour(restaurantId, date);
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
            return _unitOfWork.Statistics.GetMenuItemsByCategory(
                restaurantId, category, startDate, endDate, count, top);
        }

        public Dictionary<string, int> GetDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            return _unitOfWork.Statistics.GetDrinkItemsByAlcoholType(
                restaurantId, isAlcoholic, startDate, endDate, count, top);
        }

        public List<MenuItemDetailedStatistic> GetDetailedMenuItemsByCategory(
            int restaurantId,
            MenuItem.MenuItemCategory category,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            return _unitOfWork.Statistics.GetDetailedMenuItemsByCategory(
                restaurantId, category, startDate, endDate, count, top);
        }

        public List<MenuItemDetailedStatistic> GetDetailedDrinkItemsByAlcoholType(
            int restaurantId,
            bool isAlcoholic,
            DateOnly? startDate,
            DateOnly? endDate,
            int count,
            bool top)
        {
            return _unitOfWork.Statistics.GetDetailedDrinkItemsByAlcoholType(
                restaurantId, isAlcoholic, startDate, endDate, count, top);
        }

        // ==================== FÖRSÄLJNINGSSTATISTIK PER DAG ====================

        public Dictionary<DateOnly, int> GetMenuItemSalesPerDay(
            int restaurantId,
            DateOnly? startDate,
            DateOnly? endDate,
            params MenuItem.MenuItemCategory[] categories)
        {
            return _unitOfWork.Statistics.GetMenuItemSalesPerDay(
                restaurantId, startDate, endDate, categories);
        }

        public Dictionary<DateOnly, decimal> GetTotalSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetTotalSalesAmountPerDay(restaurantId, startDate, endDate);
        }

        public Dictionary<DateOnly, decimal> GetFoodSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetFoodSalesAmountPerDay(restaurantId, startDate, endDate);
        }

        public Dictionary<DateOnly, decimal> GetAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetAlcoholicDrinkSalesAmountPerDay(restaurantId, startDate, endDate);
        }

        public Dictionary<DateOnly, decimal> GetNonAlcoholicDrinkSalesAmountPerDay(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetNonAlcoholicDrinkSalesAmountPerDay(restaurantId, startDate, endDate);
        }

        // ==================== FÖRSÄLJNINGSSTATISTIK PER TIMME ====================

        public Dictionary<int, decimal> GetTotalSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetTotalSalesAmountPerHour(restaurantId, date);
        }

        public Dictionary<int, int> GetFoodSalesPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetFoodSalesPerHour(restaurantId, date);
        }

        public Dictionary<int, int> GetDrinkSalesPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetDrinkSalesPerHour(restaurantId, date);
        }

        public Dictionary<int, decimal> GetFoodSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetFoodSalesAmountPerHour(restaurantId, date);
        }

        public Dictionary<int, decimal> GetAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetAlcoholicDrinkSalesAmountPerHour(restaurantId, date);
        }

        public Dictionary<int, decimal> GetNonAlcoholicDrinkSalesAmountPerHour(int restaurantId, DateOnly date)
        {
            return _unitOfWork.Statistics.GetNonAlcoholicDrinkSalesAmountPerHour(restaurantId, date);
        }

        // ==================== SERVITÖRSSTATISTIK ====================

        public Dictionary<string, decimal> GetSalesPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetSalesPerWaiter(restaurantId, startDate, endDate);
        }

        public Dictionary<string, (decimal TotalSales, decimal TotalTips)> GetSalesAndTipsPerWaiter(int restaurantId, DateOnly? startDate, DateOnly? endDate)
        {
            return _unitOfWork.Statistics.GetSalesAndTipsPerWaiter(restaurantId, startDate, endDate);
        }
    }
}
