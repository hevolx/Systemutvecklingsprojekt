namespace Entities.Model.Employees
{
    public class Waiter : Employee, IEmployeeRole
    {
        // Grundläggande behörigheter
      
        /// <summary>
        /// Visningsnamn för Waiter-rollen
        /// </summary>
        public string DisplayName => "Servitör";

        /// <summary>
        /// Rolltyp för denna anställd
        /// </summary>
        public EmployeeRoleType RoleType => EmployeeRoleType.Waiter;
    }
}
