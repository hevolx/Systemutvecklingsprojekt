using System.Windows;
using System.Windows.Controls;
using EmployeePresentation.ViewModel.WaiterViewModels;

namespace EmployeePresentation.View
{
    public partial class CustomerManagementView : Window
    {
        public CustomerManagementView()
        {
            InitializeComponent();
            DataContext = new CustomerManagementViewModel();
        }
    }
}

