using Entities.Model.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IRestaurantManagerRepository : IRepository<RestaurantManager>
    {
        IEnumerable<RestaurantManager> GetAllWithRestaurant();
        void UpdateRestaurantManager(RestaurantManager manager);
    }
}
