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
    public class WaiterRepository : Repository<Waiter, RestoNationContext>, IWaiterRepository
    {
        public WaiterRepository(RestoNationContext context)
            : base(context)
        {
        }

        public IEnumerable<Waiter> GetAllWithRestaurant()
        {
            return Context.Set<Waiter>().Include(w => w.Restaurant).ThenInclude(r => r.Region).ToList();
        }
    }
}
