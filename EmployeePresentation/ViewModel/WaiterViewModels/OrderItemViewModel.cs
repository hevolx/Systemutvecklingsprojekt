using Entities.Model;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för att visa OrderItem i bordsnota
    /// </summary>
    public class OrderItemViewModel
    {
        private readonly OrderItem _orderItem;

        public OrderItemViewModel(OrderItem orderItem)
        {
            _orderItem = orderItem;
        }

        public string ItemName => _orderItem.MenuItem?.Name ?? "Okänt";
        public int Quantity => _orderItem.Quantity;
        public decimal Price => _orderItem.TotalIncVat;
        public MenuItem.MenuItemCategory Category => _orderItem.MenuItem?.Category ?? MenuItem.MenuItemCategory.Dryck;
    }
}
