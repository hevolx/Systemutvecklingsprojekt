using Datalayer.Repositories.Interfaces;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories
{
    public class MenuItemRepository : Repository<MenuItem, RestoNationContext>, IMenuItemRepository
    {
        public MenuItemRepository(RestoNationContext context)
            : base(context)
        {
        }

        public IEnumerable<MenuItem> GetActiveMenuItems()
        {
            return Context.MenuItems
                .Where(m => !m.IsDeleted)
                .ToList();
        }

        public IEnumerable<MenuItem> GetStandardMenuItems()
        {
            return Context.MenuItems
                .Where(m => !m.IsRestaurantSpecific && !m.IsDeleted)
                .ToList();
        }

        public void SoftDelete(MenuItem menuItem)
        {
            menuItem.IsDeleted = true;
            // Entity Framework kommer att tracka denna ändring
        }
    }
}
