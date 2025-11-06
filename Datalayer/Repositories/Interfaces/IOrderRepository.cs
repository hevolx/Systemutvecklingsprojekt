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
        
        /// <summary>
        /// Hämtar alla obetalda orders för ett specifikt bord
        /// </summary>
        IEnumerable<Order> GetUnpaidOrdersByTable(int tableId);

        /// <summary>
        /// Beräknar totalsumman för en samling orders
        /// </summary>
        decimal CalculateTotalAmount(IEnumerable<Order> orders);

        /// <summary>
        /// Kontrollerar om det finns några orders för ett bord
        /// </summary>
        bool HasOrders(int tableId);

        /// <summary>
        /// Hämtar en order med alla dess OrderItems och MenuItem-information
        /// </summary>
        Order? GetOrderWithItems(int orderId);
    }
}
