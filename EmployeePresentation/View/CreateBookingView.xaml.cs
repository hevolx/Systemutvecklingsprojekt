using EmployeePresentation.ViewModel;
using System.Windows;

namespace EmployeePresentation.View
{
    /// <summary>
    /// Interaction logic for CreateBookingView.xaml
    /// Code-behind för bokningsvyn
    /// </summary>
    public partial class CreateBookingView : Window
    {
        /// <summary>
        /// Konstruktor som tar emot restaurang-ID
        /// </summary>
        public CreateBookingView(int restaurantId)
        {
            InitializeComponent();
            
            // Sätt DataContext till ViewModel
            DataContext = new CreateBookingViewModel(restaurantId);
        }
    }
}
