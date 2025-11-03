using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace EmployeePresentation.ViewModel.AdminViewModels
{
    public partial class RestaurantMenuItemViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Restaurant> Restaurants { get; set; } = new();
        public ObservableCollection<RestaurantMenuItem> AllMenuItems { get; set; } = new();
        public ObservableCollection<MenuItem.MenuItemCategory> Categories { get; set; }

        [ObservableProperty]
        private Restaurant? selectedRestaurant;

        [ObservableProperty]
        private RestaurantMenuItem? selectedItem;

        [ObservableProperty]
        private string? localDescription;

        [ObservableProperty]
        private bool isAvailable = true;

        [ObservableProperty]
        private string newLocalItemName = string.Empty;

        [ObservableProperty]
        private string newLocalItemPrice = string.Empty;

        [ObservableProperty]
        private string newLocalItemVAT = string.Empty;

        [ObservableProperty]
        private MenuItem.MenuItemCategory selectedCategory;

        [ObservableProperty]
        private string? editItemName;

        [ObservableProperty]
        private string? editItemPrice;

        [ObservableProperty]
        private string? editItemVAT;

        [ObservableProperty]
        private MenuItem.MenuItemCategory? editItemCategory;

        public ObservableCollection<Region> Regions { get; set; } = new();

        [ObservableProperty]
        private Region? selectedRegion;
       

        public RestaurantMenuItemViewModel(
            INavigationService navigationService,
            IDataLoaderService dataLoaderService,
            IMessageService messageService)
            : base(navigationService)
        {
            _navigationService = navigationService;
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;

            Categories = new ObservableCollection<MenuItem.MenuItemCategory>(
                Enum.GetValues<MenuItem.MenuItemCategory>()
            );

            Regions = new ObservableCollection<Region>(_dataLoaderService.GetAllRegions());
            LoadRestaurants();
            // Förvälja första restaurangen när systemet startas
            SelectedRestaurant = Restaurants.FirstOrDefault();
        }

        public RestaurantMenuItemViewModel(
            INavigationService navigationService,
            IDataLoaderService dataLoaderService,
            IMessageService messageService,
            Admin? admin)
            : this(navigationService, dataLoaderService, messageService)
        {
            if (admin?.RestaurantId > 0)
            {
                var adminRestaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == admin.RestaurantId);
                if (adminRestaurant != null)
                {
                    SelectedRestaurant = adminRestaurant;
                }
            }
        }

        public RestaurantMenuItemViewModel(
            INavigationService navigationService,
            IDataLoaderService dataLoaderService,
            IMessageService messageService,
            Restaurant adminRestaurant)
            : this(navigationService, dataLoaderService, messageService)
        {
            // Pre-select the restaurant for the admin view
            SelectedRestaurant = adminRestaurant;
            LoadRestaurantMenu(adminRestaurant.RestaurantId);
        }

        partial void OnSelectedRestaurantChanged(Restaurant? value)
        {
            if (value != null)
            {
                LoadRestaurantMenu(value.RestaurantId);
                SelectedRegion = Regions.FirstOrDefault(reg => reg.RegionId == value.RegionId);
            }
        }

        partial void OnSelectedItemChanged(RestaurantMenuItem? value)
        {
            ItemSelected();
        }

        partial void OnSelectedRegionChanged(Region? value)
        {
            LoadRestaurants(value?.RegionId);
            SelectedRestaurant = Restaurants.FirstOrDefault();
        }

        #region Load Methods

        private void LoadRestaurants(int? regionId = null)
        {
            Restaurants.Clear();
            try
            {
                var restaurants = _dataLoaderService.GetRestaurantsWithinRegion(regionId);
                foreach (var restaurant in restaurants)
                {
                    Restaurants.Add(restaurant);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid hämtning av restauranger: {ex.Message}");
            }
        }

        private void LoadRestaurantMenu(int restaurantId)
        {
            AllMenuItems.Clear();
            ClearFields();
            try
            {
                // Ladda restaurang-specifika/lokala menyobjekt för denna restaurang
                var restaurantMenuItems = _dataLoaderService.GetMenuForRestaurant(restaurantId);
                foreach (var item in restaurantMenuItems)
                {
                    AllMenuItems.Add(item);
                }

                // Ladda även grundmenyn (globala menyobjekt som inte är restaurang-specifika)
                // och skapa RestaurantMenuItem-objekt för dem så de kan visas tillsammans
                var allGlobalMenuItems = _dataLoaderService.GetMenuItems();
                var globalNonSpecificItems = allGlobalMenuItems.Where(m => !m.IsRestaurantSpecific);

                foreach (var menuItem in globalNonSpecificItems)
                {
                    // Kontrollera om detta globala objekt redan finns för denna restaurang
                    var alreadyExists = restaurantMenuItems.Any(rmi => rmi.MenuItemId == menuItem.MenuItemId);

                    if (!alreadyExists)
                    {
                        // Skapa ett virtuellt RestaurantMenuItem-objekt för grundmenyn
                        // Detta är inte sparat i databasen än, bara för visning
                        var restaurantMenuItem = new RestaurantMenuItem
                        {
                            RestaurantId = restaurantId,
                            MenuItemId = menuItem.MenuItemId,
                            MenuItem = menuItem,
                            IsAvailable = true, // Grundmenyn är alltid tillgänglig som standard
                            LocalDescription = null
                        };
                        AllMenuItems.Add(restaurantMenuItem);
                    }
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid hämtning av meny: {ex.Message}");
            }
        }

        #endregion

        #region Helper Methods

        private void ClearFields()
        {
            LocalDescription = null;
            IsAvailable = true;
            NewLocalItemName = string.Empty;
            NewLocalItemPrice = string.Empty;
            NewLocalItemVAT = string.Empty;
            SelectedCategory = Categories.FirstOrDefault();
            SelectedItem = null;
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private bool ValidateLocalItemInput()
        {
            if (string.IsNullOrWhiteSpace(NewLocalItemName))
            {
                _messageService.ShowErrorMessage("Rätte namn måste anges!");
                return false;
            }

            if (!TryParseDecimal(NewLocalItemPrice ?? "0", out decimal price) || price <= 0)
            {
                _messageService.ShowErrorMessage("Giltigt pris måste anges!");
                return false;
            }

            if (!TryParseDecimal(NewLocalItemVAT ?? "0", out decimal vat) || vat < 0)
            {
                _messageService.ShowErrorMessage("Giltig moms måste anges!");
                return false;
            }

            return true;
        }

        private bool ValidateEditInput()
        {
            if (string.IsNullOrWhiteSpace(EditItemName))
            {
                _messageService.ShowErrorMessage("Rätte namn måste anges!");
                return false;
            }

            if (!TryParseDecimal(EditItemPrice ?? "0", out decimal price) || price <= 0)
            {
                _messageService.ShowErrorMessage("Giltigt pris måste anges!");
                return false;
            }

            if (!TryParseDecimal(EditItemVAT ?? "0", out decimal vat) || vat < 0)
            {
                _messageService.ShowErrorMessage("Giltig moms måste anges!");
                return false;
            }

            return true;
        }

        private void ClearEditFields()
        {
            EditItemName = null;
            EditItemPrice = null;
            EditItemVAT = null;
            EditItemCategory = null;
            LocalDescription = null;
            IsAvailable = true;
        }

        #endregion

        #region Commands

        [RelayCommand]
        private void CreateLocalMenuItem()
        {
            if (SelectedRestaurant == null)
            {
                _messageService.ShowErrorMessage("Välj en restaurang först!");
                return;
            }

            // Använd EditItem-fälten för att skapa
            if (!ValidateEditInput())
            {
                return;
            }

            try
            {
                var newMenuItem = new MenuItem
                {
                    Name = EditItemName!,
                    Price = decimal.Parse(EditItemPrice!, CultureInfo.CurrentCulture),
                    VAT = decimal.Parse(EditItemVAT!, CultureInfo.CurrentCulture),
                    Category = EditItemCategory ?? MenuItem.MenuItemCategory.Middag,
                    IsRestaurantSpecific = true
                };

                _dataLoaderService.AddLocalMenuItem(newMenuItem);

                var restaurantMenuItem = new RestaurantMenuItem
                {
                    RestaurantId = SelectedRestaurant.RestaurantId,
                    MenuItemId = newMenuItem.MenuItemId,
                    IsAvailable = IsAvailable,
                    LocalDescription = LocalDescription
                };

                _dataLoaderService.AddRestaurantMenuItem(restaurantMenuItem);

                LoadRestaurantMenu(SelectedRestaurant.RestaurantId);

                _messageService.ShowSuccessMessage("Lokal rätt skapad!");
                ClearEditFields();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid skapande av lokal rätt: {ex.Message}");
            }
        }

        [RelayCommand]
        private void SaveLocalModifications()
        {
            if (SelectedItem == null)
            {
                _messageService.ShowErrorMessage("Välj en rätt att redigera!");
                return;
            }

            try
            {
                // Uppdatera RestaurantMenuItem-specifika fält
                SelectedItem.LocalDescription = string.IsNullOrWhiteSpace(LocalDescription) ? null : LocalDescription;
                SelectedItem.IsAvailable = IsAvailable;

                // Uppdatera MenuItem-fält endast om det är en lokal rätt
                if (SelectedItem.MenuItem.IsRestaurantSpecific)
                {
                    if (!string.IsNullOrWhiteSpace(EditItemName))
                    {
                        SelectedItem.MenuItem.Name = EditItemName;
                    }

                    if (!string.IsNullOrWhiteSpace(EditItemPrice) &&
                        TryParseDecimal(EditItemPrice, out decimal price) &&
                        price > 0)
                    {
                        SelectedItem.MenuItem.Price = price;
                    }
                    else
                    {
                        _messageService.ShowErrorMessage("Giltigt pris måste anges!");
                        return;
                    }

                    if (!string.IsNullOrWhiteSpace(EditItemVAT) &&
                        TryParseDecimal(EditItemVAT, out decimal vat) &&
                        vat >= 0)
                    {
                        SelectedItem.MenuItem.VAT = vat;
                    }
                    else
                    {
                        _messageService.ShowErrorMessage("Giltig moms måste anges!");
                        return;
                    }

                    if (EditItemCategory.HasValue)
                    {
                        SelectedItem.MenuItem.Category = EditItemCategory.Value;
                    }

                    _dataLoaderService.UpdateMenuItem(SelectedItem.MenuItem);
                }

                // Kontrollera om RestaurantMenuItem redan existerar i databasen
                bool restaurantMenuItemExists = SelectedItem.RestaurantMenuItemId > 0;

                if (restaurantMenuItemExists)
                {
                    // Om den redan existerar, uppdatera den
                    _dataLoaderService.UpdateRestaurantMenuItem(SelectedItem);
                }
                else
                {
                    // Om det är ett nytt objekt (från grundmenyn), spara det först
                    _dataLoaderService.AddRestaurantMenuItem(SelectedItem);
                }

                // Uppdatera DataGrid genom att ladda om menyn
                LoadRestaurantMenu(SelectedRestaurant.RestaurantId);

                _messageService.ShowSuccessMessage("Ändringar sparade!");
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid sparande: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ResetToStandard()
        {
            if (SelectedItem == null)
            {
                _messageService.ShowErrorMessage("Välj en rätt att återställa!");
                return;
            }

            try
            {
                SelectedItem.LocalDescription = null;

                _dataLoaderService.UpdateRestaurantMenuItem(SelectedItem);

                // Uppdatera DataGrid genom att ladda om menyn
                LoadRestaurantMenu(SelectedRestaurant.RestaurantId);

                LocalDescription = null;

                _messageService.ShowSuccessMessage("Återställt till standard!");
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid återställning: {ex.Message}");
            }
        }

        [RelayCommand]
        private void DeleteSelected()
        {
            if (SelectedItem == null)
            {
                _messageService.ShowErrorMessage("Välj en rätt att radera!");
                return;
            }

            try
            {
                if (SelectedItem.MenuItem.IsRestaurantSpecific)
                {
                    // Det är en lokal rätt - ta bort både MenuItem och RestaurantMenuItem
                    _dataLoaderService.DeleteLocalMenuItem(SelectedItem.MenuItem);
                }
                else
                {
                    // Det är ett grundmenyobjekt - ta bara bort RestaurantMenuItem-kopplingen
                    // så att det inte längre är tillgängligt för denna restaurang
                    if (SelectedItem.RestaurantMenuItemId > 0)
                    {
                        _dataLoaderService.DeleteRestaurantMenuItem(SelectedItem);
                    }
                }

                AllMenuItems.Remove(SelectedItem);
                ClearFields();

                _messageService.ShowSuccessMessage("Rätt borttagen!");

                if (SelectedRestaurant != null)
                {
                    LoadRestaurantMenu(SelectedRestaurant.RestaurantId);
                }
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid borttagning: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ItemSelected()
        {
            if (SelectedItem != null)
            {
                LocalDescription = SelectedItem.LocalDescription;
                IsAvailable = SelectedItem.IsAvailable;

                // Fyll i alla MenuItem-egenskaper
                EditItemName = SelectedItem.MenuItem.Name;
                EditItemPrice = SelectedItem.MenuItem.Price.ToString(CultureInfo.CurrentCulture);
                EditItemVAT = SelectedItem.MenuItem.VAT.ToString(CultureInfo.CurrentCulture);
                EditItemCategory = SelectedItem.MenuItem.Category;
            }
            else
            {
                // Rensa fält om inget item är valt (likt exemplet)
                LocalDescription = null;
                IsAvailable = true;
                EditItemName = null;
                EditItemPrice = null;
                EditItemVAT = null;
                EditItemCategory = null;
            }
        }

        #endregion
    }
}
