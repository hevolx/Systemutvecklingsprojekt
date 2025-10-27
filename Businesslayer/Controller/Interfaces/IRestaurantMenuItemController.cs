using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IRestaurantMenuItemController
    {
        void AddRestaurantMenuItem(RestaurantMenuItem item);

        void AddLocalMenuItem(MenuItem localItem);

        IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId);

        IEnumerable<Restaurant> GetAllRestaurants();
        void UpdateRestaurantMenuItem(RestaurantMenuItem item);
        void DeleteRestaurantMenuItem(RestaurantMenuItem item);
        void DeleteLocalMenuItem(MenuItem item);
    }
}
