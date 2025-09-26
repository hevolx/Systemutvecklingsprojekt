using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class WaiterRepository : Repository<Waiter>, IWaiterRepository
    {
        public WaiterRepository(RestoNationContext context)
            : base(context)
        {
        }
        public RestoNationContext RestoNationContext
        {
            get { return Context as RestoNationContext; }
        }
    }
}
