using Businesslayer.Controller.Interfaces;
using Datalayer;
using Entities.Model;

namespace Businesslayer.Controller
{
    public class LoggingController : ILoggingController
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoggingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sparar en loggpost i databasen
        /// Kräver alltid en anställd för spårbarhet och ansvarsskyldighet
        /// </summary>
        /// <param name="employeeId">ID för anställd som utförde åtgärden (obligatorisk)</param>
        /// <param name="module">Vilken modul händelsen gäller</param>
        /// <param name="eventDescription">Beskrivning av händelsen</param>
        /// <exception cref="ArgumentNullException">Om employeeId är null</exception>
        public void SaveLog(int? employeeId, Logging.LoggingModule module, string eventDescription)
        {
            // Validera att employeeId alltid finns för spårbarhet
            if (!employeeId.HasValue)
            {
                throw new ArgumentNullException(nameof(employeeId), 
                    "EmployeeId är obligatorisk för alla loggningar. Systemhändelser utan anställd är inte tillåtna.");
            }

            var log = new Logging
            {
                EmployeeId = employeeId,
                DateTime = DateTime.Now,
                Module = module,
                Event = eventDescription
            };

            _unitOfWork.Loggings.Add(log);
            _unitOfWork.Save();
        }

        /// <summary>
        /// Hämtar alla loggar
        /// </summary>
        public List<Logging> GetAllLogs()
        {
            return _unitOfWork.Loggings.GetAllLogs();
        }

        /// <summary>
        /// Hämtar loggar filtrerade på modul
        /// </summary>
        public List<Logging> GetLogsByModule(Logging.LoggingModule module)
        {
            return _unitOfWork.Loggings.GetLogsByModule(module);
        }

        /// <summary>
        /// Hämtar loggar filtrerade på anställd
        /// </summary>
        public List<Logging> GetLogsByEmployee(int employeeId)
        {
            return _unitOfWork.Loggings.GetLogsByEmployee(employeeId);
        }

        /// <summary>
        /// Hämtar loggar inom ett datumintervall
        /// </summary>
        public List<Logging> GetLogsByDateRange(DateTime fromDate, DateTime toDate)
        {
            return _unitOfWork.Loggings.GetLogsByDateRange(fromDate, toDate);
        }

        /// <summary>
        /// Hämtar loggar med kombinerade filter
        /// </summary>
        public List<Logging> GetLogsFiltered(DateTime? fromDate = null, DateTime? toDate = null, 
            Logging.LoggingModule? module = null, int? employeeId = null)
        {
            return _unitOfWork.Loggings.GetLogsFiltered(fromDate, toDate, module, employeeId);
        }
    }
}
