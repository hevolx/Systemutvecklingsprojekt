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

        /// <summary>
        /// Skapar trendanalysdiagram (Bokningar/Mat/Dryck per timme eller dag)
        /// </summary>
        PlotModel CreateTrendChart();
       

        void AddHourlyTrendSeries();
         

        void AddDailyTrendSeries();
        

        // ==================== FÖRSÄLJNINGSÖVERSIKT ====================
        /// <summary>
        /// Skapar försäljningsöversiktsdiagram (Total försäljning i SEK)
        /// </summary>
        PlotModel CreateSalesOverviewChart();

        void AddHourlySalesSeries(PlotModel plotModel, Dictionary<int, decimal> salesPerHour);

        void AddDailySalesSeries(PlotModel plotModel, Dictionary<DateOnly, decimal> salesPerDay);

        // ==================== PRODUKTFÖRSÄLJNING ====================
        /// <summary>
        /// Skapar produktförsäljningsdiagram (Mat/Alkohol/Alkoholfritt)
        /// </summary>
        PlotModel CreateProductSalesChart();

        void AddHourlyProductSeries();
         

        void AddDailyProductSeries();

        // ==================== BELÄGGNING ====================
        /// <summary>
        /// Skapar beläggningsdiagram (Bokningar/Bord/Gäster)
        /// </summary>
        PlotModel CreateOccupancyChart();

        void AddHourlyOccupancySeries();

        void AddDailyOccupancySeries();

        // ==================== HJÄLPMETODER ====================
        /// <summary>
        /// Skapar en standardiserad LineSeries
        /// </summary>
        LineSeries CreateLineSeries(string title, OxyColor color, MarkerType markerType);
    }
}
