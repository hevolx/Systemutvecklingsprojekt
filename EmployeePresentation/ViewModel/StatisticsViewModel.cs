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
        private TimeFilter selectedFilter = TimeFilter.All;

        [ObservableProperty]
        private string filterDescription = "Alla bokningar";

        [ObservableProperty]
        private ObservableCollection<MonthOption> availableMonths = new ObservableCollection<MonthOption>();

        [ObservableProperty]
        private MonthOption? selectedMonth;

        [ObservableProperty]
        private bool isMonthSelectorVisible = false;

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> topFoodItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> bottomFoodItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> topDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private ObservableCollection<MenuItemStatistic> bottomDrinkItems = new ObservableCollection<MenuItemStatistic>();

        [ObservableProperty]
        private PlotModel? chartModel;

        [ObservableProperty]
        private PlotModel? salesOverviewChartModel;

        [ObservableProperty]
        private PlotModel? productSalesChartModel;

        [ObservableProperty]
        private PlotModel? bookingStatsChartModel;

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
            
            // Sätt default filter till "Alla bokningar"
            this.selectedFilter = TimeFilter.All;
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

            UpdateFilterDescription();
        }

        /// <summary>
        /// Uppdaterar diagrammet med bokningar per dag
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
                    Title = "Inga data för vald period",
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
                Angle = -45 // Rotera labels för bättre läsbarhet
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
                    Title = "?? Bokningar",
                    Color = OxyColor.FromRgb(52, 152, 219), // Blå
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
                    Title = "??? Mat sålda",
                    Color = OxyColor.FromRgb(39, 174, 96), // Grön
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
                    Title = "?? Dryck sålda",
                    Color = OxyColor.FromRgb(230, 126, 34), // Orange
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

            // Uppdatera ChartModel (detta triggar UI-uppdatering)
            ChartModel = plotModel;
        }

        /// <summary>
        /// Uppdaterar försäljningsöversiktsdiagrammet
        /// </summary>
        private void UpdateSalesOverviewChart(int restaurantId, int? year, int? month)
        {
            var plotModel = CreateBasicPlotModel("Försäljningsöversikt", "Försäljning (SEK)");

            Dictionary<string, decimal> salesData;
            string[] labels;

            // Bestäm tidsperiod baserat på filter
            if (this.selectedFilter == TimeFilter.Week || this.selectedFilter == TimeFilter.SpecificMonth)
            {
                // Visa per dag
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
                // För "Alla" eller "Month" - visa per dag också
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
                StringFormat = "C0" // Valutaformat
            });

            // Skapa linjesen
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

        /// <summary>
        /// Uppdaterar produktförsäljningsdiagrammet
        /// </summary>
        private void UpdateProductSalesChart(int restaurantId, int? year, int? month)
        {
            var plotModel = CreateBasicPlotModel("Produktförsäljning", "Försäljning (SEK)");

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

            // Lägg till serier
            if (ShowFood && foodData != null)
            {
                var foodSeries = new LineSeries
                {
                    Title = "??? Mat",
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
                    Title = "?? Alkoholdryck",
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
                    Title = "?? Alkoholfri dryck",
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
        /// Uppdaterar filterbeskrivningen
        /// </summary>
        private void UpdateFilterDescription()
        {
            this.filterDescription = this.selectedFilter switch
            {
                TimeFilter.Week => "Senaste veckan",
                TimeFilter.Month => "Senaste 30 dagarna",
                TimeFilter.SpecificMonth when this.selectedMonth != null => 
                    $"{this.selectedMonth.DisplayName}",
                TimeFilter.All => "Alla bokningar",
                _ => "Alla bokningar"
            };
        }

        /// <summary>
        /// Kommando för att sätta filter till "Alla"
        /// </summary>
        [RelayCommand]
        private void SetFilterAll()
        {
            this.selectedFilter = TimeFilter.All;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att sätta filter till "Vecka"
        /// </summary>
        [RelayCommand]
        private void SetFilterWeek()
        {
            this.selectedFilter = TimeFilter.Week;
            this.selectedMonth = null;
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att sätta filter till "Senaste 30 dagar"
        /// </summary>
        [RelayCommand]
        private void SetFilterMonth()
        {
            this.selectedFilter = TimeFilter.Month;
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
            this.isMonthSelectorVisible = true;
            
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
            
            if (e.PropertyName == "SelectedMonth" && this.selectedMonth != null)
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
            else if (e.PropertyName == nameof(ShowGuests))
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

                    UpdateBookingStatsChart(restaurantId, year, month);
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
