using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IMenuItemController
    {
        void AddMenuItem(MenuItem item, int employeeId);

        IEnumerable<MenuItem> GetAllMenuItems();

        IEnumerable<MenuItem> GetActiveMenuItems();
        
        MenuItem? GetMenuItem(int id);
        
        void UpdateMenuItem(MenuItem item, int? employeeId);
        
        void DeleteMenuItem(MenuItem item, int? employeeId = null);
        
        void SoftDeleteMenuItem(MenuItem item, int? employeeId = null);
    }
}
