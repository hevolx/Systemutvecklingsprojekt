using System.Globalization;
using System.Windows.Data;
using Entities.Model;
using Entities.Model.Employees;

namespace EmployeePresentation.Converter
{
    /// <summary>
    /// Konverterar EmployeeRoleType enum till läsbar svenska text
    /// </summary>
    public class EmployeeRoleConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo? culture)
        {
            // Om det är ett Employee-objekt, hämta RoleType via IEmployeeRole
            if (value is IEmployeeRole employeeRole)
            {
                return employeeRole.RoleType switch
                {
                    EmployeeRoleType.Waiter => "Servitör",
                    EmployeeRoleType.RestaurantManager => "Restaurangchef",
                    EmployeeRoleType.Admin => "Admin",
                    _ => "Okänd"
                };
            }

            if (value is EmployeeRoleType roleType)
            {
                return roleType switch
                {
                    EmployeeRoleType.Waiter => "Servitör",
                    EmployeeRoleType.RestaurantManager => "Restaurangchef",
                    EmployeeRoleType.Admin => "Admin",
                    _ => "Okänd"
                };
            }

            // Fallback för old EmployeeRole enum om det fortfarande används någonstans
            if (value is EmployeeRole role)
            {
                return role switch
                {
                    EmployeeRole.Waiter => "Servitör",
                    EmployeeRole.RestaurantManager => "Restaurangchef",
                    EmployeeRole.Admin => "Admin",
                    _ => "Okänd"
                };
            }
            return "Okänd";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo? culture)
        {
            if (value is string roleStr)
            {
                return roleStr switch
                {
                    "Servitör" => EmployeeRoleType.Waiter,
                    "Restaurangchef" => EmployeeRoleType.RestaurantManager,
                    "Admin" => EmployeeRoleType.Admin,
                    _ => EmployeeRoleType.Waiter
                };
            }
            return EmployeeRoleType.Waiter;
        }
    }
}
