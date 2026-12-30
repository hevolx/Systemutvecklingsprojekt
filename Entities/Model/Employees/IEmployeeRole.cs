namespace Entities.Model.Employees
{
    /// <summary>
    /// Enum för de olika rollerna
    /// </summary>
    public enum EmployeeRoleType
    {
        Waiter = 0,
        RestaurantManager = 1,
        Admin = 2
    }

    /// <summary>
    /// Interface för att definiera rollspecifika beteenden för anställda
    /// Använder polymorfism för DisplayName och RoleType
    /// </summary>
    public interface IEmployeeRole
    {
        /// <summary>
        /// Visningsnamn för rollen på svenska
        /// </summary>
        string DisplayName { get; }

        /// <summary>
        /// Returnerar typen av roll
        /// </summary>
        EmployeeRoleType RoleType { get; }
    }
}
