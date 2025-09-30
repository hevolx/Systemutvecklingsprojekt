using Datalayer.Repositories.Interfaces;
using Entities.Model.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class AdminRepository : Repository<Admin>, IAdminRepository
    {
        public AdminRepository(RestoNationContext context)
            : base(context)
        {
        }
        public RestoNationContext RestoNationContext
        {
            get { return Context as RestoNationContext; }
        }
    }
}
