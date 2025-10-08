using Datalayer.Repositories.Interfaces;
using Entities.Model;
using System.Linq;

namespace Datalayer.Repositories
{
    public class CustomerRepository : Repository<Customer, RestoNationContext>, ICustomerRepository
    {
        public CustomerRepository(RestoNationContext context) : base(context) { }

        public Customer? GetByEmail(string email)
            => Context.Set<Customer>().FirstOrDefault(c => c.Email == email);

        public bool EmailExists(string email)
            => Context.Set<Customer>().Any(c => c.Email == email);
        
    }
}

