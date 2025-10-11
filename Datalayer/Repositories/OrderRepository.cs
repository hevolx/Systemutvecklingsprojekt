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
    public class OrderRepository : Repository<Order, RestoNationContext>, IOrderRepository
    {
        public OrderRepository(RestoNationContext context)
            : base(context)
        {
        }

        /// <summary>
        /// Hämtar alla orders med inkluderade relationer för statistik
        /// </summary>
        public IQueryable<Order> GetAllWithRelations()
        {
            return Context.Orders
                .Include(o => o.Table)
                .Include(o => o.Employee)  // Lägg till Employee för servitörsstatistik
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .AsQueryable();
        }
    }
}
