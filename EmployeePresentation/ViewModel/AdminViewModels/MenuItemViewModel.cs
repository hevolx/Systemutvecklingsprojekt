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

namespace EmployeePresentation.ViewModel.AdminViewModels
{
    /// <summary>
    /// ViewModel för admin-hantering av menyobjekt (CRUD operationer)
    /// Separerad från OrderMenuItemViewModel för att följa Single Responsibility Principle
    /// </summary>
    public partial class MenuItemViewModel : NavigationViewModel
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        public ObservableCollection<MenuItem> MenuItems { get; set; } = new();

        [ObservableProperty]
        private MenuItem? selectedItem;

        public ObservableCollection<MenuItem.MenuItemCategory> Categories { get; }
        
        [ObservableProperty]
        private string _inputName = string.Empty;

        [ObservableProperty]
        private string _inputPrice = string.Empty;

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
            
            LoadMenuItems();
        }
        
        #region "Methods"
        private void LoadMenuItems()
        {
            MenuItems.Clear();
            foreach (var item in _dataLoaderService.GetMenuItems()
            .Where(m => !m.IsRestaurantSpecific))
            {
                MenuItems.Add(item);
            }
        }
        
        private void ClearFields()
        {
            InputName = string.Empty;
            InputPrice = string.Empty;
            VAT = string.Empty;
            SelectedCategory = Categories.FirstOrDefault();
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }
        #endregion

        #region "Commands"
        [RelayCommand]
        private void AddOrUpdate()
        {
            if (!TryParseDecimal(InputPrice, out decimal price) || !TryParseDecimal(VAT, out decimal vat))
            {
                _messageService.ShowErrorMessage("Felaktigt nummerformat! Använd t.ex. 129, 50 eller 129.50");
                return;
            }

            if (SelectedItem == null)
            {
                var newItem = new MenuItem
                {
                    Name = InputName,
                    Price = price,
                    VAT = vat,
                    Category = SelectedCategory
                };

                _dataLoaderService.AddMenuItem(newItem);
                MenuItems.Add(newItem);
                _messageService.ShowSuccessMessage("Ny rätt tillagd!");
            }
            else
            {
                SelectedItem.Name = InputName;
                SelectedItem.Price = price;
                SelectedItem.VAT = vat;
                SelectedItem.Category = SelectedCategory;

                _dataLoaderService.UpdateMenuItem(SelectedItem);
                _messageService.ShowSuccessMessage("Rätt uppdaterad!");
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
            _messageService.ShowSuccessMessage("Rätt borttagen!");
            ClearFields();
        }

        [RelayCommand]
        private void Edit()
        {
            if (SelectedItem == null) return;

            InputName = SelectedItem.Name;
            InputPrice = SelectedItem.Price.ToString(CultureInfo.CurrentCulture);
            VAT = SelectedItem.VAT.ToString(CultureInfo.CurrentCulture);
            SelectedCategory = SelectedItem.Category;

            AddOrUpdateButtonText = "Spara ändring";
        }
        #endregion
    }
}
