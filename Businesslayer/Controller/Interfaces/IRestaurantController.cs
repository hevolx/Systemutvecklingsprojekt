using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IRestaurantController
    {
        IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId);

        Restaurant? GetRestaurantWithTables(int restaurantId);

        Restaurant? FindRestaurantById(IEnumerable<Restaurant> restaurants, int restaurantId);

        bool RestaurantExistsInCollection(IEnumerable<Restaurant> restaurants, int restaurantId);
    }
}
