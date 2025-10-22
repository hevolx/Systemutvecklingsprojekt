using EmployeePresentation.ViewModel;
using Businesslayer.Controller;
using Entities.Model;
using System.Windows;
using EmployeePresentation.ViewModel.WaiterViewModels;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for ReceiptDialog.xaml
    /// </summary>
    public partial class ReceiptDialog : Window
    {
        private readonly IDataLoaderService _dataLoaderService;
        private readonly ReceiptDialogViewModel _viewModel;

        public ReceiptDialog()
        {
            InitializeComponent();
            _viewModel = new ReceiptDialogViewModel(_dataLoaderService);
            DataContext = _viewModel;
        }

        /// <summary>
        /// Hämtar vald betalningsmetod
        /// </summary>
        public string PaymentMethod => _viewModel.PaymentMethod;

        /// <summary>
        /// Hämtar ifylld e-postadress
        /// </summary>
        public string EmailAddress => _viewModel.EmailAddress;

        /// <summary>
        /// Hämtar kunden som hittades via e-postadressen (inte bokningens kund)
        /// </summary>
        public Customer? FoundCustomer => _viewModel.FoundCustomer;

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
