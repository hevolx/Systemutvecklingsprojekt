using Businesslayer;
using Businesslayer.Controller;
using Entities.Model;
using System.Windows;

namespace EmployeePresentation.Services
{
    public partial class DataLoaderService
    {
        public readonly LoginController _loginController;
        public readonly EmployeeController _employeeController;
        public readonly RegionController _regionController;
        public readonly RestaurantController _restaurantController;
        public readonly TableController _tableController;

        public DataLoaderService()
        {
            _loginController = ControllerLoaderService._loginController;
            _employeeController = ControllerLoaderService._employeeController; 
            _regionController = ControllerLoaderService._regionController;
            _restaurantController = ControllerLoaderService._restaurantController;
            _tableController = ControllerLoaderService._tableController;
        }

        /// <summary>
        /// Hämtar en restaurang med alla dess bord
        /// </summary>
        public Restaurant? GetRestaurantWithTables(int restaurantId)
        {
            return _restaurantController.GetRestaurantWithTables(restaurantId);
        }

        /// <summary>
        /// Hämtar alla bord för en restaurang
        /// </summary>
        public IEnumerable<Table> GetTablesForRestaurant(int restaurantId)
        {
            return _tableController.GetTablesByRestaurant(restaurantId);
        }

        /// <summary>
        /// Kontrollerar om borden behöver få positioner tilldelade
        /// </summary>
        public bool TablesNeedPositioning(IEnumerable<Table> tables)
        {
            return _tableController.TablesNeedPositioning(tables);
        }

        /// <summary>
        /// Sparar bordpositioner till databasen
        /// </summary>
        public void SaveTablePositions(IEnumerable<Table> tables)
        {
            _tableController.UpdateTablePositions(tables);
        }
    }
}
