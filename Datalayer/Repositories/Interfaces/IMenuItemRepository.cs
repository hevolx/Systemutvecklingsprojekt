using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IMenuItemRepository : IRepository<MenuItem>
    {
        /// <summary>
        /// Hämtar alla aktiva (ej borttagna) menyrätter
        /// </summary>
        IEnumerable<MenuItem> GetActiveMenuItems();
        
        /// <summary>
        /// Hämtar alla aktiva standardmenyrätter (ej restaurang-specifika)
        /// </summary>
        IEnumerable<MenuItem> GetStandardMenuItems();
        
        /// <summary>
        /// Soft delete - markerar MenuItem som borttagen
        /// </summary>
        void SoftDelete(MenuItem menuItem);
    }
}
