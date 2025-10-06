using Businesslayer.Controller;

namespace EmployeePresentation.Services
{
    public static partial class ControllerLoaderService
    {
        internal static readonly LoginController _loginController;
        internal static readonly EmployeeController _employeeController;
        internal static readonly RegionController _regionController;
        internal static readonly RestaurantController _restaurantController;
        internal static readonly TableController _tableController;

        static ControllerLoaderService()
        {
            _loginController = new LoginController();
            _employeeController = new EmployeeController();
            _regionController = new RegionController();
            _restaurantController = new RestaurantController();
            _tableController = new TableController();
        }
    }
}
