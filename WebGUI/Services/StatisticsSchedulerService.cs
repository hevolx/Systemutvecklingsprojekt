using EmployeePresentation.Helpers;
using EmployeePresentation.Services.Interfaces;
using Entities.Model.Employees;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/StatisticsSchedulerService.cs. Samma
    /// schemaläggning (kl. 15, 20 och 23) men rapporten skickas med den simulerade
    /// EmailService, och utan att öppna utskriftsdialogen mitt i arbetet.
    /// </summary>
    public class StatisticsSchedulerService : IStatisticsSchedulerService
    {
        private readonly List<System.Threading.Timer> _timers = new();
        private readonly IEmailService _emailService;
        private RestaurantManager? _restaurantManager;
        private readonly string _recipientEmail = "restonationtest@gmail.com";

        private readonly TimeOnly[] _scheduledTimes = new[]
        {
            new TimeOnly(15, 0),
            new TimeOnly(20, 0),
            new TimeOnly(23, 0)
        };

        public StatisticsSchedulerService(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public void StartScheduler(RestaurantManager restaurantManager)
        {
            _restaurantManager = restaurantManager;
            foreach (var scheduledTime in _scheduledTimes)
            {
                SetupTimer(scheduledTime);
            }
        }

        public void StopScheduler()
        {
            foreach (var timer in _timers)
            {
                timer.Dispose();
            }
            _timers.Clear();
        }

        public Task<bool> SendReportNowAsync(RestaurantManager restaurantManager)
        {
            return GenerateAndSendReportAsync(restaurantManager);
        }

        private void SetupTimer(TimeOnly scheduledTime)
        {
            var delay = CalculateNextRunTime(scheduledTime) - DateTime.Now;
            System.Threading.Timer? timer = null;
            timer = new System.Threading.Timer(async _ =>
            {
                timer?.Dispose();
                _timers.Remove(timer!);
                if (_restaurantManager != null)
                {
                    await GenerateAndSendReportAsync(_restaurantManager);
                }
                SetupTimer(scheduledTime);
            }, null, delay, Timeout.InfiniteTimeSpan);
            _timers.Add(timer);
        }

        private async Task<bool> GenerateAndSendReportAsync(RestaurantManager restaurantManager)
        {
            try
            {
                var subject = $"Statistikrapport - {restaurantManager.Restaurant.Name} - {DateTime.Now:yyyy-MM-dd HH:mm}";
                var period = $"Dagens statistik {DateTime.Today:yyyy-MM-dd}";
                return await _emailService.SendStatisticsReportAsync(_recipientEmail, Array.Empty<byte>(), subject, restaurantManager.Restaurant.Name, period);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid generering/skick av rapport: {ex.Message}");
                return false;
            }
        }

        private static DateTime CalculateNextRunTime(TimeOnly scheduledTime)
        {
            var now = DateTime.Now;
            var scheduledDateTime = DateOnly.FromDateTime(now).ToDateTime(scheduledTime);
            if (scheduledDateTime <= now)
            {
                scheduledDateTime = scheduledDateTime.AddDays(1);
            }
            return scheduledDateTime;
        }

        public void Dispose()
        {
            StopScheduler();
        }
    }
}
