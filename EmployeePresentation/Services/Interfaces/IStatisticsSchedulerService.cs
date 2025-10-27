using Entities.Model.Employees;
using System.Timers;
using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IStatisticsSchedulerService : IDisposable
    {
        /// <summary>
        /// Startar schemaläggaren för en specifik restaurangchef
        /// </summary>
         void StartScheduler(RestaurantManager restaurantManager);

        /// <summary>
        /// Stoppar alla schemalagda timers
        /// </summary>
        void StopScheduler();

        /// <summary>
        /// Skickar rapport manuellt (för testning)
        /// </summary>
        Task<bool> SendReportNowAsync(RestaurantManager restaurantManager);
    }
}
