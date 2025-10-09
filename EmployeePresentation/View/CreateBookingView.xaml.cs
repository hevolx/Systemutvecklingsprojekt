using EmployeePresentation.ViewModel;
using EmployeePresentation.Services;
using Microsoft.Extensions.DependencyInjection;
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
        /// Konstruktor som tar emot restaurang-ID och använder Dependency Injection
        /// </summary>
        public CreateBookingView(int restaurantId)
        {
            InitializeComponent();
            
            // Hämta IBookingService från DI-containern
            var bookingService = App.ServiceProvider.GetRequiredService<IBookingService>();
            
            // Sätt DataContext till ViewModel med injected service
            DataContext = new CreateBookingViewModel(restaurantId, bookingService);
        }
    }
}
