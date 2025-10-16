using CommunityToolkit.Mvvm.ComponentModel;

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
    /// <summary>
    /// ViewModel for att representera en tidsslot i bokningssystemet
    /// Foljer MVVM-monstret for att separera presentation fran logik
    /// </summary>
    public class TimeSlotsViewModel : ViewModelBase
    {
        private TimeOnly _timeSlot;
        private string _displayText = string.Empty;
        private bool _isSelected;

        /// <summary>
        /// Sjalva tidpunkten (17:00, 17:30, osv.)
        /// </summary>
        public TimeOnly TimeSlot
        {
            get => _timeSlot;
            set => SetProperty(ref _timeSlot, value);
        }

        /// <summary>
        /// Texten som visas for anvandaren (t.ex. "17:00")
        /// </summary>
        public string DisplayText
        {
            get => _displayText;
            set => SetProperty(ref _displayText, value);
        }

        /// <summary>
        /// Om denna tidsslot ar vald av anvandaren
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        /// <summary>
        /// Konstruktor for TimeSlotViewModel
        /// </summary>
        public TimeSlotsViewModel(TimeOnly time)
        {
            _timeSlot = time;
            _displayText = time.ToString("HH:mm"); // Format: "17:00"
            _isSelected = false;
        }

        /// <summary>
        /// Valjer denna tidsslot
        /// </summary>
        public void Select()
        {
            IsSelected = true;
        }

        /// <summary>
        /// Avmarkerar denna tidsslot
        /// </summary>
        public void Deselect()
        {
            IsSelected = false;
        }
    }
}
