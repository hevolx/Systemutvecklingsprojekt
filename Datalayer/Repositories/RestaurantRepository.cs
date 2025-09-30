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
    public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
    {
        public RestaurantRepository(RestoNationContext context)
            : base(context)
        {
        }
        public RestoNationContext RestoNationContext
        {
            get { return Context as RestoNationContext; }
        }

        public IEnumerable<Restaurant> GetAllRestaurantsAsync()
        {
            return RestoNationContext.Restaurants
                .Include(r => r.Region)
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToList();
        }

        public IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId)
        {
            return RestoNationContext.Restaurants
                .Include(r => r.Region)
                .AsNoTracking()
                .Where(r => !regionId.HasValue || r.RegionId == regionId.Value)
                .OrderBy(r => r.Name)
                .ToList();
        }
    }
}
