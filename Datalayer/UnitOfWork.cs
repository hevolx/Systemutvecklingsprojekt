using Datalayer.Repositories;
using Datalayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    /// <summary>
    ///  Denna klass används för att komma åt lagringen i applikationen.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        // property för att som representerar databasen.
        protected RestoNationContext _context { get; }

        public IBookingRepository Bookings { get; private set; }
        public ICustomerRepository Customers { get; private set; }
        public ILoggingRepository Loggings { get; private set; }
        public IMenuItemRepository MenuItems { get; private set; }
        public IOrderItemRepository OrderItems { get; private set; }
        public IOrderRepository Orders { get; private set; }
        public IAdminRepository Admins { get; private set; }
        public IVDRepository VDs { get; private set; }
        public IRegionRepository Regions { get; private set; }
        public IRestaurantManagerRepository RestaurantManagers { get; private set; }
        public IRestaurantRepository Restaurants { get; private set; }
        public IRestaurantMenuItemRepository RestaurantMenuItems { get; private set; }
        public ITableRepository Tables { get; private set; }
        public IWaiterRepository Waiters { get; private set; }
        public IEmployeeRepository Employees { get; private set; }
        public IStatisticsRepository Statistics { get; private set; }  // Nytt repository för statistik

        // Anropar andra konstruktorn genom "this(new SportsystemContext()"
        // och skapar en ny instans av UnitOfWork med en ny databas.
        public UnitOfWork()
            : this(new RestoNationContext(new DbContextOptions<RestoNationContext>()))
        {
        }

        // Konstruktor som tar emot en databas och sätter den till _context
        // Initialiserar samtliga repositories
        public UnitOfWork(RestoNationContext context)
        {
            _context = context;

            Bookings = new BookingRepository(_context);
            Customers = new CustomerRepository(_context);
            Loggings = new LoggingRepository(_context);
            MenuItems = new MenuItemRepository(_context);
            OrderItems = new OrderItemRepository(_context);
            Orders = new OrderRepository(_context);
            Admins = new AdminRepository(_context);
            VDs = new VDRepository(_context);
            Regions = new RegionRepository(_context);
            RestaurantManagers = new RestaurantManagerRepository(_context);
            RestaurantMenuItems = new RestaurantMenuItemRepository(_context);
            Restaurants = new RestaurantRepository(_context);
            Tables = new TableRepository(_context);
            Waiters = new WaiterRepository(_context);
            Employees = new EmployeeRepository(_context);
            Statistics = new StatisticsRepository(_context);  // Initialisera statistik repository
        }

        //Metod som används för att släppa databasen när den inte längre används.
        public void Dispose()
        {
            _context.Dispose();
        }

        //Ser till att databasen faktiskt uppdateras när "Save()" anropas. Detta görs enbart här och inte i repositories
        public int Save()
        {
            return _context.SaveChanges();
        }
    }
}
