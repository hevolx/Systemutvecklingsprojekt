using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datalayer;
using Entities.Model;

namespace Businesslayer.Controller
    {
        public class RestaurantMenuItemController
        {
            private readonly IUnitOfWork _unitOfWork;

            public RestaurantMenuItemController()
            {
                _unitOfWork = new UnitOfWork();
            }

            // --- CREATE ---
            public void AddRestaurantMenuItem(RestaurantMenuItem item)
            {
                _unitOfWork.RestaurantMenuItems.Add(item);
                _unitOfWork.Save();
            }

            // --- READ (hämtar alla poster för en viss restaurang) ---
            public IEnumerable<RestaurantMenuItem> GetMenuForRestaurant(int restaurantId)
            {
                return _unitOfWork.RestaurantMenuItems.Find(m => m.RestaurantId == restaurantId);
            }

            // --- UPDATE ---
            public void UpdateRestaurantMenuItem(RestaurantMenuItem item)
            {
                _unitOfWork.Save(); // EF spårar ändringarna automatiskt
            }

            // --- DELETE ---
            public void DeleteRestaurantMenuItem(RestaurantMenuItem item)
            {
                _unitOfWork.RestaurantMenuItems.Remove(item);
                _unitOfWork.Save();
            }
        }
    }


