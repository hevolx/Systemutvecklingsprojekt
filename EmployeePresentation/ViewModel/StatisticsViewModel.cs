using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Entities.Model.Employees;
using EmployeePresentation.Services;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för att hantera statistikdata för bokningar
    /// </summary>
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly IStatisticsService _statisticsService;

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

        [ObservableProperty]
        private string salesPeriodType = "Dag"; // "Dag", "Vecka", eller "Månad"

        private RestaurantManager? _currentRestaurantManager;

        public StatisticsViewModel()
        {
            _statisticsService = new StatisticsService();
            PopulateAvailableMonths();
            InitializeCharts();
        }

        /// <summary>
        /// Initierar alla diagram
        /// </summary>
        private void InitializeCharts()
        {
            // Försäljningsöversikt diagram
            SalesOverviewChartModel = CreateBasicPlotModel("Försäljningsöversikt", "SEK");

            // Produktförsäljning diagram
            ProductSalesChartModel = CreateBasicPlotModel("Produktförsäljning", "SEK");

            // Bokningsstatistik diagram
            BookingStatsChartModel = CreateBasicPlotModel("Bokningar & Gäster", "Antal");
        }

        /// <summary>
        /// Skapar en grundläggande PlotModel
        /// </summary>
        private PlotModel CreateBasicPlotModel(string title, string yAxisTitle)
        {
            var model = new PlotModel
            {
                Title = title,
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Tid",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = yAxisTitle,
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0
            });

            return model;
        }

        /// <summary>
        /// Fyller på tillgängliga månader (senaste 12 månaderna)
        /// </summary>
        private void PopulateAvailableMonths()
        {
            // Lägg endast till specifika månader (inga specialfilter)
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

        /// <summary>
        /// Hämtar svenskt månadsnamn
        /// </summary>
        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "Januari",
                2 => "Februari",
                3 => "Mars",
                4 => "April",
                5 => "Maj",
                6 => "Juni",
                7 => "Juli",
                8 => "Augusti",
                9 => "September",
                10 => "Oktober",
                11 => "November",
                12 => "December",
                _ => ""
            };
        }

        /// <summary>
        /// Laddar statistik för en specifik restaurangchef
        /// </summary>
        public void LoadStatistics(RestaurantManager restaurantManager)
        {
            if (restaurantManager?.Restaurant == null) return;

            _currentRestaurantManager = restaurantManager;
            this.restaurantName = restaurantManager.Restaurant.Name;
            
            // Sätt default filter till "Idag"
            this.selectedFilter = TimeFilter.Today;
            this.selectedMonth = null;

            RefreshStatistics();
        }

        /// <summary>
        /// Uppdaterar statistiken baserat på valt filter
        /// </summary>
        private void RefreshStatistics()
        {
            if (_currentRestaurantManager?.Restaurant == null) return;

            var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;

            int? year = null;
            int? month = null;

            // Om SpecificMonth är valt och en månad är vald
            if (this.selectedFilter == TimeFilter.SpecificMonth && this.selectedMonth != null)
            {
                year = this.selectedMonth.Year;
                month = this.selectedMonth.Month;
            }

            System.Diagnostics.Debug.WriteLine($"RefreshStatistics anropad - Filter: {this.selectedFilter}, År: {year}, Månad: {month}");

            // Uppdatera bokningsstatistik
            var newTotalBookings = _statisticsService.GetTotalBookingsForRestaurant(restaurantId, this.selectedFilter, year, month);
            System.Diagnostics.Debug.WriteLine($"Totalt bokningar hämtat från service: {newTotalBookings}");
            
            TotalBookings = newTotalBookings;
            System.Diagnostics.Debug.WriteLine($"TotalBookings property uppdaterad till: {TotalBookings}");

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
            UpdateChart(restaurantId, year, month);
            UpdateSalesOverviewChart(restaurantId, year, month);
            UpdateProductSalesChart(restaurantId, year, month);
            UpdateBookingStatsChart(restaurantId, year, month);
            UpdateOccupancyChart(restaurantId, year, month);

            // Uppdatera maträttsstatistik
            var topFood = _statisticsService.GetTopFoodItems(restaurantId, this.selectedFilter, year, month);
            this.topFoodItems.Clear();
            foreach (var item in topFood)
            {
                this.topFoodItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            var bottomFood = _statisticsService.GetBottomFoodItems(restaurantId, this.selectedFilter, year, month);
            this.bottomFoodItems.Clear();
            foreach (var item in bottomFood)
            {
                this.bottomFoodItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            // Uppdatera drycksstatistik
            var topDrinks = _statisticsService.GetTopDrinkItems(restaurantId, this.selectedFilter, year, month);
            this.topDrinkItems.Clear();
            foreach (var item in topDrinks)
            {
                this.topDrinkItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            var bottomDrinks = _statisticsService.GetBottomDrinkItems(restaurantId, this.selectedFilter, year, month);
            this.bottomDrinkItems.Clear();
            foreach (var item in bottomDrinks)
            {
                this.bottomDrinkItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            // Uppdatera alkoholfria drycksstatistik
            var topNonAlcoholicDrinks = _statisticsService.GetTopNonAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month);
            this.topNonAlcoholicDrinkItems.Clear();
            foreach (var item in topNonAlcoholicDrinks)
            {
                this.topNonAlcoholicDrinkItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            var bottomNonAlcoholicDrinks = _statisticsService.GetBottomNonAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month);
            this.bottomNonAlcoholicDrinkItems.Clear();
            foreach (var item in bottomNonAlcoholicDrinks)
            {
                this.bottomNonAlcoholicDrinkItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            // Uppdatera alkoholdrycksstatistik
            var topAlcoholicDrinks = _statisticsService.GetTopAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month);
            this.topAlcoholicDrinkItems.Clear();
            foreach (var item in topAlcoholicDrinks)
            {
                this.topAlcoholicDrinkItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            var bottomAlcoholicDrinks = _statisticsService.GetBottomAlcoholicDrinkItems(restaurantId, this.selectedFilter, year, month);
            this.bottomAlcoholicDrinkItems.Clear();
            foreach (var item in bottomAlcoholicDrinks)
            {
                this.bottomAlcoholicDrinkItems.Add(new MenuItemStatistic
                {
                    ItemName = item.Key,
                    SoldCount = item.Value
                });
            }

            // Uppdatera servitörsförsäljning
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

            UpdateFilterDescription();
        }

        /// <summary>
        /// Uppdaterar diagrammet med bokningar per dag eller timme
        /// </summary>
        private void UpdateChart(int restaurantId, int? year, int? month)
        {
            // Skapa nytt PlotModel
            var plotModel = new PlotModel
            {
                Title = "Trendanalys",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            // Kontrollera om vi ska visa per timme (idag) eller per dag
            bool showPerHour = this.selectedFilter == TimeFilter.Today;

            if (showPerHour)
            {
                // Visa per timme för dagens statistik
                var today = DateOnly.FromDateTime(DateTime.Today);
                
                Dictionary<int, int>? bookingsData = null;
                Dictionary<int, int>? foodData = null;
                Dictionary<int, int>? drinkData = null;

                if (ShowBookings)
                {
                    bookingsData = _statisticsService.GetBookingsPerHour(restaurantId, today);
                }

                if (ShowFoodSales)
                {
                    foodData = _statisticsService.GetFoodSalesPerHour(restaurantId, today);
                }

                if (ShowDrinkSales)
                {
                    drinkData = _statisticsService.GetDrinkSalesPerHour(restaurantId, today);
                }

                // Om ingen data finns
                if (bookingsData == null && foodData == null && drinkData == null)
                {
                    ChartModel = new PlotModel 
                    { 
                        Title = "Inga data för vald period",
                        Background = OxyColors.White
                    };
                    return;
                }

                // Skapa labels för timmar (10:00 - 23:00)
                var hours = Enumerable.Range(10, 14).ToList(); // 10 till 23 (14 timmar)
                var labels = hours.Select(h => $"{h:D2}:00").ToArray();

                // Skapa kategoriaxel med timmar
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Klockslag",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Add(categoryAxis);

                // Lägg till Y-axel
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Antal",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    MinorGridlineStyle = LineStyle.Dot,
                    MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                    Minimum = 0
                });

                // Lägg till bokningsserien om vald
                if (ShowBookings && bookingsData != null)
                {
                    var bookingSeries = new LineSeries
                    {
                        Title = "Bokningar",
                        Color = OxyColor.FromRgb(52, 152, 219),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(52, 152, 219),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var count = bookingsData.GetValueOrDefault(hours[i], 0);
                        bookingSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(bookingSeries);
                }

                // Lägg till matserien om vald
                if (ShowFoodSales && foodData != null)
                {
                    var foodSeries = new LineSeries
                    {
                        Title = "Mat salda",
                        Color = OxyColor.FromRgb(39, 174, 96),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Square,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(39, 174, 96),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var count = foodData.GetValueOrDefault(hours[i], 0);
                        foodSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(foodSeries);
                }

                // Lägg till dryckserien om vald
                if (ShowDrinkSales && drinkData != null)
                {
                    var drinkSeries = new LineSeries
                    {
                        Title = "Dryck salda",
                        Color = OxyColor.FromRgb(230, 126, 34),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Diamond,
                        MarkerSize = 7,
                        MarkerFill = OxyColor.FromRgb(230, 126, 34),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var count = drinkData.GetValueOrDefault(hours[i], 0);
                        drinkSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(drinkSeries);
                }

                ChartModel = plotModel;
            }
            else
            {
                // Visa per dag (befintlig kod)
                // Samla alla datum från alla valda dataserier
                var allDates = new HashSet<DateOnly>();
                Dictionary<DateOnly, int>? bookingsData = null;
                Dictionary<DateOnly, int>? foodData = null;
                Dictionary<DateOnly, int>? drinkData = null;

                if (ShowBookings)
                {
                    bookingsData = _statisticsService.GetBookingsPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in bookingsData.Keys) allDates.Add(date);
                }

                if (ShowFoodSales)
                {
                    foodData = _statisticsService.GetFoodSalesPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in foodData.Keys) allDates.Add(date);
                }

                if (ShowDrinkSales)
                {
                    drinkData = _statisticsService.GetDrinkSalesPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in drinkData.Keys) allDates.Add(date);
                }

                // Om ingen data finns
                if (!allDates.Any())
                {
                    ChartModel = new PlotModel 
                    { 
                        Title = "Inga data for vald period",
                        Background = OxyColors.White
                    };
                    return;
                }

                // Sortera alla datum
                var sortedDates = allDates.OrderBy(d => d).ToList();
                var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

                // Skapa kategoriaxel med datum
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Datum",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Add(categoryAxis);

                // Lägg till Y-axel
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Antal",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    MinorGridlineStyle = LineStyle.Dot,
                    MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                    Minimum = 0
                });

                // Lägg till bokningsserien om vald
                if (ShowBookings && bookingsData != null)
                {
                    var bookingSeries = new LineSeries
                    {
                        Title = "Bokningar",
                        Color = OxyColor.FromRgb(52, 152, 219),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(52, 152, 219),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var count = bookingsData.GetValueOrDefault(sortedDates[i], 0);
                        bookingSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(bookingSeries);
                }

                // Lägg till matserien om vald
                if (ShowFoodSales && foodData != null)
                {
                    var foodSeries = new LineSeries
                    {
                        Title = "Mat salda",
                        Color = OxyColor.FromRgb(39, 174, 96),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Square,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(39, 174, 96),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var count = foodData.GetValueOrDefault(sortedDates[i], 0);
                        foodSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(foodSeries);
                }

                // Lägg till dryckserien om vald
                if (ShowDrinkSales && drinkData != null)
                {
                    var drinkSeries = new LineSeries
                    {
                        Title = "Dryck salda",
                        Color = OxyColor.FromRgb(230, 126, 34),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Diamond,
                        MarkerSize = 7,
                        MarkerFill = OxyColor.FromRgb(230, 126, 34),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var count = drinkData.GetValueOrDefault(sortedDates[i], 0);
                        drinkSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(drinkSeries);
                }

                ChartModel = plotModel;
            }
        }

        /// <summary>
        /// Uppdaterar försäljningsöversiktsdiagrammet
        /// </summary>
        private void UpdateSalesOverviewChart(int restaurantId, int? year, int? month)
        {
            var plotModel = CreateBasicPlotModel("Försäljningsöversikt", "Försäljning (SEK)");

            // Kontrollera om vi ska visa per timme (idag) eller per dag
            bool showPerHour = this.selectedFilter == TimeFilter.Today;

            if (showPerHour)
            {
                // Visa per timme för dagens statistik
                var today = DateOnly.FromDateTime(DateTime.Today);
                var salesPerHour = _statisticsService.GetTotalSalesAmountPerHour(restaurantId, today);

                if (!salesPerHour.Any())
                {
                    SalesOverviewChartModel = new PlotModel { Title = "Inga försäljningsdata", Background = OxyColors.White };
                    return;
                }

                var hours = Enumerable.Range(10, 14).ToList(); // 10 till 23
                var labels = hours.Select(h => $"{h:D2}:00").ToArray();

                // Skapa kategoriaxel
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Klockslag",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Clear();
                plotModel.Axes.Add(categoryAxis);
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Försäljning (SEK)",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Minimum = 0,
                    StringFormat = "C0"
                });

                // Skapa linjeserie
                var series = new LineSeries
                {
                    Title = "Total försäljning",
                    Color = OxyColor.FromRgb(52, 152, 219),
                    StrokeThickness = 3,
                    MarkerType = MarkerType.Circle,
                    MarkerSize = 6,
                    MarkerFill = OxyColor.FromRgb(52, 152, 219),
                    MarkerStroke = OxyColors.White,
                    MarkerStrokeThickness = 2
                };

                for (int i = 0; i < hours.Count; i++)
                {
                    var amount = salesPerHour.GetValueOrDefault(hours[i], 0);
                    series.Points.Add(new DataPoint(i, (double)amount));
                }

                plotModel.Series.Add(series);
                SalesOverviewChartModel = plotModel;
            }
            else
            {
                // Visa per dag (befintlig kod)
                Dictionary<string, decimal> salesData;
                string[] labels;

                if (this.selectedFilter == TimeFilter.ThisWeek || this.selectedFilter == TimeFilter.SpecificMonth)
                {
                    var salesPerDay = _statisticsService.GetTotalSalesAmountPerDay(restaurantId, this.selectedFilter, year, month);
                    
                    if (!salesPerDay.Any())
                    {
                        SalesOverviewChartModel = new PlotModel { Title = "Inga försäljningsdata", Background = OxyColors.White };
                        return;
                    }

                    var dates = salesPerDay.Keys.OrderBy(d => d).ToList();
                    labels = dates.Select(d => d.ToString("dd MMM")).ToArray();
                    salesData = dates.ToDictionary(d => d.ToString("dd MMM"), d => salesPerDay[d]);
                }
                else
                {
                    var salesPerDay = _statisticsService.GetTotalSalesAmountPerDay(restaurantId, this.selectedFilter, year, month);
                    
                    if (!salesPerDay.Any())
                    {
                        SalesOverviewChartModel = new PlotModel { Title = "Inga försäljningsdata", Background = OxyColors.White };
                        return;
                    }

                    var dates = salesPerDay.Keys.OrderBy(d => d).ToList();
                    labels = dates.Select(d => d.ToString("dd MMM")).ToArray();
                    salesData = dates.ToDictionary(d => d.ToString("dd MMM"), d => salesPerDay[d]);
                }

                // Skapa kategoriaxel
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Datum",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Clear();
                plotModel.Axes.Add(categoryAxis);
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Försäljning (SEK)",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Minimum = 0,
                    StringFormat = "C0"
                });

                // Skapa linjeserie
                var series = new LineSeries
                {
                    Title = "Total försäljning",
                    Color = OxyColor.FromRgb(52, 152, 219),
                    StrokeThickness = 3,
                    MarkerType = MarkerType.Circle,
                    MarkerSize = 6,
                    MarkerFill = OxyColor.FromRgb(52, 152, 219),
                    MarkerStroke = OxyColors.White,
                    MarkerStrokeThickness = 2
                };

                for (int i = 0; i < labels.Length; i++)
                {
                    var amount = salesData[labels[i]];
                    series.Points.Add(new DataPoint(i, (double)amount));
                }

                plotModel.Series.Add(series);
                SalesOverviewChartModel = plotModel;
            }
        }

        /// <summary>
        /// Uppdaterar produktförsäljningdiagrammet
        /// </summary>
        private void UpdateProductSalesChart(int restaurantId, int? year, int? month)
        {
            var plotModel = new PlotModel
            {
                Title = "Produktförsäljning",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            // Kontrollera om vi ska visa per timme (idag) eller per dag
            bool showPerHour = this.selectedFilter == TimeFilter.Today;

            if (showPerHour)
            {
                // Visa per timme för dagens statistik
                var today = DateOnly.FromDateTime(DateTime.Today);
                
                Dictionary<int, decimal>? foodData = null;
                Dictionary<int, decimal>? alcoholicData = null;
                Dictionary<int, decimal>? nonAlcoholicData = null;

                if (ShowFood)
                {
                    foodData = _statisticsService.GetFoodSalesAmountPerHour(restaurantId, today);
                }

                if (ShowAlcoholic)
                {
                    alcoholicData = _statisticsService.GetAlcoholicDrinkSalesAmountPerHour(restaurantId, today);
                }

                if (ShowNonAlcoholic)
                {
                    nonAlcoholicData = _statisticsService.GetNonAlcoholicDrinkSalesAmountPerHour(restaurantId, today);
                }

                // Om ingen data finns
                if (foodData == null && alcoholicData == null && nonAlcoholicData == null)
                {
                    ProductSalesChartModel = new PlotModel 
                    { 
                        Title = "Inga produktdata",
                        Background = OxyColors.White
                    };
                    return;
                }

                // Skapa labels för timmar (10:00 - 23:00)
                var hours = Enumerable.Range(10, 14).ToList(); // 10 till 23 (14 timmar)
                var labels = hours.Select(h => $"{h:D2}:00").ToArray();

                // Skapa kategoriaxel med timmar
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Klockslag",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Add(categoryAxis);

                // Lägg till Y-axel
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Försäljning (SEK)",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    MinorGridlineStyle = LineStyle.Dot,
                    MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                    Minimum = 0,
                    StringFormat = "C0"
                });

                // Lägg till matserien om vald
                if (ShowFood && foodData != null)
                {
                    var foodSeries = new LineSeries
                    {
                        Title = "Mat",
                        Color = OxyColor.FromRgb(39, 174, 96),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(39, 174, 96),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var amount = foodData.GetValueOrDefault(hours[i], 0);
                        foodSeries.Points.Add(new DataPoint(i, (double)amount));
                    }

                    plotModel.Series.Add(foodSeries);
                }

                // Lägg till alkoholdryckserien om vald
                if (ShowAlcoholic && alcoholicData != null)
                {
                    var alcoholSeries = new LineSeries
                    {
                        Title = "Alkoholdryck",
                        Color = OxyColor.FromRgb(231, 76, 60),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Square,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(231, 76, 60),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var amount = alcoholicData.GetValueOrDefault(hours[i], 0);
                        alcoholSeries.Points.Add(new DataPoint(i, (double)amount));
                    }

                    plotModel.Series.Add(alcoholSeries);
                }

                // Lägg till alkoholfri dryckserien om vald
                if (ShowNonAlcoholic && nonAlcoholicData != null)
                {
                    var nonAlcoholSeries = new LineSeries
                    {
                        Title = "Alkoholfri dryck",
                        Color = OxyColor.FromRgb(52, 152, 219),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Diamond,
                        MarkerSize = 7,
                        MarkerFill = OxyColor.FromRgb(52, 152, 219),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var amount = nonAlcoholicData.GetValueOrDefault(hours[i], 0);
                        nonAlcoholSeries.Points.Add(new DataPoint(i, (double)amount));
                    }

                    plotModel.Series.Add(nonAlcoholSeries);
                }

                ProductSalesChartModel = plotModel;
            }
            else
            {
                // Visa per dag (befintlig kod)
                var allDates = new HashSet<DateOnly>();
                Dictionary<DateOnly, decimal>? foodData = null;
                Dictionary<DateOnly, decimal>? alcoholicData = null;
                Dictionary<DateOnly, decimal>? nonAlcoholicData = null;

                if (ShowFood)
                {
                    foodData = _statisticsService.GetFoodSalesAmountPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in foodData.Keys) allDates.Add(date);
                }

                if (ShowAlcoholic)
                {
                    alcoholicData = _statisticsService.GetAlcoholicDrinkSalesAmountPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in alcoholicData.Keys) allDates.Add(date);
                }

                if (ShowNonAlcoholic)
                {
                    nonAlcoholicData = _statisticsService.GetNonAlcoholicDrinkSalesAmountPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in nonAlcoholicData.Keys) allDates.Add(date);
                }

                if (!allDates.Any())
                {
                    ProductSalesChartModel = new PlotModel { Title = "Inga produktdata", Background = OxyColors.White };
                    return;
                }

                var sortedDates = allDates.OrderBy(d => d).ToList();
                var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

                // Skapa kategoriaxel
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Datum",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Add(categoryAxis);
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Försäljning (SEK)",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Minimum = 0,
                    StringFormat = "C0"
                });

                // Lägg till serier
                if (ShowFood && foodData != null)
                {
                    var foodSeries = new LineSeries
                    {
                        Title = "Mat",
                        Color = OxyColor.FromRgb(39, 174, 96),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(39, 174, 96),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var amount = foodData.GetValueOrDefault(sortedDates[i], 0);
                        foodSeries.Points.Add(new DataPoint(i, (double)amount));
                    }

                    plotModel.Series.Add(foodSeries);
                }

                if (ShowAlcoholic && alcoholicData != null)
                {
                    var alcoholSeries = new LineSeries
                    {
                        Title = "Alkoholdryck",
                        Color = OxyColor.FromRgb(231, 76, 60),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Square,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(231, 76, 60),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var amount = alcoholicData.GetValueOrDefault(sortedDates[i], 0);
                        alcoholSeries.Points.Add(new DataPoint(i, (double)amount));
                    }

                    plotModel.Series.Add(alcoholSeries);
                }

                if (ShowNonAlcoholic && nonAlcoholicData != null)
                {
                    var nonAlcoholSeries = new LineSeries
                    {
                        Title = "Alkoholfri dryck",
                        Color = OxyColor.FromRgb(52, 152, 219),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Diamond,
                        MarkerSize = 7,
                        MarkerFill = OxyColor.FromRgb(52, 152, 219),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var amount = nonAlcoholicData.GetValueOrDefault(sortedDates[i], 0);
                        nonAlcoholSeries.Points.Add(new DataPoint(i, (double)amount));
                    }

                    plotModel.Series.Add(nonAlcoholSeries);
                }

                ProductSalesChartModel = plotModel;
            }
        }

        /// <summary>
        /// Uppdaterar bokningsstatistikdiagrammet
        /// </summary>
        private void UpdateBookingStatsChart(int restaurantId, int? year, int? month)
        {
            var plotModel = CreateBasicPlotModel("Bokningar & Gäster", "Antal");

            var allDates = new HashSet<DateOnly>();
            Dictionary<DateOnly, int>? bookingsData = null;
            Dictionary<DateOnly, int>? guestsData = null;

            if (ShowBookings)
            {
                bookingsData = _statisticsService.GetBookingsPerDay(restaurantId, this.selectedFilter, year, month);
                foreach (var date in bookingsData.Keys) allDates.Add(date);
            }

            if (ShowGuests)
            {
                guestsData = _statisticsService.GetGuestsPerDay(restaurantId, this.selectedFilter, year, month);
                foreach (var date in guestsData.Keys) allDates.Add(date);
            }

            if (!allDates.Any())
            {
                BookingStatsChartModel = new PlotModel { Title = "Inga bokningsdata", Background = OxyColors.White };
                return;
            }

            var sortedDates = allDates.OrderBy(d => d).ToList();
            var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

            // Skapa kategoriaxel
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Datum",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Clear();
            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Antal",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Minimum = 0
            });

            // Lägg till serier
            if (ShowBookings && bookingsData != null)
            {
                var bookingSeries = new LineSeries
                {
                    Title = "?? Bokningar",
                    Color = OxyColor.FromRgb(52, 152, 219),
                    StrokeThickness = 3,
                    MarkerType = MarkerType.Circle,
                    MarkerSize = 6,
                    MarkerFill = OxyColor.FromRgb(52, 152, 219),
                    MarkerStroke = OxyColors.White,
                    MarkerStrokeThickness = 2
                };

                for (int i = 0; i < sortedDates.Count; i++)
                {
                    var count = bookingsData.GetValueOrDefault(sortedDates[i], 0);
                    bookingSeries.Points.Add(new DataPoint(i, count));
                }

                plotModel.Series.Add(bookingSeries);
            }

            if (ShowGuests && guestsData != null)
            {
                var guestsSeries = new LineSeries
                {
                    Title = "?? Gaster",
                    Color = OxyColor.FromRgb(39, 174, 96),
                    StrokeThickness = 3,
                    MarkerType = MarkerType.Square,
                    MarkerSize = 6,
                    MarkerFill = OxyColor.FromRgb(39, 174, 96),
                    MarkerStroke = OxyColors.White,
                    MarkerStrokeThickness = 2
                };

                for (int i = 0; i < sortedDates.Count; i++)
                {
                    var count = guestsData.GetValueOrDefault(sortedDates[i], 0);
                    guestsSeries.Points.Add(new DataPoint(i, count));
                }

                plotModel.Series.Add(guestsSeries);
            }

            BookingStatsChartModel = plotModel;
        }

        /// <summary>
        /// Uppdaterar beläggningsdiagrammet (bokningar, bord, gäster)
        /// </summary>
        private void UpdateOccupancyChart(int restaurantId, int? year, int? month)
        {
            var plotModel = new PlotModel
            {
                Title = "Belaggning",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            // Kontrollera om vi ska visa per timme (idag) eller per dag
            bool showPerHour = this.selectedFilter == TimeFilter.Today;

            if (showPerHour)
            {
                // Visa per timme för dagens statistik
                var today = DateOnly.FromDateTime(DateTime.Today);
                
                Dictionary<int, int>? bookingsData = null;
                Dictionary<int, int>? tablesData = null;
                Dictionary<int, int>? guestsData = null;

                if (ShowBookings)
                {
                    bookingsData = _statisticsService.GetBookingsPerHour(restaurantId, today);
                }

                if (ShowTables)
                {
                    tablesData = _statisticsService.GetTablesPerHour(restaurantId, today);
                }

                if (ShowGuests)
                {
                    guestsData = _statisticsService.GetGuestsPerHour(restaurantId, today);
                }

                // Om ingen data finns
                if (bookingsData == null && tablesData == null && guestsData == null)
                {
                    OccupancyChartModel = new PlotModel 
                    { 
                        Title = "Inga data for vald period",
                        Background = OxyColors.White
                    };
                    return;
                }

                // Skapa labels för timmar (10:00 - 23:00)
                var hours = Enumerable.Range(10, 14).ToList(); // 10 till 23 (14 timmar)
                var labels = hours.Select(h => $"{h:D2}:00").ToArray();

                // Skapa kategoriaxel med timmar
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Klockslag",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Add(categoryAxis);

                // Lägg till Y-axel
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Antal",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    MinorGridlineStyle = LineStyle.Dot,
                    MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                    Minimum = 0
                });

                // Lägg till bokningsserien om vald
                if (ShowBookings && bookingsData != null)
                {
                    var bookingSeries = new LineSeries
                    {
                        Title = "Bokningar",
                        Color = OxyColor.FromRgb(52, 152, 219),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(52, 152, 219),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var count = bookingsData.GetValueOrDefault(hours[i], 0);
                        bookingSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(bookingSeries);
                }

                // Lägg till bordserien om vald
                if (ShowTables && tablesData != null)
                {
                    var tablesSeries = new LineSeries
                    {
                        Title = "Bord",
                        Color = OxyColor.FromRgb(155, 89, 182),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Square,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(155, 89, 182),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var count = tablesData.GetValueOrDefault(hours[i], 0);
                        tablesSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(tablesSeries);
                }

                // Lägg till gästserien om vald
                if (ShowGuests && guestsData != null)
                {
                    var guestsSeries = new LineSeries
                    {
                        Title = "Gaster",
                        Color = OxyColor.FromRgb(39, 174, 96),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Diamond,
                        MarkerSize = 7,
                        MarkerFill = OxyColor.FromRgb(39, 174, 96),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < hours.Count; i++)
                    {
                        var count = guestsData.GetValueOrDefault(hours[i], 0);
                        guestsSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(guestsSeries);
                }

                OccupancyChartModel = plotModel;
            }
            else
            {
                // Visa per dag
                var allDates = new HashSet<DateOnly>();
                Dictionary<DateOnly, int>? bookingsData = null;
                Dictionary<DateOnly, int>? tablesData = null;
                Dictionary<DateOnly, int>? guestsData = null;

                if (ShowBookings)
                {
                    bookingsData = _statisticsService.GetBookingsPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in bookingsData.Keys) allDates.Add(date);
                }

                if (ShowTables)
                {
                    tablesData = _statisticsService.GetTablesPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in tablesData.Keys) allDates.Add(date);
                }

                if (ShowGuests)
                {
                    guestsData = _statisticsService.GetGuestsPerDay(restaurantId, this.selectedFilter, year, month);
                    foreach (var date in guestsData.Keys) allDates.Add(date);
                }

                // Om ingen data finns
                if (!allDates.Any())
                {
                    OccupancyChartModel = new PlotModel 
                    { 
                        Title = "Inga data for vald period",
                        Background = OxyColors.White
                    };
                    return;
                }

                // Sortera alla datum
                var sortedDates = allDates.OrderBy(d => d).ToList();
                var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

                // Skapa kategoriaxel med datum
                var categoryAxis = new CategoryAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "Datum",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    Angle = -45
                };

                foreach (var label in labels)
                {
                    categoryAxis.Labels.Add(label);
                }

                plotModel.Axes.Add(categoryAxis);

                // Lägg till Y-axel
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = "Antal",
                    TitleFontSize = 14,
                    FontSize = 12,
                    MajorGridlineStyle = LineStyle.Solid,
                    MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    MinorGridlineStyle = LineStyle.Dot,
                    MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                    Minimum = 0
                });

                // Lägg till bokningsserien omvald
                if (ShowBookings && bookingsData != null)
                {
                    var bookingSeries = new LineSeries
                    {
                        Title = "Bokningar",
                        Color = OxyColor.FromRgb(52, 152, 219),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(52, 152, 219),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var count = bookingsData.GetValueOrDefault(sortedDates[i], 0);
                        bookingSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(bookingSeries);
                }

                // Lägg till bordserien om vald
                if (ShowTables && tablesData != null)
                {
                    var tablesSeries = new LineSeries
                    {
                        Title = "Bord",
                        Color = OxyColor.FromRgb(155, 89, 182),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Square,
                        MarkerSize = 6,
                        MarkerFill = OxyColor.FromRgb(155, 89, 182),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var count = tablesData.GetValueOrDefault(sortedDates[i], 0);
                        tablesSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(tablesSeries);
                }

                // Lägg till gästserien om vald
                if (ShowGuests && guestsData != null)
                {
                    var guestsSeries = new LineSeries
                    {
                        Title = "Gaster",
                        Color = OxyColor.FromRgb(39, 174, 96),
                        StrokeThickness = 3,
                        MarkerType = MarkerType.Diamond,
                        MarkerSize = 7,
                        MarkerFill = OxyColor.FromRgb(39, 174, 96),
                        MarkerStroke = OxyColors.White,
                        MarkerStrokeThickness = 2
                    };

                    for (int i = 0; i < sortedDates.Count; i++)
                    {
                        var count = guestsData.GetValueOrDefault(sortedDates[i], 0);
                        guestsSeries.Points.Add(new DataPoint(i, count));
                    }

                    plotModel.Series.Add(guestsSeries);
                }

                OccupancyChartModel = plotModel;
            }
        }

        /// <summary>
        /// Uppdaterar filterbeskrivningen
        /// </summary>
        private void UpdateFilterDescription()
        {
            this.filterDescription = this.selectedFilter switch
            {
                TimeFilter.Today => "Dagens statistik",
                TimeFilter.ThisWeek => "Denna veckan",
                TimeFilter.ThisMonth => "Denna månaden",
                TimeFilter.SpecificMonth when this.selectedMonth != null => 
                    $"{this.selectedMonth.DisplayName}",
                _ => "Idag"
            };
        }

        /// <summary>
        /// Kommando för att sätta filter till "Idag"
        /// </summary>
        [RelayCommand]
        private void SetFilterToday()
        {
            this.selectedFilter = TimeFilter.Today;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att sätta filter till "Denna veckan"
        /// </summary>
        [RelayCommand]
        private void SetFilterThisWeek()
        {
            this.selectedFilter = TimeFilter.ThisWeek;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att sätta filter till "Denna månaden"
        /// </summary>
        [RelayCommand]
        private void SetFilterThisMonth()
        {
            this.selectedFilter = TimeFilter.ThisMonth;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att öppna månadsväljaren
        /// </summary>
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

        /// <summary>
        /// Anropas när användaren väljer en månad från dropdown
        /// </summary>
        protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            
            if (e.PropertyName == nameof(SelectedMonth) && this.selectedMonth != null)
            {
                this.selectedFilter = TimeFilter.SpecificMonth;
                RefreshStatistics();
            }
            // Uppdatera diagram när checkboxar ändras
            else if (e.PropertyName == nameof(ShowBookings) || 
                     e.PropertyName == nameof(ShowFoodSales) || 
                     e.PropertyName == nameof(ShowDrinkSales))
            {
                if (_currentRestaurantManager?.Restaurant != null)
                {
                    var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
                    int? year = null;
                    int? month = null;

                    if (this.selectedFilter == TimeFilter.SpecificMonth && this.selectedMonth != null)
                    {
                        year = this.selectedMonth.Year;
                        month = this.selectedMonth.Month;
                    }

                    UpdateChart(restaurantId, year, month);
                    UpdateBookingStatsChart(restaurantId, year, month);
                    UpdateOccupancyChart(restaurantId, year, month);
                }
            }
            // Uppdatera produktförsäljningsdiagram
            else if (e.PropertyName == nameof(ShowFood) ||
                     e.PropertyName == nameof(ShowAlcoholic) ||
                     e.PropertyName == nameof(ShowNonAlcoholic))
            {
                if (_currentRestaurantManager?.Restaurant != null)
                {
                    var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
                    int? year = null;
                    int? month = null;

                    if (this.selectedFilter == TimeFilter.SpecificMonth && this.selectedMonth != null)
                    {
                        year = this.selectedMonth.Year;
                        month = this.selectedMonth.Month;
                    }

                    UpdateProductSalesChart(restaurantId, year, month);
                }
            }
            // Uppdatera gäster checkbox
            else if (e.PropertyName == nameof(ShowGuests) ||
                     e.PropertyName == nameof(ShowTables))
            {
                if (_currentRestaurantManager?.Restaurant != null)
                {
                    var restaurantId = _currentRestaurantManager.Restaurant.RestaurantId;
                    int? year = null;
                    int? month = null;

                    if (this.selectedFilter == TimeFilter.SpecificMonth && this.selectedMonth != null)
                    {
                        year = this.selectedMonth.Year;
                        month = this.selectedMonth.Month;
                    }

                    UpdateOccupancyChart(restaurantId, year, month);
                }
            }
        }
    }

    /// <summary>
    /// Klass för att representera bokningsstatistik per anställd
    /// </summary>
    public class StaffBookingStatistic
    {
        public string StaffName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
    }

    /// <summary>
    /// Klass för att representera statistik för menyer (mat/dryck)
    /// </summary>
    public class MenuItemStatistic
    {
        public string ItemName { get; set; } = string.Empty;
        public int SoldCount { get; set; }
    }

    /// <summary>
    /// Klass för att representera försäljning per servitör
    /// </summary>
    public class WaiterSalesStatistic
    {
        public string WaiterName { get; set; } = string.Empty;
        public decimal TotalSales { get; set; }
        
        /// <summary>
        /// Formaterad försäljningssumma för visning
        /// </summary>
        public string FormattedSales => $"{TotalSales:N2} kr";
    }

    /// <summary>
    /// Klass för att representera ett månadval
    /// </summary>
    public class MonthOption
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public TimeFilter FilterType { get; set; } = TimeFilter.SpecificMonth;
        public bool IsEnabled { get; set; } = true;
    }
}
