using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för en MenuItem i orderdialogen
    /// Hanterar kvantitet och visar menuitem-information
    /// </summary>
    public partial class MenuItemViewModel : ObservableObject
    {
        private readonly MenuItem _menuItem;

        [ObservableProperty]
        private int quantity;

        public event EventHandler? QuantityChanged;

        public MenuItemViewModel(MenuItem menuItem)
        {
            _menuItem = menuItem;
            Quantity = 0;
        }

        public MenuItem MenuItem => _menuItem;
        public int MenuItemId => _menuItem.MenuItemId;
        public string Name => _menuItem.Name;
        public decimal Price => _menuItem.Price;
        public string PriceText => $"{_menuItem.Price:F2} kr";
        public MenuItem.MenuItemCategory Category => _menuItem.Category;
        
        public string CategoryText => Category switch
        {
            MenuItem.MenuItemCategory.Middag => "Middag",
            MenuItem.MenuItemCategory.Lunch => "Lunch",
            MenuItem.MenuItemCategory.Dryck => "Dryck",
            _ => "Okänd"
        };

        public decimal TotalPrice => Price * Quantity;
        public string TotalPriceText => $"{TotalPrice:F2} kr";

        public bool HasQuantity => Quantity > 0;

        partial void OnQuantityChanged(int value)
        {
            OnPropertyChanged(nameof(TotalPrice));
            OnPropertyChanged(nameof(TotalPriceText));
            OnPropertyChanged(nameof(HasQuantity));
            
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
                Quantity--;
        }
    }
}
