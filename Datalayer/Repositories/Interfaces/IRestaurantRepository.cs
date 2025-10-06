using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IRestaurantRepository : IRepository<Restaurant>
    {
        IEnumerable<Restaurant> GetAllRestaurantsAsync();
        IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId);
        Restaurant? GetRestaurantWithTables(int restaurantId);
        IEnumerable<Table> GetSortedTablesForRestaurant(int restaurantId);
    }
}
