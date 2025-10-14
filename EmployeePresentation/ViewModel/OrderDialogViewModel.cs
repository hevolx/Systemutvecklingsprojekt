using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för orderdialog där man kan lägga till menuitems till en order
    /// </summary>
    public partial class OrderDialogViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly int _tableId;
        private readonly int _employeeId;
        private readonly Window _dialogWindow;

        [ObservableProperty]
        private ObservableCollection<MenuItemViewModel> menuItems = new();

        [ObservableProperty]
        private ObservableCollection<MenuItemViewModel> filteredMenuItems = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private MenuItem.MenuItemCategory? selectedCategory = null;

        public OrderDialogViewModel(DataLoaderService dataLoaderService, int tableId, int employeeId, Window dialogWindow)
        {
            _dataLoaderService = dataLoaderService;
            _tableId = tableId;
            _employeeId = employeeId;
            _dialogWindow = dialogWindow;

            LoadMenuItems();
        }

        public string TableInfo => $"Bord: {_tableId}";
        
        public decimal TotalAmount => MenuItems.Sum(m => m.TotalPrice);
        public string TotalAmountText => $"Total: {TotalAmount:F2} kr";
        public bool HasItems => MenuItems.Any(m => m.HasQuantity);

        private void LoadMenuItems()
        {
            var allMenuItems = _dataLoaderService._orderController.GetAllMenuItems();
            
            MenuItems.Clear();
            foreach (var menuItem in allMenuItems.OrderBy(m => m.Category).ThenBy(m => m.Name))
            {
                MenuItems.Add(new MenuItemViewModel(menuItem));
            }

            FilterMenuItems();
        }

        partial void OnSearchTextChanged(string value)
        {
            FilterMenuItems();
        }

        partial void OnSelectedCategoryChanged(MenuItem.MenuItemCategory? value)
        {
            FilterMenuItems();
        }

        private void FilterMenuItems()
        {
            var filtered = MenuItems.AsEnumerable();

            if (SelectedCategory.HasValue)
            {
                filtered = filtered.Where(m => m.Category == SelectedCategory.Value);
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(m => 
                    m.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            FilteredMenuItems.Clear();
            foreach (var item in filtered)
            {
                FilteredMenuItems.Add(item);
            }
        }

        [RelayCommand]
        private void IncrementQuantity(MenuItemViewModel menuItemVm)
        {
            menuItemVm.IncrementQuantity();
            UpdateTotals();
        }

        [RelayCommand]
        private void DecrementQuantity(MenuItemViewModel menuItemVm)
        {
            menuItemVm.DecrementQuantity();
            UpdateTotals();
        }

        [RelayCommand]
        private void FilterByCategory(string category)
        {
            if (string.IsNullOrEmpty(category) || category == "Alla")
            {
                SelectedCategory = null;
            }
            else if (Enum.TryParse<MenuItem.MenuItemCategory>(category, out var cat))
            {
                SelectedCategory = cat;
            }
        }

        [RelayCommand]
        private void ClearFilter()
        {
            SelectedCategory = null;
            SearchText = string.Empty;
        }

        [RelayCommand]
        private void SaveOrder()
        {
            var itemsToAdd = MenuItems.Where(m => m.Quantity > 0).ToList();
            
            if (!itemsToAdd.Any())
            {
                MessageBox.Show("Välj minst en artikel att lägga till.", "Ingen artikel vald", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var order = _dataLoaderService._orderController.GetOrCreateActiveOrder(_tableId, _employeeId);

                foreach (var item in itemsToAdd)
                {
                    _dataLoaderService._orderController.AddOrderItem(order.OrderId, item.MenuItemId, item.Quantity);
                }

                MessageBox.Show($"Order sparad! Totalt: {TotalAmount:F2} kr", "Order sparad", 
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _dialogWindow.DialogResult = true;
                _dialogWindow.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fel vid sparande av order: {ex.Message}", "Fel", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _dialogWindow.DialogResult = false;
            _dialogWindow.Close();
        }

        private void UpdateTotals()
        {
            OnPropertyChanged(nameof(TotalAmount));
            OnPropertyChanged(nameof(TotalAmountText));
            OnPropertyChanged(nameof(HasItems));
        }
    }
}
