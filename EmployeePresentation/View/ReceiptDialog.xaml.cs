using EmployeePresentation.ViewModel.WaiterViewModels;
using System;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for ReceiptDialog.xaml
    /// </summary>
    public partial class ReceiptDialog : Window
    {
        public ReceiptDialog(ReceiptDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
