using Entities.Model.Employees;
using QuestPDF.Infrastructure;
using System.IO;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IStatisticsPDFService
    {
        /// <summary>
        /// Genererar en komplett PDF-rapport med statistik
        /// </summary>
        byte[] GenerateStatisticsReport(RestaurantManager restaurantManager, TimeFilter filter, int? year = null, int? month = null);

        /// <summary>
        /// Sparar PDF till disk och returnerar sökvägen
        /// </summary>
        string SavePDFReport(RestaurantManager restaurantManager, TimeFilter filter, int? year = null, int? month = null);

        // ==================== PRIVATA HJÄLPMETODER ====================

        void ComposeHeader(IContainer container, string restaurantName, TimeFilter filter, int? year, int? month);

        void ComposeContent(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month);

        void ComposeBookingStatistics(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month);

        void ComposeProductSales(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month);

        void ComposeSalesOverview(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month);

        void ComposeWaiterStatistics(IContainer container, int restaurantId, TimeFilter filter, int? year, int? month);
       
        string GetFilterDescription(TimeFilter filter, int? year, int? month);
       
        string GetFilterName(TimeFilter filter, int? year, int? month);

        string GetMonthName(int month);
    }
}
