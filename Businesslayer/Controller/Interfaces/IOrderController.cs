using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface IOrderController
    {
        IEnumerable<Order> GetUnpaidOrdersByTable(int tableId);

        decimal CalculateTotalAmount(IEnumerable<Order> orders);

        bool CheckIfTableHasOrders(int tableId);

        IEnumerable<Order> GetOrdersByTable(int tableId);

        Order CreateOrder(Booking booking);

        void AddOrderItem(int orderId, int menuItemId, int quantity);

        Order GetOrCreateActiveOrder(Booking booking);
        
        IEnumerable<MenuItem> GetAllMenuItems();

        bool MarkOrderAsPaid(int orderId, int employeeId);

        bool MarkBookingOrdersAsPaid(int bookingId);

        /// <summary>
        /// Hämtar alla obetalda orders för en specifik bokning
        /// </summary>
        IEnumerable<Order> GetUnpaidOrdersByBooking(int bookingId);

        /// <summary>
        /// Hämtar en order med alla dess OrderItems
        /// </summary>
        Order? GetOrderById(int orderId);
    }
}
