using EmployeePresentation.Helpers;
using EmployeePresentation.Services.Interfaces;
using Entities.Model.Employees;
using System.Timers;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att schemalägga automatisk generering och utskick av statistikrapporter
    /// Följer Single Responsibility - Ansvarar endast för schemaläggning
    /// </summary>
    public class StatisticsSchedulerService : IStatisticsSchedulerService, IDisposable
    {
        private readonly List<System.Timers.Timer> _timers = new();
        private readonly IDataLoaderService _dataLoaderService;
        private readonly StatisticsPDFService _pdfService;
        private readonly EmailService _emailService;
        private RestaurantManager? _restaurantManager;
        private readonly string _recipientEmail = "restaurangchef@restonation.se";

        // Schemalagda tider: 15:00, 20:00, 23:00
        private readonly List<TimeOnly> _scheduledTimes = new()
        {
            new TimeOnly(15, 0),  // 15:00
            new TimeOnly(20, 0),  // 20:00
            new TimeOnly(23, 0)   // 23:00
        };

        public StatisticsSchedulerService(IDataLoaderService dataLoaderService)
        {
            _pdfService = new StatisticsPDFService(dataLoaderService);
            _emailService = new EmailService();
            _dataLoaderService = dataLoaderService;
        }

        public StatisticsSchedulerService(StatisticsPDFService pdfService, EmailService emailService)
        {
            _pdfService = pdfService;
            _emailService = emailService;
        }

        /// <summary>
        /// Startar schemaläggaren för en specifik restaurangchef
        /// </summary>
        public void StartScheduler(RestaurantManager restaurantManager)
        {
            _restaurantManager = restaurantManager;

            foreach (var scheduledTime in _scheduledTimes)
            {
                SetupTimer(scheduledTime);
            }
        }

        /// <summary>
        /// Stoppar alla schemalagda timers
        /// </summary>
        public void StopScheduler()
        {
            foreach (var timer in _timers)
            {
                timer.Stop();
                timer.Dispose();
            }
            _timers.Clear();
        }

        /// <summary>
        /// Skickar rapport manuellt (för testning)
        /// </summary>
        public async Task<bool> SendReportNowAsync(RestaurantManager restaurantManager)
        {
            return await GenerateAndSendReportAsync(restaurantManager);
        }

        private void SetupTimer(TimeOnly scheduledTime)
        {
            var now = DateTime.Now;
            var nextRun = CalculateNextRunTime(scheduledTime);
            
            var timer = new System.Timers.Timer();
            timer.Interval = (nextRun - now).TotalMilliseconds;
            timer.AutoReset = false;  // Kör endast en gång, sedan beräkna nästa
            
            timer.Elapsed += async (sender, e) => await OnTimerElapsedAsync(sender, e, scheduledTime);
            timer.Start();

            _timers.Add(timer);

            Console.WriteLine($"Schemalagd rapport för kl. {scheduledTime:HH:mm} - Nästa körning: {nextRun:yyyy-MM-dd HH:mm:ss}");
        }

        private async Task OnTimerElapsedAsync(object? sender, ElapsedEventArgs e, TimeOnly scheduledTime)
        {
            if (_restaurantManager != null)
            {
                Console.WriteLine($"Genererar och skickar schemalagd rapport kl. {DateTime.Now:HH:mm:ss}");
                await GenerateAndSendReportAsync(_restaurantManager);
            }

            // Schemalägg nästa körning för samma tid imorgon
            SetupTimer(scheduledTime);
        }

        private async Task<bool> GenerateAndSendReportAsync(RestaurantManager restaurantManager)
        {
            try
            {
                // Generera PDF för dagens statistik
                var pdfBytes = _pdfService.GenerateStatisticsReport(restaurantManager, TimeFilter.Today);

                // Skapa subject
                var subject = $"Statistikrapport - {restaurantManager.Restaurant.Name} - {DateTime.Now:yyyy-MM-dd HH:mm}";
                var period = $"Dagens statistik {DateTime.Today:yyyy-MM-dd}";

                // Skicka email
                var success = await _emailService.SendStatisticsReportAsync(
                    _recipientEmail,
                    pdfBytes,
                    subject,
                    restaurantManager.Restaurant.Name,
                    period
                );

                if (success)
                {
                    Console.WriteLine($"Statistikrapport skickad till {_recipientEmail} kl. {DateTime.Now:HH:mm:ss}");
                }
                else
                {
                    Console.WriteLine($"Kunde inte skicka statistikrapport kl. {DateTime.Now:HH:mm:ss}");
                }

                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid generering/skick av rapport: {ex.Message}");
                return false;
            }
        }

        private DateTime CalculateNextRunTime(TimeOnly scheduledTime)
        {
            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            var scheduledDateTime = today.ToDateTime(scheduledTime);

            // Om tiden redan passerat idag, schemalägg för imorgon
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
