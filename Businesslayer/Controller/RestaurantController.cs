using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling login operations.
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
    }
}