using System.Collections.ObjectModel;
using Entities.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.View;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för servitörens arbetsyta - koordinerar bordskarta, bordslista och betalning
    /// </summary>
    public partial class WaiterWorkspaceViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private readonly TableMapViewModel _tableMapViewModel;
        private int _currentRestaurantId;

        [ObservableProperty]
        private TableViewModel? selectedTable;

        [ObservableProperty]
        private string selectedTableInfo = "Inget bord valt";

        [ObservableProperty]
        private bool hasNoOrders = true;

        [ObservableProperty]
        private decimal totalAmount = 0;

        [ObservableProperty]
        private bool canPay = false;

        [ObservableProperty]
        private ObservableCollection<OrderItemViewModel> orderItems = new();

        // Ändrad till TableViewModel collection
        public ObservableCollection<TableViewModel> AllTables { get; } = new();

        public WaiterWorkspaceViewModel(DataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
            _tableMapViewModel = new TableMapViewModel(dataLoaderService);
        }

        /// <summary>
        /// Laddar bord för en specifik restaurang
        /// </summary>
        public void LoadRestaurant(int restaurantId)
        {
            _currentRestaurantId = restaurantId;
            
            // Delegera till TableMapViewModel
            _tableMapViewModel.LoadTablesForRestaurant(restaurantId);
            
            // Wrappa Tables i TableViewModel
            AllTables.Clear();
            foreach (var table in _tableMapViewModel.Tables)
            {
                AllTables.Add(new TableViewModel(table));
            }
        }

        /// <summary>
        /// Command för att välja ett bord från kartan eller listan
        /// </summary>
        [RelayCommand]
        private void SelectTable(object? parameter)
        {
            TableViewModel? tableViewModel = parameter as TableViewModel;
            
            if (tableViewModel == null)
            {
                // Om parametern är en Table, hitta motsvarande TableViewModel
                if (parameter is Table table)
                {
                    tableViewModel = AllTables.FirstOrDefault(tv => tv.TableId == table.TableId);
                }
            }

            if (tableViewModel == null)
                return;

            SelectedTable = tableViewModel;
            UpdateSelectedTableInfo();
            LoadOrdersForSelectedTable();
        }

        /// <summary>
        /// Uppdaterar informationen om det valda bordet
        /// </summary>
        private void UpdateSelectedTableInfo()
        {
            if (SelectedTable == null)
            {
                SelectedTableInfo = "Inget bord valt";
                HasNoOrders = true;
                CanPay = false;
                return;
            }

            SelectedTableInfo = $"{SelectedTable.Name} - {SelectedTable.StatusText}";
        }

        /// <summary>
        /// Laddar beställningar för det valda bordet
        /// </summary>
        private void LoadOrdersForSelectedTable()
        {
            if (SelectedTable?.Orders == null || !SelectedTable.Orders.Any())
            {
                HasNoOrders = true;
                OrderItems.Clear();
                TotalAmount = 0;
                CanPay = false;
                return;
            }

            HasNoOrders = false;
            
            // Ladda OrderItems
            OrderItems.Clear();
            var unpaidOrders = SelectedTable.Orders.Where(o => !o.IsPaid).ToList();
            
            foreach (var order in unpaidOrders)
            {
                foreach (var item in order.OrderItems)
                {
                    OrderItems.Add(new OrderItemViewModel(item));
                }
            }

            // Beräkna totalsumma från alla aktiva orders
            TotalAmount = unpaidOrders.Sum(o => o.TotalAmount);

            CanPay = TotalAmount > 0 && SelectedTable.Status == Table.TableStatus.Aktivt;
        }

        /// <summary>
        /// Betala kommando
        /// </summary>
        [RelayCommand]
        private void Pay()
        {
            if (SelectedTable == null || !CanPay)
                return;

            // Här skulle du anropa service för att markera order som betald
            // _dataLoaderService.MarkOrdersAsPaid(SelectedTable.TableId);
            
            // Uppdatera bordsstatus till Betalt
            var table = SelectedTable.Table;
            table.Status = Table.TableStatus.Betalt;
            
            // Uppdatera UI
            SelectedTable.Refresh();
            UpdateSelectedTableInfo();
            LoadOrdersForSelectedTable();
            
            // Uppdatera alla TableViewModels
            foreach (var tableVm in AllTables)
            {
                tableVm.Refresh();
            }
        }

        /// <summary>
        /// Command för att öppna bokningsvyn
        /// Följer Low Coupling (GRASP) - öppnar en ny vy utan stark koppling
        /// </summary>
        [RelayCommand]
        private void CreateBooking()
        {
            // Skapa och visa bokningsfönstret
            CreateBookingView bookingView = new CreateBookingView(_currentRestaurantId);
            
            // Visa som dialog (blockerar tills fönstret stängs)
            bool? result = bookingView.ShowDialog();
            
            // Om bokningen skapades, uppdatera bordlistan
            if (result == true)
            {
                LoadRestaurant(_currentRestaurantId);
            }
        }
    }
}
