using Datalayer.Repositories.Interfaces;
using Entities.Model;

using System.Linq;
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

        

        public Customer? GetByEmail(string email)
            => Context.Set<Customer>().FirstOrDefault(c => c.Email == email);

        public bool EmailExists(string email)
            => Context.Set<Customer>().Any(c => c.Email == email);
        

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

        public void Update(Customer customer)
        {
            Context.Customers.Update(customer);
        }
    }
}

