using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IRestaurantMenuItemRepository : IRepository<RestaurantMenuItem>
    {
        /// <summary>
        /// Hämtar all restaurangmeny för en specifik restaurang med MenuItem inkluderad
        /// </summary>
        IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId);
    }
}
