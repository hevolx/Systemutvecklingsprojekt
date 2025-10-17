using EmployeePresentation.ViewModel;
using EmployeePresentation.ViewModel.AdminViewModels;
using Entities.Model;
using System.Windows;

namespace EmployeePresentation.View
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
