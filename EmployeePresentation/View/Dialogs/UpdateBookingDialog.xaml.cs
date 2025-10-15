using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.WaiterViewModels;
using System.Windows;

namespace EmployeePresentation.View.Dialogs
{
    /// <summary>
    /// Interaction logic for UpdateBookingDialog.xaml
    /// </summary>
    public partial class UpdateBookingDialog : Window
    {
        public UpdateBookingDialog(UpdateBookingDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            // Lyssna på RequestClose-eventet för att stänga dialogen
            viewModel.RequestClose += () => 
            {
                DialogResult = viewModel.DialogResult;
                Close();
            };
        }
    }
}
