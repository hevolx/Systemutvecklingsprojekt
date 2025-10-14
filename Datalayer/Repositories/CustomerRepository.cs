using Datalayer.Repositories.Interfaces;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class CustomerRepository : Repository<Customer, RestoNationContext>, ICustomerRepository
    {
        public CustomerRepository(RestoNationContext context)
            : base(context)
        {
        }
        public void Update(Customer customer)
        {
            Context.Customers.Update(customer);
        }
    }
}
