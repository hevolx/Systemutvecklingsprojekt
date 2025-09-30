using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Model.Employees
{
    public class Admin : Employee
    {
        // hanterar menyer, grunduppgifter, kan ta bort kunder
        public Admin()
        {
            GrantEmployeeManagement();
        }
    }
}
