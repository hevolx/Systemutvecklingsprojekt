using System.Collections.ObjectModel;
using Entities.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using EmployeePresentation.Services;

namespace EmployeePresentation.ViewModel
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

            // Uppdatera bordsstatus baserat på bokningar
            UpdateTableStatuses(allTables);

            // Lägg till borden i ObservableCollection
            foreach (var table in allTables)
            {
                Tables.Add(table);
            }
        }

        /// <summary>
        /// Uppdaterar bordsstatus baserat på bokningar för idag
        /// </summary>
        private void UpdateTableStatuses(List<Table> tables)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);

            foreach (var table in tables)
            {
                // Hämta bokningar för bordet idag
                var todaysBookings = table.Bookings?
                    .Where(b => b.Date == today && b.Status == Booking.BookingStatus.Bekräftad)
                    .ToList() ?? new List<Booking>();

                if (todaysBookings.Any())
                {
                    // Kontrollera om någon bokning är aktiv nu (inom 2 timmar från starttid)
                    bool hasActiveBooking = todaysBookings.Any(b =>
                    {
                        TimeOnly bookingStart = b.TimeSlot;
                        TimeOnly bookingEnd = b.TimeSlot.AddHours(2);
                        return now >= bookingStart && now <= bookingEnd;
                    });

                    if (hasActiveBooking)
                    {
                        // Om bokningen är aktiv, sätt status till Aktivt (om det inte redan är det)
                        if (table.Status != Table.TableStatus.Aktivt && table.Status != Table.TableStatus.Betalt)
                        {
                            table.Status = Table.TableStatus.Aktivt;
                        }
                    }
                    else
                    {
                        // Om det finns bokning men den inte är aktiv än, sätt status till Bokat
                        bool hasFutureBooking = todaysBookings.Any(b => b.TimeSlot > now);
                        
                        if (hasFutureBooking && table.Status == Table.TableStatus.Ledigt)
                        {
                            table.Status = Table.TableStatus.Bokat;
                        }
                    }
                }
                else if (table.Status == Table.TableStatus.Bokat)
                {
                    // Om bordet är markerat som bokat men har inga bokningar idag, sätt tillbaka till Ledigt
                    table.Status = Table.TableStatus.Ledigt;
                }
            }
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
