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
    public class EmployeeRepository : Repository<Employee, RestoNationContext>, IEmployeeRepository
    {
        public EmployeeRepository(RestoNationContext context)
            : base(context)
        {
        }
        // Plan (pseudokod):
        // 1. Hämta anställda (Employees) inklusive relaterad Restaurant och Region med Include/ThenInclude och AsNoTracking.
        // 2. Hitta första anställd vars EmployeeId matchar inparametern employeeId.
        // 3. Om ingen hittas: kasta InvalidOperationException för att garantera att metoden inte returnerar null (eliminerar CS8603/CS8602-varningar senare).
        // 4. Returnera den hittade anställda.
        public Employee GetEmployeeStandardRestaurant(int employeeId)
        {
            var employee = Context.Employees
                .Include(e => e.Restaurant)
                    .ThenInclude(r => r.Region)
                .AsNoTracking()
                .FirstOrDefault(e => e.EmployeeId == employeeId);

            if (employee is null)
            {
                throw new InvalidOperationException($"Employee with id {employeeId} was not found.");
            }

            return employee;
        }
    }
}
