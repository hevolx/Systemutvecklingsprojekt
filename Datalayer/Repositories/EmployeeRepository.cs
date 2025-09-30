using Datalayer.Repositories.Interfaces;
using Entities.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(RestoNationContext context)
            : base(context)
        {
        }
        public RestoNationContext RestoNationContext
        {
            get { return Context as RestoNationContext; }
        }
        public Employee GetEmployeeStandardRestaurant(int employeeId)
        {
            return RestoNationContext.Employees
                .Include(e => e.Restaurant)
                    .ThenInclude(r => r.Region)
                .AsNoTracking()
                .FirstOrDefault(e => e.EmployeeId == employeeId);
        }

    }
}
