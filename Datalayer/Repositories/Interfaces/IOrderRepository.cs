using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datalayer.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        /// <summary>
        /// Hämtar alla orders med inkluderade relationer för statistik
        /// </summary>
        IQueryable<Order> GetAllWithRelations();
    }
}
