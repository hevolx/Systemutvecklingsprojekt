using Businesslayer.Controller.Interfaces;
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
    public class OrderController : IOrderController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderController"/> class.
        /// </summary>
        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
        public bool CheckIfTableHasOrders(int tableId)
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

        /// <summary>
        /// Skapar en ny order för ett bord och en specifik bokning
        /// För Takeaway-bokningar (tableId = 0 eller null) sätts TableId till null
        /// </summary>
        public Order CreateOrder(int? tableId, int employeeId, int? bookingId)
        {
            var order = new Order
            {
                TableId = (tableId.HasValue && tableId.Value > 0) ? tableId.Value : null, // Hantera Takeaway (inget bord)
                EmployeeId = employeeId,
                BookingId = bookingId,
                CreatedAt = DateTime.Now,
                IsPaid = false
            };

            _unitOfWork.Orders.Add(order);
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(employeeId);
            string tableInfo = tableId.HasValue && tableId.Value > 0 ? $"Bord {tableId}" : "Takeaway";
            string logMessage = $"Order (ID: {order.OrderId}) skapad för {tableInfo}";
            if (employee != null)
                logMessage += $" av {employee.FirstName} {employee.LastName}";
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.Order, logMessage);
            
            return order;
        }

        /// <summary>
        /// Lägger till ett orderitem till en befintlig order
        /// </summary>
        public void AddOrderItem(int orderId, int menuItemId, int quantity)
        {
            var order = _unitOfWork.Orders.Get(orderId);
            
            var menuItem = _unitOfWork.MenuItems.Get(menuItemId);

            // Kontrollera om orderitem redan finns, isåfall öka quantity
            OrderItem? existingItem = order.OrderItems.FirstOrDefault(oi => oi.MenuItemId == menuItemId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var orderItem = new OrderItem
                {
                    OrderId = orderId,
                    MenuItemId = menuItemId,
                    Quantity = quantity,
                    MenuItem = menuItem
                };
                _unitOfWork.OrderItems.Add(orderItem);
            }

            _unitOfWork.Save();
        }

        /// <summary>
        /// Hämtar eller skapar en aktiv (obetald) order för ett bord och bokning
        /// För Takeaway-bokningar kan tableId vara 0 eller null
        /// </summary>
        public Order GetOrCreateActiveOrder(int? tableId, int employeeId, int? bookingId = null)
        {
            // För Takeaway (inget bord): sök efter orders med samma bookingId och TableId = null
            if (!tableId.HasValue || tableId.Value == 0)
            {
                var takeawayOrder = _unitOfWork.Orders
                    .Find(o => !o.IsPaid && o.BookingId == bookingId && o.TableId == null)
                    .FirstOrDefault();
                
                if (takeawayOrder != null)
                    return takeawayOrder;
                
                return CreateOrder(null, employeeId, bookingId);
            }
            
            // För vanliga bokningar med bord
            var activeOrder = GetUnpaidOrdersByTable(tableId.Value)
                .FirstOrDefault(o => o.BookingId == bookingId);
            
            if (activeOrder != null)
                return activeOrder;

            return CreateOrder(tableId, employeeId, bookingId);
        }

        /// <summary>
        /// Hämtar alla menuitems
        /// </summary>
        public IEnumerable<MenuItem> GetAllMenuItems()
        {
            return _unitOfWork.MenuItems.GetAll();
        }

        /// <summary>
        /// Markerar en order som betald
        /// </summary>
        /// <param name="orderId">ID för ordern som ska markeras som betald</param>
        /// <param name="employeeId">ID för anställd som markerar ordern som betald (obligatorisk för spårbarhet)</param>
        public bool MarkOrderAsPaid(int orderId, int employeeId)
        {
            var order = _unitOfWork.Orders.Get(orderId);
            if (order == null)
                return false;

            order.IsPaid = true;
            order.ClosedAt = DateTime.Now;
            _unitOfWork.Save();

            // Logga händelsen
            var employee = _unitOfWork.Employees.Get(employeeId);
            string logMessage = $"Order (ID: {orderId}) markerad som betald av {employee?.FirstName} {employee?.LastName}";
            _unitOfWork.Loggings.SaveLog(employeeId, Logging.LoggingModule.Order, logMessage);
            
            return true;
        }

        /// <summary>
        /// Markerar alla obetalda orders för en specifik bokning som betalda
        /// Notering: TipAmount bör redan vara satt på orderna innan denna metod anropas
        /// </summary>
        public bool MarkBookingOrdersAsPaid(int bookingId)
        {
            var bookingOrders = _unitOfWork.Orders
                .Find(o => o.BookingId == bookingId && !o.IsPaid)
                .ToList();

            if (!bookingOrders.Any())
                return false;

            foreach (var order in bookingOrders)
            {
                order.IsPaid = true;
                order.ClosedAt = DateTime.Now;
            }

            _unitOfWork.Save();
            return true;
        }

        /// <summary>
        /// Hämtar alla obetalda orders för en specifik bokning
        /// </summary>
        public IEnumerable<Order> GetUnpaidOrdersByBooking(int bookingId)
        {
            return _unitOfWork.Orders.Find(o => o.BookingId == bookingId && !o.IsPaid)
                .ToList();
        }
    }
}
