using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.WaiterViewModels;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for OrderDialog.xaml
    /// För Takeaway-bokningar kan tableId vara 0 eller null
    /// </summary>
    public partial class OrderDialog : Window
    {
        public OrderDialog(IDataLoaderService dataLoaderService, IMessageService messageService, int? tableId, int employeeId, int? bookingId = null)
        {
            InitializeComponent();
            DataContext = new OrderDialogViewModel(dataLoaderService, messageService, tableId, employeeId, bookingId, this);
        }
    }
}
