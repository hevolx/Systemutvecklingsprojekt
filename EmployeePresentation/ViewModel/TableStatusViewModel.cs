using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för TableStatus UserControl - hanterar listan av aktiva bord
    /// </summary>
    public partial class TableStatusViewModel : ViewModelBase
    {
        private readonly DataLoaderService _dataLoaderService;

        [ObservableProperty]
        private ObservableCollection<TableViewModel> activeTables = new();

        public TableStatusViewModel(DataLoaderService dataLoaderService)
        {
            _dataLoaderService = dataLoaderService;
        }

        /// <summary>
        /// Uppdaterar listan över aktiva bord
        /// </summary>
        public void RefreshActiveTables(ObservableCollection<TableViewModel> allTables)
        {
            ActiveTables.Clear();
            foreach (var tableVm in allTables)
            {
                if (tableVm.Status == Table.TableStatus.Aktivt || tableVm.Status == Table.TableStatus.Bokat)
                {
                    ActiveTables.Add(tableVm);
                }
            }
        }

        /// <summary>
        /// Command för att välja ett bord från listan
        /// </summary>
        [RelayCommand]
        private void SelectTable(TableViewModel? tableViewModel)
        {
            if (tableViewModel == null)
                return;

            // Här kan du lägga till logik för att hantera val av bord från TableStatus
            // T.ex. navigera till bordet eller visa mer info
        }
    }
}