using Entities.Model;
using EmployeePresentation.Services;
using System;

namespace EmployeePresentation.Helpers
{
    /// <summary>
    /// Helper-klass för att hantera logging med automatisk hämtning av inloggad användare
    /// Följer DRY-principen genom att centralisera logiken för att hämta EmployeeId
    /// </summary>
    public static class LoggingHelper
    {
        /// <summary>
        /// Hämtar ID för den inloggade användaren
        /// </summary>
        /// <returns>EmployeeId för inloggad användare</returns>
        /// <exception cref="InvalidOperationException">Om ingen användare är inloggad</exception>
        public static int GetCurrentEmployeeId()
        {
            var currentUser = SessionManagerService.Instance.CurrentUser;
            
            if (currentUser == null)
            {
                throw new InvalidOperationException(
                    "Ingen användare är inloggad. Loggning kräver en aktiv session.");
            }

            // Cast till Employee för att få tillgång till EmployeeId
            if (currentUser is Employee employee)
            {
                return employee.EmployeeId;
            }

            throw new InvalidOperationException(
                "Inloggad användare är inte en Employee.");
        }

        /// <summary>
        /// Försöker hämta ID för den inloggade användaren
        /// </summary>
        /// <param name="employeeId">EmployeeId om en användare är inloggad, annars 0</param>
        /// <returns>True om en användare är inloggad, annars false</returns>
        public static bool TryGetCurrentEmployeeId(out int employeeId)
        {
            var currentUser = SessionManagerService.Instance.CurrentUser;
            
            if (currentUser is Employee employee)
            {
                employeeId = employee.EmployeeId;
                return true;
            }

            employeeId = 0;
            return false;
        }

        /// <summary>
        /// Kontrollerar om en användare är inloggad
        /// </summary>
        public static bool IsUserLoggedIn()
        {
            return SessionManagerService.Instance.CurrentUser is Employee;
        }
    }
}
