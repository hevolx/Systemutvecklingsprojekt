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
        
        /// <summary>
        /// Hittar en restaurang baserat på ID från en given collection
        /// </summary>
        Restaurant? FindRestaurantById(IEnumerable<Restaurant> restaurants, int restaurantId);
        
        /// <summary>
        /// Kontrollerar om en restaurang med givet ID finns i en collection
        /// </summary>
        bool RestaurantExistsInCollection(IEnumerable<Restaurant> restaurants, int restaurantId);
    }
}
