using Entities.Model;
using System.Security;

namespace Businesslayer.Controller.Interfaces
{
    public interface ILoginController
    {
        Employee? AuthenticateUser(int employeeId, SecureString securePassword);
    }
}
