using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class RestaurantManagerRepository : Repository<RestaurantManager, RestoNationContext>, IRestaurantManagerRepository
    {
        public RestaurantManagerRepository(RestoNationContext context)
            : base(context)
        {
        }

        public IEnumerable<RestaurantManager> GetAllWithRestaurant()
        {
            return Context.Set<RestaurantManager>().Include(rm => rm.Restaurant).ThenInclude(r => r.Region).ToList();
        }

        public void UpdateRestaurantManager(RestaurantManager manager)
        {
            if (manager == null)
                throw new ArgumentNullException(nameof(manager));

            // Detach any existing tracked entity with the same EmployeeId
            var trackedEntities = Context.ChangeTracker.Entries<Entities.Model.Employee>()
                .Where(e => e.Entity.EmployeeId == manager.EmployeeId)
                .ToList();
            foreach (var entry in trackedEntities)
            {
                entry.State = EntityState.Detached;
            }

            // Attach and mark as modified
            Context.Attach(manager);
            Context.Entry(manager).State = EntityState.Modified;
        }
    }
}
