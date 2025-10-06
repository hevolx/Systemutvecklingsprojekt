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
    public class RestaurantRepository : Repository<Restaurant, RestoNationContext>, IRestaurantRepository
    {
        public RestaurantRepository(RestoNationContext context)
            : base(context)
        {
        }

        public IEnumerable<Restaurant> GetAllRestaurantsAsync()
        {
            return Context.Restaurants
                .Include(r => r.Region)
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToList();
        }

        public IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId)
        {
            return Context.Restaurants
                .Include(r => r.Region)
                .AsNoTracking()
                .Where(r => !regionId.HasValue || r.RegionId == regionId.Value)
                .OrderBy(r => r.Name)
                .ToList();
        }

        public Restaurant? GetRestaurantWithTables(int restaurantId)
        {
            return Context.Restaurants
                .Include(r => r.Tables)
                .AsNoTracking()
                .FirstOrDefault(r => r.RestaurantId == restaurantId);
        }

        /// <summary>
        /// Hämtar sorterade bord för en restaurang, sorterade efter bordsnummer
        /// </summary>
        public IEnumerable<Table> GetSortedTablesForRestaurant(int restaurantId)
        {
            return Context.Tables
                .AsNoTracking()
                .Where(t => t.RestaurantId == restaurantId)
                .OrderBy(t => t.TableNumber)
                .ToList();
        }
    }
}
