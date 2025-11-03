namespace Entities.Model.Employees
{
    public class RestaurantManager : Employee, IEmployeeRole
    {
        // Utökade behörigheter såsom; tillgång till statistik (för sin egen restaurang), ej bokningar.
     
        /// <summary>
        /// Visningsnamn för RestaurantManager-rollen
        /// </summary>
        public string DisplayName => "Restaurangchef";

        /// <summary>
        /// Rolltyp för denna anställd
        /// </summary>
        public EmployeeRoleType RoleType => EmployeeRoleType.RestaurantManager;
    }
}
