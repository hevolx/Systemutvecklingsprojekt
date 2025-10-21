using EmployeePresentation.Services;
using Entities.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePresentation.ViewModel.AdminViewModels
{
    public class RestaurantMenuItemViewModel : INotifyPropertyChanged
    {
        private readonly DataLoaderService _dataLoaderService;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<RestaurantMenuItem> RestaurantMenuItems { get; set; }

        private RestaurantMenuItem? _selectedItem;
        public RestaurantMenuItem? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                PropertyChanged?.Invoke(this, new(nameof(SelectedItem)));
            }
        }

        // Fält för inmatning
        public string? LocalDescription { get; set; }
        public decimal? LocalPrice { get; set; }
        public bool IsAvailable { get; set; } = true;

        // Just nu hårdkodar vi restaurantId tills du kopplar ihop med restauranger
        private int _currentRestaurantId = 1;

        public RestaurantMenuItemViewModel()
        {
            _dataLoaderService = new DataLoaderService();
            var items = _dataLoaderService.GetMenuForRestaurant(_currentRestaurantId);
            RestaurantMenuItems = new ObservableCollection<RestaurantMenuItem>(items);
        }

        // Lägger till ny eller uppdaterar befintlig rätt
        public void SaveItem()
        {
            if (SelectedItem == null)
            {
                var newItem = new RestaurantMenuItem
                {
                    RestaurantId = _currentRestaurantId,
                    LocalDescription = LocalDescription,
                    LocalPrice = LocalPrice,
                    IsAvailable = IsAvailable
                };

                _dataLoaderService.AddRestaurantMenuItem(newItem);
                RestaurantMenuItems.Add(newItem);
            }
            else
            {
                SelectedItem.LocalDescription = LocalDescription;
                SelectedItem.LocalPrice = LocalPrice;
                SelectedItem.IsAvailable = IsAvailable;

                _dataLoaderService.UpdateRestaurantMenuItem(SelectedItem);
            }

            ClearFields();
        }

        public void DeleteSelected()
        {
            if (SelectedItem != null)
            {
                _dataLoaderService.DeleteRestaurantMenuItem(SelectedItem);
                RestaurantMenuItems.Remove(SelectedItem);
                SelectedItem = null;
            }
        }

        public void ClearFields()
        {
            LocalDescription = null;
            LocalPrice = null;
            IsAvailable = true;
            SelectedItem = null;
            PropertyChanged?.Invoke(this, new(nameof(LocalDescription)));
            PropertyChanged?.Invoke(this, new(nameof(LocalPrice)));
            PropertyChanged?.Invoke(this, new(nameof(IsAvailable)));
        }
    }
}
