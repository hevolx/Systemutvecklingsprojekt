
using Datalayer;
using Entities.Model;
using Entities.Model.Employees;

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
        public Employee AuthenticateUser(int employeeId, string password)
        {

            Waiter waiter = _unitOfWork.Waiters.GetAll()
                .FirstOrDefault(w => w.EmployeeId == employeeId && w.Password == password);
            return waiter;
        }
    }
}