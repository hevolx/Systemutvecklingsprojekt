using Datalayer.Repositories.Interfaces;
using Entities.Model;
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
    }

}
