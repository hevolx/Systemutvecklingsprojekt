using EmployeePresentation.ViewModel.WaiterViewModels;
using System;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for ReceiptDialog.xaml
    /// </summary>
    public partial class ReceiptView : Window
    {
        public ReceiptView(ReceiptViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
