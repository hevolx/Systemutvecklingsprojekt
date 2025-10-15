using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datalayer;

namespace Datalayer.Repositories
{
    public class CustomerRepository : Repository<Customer, RestoNationContext>, ICustomerRepository
    {
        private readonly RestoNationContext _context;
        public CustomerRepository(RestoNationContext context)
            : base(context)
        {
            _context = context;
        }
        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

    }
}
