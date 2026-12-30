using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.WaiterViewModels;
using Entities.Model;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for OrderDialog.xaml
    /// För Takeaway-bokningar kan tableId vara 0 eller null
    /// </summary>
    public partial class OrderView : Window
    {
        public OrderView(OrderViewModel viewModel)
        {
            InitializeComponent();
        }
    }
}
