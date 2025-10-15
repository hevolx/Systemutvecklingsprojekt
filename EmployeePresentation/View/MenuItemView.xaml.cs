using System.Windows;
using EmployeePresentation.ViewModel;

namespace EmployeePresentation.Views
{
    public partial class MenuItemView : Window
    {
        public MenuItemView()
        {
            InitializeComponent();
            DataContext = new MenuItemViewModel();
        }
    }
}
