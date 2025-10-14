using EmployeePresentation.ViewModel;
using Entities.Model;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for ReceiptDialog.xaml
    /// </summary>
    public partial class ReceiptDialog : Window
    {
        private readonly ReceiptDialogViewModel _viewModel;

        public ReceiptDialog(Table table, Booking booking)
        {
            InitializeComponent();
            _viewModel = new ReceiptDialogViewModel(table, booking);
            DataContext = _viewModel;
        }

        /// <summary>
        /// Hämtar vald betalningsmetod
        /// </summary>
        public string PaymentMethod => _viewModel.PaymentMethod;

        protected override void OnContentRendered(System.EventArgs e)
        {
            base.OnContentRendered(e);
            
            // Lyssna på DialogResult-ändringar från ViewModel
            if (_viewModel.DialogResult.HasValue)
            {
                DialogResult = _viewModel.DialogResult;
                Close();
            }
        }

        private void OnPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.DialogResult) && _viewModel.DialogResult.HasValue)
            {
                DialogResult = _viewModel.DialogResult;
                Close();
            }
        }

        public new bool? ShowDialog()
        {
            _viewModel.PropertyChanged += OnPropertyChanged;
            return base.ShowDialog();
        }
    }
}
