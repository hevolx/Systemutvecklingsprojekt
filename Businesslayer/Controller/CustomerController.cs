using Datalayer;
using Datalayer.Repositories;
using Entities;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller
{
    public class CustomerService
    {
        public List<Customer> GetAllCustomers()
        {
            using (var context = new RestoNationContext(new Microsoft.EntityFrameworkCore.DbContextOptions<RestoNationContext>()))
            {
                var repo = new CustomerRepository(context);
                return repo.GetAllCustomers();
            }
        }
    }
}
