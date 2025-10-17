using Businesslayer.Controller;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att ladda och tillhandahålla controllers
    /// Följer Singleton pattern för att säkerställa att endast en instans av varje controller finns
    /// </summary>
    public static partial class ControllerLoaderService
    {
        internal static readonly LoginController _loginController;
        internal static readonly EmployeeController _employeeController;
        internal static readonly RegionController _regionController;
        internal static readonly RestaurantController _restaurantController;
        internal static readonly MenuItemController _menuItemController;
        internal static readonly TableController _tableController;
        internal static readonly BookingController _bookingController;
        internal static readonly CustomerController _customerController;
        internal static readonly OrderController _orderController;

        static ControllerLoaderService()
        {
            _loginController = new LoginController();
            _employeeController = new EmployeeController();
            _regionController = new RegionController();
            _restaurantController = new RestaurantController();
            _tableController = new TableController();
            _bookingController = new BookingController();
            _customerController = new CustomerController();
            _orderController = new OrderController();
            _menuItemController = new MenuItemController();
        }
    }
}
