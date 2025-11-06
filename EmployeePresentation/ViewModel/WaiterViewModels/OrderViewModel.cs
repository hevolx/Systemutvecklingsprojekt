using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för orderdialog där man kan lägga till menuitems till en order
    /// Hanterar både vanliga bokningar (med bord) och Takeaway-bokningar (utan bord)
    /// </summary>
    public partial class OrderViewModel : NavigationViewModel
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly IMessageService _messageService;
        private readonly INavigationService _navigationService;
        private readonly IKitchenOrderPDFService _kitchenOrderPDFService;

        [ObservableProperty]
        private ObservableCollection<OrderMenuItemViewModel> menuItems = new();

        [ObservableProperty]
        private ObservableCollection<OrderMenuItemViewModel> filteredMenuItems = new();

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

        [ObservableProperty]
        private Booking booking;

        public bool DialogResult { get; private set; } = false;

        public OrderViewModel(
            INavigationService navigationService,
            IDataLoaderService dataLoaderService,
            IMessageService messageService,
            IKitchenOrderPDFService kitchenOrderPDFService,
            Booking booking)
            : base(navigationService)
        {
            _navigationService = navigationService;
            _dataLoaderService = dataLoaderService;
            _messageService = messageService;
            _kitchenOrderPDFService = kitchenOrderPDFService;
            Booking = booking;
            Booking.Table = booking.Table;
            Booking.RestaurantId = booking.RestaurantId;
            Booking.EmployeeId = booking.EmployeeId;

            LoadMenuItems();
        }

        public string TableInfo => Booking.Type == Booking.BookingType.Takeaway
            ? "Takeaway"
            : $"Bord {Booking.Table?.TableNumber ?? 0}";

        private void LoadMenuItems()
        {
            // Hämta menyn för denna restaurang (både lokala och redan kopplade grundmenyobjekt)
            var restaurantMenuItems = _dataLoaderService.GetMenuForRestaurant(Booking.RestaurantId);
        
            MenuItems.Clear();
        
            // Först, lägg till alla restaurang-specifika menyobjekt som redan är kopplade
            foreach (var restaurantMenuItem in restaurantMenuItems.OrderBy(m => m.MenuItem.Category).ThenBy(m => m.MenuItem.Name))
            {
                // Om menyobjektet är tillgängligt för denna restaurang
                if (restaurantMenuItem.IsAvailable)
                {
                    var menuItemVm = new OrderMenuItemViewModel(restaurantMenuItem.MenuItem);
        
                    // Prenumerera på QuantityChanged event
                    menuItemVm.QuantityChanged += (sender, args) => UpdateTotals();
      
                    MenuItems.Add(menuItemVm);
                }
            }

            // Sedan, lägg till grundmenyobjekt som inte är restaurant-specifika
            // och som inte redan är kopplade till denna restaurang
            var allGlobalMenuItems = _dataLoaderService.GetMenuItems();
            var globalNonSpecificItems = allGlobalMenuItems.Where(m => !m.IsRestaurantSpecific);

            foreach (var menuItem in globalNonSpecificItems.OrderBy(m => m.Category).ThenBy(m => m.Name))
            {
                // Kontrollera om detta globala objekt redan finns för denna restaurang
                var alreadyExists = restaurantMenuItems.Any(rmi => rmi.MenuItemId == menuItem.MenuItemId);

                if (!alreadyExists)
                {
                    // Lägg till grundmenyobjektet om det inte redan finns
                    var menuItemVm = new OrderMenuItemViewModel(menuItem);

                    // Prenumerera på QuantityChanged event
                    menuItemVm.QuantityChanged += (sender, args) => UpdateTotals();

                    MenuItems.Add(menuItemVm);
                }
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
        private void IncrementQuantity(OrderMenuItemViewModel menuItemVm)
        {
            menuItemVm.IncrementQuantity();
        }

        [RelayCommand]
        private void DecrementQuantity(OrderMenuItemViewModel menuItemVm)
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
                _messageService.ShowWarningMessage("Välj minst en artikel att lägga till.", "Ingen artikel vald");
                return;
            }

            try
            {
                // Skapa eller hämta order med bookingId
                // För Takeaway: Booking.Table är null, så skicka null som tableId
                Booking.TableId = Booking.Type == Booking.BookingType.Takeaway ? null : Booking.Table?.TableId;

                var order = _dataLoaderService.GetOrCreateActiveOrder(Booking);

                foreach (var item in itemsToAdd)
                {
                    _dataLoaderService.AddOrderItem(order.OrderId, item.MenuItemId, item.Quantity);
                }

                // Hämta uppdaterad order med alla OrderItems (viktigt för PDF)
                var updatedOrder = _dataLoaderService.GetOrderById(order.OrderId);

                if (updatedOrder == null)
                {
                    _messageService.ShowErrorMessage("Kunde inte hämta order från databasen.");
                    return;
                }

                // Generera och spara PDF-bong
                try
                {
                    var pdfPath = _kitchenOrderPDFService.SaveKitchenOrderPDF(updatedOrder, Booking);

                    // Öppna PDF automatiskt
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = pdfPath,
                        UseShellExecute = true
                    });

                    _messageService.ShowSuccessMessage($"Bong skickad till köket och sparad!\n{pdfPath}");
                }
                catch (Exception pdfEx)
                {
                    // Om PDF-generering misslyckas, visa varning men fortsätt
                    _messageService.ShowWarningMessage($"Beställning sparad men PDF kunde inte skapas: {pdfEx.Message}", "Varning");
                }

                // Notifiera prenumeranter om att bokningen har uppdaterats (nya order-items)
                var bookingService = App.ServiceProvider.GetRequiredService<IBookingService>();
                bookingService.NotifyBookingUpdated(Booking);

                Cancel();
            }
            catch (Exception ex)
            {
                _messageService.ShowErrorMessage($"Fel vid sparande av order: {ex.Message}");
            }
        }


        [RelayCommand]
        private void Cancel()
        {
            _navigationService.CloseCurrentWindow();
        }

        private void UpdateTotals()
        {
            TotalAmount = MenuItems.Sum(m => m.TotalPrice);
            TotalAmountText = $"Total: {TotalAmount:F2} kr";
            HasItems = MenuItems.Any(m => m.HasQuantity);
        }
    }
}
