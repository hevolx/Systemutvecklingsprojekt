using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Entities.Model.Employees;
using EmployeePresentation.Services;
using OxyPlot;

namespace EmployeePresentation.ViewModel.RestaurantManagerViewModels
{
    /// <summary>
    /// ViewModel för att hantera statistikdata för bokningar
    /// Refaktorerad enligt GRASP & SOLID - Delegerar diagram-skapande till ChartBuilderService
    /// </summary>
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly IStatisticsService _statisticsService;
        private readonly ChartBuilderService _chartBuilder;

        // ==================== PROPERTIES ====================

        [ObservableProperty]
        private ObservableCollection<StaffBookingStatistic> staffBookings = new ObservableCollection<StaffBookingStatistic>();

        [ObservableProperty]
        private int totalBookings;

        [ObservableProperty]
        private string restaurantName = string.Empty;

        [ObservableProperty]
        private TimeFilter selectedFilter = TimeFilter.Today;

        [ObservableProperty]
        private string filterDescription = "Dagens statistik";

        [ObservableProperty]
        private ObservableCollection<MonthOption> availableMonths = new ObservableCollection<MonthOption>();

        [ObservableProperty]
        private MonthOption? selectedMonth;

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> topFoodItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> bottomFoodItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> topDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> bottomDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> topNonAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> bottomNonAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> topAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> bottomAlcoholicDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<WaiterSalesStatistic> waiterSales = new ObservableCollection<WaiterSalesStatistic>();

        [ObservableProperty]
        private PlotModel? chartModel;

        [ObservableProperty]
        private PlotModel? salesOverviewChartModel;

        [ObservableProperty]
        private PlotModel? productSalesChartModel;

        [ObservableProperty]
        private PlotModel? bookingStatsChartModel;

        [ObservableProperty]
        private PlotModel? occupancyChartModel;

        [ObservableProperty]
        private bool showBookings = true;

        [ObservableProperty]
        private bool showFoodSales = false;

        [ObservableProperty]
        private bool showDrinkSales = false;

        [ObservableProperty]
        private bool showFood = true;

        [ObservableProperty]
        private bool showAlcoholic = false;

        [ObservableProperty]
        private bool showNonAlcoholic = false;

        [ObservableProperty]
        private bool showGuests = false;

        [ObservableProperty]
        private bool showTables = false;

        private RestaurantManager? _currentRestaurantManager;

        // ==================== CONSTRUCTOR ====================

        public StatisticsViewModel()
        {
            _statisticsService = new StatisticsService();
            _chartBuilder = new ChartBuilderService();
            PopulateAvailableMonths();
        }

        // ==================== INITIALIZATION ====================

        private void PopulateAvailableMonths()
        {
            var today = DateTime.Today;
            for (int i = 0; i < 12; i++)
            {
                var date = today.AddMonths(-i);
                this.availableMonths.Add(new MonthOption
                {
                    Year = date.Year,
                    Month = date.Month,
                    DisplayName = $"{GetMonthName(date.Month)} {date.Year}",
                    FilterType = TimeFilter.SpecificMonth
                });
            }
        }

        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "Januari", 2 => "Februari", 3 => "Mars", 4 => "April",
                5 => "Maj", 6 => "Juni", 7 => "Juli", 8 => "Augusti",
                9 => "September", 10 => "Oktober", 11 => "November", 12 => "December",
                _ => ""
            };
        }

        public void LoadStatistics(RestaurantManager restaurantManager)
        {
            if (restaurantManager?.Restaurant == null) return;

            _currentRestaurantManager = restaurantManager;
            this.restaurantName = restaurantManager.Restaurant.Name;
            this.selectedFilter = TimeFilter.Today;
            this.selectedMonth = null;

            RefreshStatistics();
        }

        // ==================== REFRESH LOGIC ====================

        private void RefreshStatistics()
        {
            if (_currentRestaurantManager?.Restaurant == null) return;

            var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
            int? year = null;
            int? month = null;

            if (this.selectedFilter == TimeFilter.SpecificMonth && this.selectedMonth != null)
            {
                year = this.selectedMonth.Year;
                month = this.selectedMonth.Month;
            }

            // Uppdatera bokningsstatistik
            TotalBookings = _statisticsService.GetTotalBookingsForRestaurant(restaurantId, this.selectedFilter, year, month);

            var bookingsPerStaff = _statisticsService.GetBookingsPerStaff(restaurantId, this.selectedFilter, year, month);
            this.staffBookings.Clear();
            foreach (var booking in bookingsPerStaff.OrderByDescending(x => x.Value))
            {
                this.staffBookings.Add(new StaffBookingStatistic
                {
                    StaffName = booking.Key,
                    BookingCount = booking.Value
                });
            }

            // Uppdatera diagram
            UpdateAllCharts(restaurantId, year, month);

            // Uppdatera statistiktabeller
            UpdateStatisticsTables(restaurantId, year, month);

            UpdateFilterDescription();
        }

        private void UpdateStatisticsTables(int restaurantId, int? year, int? month)
        {
            // Maträtter - UPPDATERAD MED PRIS & MOMS
            UpdateDetailedCollection(this.topFoodItems, _statisticsService.GetDetailedTopFoodItems(restaurantId, this.selectedFilter, year, month));
            UpdateDetailedCollection(this.bottomFoodItems, _statisticsService.GetDetailedBottomFoodItems(restaurantId, this.selectedFilter, year, month));

            // Drycker - använder gamla metoden (ingen pris/moms-info krävs här)
            UpdateCollection(this.topDrinkItems, _statisticsService.GetTopDrinkItems(restaurantId, this.selectedFilter, year, month));
            UpdateCollection(this.bottomDrinkItems, _statisticsService.GetBottomDrinkItems(restaurantId, this.selectedFilter, year, month));

            // Alkoholfria drycker - UPPDATERAD MED PRIS & MOMS
            UpdateDetailedCollection(this.topNonAlcoholicDrinkItems, _statisticsService.GetDetailedTopNonAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month));
            UpdateDetailedCollection(this.bottomNonAlcoholicDrinkItems, _statisticsService.GetDetailedBottomNonAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month));

            // Alkoholdrycker - UPPDATERAD MED PRIS & MOMS
            UpdateDetailedCollection(this.topAlcoholicDrinkItems, _statisticsService.GetDetailedTopAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month));
            UpdateDetailedCollection(this.bottomAlcoholicDrinkItems, _statisticsService.GetDetailedBottomAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month));

            // Servitörsförsäljning
            var waiterSalesData = _statisticsService.GetSalesPerWaiter(restaurantId, this.selectedFilter, year, month);
            this.waiterSales.Clear();
            foreach (var sale in waiterSalesData)
            {
                this.waiterSales.Add(new WaiterSalesStatistic
                {
                    WaiterName = sale.Key,
                    TotalSales = sale.Value
                });
            }
        }

        private void UpdateCollection(ObservableCollection<MenuItemStatistic> collection, Dictionary<string, int> data)
        {
            collection.Clear();
            foreach (var item in data)
            {
                collection.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value,
                    PricePerUnit = 0,  // Ingen pris-info från denna metod
                    VATPerUnit = 0     // Ingen moms-info från denna metod
                });
            }
        }

        /// <summary>
        /// Uppdaterar kollektion med detaljerad statistik (inkl. pris och moms)
        /// </summary>
        private void UpdateDetailedCollection(ObservableCollection<MenuItemStatistic> collection, List<Datalayer.Repositories.Interfaces.MenuItemDetailedStatistic> data)
        {
            collection.Clear();
            foreach (var item in data)
            {
                collection.Add(new MenuItemStatistic
                {
                    ItemName = item.ItemName,
                    SoldCount = item.SoldCount,
                    PricePerUnit = item.PricePerUnit,
                    VATPerUnit = item.VATPerUnit
                });
            }
        }

        // ==================== CHART UPDATES (using ChartBuilderService) ====================

        private void UpdateAllCharts(int restaurantId, int? year, int? month)
        {
            UpdateChart(restaurantId, year, month);
            UpdateSalesOverviewChart(restaurantId, year, month);
            UpdateProductSalesChart(restaurantId, year, month);
            UpdateOccupancyChart(restaurantId, year, month);
        }

        private void UpdateChart(int restaurantId, int? year, int? month)
        {
            bool showPerHour = this.selectedFilter == TimeFilter.Today;
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (showPerHour)
            {
                var bookingsData = ShowBookings ? _statisticsService.GetBookingsPerHour(restaurantId, today) : null;
                var foodData = ShowFoodSales ? _statisticsService.GetFoodSalesPerHour(restaurantId, today) : null;
                var drinkData = ShowDrinkSales ? _statisticsService.GetDrinkSalesPerHour(restaurantId, today) : null;

                ChartModel = _chartBuilder.CreateTrendChart(true, bookingsData, foodData, drinkData);
            }
            else
            {
                var bookingsData = ShowBookings ? _statisticsService.GetBookingsPerDay(restaurantId, this.selectedFilter, year, month) : null;
                var foodData = ShowFoodSales ? _statisticsService.GetFoodSalesPerDay(restaurantId, this.selectedFilter, year, month) : null;
                var drinkData = ShowDrinkSales ? _statisticsService.GetDrinkSalesPerDay(restaurantId, this.selectedFilter, year, month) : null;

                ChartModel = _chartBuilder.CreateTrendChart(false, null, null, null, bookingsData, foodData, drinkData);
            }
        }

        private void UpdateSalesOverviewChart(int restaurantId, int? year, int? month)
        {
            bool showPerHour = this.selectedFilter == TimeFilter.Today;
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (showPerHour)
            {
                var salesPerHour = _statisticsService.GetTotalSalesAmountPerHour(restaurantId, today);
                SalesOverviewChartModel = _chartBuilder.CreateSalesOverviewChart(true, salesPerHour);
            }
            else
            {
                var salesPerDay = _statisticsService.GetTotalSalesAmountPerDay(restaurantId, this.selectedFilter, year, month);
                SalesOverviewChartModel = _chartBuilder.CreateSalesOverviewChart(false, null, salesPerDay);
            }
        }

        private void UpdateProductSalesChart(int restaurantId, int? year, int? month)
        {
            bool showPerHour = this.selectedFilter == TimeFilter.Today;
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (showPerHour)
            {
                var foodData = ShowFood ? _statisticsService.GetFoodSalesAmountPerHour(restaurantId, today) : null;
                var alcoholicData = ShowAlcoholic ? _statisticsService.GetAlcoholicDrinkSalesAmountPerHour(restaurantId, today) : null;
                var nonAlcoholicData = ShowNonAlcoholic ? _statisticsService.GetNonAlcoholicDrinkSalesAmountPerHour(restaurantId, today) : null;

                ProductSalesChartModel = _chartBuilder.CreateProductSalesChart(true, foodData, alcoholicData, nonAlcoholicData);
            }
            else
            {
                var foodData = ShowFood ? _statisticsService.GetFoodSalesAmountPerDay(restaurantId, this.selectedFilter, year, month) : null;
                var alcoholicData = ShowAlcoholic ? _statisticsService.GetAlcoholicDrinkSalesAmountPerDay(restaurantId, this.selectedFilter, year, month) : null;
                var nonAlcoholicData = ShowNonAlcoholic ? _statisticsService.GetNonAlcoholicDrinkSalesAmountPerDay(restaurantId, this.selectedFilter, year, month) : null;

                ProductSalesChartModel = _chartBuilder.CreateProductSalesChart(false, null, null, null, foodData, alcoholicData, nonAlcoholicData);
            }
        }

        private void UpdateOccupancyChart(int restaurantId, int? year, int? month)
        {
            bool showPerHour = this.selectedFilter == TimeFilter.Today;
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (showPerHour)
            {
                var bookingsData = ShowBookings ? _statisticsService.GetBookingsPerHour(restaurantId, today) : null;
                var tablesData = ShowTables ? _statisticsService.GetTablesPerHour(restaurantId, today) : null;
                var guestsData = ShowGuests ? _statisticsService.GetGuestsPerHour(restaurantId, today) : null;

                OccupancyChartModel = _chartBuilder.CreateOccupancyChart(true, bookingsData, tablesData, guestsData);
            }
            else
            {
                var bookingsData = ShowBookings ? _statisticsService.GetBookingsPerDay(restaurantId, this.selectedFilter, year, month) : null;
                var tablesData = ShowTables ? _statisticsService.GetTablesPerDay(restaurantId, this.selectedFilter, year, month) : null;
                var guestsData = ShowGuests ? _statisticsService.GetGuestsPerDay(restaurantId, this.selectedFilter, year, month) : null;

                OccupancyChartModel = _chartBuilder.CreateOccupancyChart(false, null, null, null, bookingsData, tablesData, guestsData);
            }
        }

        private void UpdateFilterDescription()
        {
            this.filterDescription = this.selectedFilter switch
            {
                TimeFilter.Today => "Dagens statistik",
                TimeFilter.ThisWeek => "Denna veckan",
                TimeFilter.ThisMonth => "Denna månaden",
                TimeFilter.SpecificMonth when this.selectedMonth != null => $"{this.selectedMonth.DisplayName}",
                _ => "Idag"
            };
        }

        // ==================== COMMANDS ====================

        [RelayCommand]
        private void SetFilterToday()
        {
            this.selectedFilter = TimeFilter.Today;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        [RelayCommand]
        private void SetFilterThisWeek()
        {
            this.selectedFilter = TimeFilter.ThisWeek;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        [RelayCommand]
        private void SetFilterThisMonth()
        {
            this.selectedFilter = TimeFilter.ThisMonth;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        [RelayCommand]
        private void OpenMonthSelector()
        {
            this.selectedFilter = TimeFilter.SpecificMonth;
            
            if (this.selectedMonth == null && this.availableMonths.Count > 0)
            {
                this.selectedMonth = this.availableMonths[0];
            }
            
            RefreshStatistics();
        }

        // ==================== PROPERTY CHANGED HANDLERS ====================

        protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (_currentRestaurantManager?.Restaurant == null) return;

            var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
            int? year = null;
            int? month = null;

            if (this.selectedFilter == TimeFilter.SpecificMonth && this.selectedMonth != null)
            {
                year = this.selectedMonth.Year;
                month = this.selectedMonth.Month;
            }

            // Uppdatera när månadsval ändras
            if (e.PropertyName == nameof(SelectedMonth) && this.selectedMonth != null)
            {
                this.selectedFilter = TimeFilter.SpecificMonth;
                RefreshStatistics();
            }
            // Uppdatera trendanalys och beläggning när checkboxar ändras
            else if (e.PropertyName == nameof(ShowBookings) || 
                     e.PropertyName == nameof(ShowFoodSales) || 
                     e.PropertyName == nameof(ShowDrinkSales))
            {
                UpdateChart(restaurantId, year, month);
                UpdateOccupancyChart(restaurantId, year, month);
            }
            // Uppdatera produktförsäljning
            else if (e.PropertyName == nameof(ShowFood) ||
                     e.PropertyName == nameof(ShowAlcoholic) ||
                     e.PropertyName == nameof(ShowNonAlcoholic))
            {
                UpdateProductSalesChart(restaurantId, year, month);
            }
            // Uppdatera beläggning för gäster/bord
            else if (e.PropertyName == nameof(ShowGuests) ||
                     e.PropertyName == nameof(ShowTables))
            {
                UpdateOccupancyChart(restaurantId, year, month);
            }
        }
    }

    // ==================== HELPER CLASSES ====================

    public class StaffBookingStatistic
    {
        public string StaffName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
    }

    public class MenuItemStatistic
    {
        public string ItemName { get; set; } = string.Empty;
        public int SoldCount { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal VATPerUnit { get; set; }
        
        public decimal TotalCost => PricePerUnit * SoldCount;
        public decimal TotalVAT => VATPerUnit * SoldCount;
        
        public string FormattedTotalCost => $"{TotalCost:N2} kr";
        public string FormattedTotalVAT => $"{TotalVAT:N2} kr";
        public string FormattedPricePerUnit => $"{PricePerUnit:N2} kr";
        public string FormattedVATPerUnit => $"{VATPerUnit:N2} kr";
    }

    public class WaiterSalesStatistic
    {
        public string WaiterName { get; set; } = string.Empty;
        public decimal TotalSales { get; set; }
        public string FormattedSales => $"{TotalSales:N2} kr";
    }

    public class MonthOption
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public TimeFilter FilterType { get; set; } = TimeFilter.SpecificMonth;
        public bool IsEnabled { get; set; } = true;
    }
}
