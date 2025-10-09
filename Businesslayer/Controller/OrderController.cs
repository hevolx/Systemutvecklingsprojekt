using Datalayer;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class OrderController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderController"/> class.
        /// </summary>
        public OrderController()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Hämtar alla obetalda orders för ett specifikt bord
        /// Följer Information Expert (GRASP) - Controller frågar Repository om data
        /// </summary>
        public IEnumerable<Order> GetUnpaidOrdersByTable(int tableId)
        {
            return _unitOfWork.Orders.GetUnpaidOrdersByTable(tableId);
        }

        /// <summary>
        /// Beräknar totalsumman för en samling orders
        /// </summary>
        public decimal CalculateTotalAmount(IEnumerable<Order> orders)
        {
            return _unitOfWork.Orders.CalculateTotalAmount(orders);
        }

        /// <summary>
        /// Kontrollerar om det finns några orders för ett bord
        /// </summary>
        public bool HasOrders(int tableId)
        {
            return _unitOfWork.Orders.HasOrders(tableId);
        }

        /// <summary>
        /// Hämtar alla orders för ett specifikt bord (betalda och obetalda)
        /// </summary>
        public IEnumerable<Order> GetOrdersByTable(int tableId)
        {
            List<Order> tableOrders = new List<Order>();

            IEnumerable<Order> allOrders = _unitOfWork.Orders.GetAll();
            foreach (Order order in allOrders)
            {
                if (order.TableId == tableId)
                {
                    tableOrders.Add(order);
                }
            }

            return tableOrders;
        }
    }
}
