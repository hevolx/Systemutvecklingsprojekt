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
        /// Returnerar true om TableNumber inte är satt (TableNumber är NotMapped och sätts vid runtime)
        /// </summary>
        public bool TablesNeedPositioning(IEnumerable<Table> tables)
        {
            // Check if ALL tables have default positioning (0,0)
            // OR check if any table has negative values indicating uninitialized state
            // Better approach: Check if all tables are at (0,0) which would indicate no positioning has been done
            var tableList = tables.ToList();
            if (!tableList.Any()) return false;
            
            // If ALL tables are at (0,0), they likely need positioning
            // (except if there's truly only 1 table that should be at 0,0)
            var allAtOrigin = tableList.All(t => t.GridRow == 0 && t.GridColumn == 0);
            
            // If more than one table at same position, needs repositioning
            if (tableList.Count > 1 && allAtOrigin)
                return true;
                
            // Check for duplicate positions (multiple tables at same grid location)
            var duplicatePositions = tableList
                .GroupBy(t => new { t.GridRow, t.GridColumn })
                .Any(g => g.Count() > 1);
            
            return duplicatePositions;
        }

        public IEnumerable<Table> GetTablesByRestaurant(int restaurantId)
        {
            return Context.Tables
                .AsNoTracking() // Hämta alltid färsk data från databasen utan caching
                .Where(t => t.RestaurantId == restaurantId)
                .Include(t => t.Restaurant) // Laddar Restaurant navigation property
                .Include(t => t.Bookings) // Laddar bokningar för bordet
                    .ThenInclude(b => b.Customer) // Laddar kund för varje bokning
                .Include(t => t.Orders) // Laddar orders för bordet
                    .ThenInclude(o => o.OrderItems) // Laddar orderitems
                        .ThenInclude(oi => oi.MenuItem) // Laddar menuitems
                .AsSplitQuery() // En fråga per samling i stället för en JOIN där bokningar × orderrader multipliceras
                .ToList();
        }
    }
}
