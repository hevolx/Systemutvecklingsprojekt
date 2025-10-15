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
    public class MenuItemViewModel : INotifyPropertyChanged
    {
        private readonly DataLoaderService _dataLoaderService = new();

        public ObservableCollection<MenuItem> MenuItems { get; set; } = new();

        private MenuItem? _selectedItem;
        public MenuItem? SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); }
        }

        public ObservableCollection<MenuItem.MenuItemCategory> Categories { get; } =
            new(Enum.GetValues(typeof(MenuItem.MenuItemCategory)).Cast<MenuItem.MenuItemCategory>());

        private string _name = string.Empty;
        public string Name { get => _name; set { _name = value; OnPropertyChanged(nameof(Name)); } }

        private string _price = string.Empty;
        public string Price { get => _price; set { _price = value; OnPropertyChanged(nameof(Price)); } }

        private string _vat = string.Empty;
        public string VAT { get => _vat; set { _vat = value; OnPropertyChanged(nameof(VAT)); } }

        private MenuItem.MenuItemCategory _selectedCategory;
        public MenuItem.MenuItemCategory SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(nameof(SelectedCategory)); }
        }

        private string _addOrUpdateButtonText = "Lägg till";
        public string AddOrUpdateButtonText
        {
            get => _addOrUpdateButtonText;
            set { _addOrUpdateButtonText = value; OnPropertyChanged(nameof(AddOrUpdateButtonText)); }
        }

        // KOMMANDON
        public ICommand AddOrUpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }

        public MenuItemViewModel()
        {
            AddOrUpdateCommand = new RelayCommand(_ => AddOrUpdate());
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedItem != null);
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedItem != null);

            LoadMenuItems();
        }

        private void LoadMenuItems()
        {
            MenuItems.Clear();
            foreach (var item in _dataLoaderService.GetMenuItems())
                MenuItems.Add(item);
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void AddOrUpdate()
        {
            if (!TryParseDecimal(Price, out var price) || !TryParseDecimal(VAT, out var vat))
            {
                MessageBox.Show("Felaktigt nummerformat! Använd t.ex. 129,50 eller 129.50");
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
                MessageBox.Show("Ny rätt tillagd!");
            }
            else
            {
                SelectedItem.Name = Name;
                SelectedItem.Price = price;
                SelectedItem.VAT = vat;
                SelectedItem.Category = SelectedCategory;

                _dataLoaderService.UpdateMenuItem(SelectedItem);
                MessageBox.Show("Rätt uppdaterad!");
                AddOrUpdateButtonText = "Lägg till";
                SelectedItem = null;
            }

            ClearFields();
            LoadMenuItems();
        }

        private void Delete()
        {
            if (SelectedItem == null) return;
            _dataLoaderService.DeleteMenuItem(SelectedItem);
            MenuItems.Remove(SelectedItem);
            MessageBox.Show("Rätt borttagen!");
            ClearFields();
        }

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
            SelectedCategory = Categories.First();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // Enkel ICommand-implementation
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);
    }
}
