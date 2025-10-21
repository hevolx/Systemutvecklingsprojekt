using EmployeePresentation.ViewModel.AdminViewModels;
using System.Windows;

namespace EmployeePresentation.Views
{
    public partial class RestaurantMenuItemView : Window
    {
        public RestaurantMenuItemView()
        {
            InitializeComponent();
            DataContext = new RestaurantMenuItemViewModel();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            ((RestaurantMenuItemViewModel)DataContext).SaveItem();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            ((RestaurantMenuItemViewModel)DataContext).DeleteSelected();
        }
    }
}
