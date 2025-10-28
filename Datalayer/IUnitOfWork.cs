using Datalayer.Repositories.Interfaces;

namespace Datalayer
{
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Specifika klass-repositories som deklareras och används för att utföra specifika operationer
        /// </summary>

        public IBookingRepository Bookings { get; }
        public ICustomerRepository Customers { get; }
        public ILoggingRepository Loggings { get; }
        public IMenuItemRepository MenuItems { get; }
        public IRestaurantMenuItemRepository RestaurantMenuItems { get; }
        public IOrderItemRepository OrderItems { get; }
        public IOrderRepository Orders { get; }
        public IAdminRepository Admins { get; }
        public IRegionRepository Regions { get; }
        public IRestaurantManagerRepository RestaurantManagers { get; }
        public IRestaurantRepository Restaurants { get; }
        public ITableRepository Tables { get; }
        public IWaiterRepository Waiters { get; }
        public IEmployeeRepository Employees { get; }
        public IStatisticsRepository Statistics { get; }  // Nytt repository för statistik

        // Sparar ändringar till databasen
        int Save();
    }
}
