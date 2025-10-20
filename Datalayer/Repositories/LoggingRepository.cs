using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class LoggingRepository : Repository<Logging, RestoNationContext>, ILoggingRepository
    {
        public LoggingRepository(RestoNationContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Sparar en loggpost i databasen (för nullable EmployeeId, t.ex. systemhändelser)
        /// </summary>
        /// <param name="employeeId">ID för anställd som utförde åtgärden, eller null för systemhändelser</param>
        /// <param name="module">Vilken modul händelsen gäller</param>
        /// <param name="logMessage">Beskrivning av händelsen</param>
        public void SaveLog(int? employeeId, Logging.LoggingModule module, string logMessage)
        {
            var log = new Logging
            {
                EmployeeId = employeeId,
                DateTime = DateTime.Now,
                Module = module,
                Event = logMessage
            };

            Add(log);
        }

        /// <summary>
        /// Hämtar alla loggar
        /// </summary>
        public List<Logging> GetAllLogs()
        {
            return Context.Loggings
                .Include(l => l.Employee)
                .OrderByDescending(l => l.DateTime)
                .ToList();
        }

        /// <summary>
        /// Hämtar loggar filtrerade på modul
        /// </summary>
        public List<Logging> GetLogsByModule(Logging.LoggingModule module)
        {
            return Context.Loggings
                .Include(l => l.Employee)
                .Where(l => l.Module == module)
                .OrderByDescending(l => l.DateTime)
                .ToList();
        }

        /// <summary>
        /// Hämtar loggar filtrerade på anställd
        /// </summary>
        public List<Logging> GetLogsByEmployee(int employeeId)
        {
            return Context.Loggings
                .Include(l => l.Employee)
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.DateTime)
                .ToList();
        }

        /// <summary>
        /// Hämtar loggar inom ett datumintervall
        /// </summary>
        public List<Logging> GetLogsByDateRange(DateTime fromDate, DateTime toDate)
        {
            return Context.Loggings
                .Include(l => l.Employee)
                .Where(l => l.DateTime >= fromDate && l.DateTime <= toDate)
                .OrderByDescending(l => l.DateTime)
                .ToList();
        }

        /// <summary>
        /// Hämtar loggar med kombinerade filter
        /// </summary>
        public List<Logging> GetLogsFiltered(DateTime? fromDate = null, DateTime? toDate = null,
            Logging.LoggingModule? module = null, int? employeeId = null)
        {
            var query = Context.Loggings.Include(l => l.Employee).AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(l => l.DateTime >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(l => l.DateTime <= toDate.Value);

            if (module.HasValue)
                query = query.Where(l => l.Module == module.Value);

            if (employeeId.HasValue)
                query = query.Where(l => l.EmployeeId == employeeId.Value);

            return query.OrderByDescending(l => l.DateTime).ToList();
        }
    }
}
