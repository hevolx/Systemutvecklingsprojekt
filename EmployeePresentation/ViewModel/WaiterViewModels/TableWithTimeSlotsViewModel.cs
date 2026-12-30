using CommunityToolkit.Mvvm.ComponentModel;
using Entities.Model;
using System.Collections.ObjectModel;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel för att representera ett bord med dess tillgängliga tidslots
    /// Används i UpdateBookingDialog för att visa bord och tillgängliga tider
    /// </summary>
    public partial class TableWithTimeSlotsViewModel : ObservableObject
    {
        [ObservableProperty]
        private Table table;

        [ObservableProperty]
        private ObservableCollection<TimeSlotsViewModel> availableTimeSlots = new();

        [ObservableProperty]
        private bool isCurrentBooking = false;

        [ObservableProperty]
        private TimeOnly? currentBookingTime;

        public TableWithTimeSlotsViewModel(Table table)
        {
            this.table = table;
        }

        public string TableDisplayName => $"Bord {Table.TableNumber} ({Table.NumberOfSeats} platser)";

        public bool HasAvailableSlots => AvailableTimeSlots.Count > 0;
    }
}
