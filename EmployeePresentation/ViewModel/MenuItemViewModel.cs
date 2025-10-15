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
        public ObservableCollection<MenuItem> MenuItems { get; set; } = new();

        [ObservableProperty]
        private MenuItem? selectedItem;

        public ObservableCollection<MenuItem.MenuItemCategory> Categories { get; }

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _price = string.Empty;

        [ObservableProperty]
        public string _VAT = string.Empty;

        [ObservableProperty]
        private MenuItem.MenuItemCategory _selectedCategory;

        [ObservableProperty]
        private string addOrUpdateButtonText = "Lägg till";

        public MenuItemViewModel()
        {
            _dataLoaderService = new DataLoaderService();
            _messageService = new MessageService();

            // Ladda alla enum-värden till Categories
            Categories = new ObservableCollection<MenuItem.MenuItemCategory>(Enum.GetValues<MenuItem.MenuItemCategory>()
            );

            LoadMenuItems();
        }

        private void LoadMenuItems()
        {
            MenuItems.Clear();
            foreach (var item in _dataLoaderService.GetMenuItems())
            {
                MenuItems.Add(item);
            }
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        [RelayCommand]
        private void AddOrUpdate()
        {
            if (!TryParseDecimal(Price, out decimal price) || !TryParseDecimal(VAT, out decimal vat))
            {
                _messageService.ShowErrorMessage("Felaktigt nummerformat! Använd t.ex. 129, 50 eller 129.50");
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
                _messageService.ShowSuccessMessage("Ny rätt tillagd!");
            }
            else
            {
                SelectedItem.Name = Name;
                SelectedItem.Price = price;
                SelectedItem.VAT = vat;
                SelectedItem.Category = SelectedCategory;

                _dataLoaderService.UpdateMenuItem(SelectedItem);
                _messageService.ShowSuccessMessage("Rätt uppdaterad!");
                AddOrUpdateButtonText = "Lägg till";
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

            Name = SelectedItem.Name;
            Price = SelectedItem.Price.ToString(CultureInfo.CurrentCulture);
            VAT = SelectedItem.VAT.ToString(CultureInfo.CurrentCulture);
            SelectedCategory = SelectedItem.Category;

            AddOrUpdateButtonText = "Spara ändring";
        }

        private void ClearFields()
        {
            Name = string.Empty;
            Price = string.Empty;
            VAT = string.Empty;
            SelectedCategory = Categories.FirstOrDefault();
        }
    }
}
