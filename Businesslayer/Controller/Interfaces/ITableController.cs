using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface ITableController
    {
        IEnumerable<Table> GetTablesByRestaurant(int restaurantId);

        IEnumerable<Table> GetTablesByRestaurantId(int restaurantId);

        Table? GetTable(int tableId);

        bool TablesNeedPositioning(IEnumerable<Table> tables);
    }
}
