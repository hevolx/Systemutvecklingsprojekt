using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Model.Employees
{
    public class RestaurantManager : Employee
    {
        // Utökade behörigheter såsom; tillgång till statistik (för sin egen restaurang), ej bokningar.
    }
}
