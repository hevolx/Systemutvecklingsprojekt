using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling restaurant operations.
    /// </summary>
    public class RestaurantController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RestaurantController"/> class.
        /// </summary>
        public RestaurantController()
        {
            _unitOfWork = new UnitOfWork();
        }

        public IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId)
        {
            return _unitOfWork.Restaurants.GetRestaurantsWithinRegion(regionId);
        }

        /// <summary>
        /// Hämtar en restaurang med alla dess bord
        /// </summary>
        public Restaurant? GetRestaurantWithTables(int restaurantId)
        {
            return _unitOfWork.Restaurants.GetRestaurantWithTables(restaurantId);
        }

        /// <summary>
        /// Hämtar sorterade bord för en restaurang
        /// </summary>
        public IEnumerable<Table> GetSortedTablesForRestaurant(int restaurantId)
        {
            return _unitOfWork.Restaurants.GetSortedTablesForRestaurant(restaurantId);
        }
    }
}