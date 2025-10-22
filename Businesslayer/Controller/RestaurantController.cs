using Businesslayer.Controller.Interfaces;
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
    public class RestaurantController : IRestaurantController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="RestaurantController"/> class.
        /// </summary>
        public RestaurantController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Hämta restauranger inom en region
        /// </summary>
        /// <param name="regionId">ID för regionen</param>
        /// <returns>En lista av restauranger inom den angivna regionen</returns>
        public IEnumerable<Restaurant> GetRestaurantsWithinRegion(int? regionId)
        {
            return _unitOfWork.Restaurants.GetRestaurantsWithinRegion(regionId);
        }

        /// <summary>
        /// Hämtar en restaurang med alla dess bord
        /// </summary>
        /// <param name="restaurantId">ID för restaurangen</param>
        /// <returns>En restaurang med dess bord</returns>
        public Restaurant? GetRestaurantWithTables(int restaurantId)
        {
            return _unitOfWork.Restaurants.GetRestaurantWithTables(restaurantId);
        }

        /// <summary>
        /// Hittar en restaurang baserat på ID från en given collection
        /// </summary>
        public Restaurant? FindRestaurantById(IEnumerable<Restaurant> restaurants, int restaurantId)
        {
            return _unitOfWork.Restaurants.FindRestaurantById(restaurants, restaurantId);
        }

        /// <summary>
        /// Kontrollerar om en restaurang med givet ID finns i en collection
        /// </summary>
        public bool RestaurantExistsInCollection(IEnumerable<Restaurant> restaurants, int restaurantId)
        {
            return _unitOfWork.Restaurants.RestaurantExistsInCollection(restaurants, restaurantId);
        }
    }
}