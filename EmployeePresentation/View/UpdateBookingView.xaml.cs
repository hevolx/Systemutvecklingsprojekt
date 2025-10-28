using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.WaiterViewModels;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for UpdateBookingDialog.xaml
    /// </summary>
    public partial class UpdateBookingView : Window
    {
        public UpdateBookingView(UpdateBookingViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
