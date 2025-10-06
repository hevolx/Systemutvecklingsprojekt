using Datalayer.Repositories.Interfaces;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class TableRepository : Repository<Table, RestoNationContext>, ITableRepository
    {
        public TableRepository(RestoNationContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Uppdaterar bordpositioner i databasen
        /// </summary>
        public void UpdateTablePositions(IEnumerable<Table> tables)
        {
            foreach (var table in tables)
            {
                var existingTable = Context.Tables.Find(table.TableId);
                if (existingTable != null)
                {
                    existingTable.TableNumber = table.TableNumber;
                    existingTable.GridRow = table.GridRow;
                    existingTable.GridColumn = table.GridColumn;
                }
            }
        }

        /// <summary>
        /// Kontrollerar om borden behöver få positioner tilldelade
        /// </summary>
        public bool TablesNeedPositioning(IEnumerable<Table> tables)
        {
            return tables.Any(t => t.GridRow == 0 && t.GridColumn == 0);
        }
    }
}
