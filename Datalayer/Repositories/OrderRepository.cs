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
        
        /// <summary>
        /// Hämtar alla obetalda orders för ett specifikt bord
        /// Följer Information Expert (GRASP) - Repository vet hur man hämtar data från databasen
        /// </summary>
        public IEnumerable<Order> GetUnpaidOrdersByTable(int tableId)
        {
            List<Order> unpaidOrders = new List<Order>();

            IEnumerable<Order> allOrders = GetAll();
            foreach (Order order in allOrders)
            {
                if (order.TableId == tableId && !order.IsPaid)
                {
                    unpaidOrders.Add(order);
                }
            }

            return unpaidOrders;
        }

        /// <summary>
        /// Beräknar totalsumman för en samling orders
        /// Följer Single Responsibility Principle - Repository ansvarar för databeräkningar
        /// </summary>
        public decimal CalculateTotalAmount(IEnumerable<Order> orders)
        {
            decimal total = 0;

            foreach (Order order in orders)
            {
                total += order.TotalAmount;
            }

            return total;
        }

        /// <summary>
        /// Kontrollerar om det finns några orders för ett bord
        /// </summary>
        public bool HasOrders(int tableId)
        {
            IEnumerable<Order> allOrders = GetAll();

            foreach (Order order in allOrders)
            {
                if (order.TableId == tableId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Hämtar en order med alla dess OrderItems och MenuItem-information
        /// </summary>
        public Order? GetOrderWithItems(int orderId)
        {
            return Context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Table)
                .Include(o => o.Employee)
                .Include(o => o.Booking)
                    .ThenInclude(b => b.Customer)
                .Include(o => o.Booking)
                    .ThenInclude(b => b.Restaurant)
                .FirstOrDefault(o => o.OrderId == orderId);
        }
    }
}
