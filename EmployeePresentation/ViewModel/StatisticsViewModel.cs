using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Entities.Model.Employees;
using EmployeePresentation.Services;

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

        private RestaurantManager? _currentRestaurantManager;

        public StatisticsViewModel()
        {
            _statisticsService = new StatisticsService();
            PopulateAvailableMonths();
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
            this.selectedMonth = null;  // Rensa månadsval
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att sätta filter till "Vecka"
        /// </summary>
        [RelayCommand]
        private void SetFilterWeek()
        {
            this.selectedFilter = TimeFilter.Week;
            this.selectedMonth = null;  // Rensa månadsval
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att sätta filter till "Senaste 30 dagar"
        /// </summary>
        [RelayCommand]
        private void SetFilterMonth()
        {
            this.selectedFilter = TimeFilter.Month;
            this.selectedMonth = null;  // Rensa månadsval
            RefreshStatistics();
        }

        /// <summary>
        /// Kommando för att öppna månadsväljaren
        /// </summary>
        [RelayCommand]
        private void OpenMonthSelector()
        {
            System.Diagnostics.Debug.WriteLine("OpenMonthSelector anropad!");
            
            this.selectedFilter = TimeFilter.SpecificMonth;
            this.isMonthSelectorVisible = true;
            
            System.Diagnostics.Debug.WriteLine($"IsMonthSelectorVisible satt till: {this.isMonthSelectorVisible}");
            
            // Välj nuvarande månad som standard om ingen är vald
            if (this.selectedMonth == null && this.availableMonths.Count > 0)
            {
                this.selectedMonth = this.availableMonths[0];
                System.Diagnostics.Debug.WriteLine($"SelectedMonth satt till: {this.selectedMonth.DisplayName}");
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
