using Datalayer;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller
{
    public class TableController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="TableController"/> class.
        /// </summary>
        public TableController()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Hämtar alla bord för en restaurang
        /// </summary>
        public IEnumerable<Table> GetTablesByRestaurant(int restaurantId)
        {
            return _unitOfWork.Tables.GetTablesByRestaurant(restaurantId);
        }

        /// <summary>
        /// Hämtar alla bord för en restaurang (alias för GetTablesByRestaurant)
        /// </summary>
        public IEnumerable<Table> GetTablesByRestaurantId(int restaurantId)
        {
            return _unitOfWork.Tables.GetTablesByRestaurant(restaurantId);
        }

        /// <summary>
        /// Hämtar ett specifikt bord baserat på ID
        /// </summary>
        public Table? GetTable(int tableId)
        {
            return _unitOfWork.Tables.Get(tableId);
        }

        /// <summary>
        /// Uppdaterar bordpositioner och sparar till databasen
        /// </summary>
        public void UpdateTablePositions(IEnumerable<Table> tables, int? employeeId)
        {
            _unitOfWork.Tables.UpdateTablePositions(tables);
            _unitOfWork.Save();

            // Logga händelsen
            int tableCount = tables.Count();
            string logMessage = $"{tableCount} bord uppdaterade med nya positioner";
            if (employeeId.HasValue)
            {
                var employee = _unitOfWork.Employees.Get(employeeId.Value);
                if (employee != null)
                    logMessage += $" av {employee.FirstName} {employee.LastName}";
            }
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.Table, logMessage);
        }

        /// <summary>
        /// Kontrollerar om borden behöver få positioner tilldelade
        /// </summary>
        public bool TablesNeedPositioning(IEnumerable<Table> tables)
        {
            return _unitOfWork.Tables.TablesNeedPositioning(tables);
        }
    }
}
