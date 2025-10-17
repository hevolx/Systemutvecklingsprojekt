using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Customer? GetByEmail(string email);
        bool EmailExists(string email);
        void Update(Customer customer);
    }
}
