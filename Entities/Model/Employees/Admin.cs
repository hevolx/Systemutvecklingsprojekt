namespace Entities.Model.Employees
{
    public class Admin : Employee, IEmployeeRole
    {
        // hanterar menyer, grunduppgifter, kan ta bort kunder

        /// <summary>
        /// Visningsnamn för Admin-rollen
        /// </summary>
        public string DisplayName => "Admin";

        /// <summary>
        /// Rolltyp för denna anställd
        /// </summary>
        public EmployeeRoleType RoleType => EmployeeRoleType.Admin;
    }
}
