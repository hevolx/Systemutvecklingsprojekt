using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using System;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för att visa MenuItem i OrderDialog med quantity-hantering
    /// Separerad från MenuItemViewModel för att följa Single Responsibility Principle
    /// </summary>
    public partial class OrderMenuItemViewModel : ObservableObject
    {
        private readonly MenuItem _menuItem;
        public event EventHandler? QuantityChanged;

        public OrderMenuItemViewModel(MenuItem menuItem)
        {
            _menuItem = menuItem;
        }

        // Properties för att visa menyobjektets data i OrderDialog
        public int MenuItemId => _menuItem.MenuItemId;
        
        public string Name => _menuItem.Name;
        
        public MenuItem.MenuItemCategory Category => _menuItem.Category;
        
        public string CategoryText => Category switch
        {
            MenuItem.MenuItemCategory.Middag => "Middag",
            MenuItem.MenuItemCategory.Lunch => "Lunch",
            MenuItem.MenuItemCategory.Dryck => "Dryck",
            MenuItem.MenuItemCategory.Alkoholdryck => "Alkoholdryck",
            _ => "Okänd"
        };
        
        // Pris formaterat som text (enhetspris)
        public string PriceText => $"{_menuItem.Price:F2} kr";

        // ObservableProperty för quantity med automatisk notification
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalPrice), nameof(TotalPriceText), nameof(HasQuantity))]
        private int quantity;

        // Totalpris beräknat från MenuItem.Price * Quantity
        // Använder samma logik som OrderItem.TotalIncVat
        public decimal TotalPrice => _menuItem.Price * Quantity;
        
        // Totalpris formaterat som text
        public string TotalPriceText => $"{TotalPrice:F2} kr";

        public bool HasQuantity => Quantity > 0;

        partial void OnQuantityChanged(int value)
        {
            // Meddela att quantity har ändrats
            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        public void IncrementQuantity()
        {
            Quantity++;
        }

        public void DecrementQuantity()
        {
            if (Quantity > 0)
            {
                Quantity--;
            }
        }
    }
}
