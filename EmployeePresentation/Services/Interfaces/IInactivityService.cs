using System.Windows;

namespace EmployeePresentation.Services.Interfaces
{
    public interface IInactivityService
    {
        void StartMonitoring();
        void StopMonitoring();
        void ResetTimer();
    }
}
