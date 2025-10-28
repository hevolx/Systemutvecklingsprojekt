using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface ILoggingController
    {
        void SaveLog(int? employeeId, Logging.LoggingModule module, string eventDescription);
        List<Logging> GetAllLogs();
        List<Logging> GetLogsByModule(Logging.LoggingModule module);
        List<Logging> GetLogsByEmployee(int employeeId);
        List<Logging> GetLogsByDateRange(DateTime fromDate, DateTime toDate);
        List<Logging> GetLogsFiltered(DateTime? fromDate = null, DateTime? toDate = null,
            Logging.LoggingModule? module = null, int? employeeId = null);
    }
}
