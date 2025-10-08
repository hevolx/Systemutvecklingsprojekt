using Entities.Model;

namespace Datalayer.Repositories.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer? GetByEmail(string email);
        bool EmailExists(string email);
    }
}
