using System.Collections.ObjectModel;
using Entities.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using EmployeePresentation.Services;

namespace EmployeePresentation.ViewModel
{
    public partial class TableMapViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;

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
            Tables.Clear();

            // Hämta sorterade bord via DataLoaderService (Repository hanterar sortering)
            var sortedTables = _dataLoaderService.GetSortedTablesForRestaurant(restaurantId).ToList();

            if (!sortedTables.Any())
                return;

            // Kolla om borden behöver få positioner tilldelade (Repository hanterar logiken)
            bool needsPositioning = _dataLoaderService.TablesNeedPositioning(sortedTables);

            if (needsPositioning)
            {
                AssignTablePositions(sortedTables);
                // Spara positionerna till databasen
                _dataLoaderService.SaveTablePositions(sortedTables);
            }

            // Lägg till borden i ObservableCollection
            foreach (var table in sortedTables)
            {
                Tables.Add(table);
            }
        }

        /// <summary>
        /// Tilldelar positioner till bord automatiskt i ett rutnät
        /// </summary>
        private void AssignTablePositions(List<Table> tables)
        {
            const int maxColumns = 5; // Max antal kolumner i gridet
            int tableNumber = 1;

            for (int i = 0; i < tables.Count; i++)
            {
                var table = tables[i];

                // Tilldela bordsnummer
                table.TableNumber = tableNumber++;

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
