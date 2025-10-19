using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface ILoggingRepository : IRepository<Logging>
    {
        void SaveLog(int? employeeId, Logging.LoggingModule order, string logMessage);
        
        /// <summary>
        /// Hämtar alla loggar
        /// </summary>
        List<Logging> GetAllLogs();
        
        /// <summary>
        /// Hämtar loggar filtrerade på modul
        /// </summary>
        List<Logging> GetLogsByModule(Logging.LoggingModule module);
        
        /// <summary>
        /// Hämtar loggar filtrerade på anställd
        /// </summary>
        List<Logging> GetLogsByEmployee(int employeeId);
        
        /// <summary>
        /// Hämtar loggar inom ett datumintervall
        /// </summary>
        List<Logging> GetLogsByDateRange(DateTime fromDate, DateTime toDate);
        
        /// <summary>
        /// Hämtar loggar med kombinerade filter
        /// </summary>
        List<Logging> GetLogsFiltered(DateTime? fromDate = null, DateTime? toDate = null, 
            Logging.LoggingModule? module = null, int? employeeId = null);
    }
}
