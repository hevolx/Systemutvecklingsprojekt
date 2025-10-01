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
    }
}
