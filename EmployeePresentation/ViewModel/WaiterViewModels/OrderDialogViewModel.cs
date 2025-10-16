using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.ViewModel.AdminViewModels;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för orderdialog där man kan lägga till menuitems till en order
    /// Hanterar både vanliga bokningar (med bord) och Takeaway-bokningar (utan bord)
    /// </summary>
    public partial class OrderDialogViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly int? _tableId; // Nullable för Takeaway (inget bord)
        private readonly int _employeeId;
        private readonly int? _bookingId;
        private readonly Window _dialogWindow;

        [ObservableProperty]
        private ObservableCollection<MenuItemViewModel> menuItems = new();

        [ObservableProperty]
        private ObservableCollection<MenuItemViewModel> filteredMenuItems = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private MenuItem.MenuItemCategory? selectedCategory = null;

        [ObservableProperty]
        private decimal totalAmount = 0;

        [ObservableProperty]
        private string totalAmountText = "Total: 0,00 kr";

        [ObservableProperty]
        private bool hasItems = false;

        public OrderDialogViewModel(DataLoaderService dataLoaderService, int? tableId, int employeeId, int? bookingId, Window dialogWindow)
        {
            _dataLoaderService = dataLoaderService;
            _tableId = tableId;
            _employeeId = employeeId;
            _bookingId = bookingId;
            _dialogWindow = dialogWindow;

            LoadMenuItems();
        }

        public string TableInfo => _tableId.HasValue && _tableId.Value > 0 
            ? $"Bord: {_tableId.Value}" 
            : "Takeaway"; // Visa "Takeaway" istället för bordnummer

        private void LoadMenuItems()
        {
            var allMenuItems = _dataLoaderService._orderController.GetAllMenuItems();
            
            MenuItems.Clear();
            foreach (var menuItem in allMenuItems.OrderBy(m => m.Category).ThenBy(m => m.Name))
            {
                var menuItemVm = new MenuItemViewModel(menuItem);
                
                // Prenumerera på QuantityChanged event
                menuItemVm.QuantityChanged += (sender, args) => UpdateTotals();
                
                MenuItems.Add(menuItemVm);
            }

            FilterMenuItems();
            UpdateTotals();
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
        }

        [RelayCommand]
        private void DecrementQuantity(MenuItemViewModel menuItemVm)
        {
            menuItemVm.DecrementQuantity();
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
                // Skapa eller hämta order med bookingId
                var order = _dataLoaderService._orderController.GetOrCreateActiveOrder(_tableId, _employeeId, _bookingId);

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
            TotalAmount = MenuItems.Sum(m => m.TotalPrice);
            TotalAmountText = $"Total: {TotalAmount:F2} kr";
            HasItems = MenuItems.Any(m => m.HasQuantity);
        }
    }
}
