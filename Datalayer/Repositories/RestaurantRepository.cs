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
        /// Hittar en restaurang baserat på ID från en given collection
        /// Använder explicit loop istället för LINQ lambda
        /// </summary>
        public Restaurant? FindRestaurantById(IEnumerable<Restaurant> restaurants, int restaurantId)
        {
            foreach (Restaurant restaurant in restaurants)
            {
                if (restaurant.RestaurantId == restaurantId)
                {
                    return restaurant;
                }
            }
            return null;
        }

        /// <summary>
        /// Kontrollerar om en restaurang med givet ID finns i en collection
        /// Använder explicit loop istället för LINQ lambda
        /// </summary>
        public bool RestaurantExistsInCollection(IEnumerable<Restaurant> restaurants, int restaurantId)
        {
            foreach (Restaurant restaurant in restaurants)
            {
                if (restaurant.RestaurantId == restaurantId)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
