using Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Businesslayer.Controller.Interfaces
{
    public interface ILoginController
    {
        Employee? AuthenticateUser(int employeeId, SecureString securePassword);
        string SecureStringToString(SecureString value);
    }
}
