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
    public class RestaurantMenuItemViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;

        // Potentiellt ta bort och flytta till en helper klass likt "BookingService"
        public event PropertyChangedEventHandler? PropertyChanged;

        [ObservableProperty]
        private ObservableCollection<RestaurantMenuItem> restaurantMenuItems = new();

        [ObservableProperty]
        private RestaurantMenuItem? selectedItem;

        // Fält för inmatning
        [ObservableProperty]
        private string? localDescription;

        [ObservableProperty]
        private decimal? localPrice;

        [ObservableProperty]
        private bool isAvailable;

        // Istället för att hårdkoda, kanske göra en combobox där en användare kan välja restaurang
        [ObservableProperty]
        private int currentRestaurantId;

        public RestaurantMenuItemViewModel()
        {
            _dataLoaderService = new DataLoaderService();
            var items = _dataLoaderService.GetMenuForRestaurant(CurrentRestaurantId);
        }

        // Lägger till ny eller uppdaterar befintlig rätt
        public void SaveItem()
        {
            if (SelectedItem == null)
            {
                var newItem = new RestaurantMenuItem
                {
                    RestaurantId = CurrentRestaurantId,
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
