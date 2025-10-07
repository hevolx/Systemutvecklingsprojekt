using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface ITableRepository : IRepository<Table>
    {
        void UpdateTablePositions(IEnumerable<Table> tables);
        bool TablesNeedPositioning(IEnumerable<Table> tables);
        IEnumerable<Table> GetTablesByRestaurant(int restaurantId);
    }
}
