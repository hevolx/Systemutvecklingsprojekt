using Datalayer.Repositories.Interfaces;
using Entities.Model.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class AdminRepository : Repository<Admin, RestoNationContext>, IAdminRepository
    {
        public AdminRepository(RestoNationContext context)
            : base(context)
        {
        }
        // Add Admin specific query methods here if needed, using strongly typed Context.
        // Example:
        // public IEnumerable<Admin> GetActiveAdmins() => Context.Set<Admin>().Where(a => a.IsActive);
    }
   
}
