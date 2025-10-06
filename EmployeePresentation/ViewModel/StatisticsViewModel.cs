using CommunityToolkit.Mvvm.ComponentModel;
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

        public StatisticsViewModel()
        {
            _statisticsService = new StatisticsService();
        }

        /// <summary>
        /// Laddar statistik för en specifik restaurangchef
        /// </summary>
        public void LoadStatistics(RestaurantManager restaurantManager)
        {
            if (restaurantManager?.Restaurant == null) return;

            this.restaurantName = restaurantManager.Restaurant.Name;
            this.totalBookings = _statisticsService.GetTotalBookingsForRestaurant(restaurantManager.Restaurant.RestaurantId);

            var bookingsPerStaff = _statisticsService.GetBookingsPerStaff(restaurantManager.Restaurant.RestaurantId);

            this.staffBookings.Clear();
            foreach (var booking in bookingsPerStaff.OrderByDescending(x => x.Value))
            {
                this.staffBookings.Add(new StaffBookingStatistic
                {
                    StaffName = booking.Key,
                    BookingCount = booking.Value
                });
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
}
