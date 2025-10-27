using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IChartBuilderService
    {
        // ==================== GRUNDLÄGGANDE DIAGRAM ====================
        /// <summary>
        /// Skapar en grundläggande PlotModel med standardinställningar
        /// </summary>
        PlotModel CreateBasicPlotModel(string title, string yAxisTitle);

        // ==================== TRENDANALYSDIAGRAM ====================
        /// <summary>
        /// Skapar trendanalysdiagram (Bokningar/Mat/Dryck per timme eller dag)
        /// </summary>
        PlotModel CreateTrendChart(bool showPerHour,
            Dictionary<int, int>? bookingsData = null,
            Dictionary<int, int>? foodData = null,
            Dictionary<int, int>? drinkData = null,
            Dictionary<DateOnly, int>? bookingsPerDay = null,
            Dictionary<DateOnly, int>? foodPerDay = null,
            Dictionary<DateOnly, int>? drinkPerDay = null);
       

        // ==================== FÖRSÄLJNINGSÖVERSIKT ====================
        /// <summary>
        /// Skapar försäljningsöversiktsdiagram (Total försäljning i SEK)
        /// </summary>
        PlotModel CreateSalesOverviewChart(bool showPerHour,
            Dictionary<int, decimal>? salesPerHour = null,
            Dictionary<DateOnly, decimal>? salesPerDay = null);

        // ==================== PRODUKTFÖRSÄLJNING ====================
        /// <summary>
        /// Skapar produktförsäljningsdiagram (Mat/Alkohol/Alkoholfritt)
        /// </summary>
        PlotModel CreateProductSalesChart(bool showPerHour,
            Dictionary<int, decimal>? foodDataHour = null,
            Dictionary<int, decimal>? alcoholicDataHour = null,
            Dictionary<int, decimal>? nonAlcoholicDataHour = null,
            Dictionary<DateOnly, decimal>? foodDataDay = null,
            Dictionary<DateOnly, decimal>? alcoholicDataDay = null,
            Dictionary<DateOnly, decimal>? nonAlcoholicDataDay = null);

        // ==================== BELÄGGNING ====================
        /// <summary>
        /// Skapar beläggningsdiagram (Bokningar/Bord/Gäster)
        /// </summary>
        PlotModel CreateOccupancyChart(bool showPerHour,
            Dictionary<int, int>? bookingsHour = null,
            Dictionary<int, int>? tablesHour = null,
            Dictionary<int, int>? guestsHour = null,
            Dictionary<DateOnly, int>? bookingsDay = null,
            Dictionary<DateOnly, int>? tablesDay = null,
            Dictionary<DateOnly, int>? guestsDay = null);
    }
}
