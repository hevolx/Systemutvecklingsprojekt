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

    public class RestaurantMenuItemRepository
        : Repository<RestaurantMenuItem, RestoNationContext>, IRestaurantMenuItemRepository
    {
        public RestaurantMenuItemRepository(RestoNationContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Hämtar all restaurangmeny för en specifik restaurang med MenuItem inkluderad
        /// </summary>
        public IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId)
        {
            return Context.RestaurantMenuItems
                .Where(rmi => rmi.RestaurantId == restaurantId)
                .Include(rmi => rmi.MenuItem)
                .ToList();
        }
    }

}
