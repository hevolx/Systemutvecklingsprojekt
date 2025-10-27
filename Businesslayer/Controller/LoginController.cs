using Businesslayer.Controller.Interfaces;
using Datalayer;
using Entities.Model;
using Entities.Model.Employees;
using System.Runtime.InteropServices;
using System.Security;

namespace Businesslayer.Controller
{
    /// <summary>
    /// Controller for handling login operations.
    /// </summary>
    public class LoginController : ILoginController
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginController"/> class.
        /// </summary>
        public LoginController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Authenticates a user by comparing the provided username and password.
        /// </summary>
        /// <param name="username">The username entered by the user.</param>
        /// <param name="password">The password entered by the user.</param>
        /// <returns>Returns a <see cref="User"/> object if authentication is successful; otherwise, null.</returns>
        public Employee? AuthenticateUser(int employeeId, SecureString securePassword)
        {

            if (securePassword == null || securePassword.Length == 0)
                return null;

            string plainPassword = SecureStringToString(securePassword);
            Employee? employee = _unitOfWork.Employees.GetEmployeeStandardRestaurant(employeeId);

            if (employee is null || !employee.VerifyPassword(plainPassword))
                return null;
            return employee;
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