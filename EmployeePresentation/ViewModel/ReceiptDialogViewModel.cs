using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Entities.Model;
using System.Collections.ObjectModel;
using System.Linq;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// ViewModel för nota-dialogen som visar alla beställningar och totalsumman
    /// </summary>
    public partial class ReceiptDialogViewModel : ObservableObject
    {
        private readonly Table _table;
        private readonly Booking _booking;

        [ObservableProperty]
        private decimal totalAmount;

        [ObservableProperty]
        private string paymentMethod = "Kort"; // Standard: Betala med kort

        public ReceiptDialogViewModel(Table table, Booking booking)
        {
            _table = table;
            _booking = booking;
            LoadOrderItems();
        }

        public ObservableCollection<OrderItemViewModel> OrderItems { get; } = new();

        public string TableInfo => $"Bord {_table.TableNumber}";
        public string CustomerName => _booking.Customer?.FullName ?? "Okänd kund";
        public string GuestCount => $"{_booking.NumberOfGuests} {(_booking.NumberOfGuests == 1 ? "gäst" : "gäster")}";
        public string TotalAmountText => $"Total: {TotalAmount:F2} kr";

        /// <summary>
        /// Kontrollerar om kunden är lojalitetsmedlem
        /// </summary>
        public bool IsLoyaltyMember => _booking.Customer?.IsLoyaltyMember ?? false;

        /// <summary>
        /// Betalningsmetod är "Poäng"
        /// </summary>
        public bool IsPayingWithPoints => PaymentMethod == "Poäng";

        /// <summary>
        /// Betalningsmetod är "Kort"
        /// </summary>
        public bool IsPayingWithCard => PaymentMethod == "Kort";

        /// <summary>
        /// Laddar alla orderitems från bordets obetalda orders
        /// </summary>
        private void LoadOrderItems()
        {
            OrderItems.Clear();
            
            if (_table.Orders == null)
                return;

            var unpaidOrders = _table.Orders.Where(o => !o.IsPaid);
            var allOrderItems = unpaidOrders.SelectMany(o => o.OrderItems);

            foreach (var orderItem in allOrderItems)
            {
                OrderItems.Add(new OrderItemViewModel(orderItem));
            }

            TotalAmount = unpaidOrders.Sum(o => o.TotalAmount);
            OnPropertyChanged(nameof(TotalAmountText));
        }

        /// <summary>
        /// Välj betalningsmetod: Poäng
        /// </summary>
        [RelayCommand]
        private void SelectPaymentPoints()
        {
            PaymentMethod = "Poäng";
            OnPropertyChanged(nameof(IsPayingWithPoints));
            OnPropertyChanged(nameof(IsPayingWithCard));
        }

        /// <summary>
        /// Välj betalningsmetod: Kort
        /// </summary>
        [RelayCommand]
        private void SelectPaymentCard()
        {
            PaymentMethod = "Kort";
            OnPropertyChanged(nameof(IsPayingWithPoints));
            OnPropertyChanged(nameof(IsPayingWithCard));
        }

        /// <summary>
        /// Bekräfta och stäng dialogen
        /// </summary>
        [RelayCommand]
        private void Confirm()
        {
            DialogResult = true;
        }

        /// <summary>
        /// Avbryt och stäng dialogen
        /// </summary>
        [RelayCommand]
        private void Cancel()
        {
            DialogResult = false;
        }

        public bool? DialogResult { get; private set; }
    }
}
