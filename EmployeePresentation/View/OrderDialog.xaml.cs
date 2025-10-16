using EmployeePresentation.Services;
using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.WaiterViewModels;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for OrderDialog.xaml
    /// </summary>
    public partial class OrderDialog : Window
    {
        public OrderDialog(DataLoaderService dataLoaderService, int tableId, int employeeId, int? bookingId = null)
        {
            InitializeComponent();
            DataContext = new OrderDialogViewModel(dataLoaderService, tableId, employeeId, bookingId, this);
        }
    }
}
