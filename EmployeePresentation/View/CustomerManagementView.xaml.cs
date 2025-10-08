using System.Windows.Controls;
using EmployeePresentation.ViewModel;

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

