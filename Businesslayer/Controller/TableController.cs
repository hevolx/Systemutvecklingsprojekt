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
        /// Uppdaterar bordpositioner och sparar till databasen
        /// </summary>
        public void UpdateTablePositions(IEnumerable<Table> tables)
        {
            _unitOfWork.Tables.UpdateTablePositions(tables);
            _unitOfWork.Save();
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
