using EmployeePresentation.ViewModel.AdminViewModels;
using System.Windows;

namespace EmployeePresentation.View
{
    public partial class RestaurantMenuItemView : Window
    {
        public RestaurantMenuItemView()
        {
            InitializeComponent();
            DataContext = new RestaurantMenuItemViewModel();
        }
    }
}
