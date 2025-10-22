using Entities.Model.Employees;
using EmployeePresentation.Helpers;
using QuestPDF.Infrastructure;

namespace EmployeePresentation.Services.Interfaces
{
    /// <summary>
    /// Service för att generera PDF-rapporter med statistik
    /// </summary>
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
    }
}
