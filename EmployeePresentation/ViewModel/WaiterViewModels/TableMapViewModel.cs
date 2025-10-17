using System.Collections.ObjectModel;
using Entities.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using EmployeePresentation.Services;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    public partial class TableMapViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;
        private int _currentRestaurantId;

        [ObservableProperty]
        private ObservableCollection<Table> tables = new();

        public TableMapViewModel(DataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
        }

        /// <summary>
        /// Laddar bord för en specifik restaurang och placerar dem automatiskt om de inte har position
        /// </summary>
        public void LoadTablesForRestaurant(int restaurantId)
        {
            _currentRestaurantId = restaurantId;
            RefreshTables();
        }

        /// <summary>
        /// Laddar bord för en specifik restaurang
        /// </summary>
        public void LoadRestaurant(int restaurantId)
        {
            _currentRestaurantId = restaurantId;
            LoadTablesForRestaurant(restaurantId);
        }

        /// <summary>
        /// Uppdaterar bordslistan (används efter att en bokning har skapats)
        /// </summary>
        public void RefreshTables()
        {
            Tables.Clear();

            // Hämta bord via DataLoaderService
            var allTables = _dataLoaderService.GetTablesForRestaurant(_currentRestaurantId).ToList();

            if (!allTables.Any())
                return;

            // Kolla om borden behöver få positioner tilldelade
            bool needsPositioning = _dataLoaderService.TablesNeedPositioning(allTables);

            if (needsPositioning)
            {
                AssignTablePositions(allTables);
                // Spara positionerna till databasen
                _dataLoaderService.SaveTablePositions(allTables);
            }
            else
            {
                // Om positionerna redan finns, tilldela bara TableNumber baserat på GridPosition
                AssignTableNumbers(allTables);
            }

            // Lägg till borden i ObservableCollection
            foreach (var table in allTables)
            {
                Tables.Add(table);
            }
        }

        /// <summary>
        /// Uppdaterar bord efter en bokning har skapats
        /// </summary>
        public void RefreshAfterBooking()
        {
            RefreshTables();
        }

        /// <summary>
        /// Tilldelar bordsnummer baserat på befintliga grid-positioner
        /// </summary>
        private void AssignTableNumbers(List<Table> tables)
        {
            // Sortera borden baserat på deras grid-position (rad först, sedan kolumn)
            var sortedTables = tables.OrderBy(t => t.GridRow).ThenBy(t => t.GridColumn).ToList();
            
            int tableNumber = 1;
            foreach (var table in sortedTables)
            {
                table.TableNumber = tableNumber++;
            }
        }

        /// <summary>
        /// Tilldelar positioner till bord automatiskt i ett rutnät
        /// </summary>
        private void AssignTablePositions(List<Table> tables)
        {
            const int maxColumns = 5; // Max antal kolumner i gridet
            int tableNumber = 0;

            for (int i = 0; i < tables.Count; i++)
            {
                var table = tables[i];

                // Tilldela bordsnummer (endast för UI)
                table.TableNumber = ++tableNumber;

                // Beräkna position i gridet
                // Lämna lite luft mellan borden för bättre layout
                int row = (i / maxColumns) * 2; // *2 för att lämna utrymme mellan raderna
                int column = (i % maxColumns);

                table.GridRow = row;
                table.GridColumn = column;
            }
        }
    }
}
