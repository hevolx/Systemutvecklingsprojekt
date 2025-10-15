using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace EmployeePresentation.ViewModel
{
    public partial class MenuItemViewModel : NavigationViewModel
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly MenuItem _menuItem;
        public ObservableCollection<MenuItem> MenuItems { get; set; } = new();

        [ObservableProperty]
        private MenuItem? selectedItem;

        public ObservableCollection<MenuItem.MenuItemCategory> Categories { get; }

        [ObservableProperty]
        private MenuItem _menuItem;
        
        [ObservableProperty]
        private int _quantity;
        
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _price = string.Empty;

        [ObservableProperty]
        public string _VAT = string.Empty;

        [ObservableProperty]
        private MenuItem.MenuItemCategory _selectedCategory;

        [ObservableProperty]
        private string addOrUpdateButtonText = "LÃ¤gg till";

        public MenuItemViewModel()
        {
            _dataLoaderService = new DataLoaderService();
            _messageService = new MessageService();

            // Ladda alla enum-vÃ¤rden till Categories
            Categories = new ObservableCollection<MenuItem.MenuItemCategory>(Enum.GetValues<MenuItem.MenuItemCategory>()
            );
            
            Quantity = 0;
            MenuItem = _menuItem;
            LoadMenuItems();
        }
        
        #region "Methods"
        private void LoadMenuItems()
        {
            MenuItems.Clear();
            foreach (var item in _dataLoaderService.GetMenuItems())
            {
                MenuItems.Add(item);
            }
        }
        
        private void ClearFields()
        {
            Name = string.Empty;
            Price = string.Empty;
            VAT = string.Empty;
            SelectedCategory = Categories.FirstOrDefault();
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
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
        #endregion

        #region "Commands"
        [RelayCommand]
        private void AddOrUpdate()
        {
            if (!TryParseDecimal(Price, out decimal price) || !TryParseDecimal(VAT, out decimal vat))
            {
                _messageService.ShowErrorMessage("Felaktigt nummerformat! AnvÃ¤nd t.ex. 129, 50 eller 129.50");
                return;
            }

            if (SelectedItem == null)
            {
                var newItem = new MenuItem
                {
                    Name = Name,
                    Price = price,
                    VAT = vat,
                    Category = SelectedCategory
                };

                _dataLoaderService.AddMenuItem(newItem);
                MenuItems.Add(newItem);
                _messageService.ShowSuccessMessage("Ny rÃ¤tt tillagd!");
            }
            else
            {
                SelectedItem.Name = Name;
                SelectedItem.Price = price;
                SelectedItem.VAT = vat;
                SelectedItem.Category = SelectedCategory;

                _dataLoaderService.UpdateMenuItem(SelectedItem);
                _messageService.ShowSuccessMessage("RÃ¤tt uppdaterad!");
                AddOrUpdateButtonText = "LÃ¤gg till";
                SelectedItem = null;
            }

            ClearFields();
            LoadMenuItems();
        }

        [RelayCommand]
        private void Delete()
        {
            if (SelectedItem == null) return;
            _dataLoaderService.DeleteMenuItem(SelectedItem);
            MenuItems.Remove(SelectedItem);
            _messageService.ShowSuccessMessage("RÃ¤tt borttagen!");
            ClearFields();
        }

        [RelayCommand]
        private void Edit()
        {
            if (SelectedItem == null) return;

            Name = SelectedItem.Name;
            Price = SelectedItem.Price.ToString(CultureInfo.CurrentCulture);
            VAT = SelectedItem.VAT.ToString(CultureInfo.CurrentCulture);
            SelectedCategory = SelectedItem.Category;

            AddOrUpdateButtonText = "Spara Ã¤ndring";
        }
        #endregion
    }
}
