using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Businesslayer.Controller.Interfaces;
using Datalayer;
using Entities.Model;

namespace Businesslayer.Controller
{
    public class RestaurantMenuItemController : IRestaurantMenuItemController
    {
        private readonly IUnitOfWork _unitOfWork;

        public RestaurantMenuItemController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region CREATE
        public void AddRestaurantMenuItem(RestaurantMenuItem item)
        {
            _unitOfWork.RestaurantMenuItems.Add(item);
            _unitOfWork.Save();
        }

        public void AddLocalMenuItem(MenuItem localItem)
        {
            _unitOfWork.MenuItems.Add(localItem);
            _unitOfWork.Save();
        }
        #endregion

        #region READ
        /// <summary>
        /// Hämtar alla menurätter för en specifik restaurang (både standard och lokala)
        /// </summary>
        public IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId)
        {
            return _unitOfWork.RestaurantMenuItems.GetMenuForRestaurant(restaurantId);
        }

        /// <summary>
        /// Hämtar alla restauranger
        /// </summary>
        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return _unitOfWork.Restaurants.GetAll();
        }
        #endregion

        #region UPDATE
        public void UpdateRestaurantMenuItem(RestaurantMenuItem item)
        {
            _unitOfWork.Save(); // EF spårar ändringarna automatiskt
        }
        #endregion

        #region DELETE
        public void DeleteRestaurantMenuItem(RestaurantMenuItem item)
        {
            _unitOfWork.RestaurantMenuItems.Remove(item);
            _unitOfWork.Save();
        }

        /// <summary>
        /// Tar bort en lokal rätt och alla dess RestaurantMenuItem kopplingar
        /// </summary>
        public void DeleteLocalMenuItem(MenuItem item)
        {
            // Hämta alla RestaurantMenuItems som är kopplade till denna MenuItem
            var relatedItems = _unitOfWork.RestaurantMenuItems.Find(rmi => rmi.MenuItemId == item.MenuItemId);

            // Radera alla kopplingar
            foreach (var relatedItem in relatedItems)
            {
                _unitOfWork.RestaurantMenuItems.Remove(relatedItem);
            }

            // Radera själva MenuItem
            _unitOfWork.MenuItems.Remove(item);
            _unitOfWork.Save();
        }
        #endregion
    }
}


