
using Entities.Model;

namespace EmployeePresentation.Services
{
    public class SessionManagerService
    {
        /// <summary>
        /// Singleton instance of the SessionManager.
        /// Lazy Initialization with Lazy<T>
        /// </summary>
        private static readonly Lazy<SessionManagerService> _instance = new Lazy<SessionManagerService>(() => new SessionManagerService());
        private Employee? _currentUser;

        // Private constructor to enforce Singleton
        private SessionManagerService()
        {
            _currentUser = null;
        }

        public static SessionManagerService Instance => _instance.Value;

        public User? CurrentUser
        {
            get => _currentUser;
            set => _currentUser = (Employee?)value;
        }
    }
}
