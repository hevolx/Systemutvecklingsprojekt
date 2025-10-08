using System.Windows.Controls;
using EmployeePresentation.ViewModels;

namespace EmployeePresentation.Views
{
    public partial class CustomerManagementView : UserControl
    {
        public CustomerManagementView()
        {
            InitializeComponent();
            DataContext = new CustomerManagementViewModel();
        }
    }
}

