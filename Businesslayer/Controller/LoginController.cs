using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;

namespace Businesslayer
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class LoginController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginController"/> class.
        /// </summary>
        public LoginController()
        {
            _unitOfWork = new UnitOfWork();
        }

        /// <summary>
        /// Authenticates a user by comparing the provided username and password.
        /// </summary>
        /// <param name="username">The username entered by the user.</param>
        /// <param name="password">The password entered by the user.</param>
        /// <returns>Returns a <see cref="User"/> object if authentication is successful; otherwise, null.</returns>
        public Employee AuthenticateUser(int employeeId, SecureString securePassword)
        {

            if (securePassword == null || securePassword.Length == 0)
                return null;

            string plainPassword = SecureStringToString(securePassword);

            // GetAll() might (defensively) be null -> use null conditional to avoid CS8600
            Employee? employee = _unitOfWork.Employees
                .GetAll()?
                .FirstOrDefault(e => e.EmployeeId == employeeId && e.Password == plainPassword);

            // plainPassword is a managed string; cannot be reliably wiped.
            return employee; // Return type made nullable to avoid CS8603
        }
        private static string SecureStringToString(SecureString value)
        {
            IntPtr ptr = Marshal.SecureStringToBSTR(value);
            try
            {
                return Marshal.PtrToStringBSTR(ptr)!;
            }
            finally
            {
                Marshal.ZeroFreeBSTR(ptr);
            }
        }
    }
}