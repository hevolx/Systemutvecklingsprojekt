using Datalayer.Repositories.Interfaces;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(RestoNationContext context)
            : base(context)
        {
        }
        public RestoNationContext RestoNationContext
        {
            get { return Context as RestoNationContext; }
        }
    }
}
