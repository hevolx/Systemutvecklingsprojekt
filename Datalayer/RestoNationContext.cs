using Entities.Model;
using Entities.Model.Employees;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class RestoNationContext : DbContext
    {
        // Skapar själva tabellerna i databasen
        public DbSet<Region> Regions { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Logging> Loggings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<RestaurantMenuItem> RestaurantMenuItems { get; set; }
        public DbSet<Employee> Employees { get; set; }

        // Skapar en connection till databasen
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
             optionsBuilder
                .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RestoNationDB2;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
            .ToTable("Employees") // namnet som efterfrågas
            .HasDiscriminator<string>("EmployeeType")
            .HasValue<Waiter>("Waiter")
            .HasValue<RestaurantManager>("RestaurantManager")
            .HasValue<VD>("VD")
            .HasValue<Admin>("Admin");

            modelBuilder.Entity<Employee>()
                .Property(e => e.CanManageEmployees)
                .HasDefaultValue(false);

            modelBuilder.Entity<Employee>()
            .HasOne(e => e.Restaurant)
            .WithMany(r => r.Employees)
            .HasForeignKey(e => e.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .Property(e => e.PasswordSalt)
                .HasColumnType("binary(16)")
                .IsRequired();

            modelBuilder.Entity<Employee>()
                .Property(e => e.PasswordHash)
                .HasColumnType("binary(32)")
                .IsRequired();

            // Region -> Restaurants
            modelBuilder.Entity<Restaurant>()
                .HasOne(r => r.Region)
                .WithMany(reg => reg.Restaurants)
                .HasForeignKey(r => r.RegionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restaurant -> Customers
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Restaurant)
                .WithMany(r => r.Customers)
                .HasForeignKey(c => c.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restaurant -> Bookings
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Restaurant)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer -> Bookings (behåll historik)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restaurant -> Tables
            modelBuilder.Entity<Table>()
                .HasOne(t => t.Restaurant)
                .WithMany(r => r.Tables)
                .HasForeignKey(t => t.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Table -> Orders
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Table)
                .WithMany(t => t.Orders)
                .HasForeignKey(o => o.TableId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee -> Orders
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Employee)
                .WithMany() // (lägg ev. Orders-samling om du vill)
                .HasForeignKey(o => o.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order -> OrderItems (ägarskap)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // MenuItem -> OrderItems (historik)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany(mi => mi.OrderItems)
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restaurant -> RestaurantMenuItems (join-rad)
            modelBuilder.Entity<RestaurantMenuItem>()
                .HasOne(rmi => rmi.Restaurant)
                .WithMany(r => r.RestaurantMenuItems)
                .HasForeignKey(rmi => rmi.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RestaurantMenuItem>()
                .HasOne(rmi => rmi.MenuItem)
                .WithMany() // om du inte har en samling på MenuItem
                .HasForeignKey(rmi => rmi.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Logging -> Employee (informativ koppling)
            modelBuilder.Entity<Logging>()
                .HasOne(l => l.Employee)
                .WithMany(e => e.Loggings)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Employee -> Bookings (bokningar skapade av anställd)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Employee)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // ------------ Regions ------------
            modelBuilder.Entity<Region>().HasData(
                new { RegionId = 1, Name = "Södra Sverige" },
                new { RegionId = 2, Name = "Norra Sverige" }
            );

            // ------------ Restaurants ------------
            modelBuilder.Entity<Restaurant>().HasData(
                new { RestaurantId = 1, RegionId = 1, Name = "Havsbris", Address = "Hamngatan 1, Malmö", OpeningHours = "10-22" },
                new { RestaurantId = 2, RegionId = 1, Name = "Grillmästaren", Address = "Storgatan 5, Lund", OpeningHours = "11-23" },
                new { RestaurantId = 3, RegionId = 2, Name = "Fjällkrogen", Address = "Fjällvägen 12, Åre", OpeningHours = "12-21" }
            );

            // ------------ Employees (TPH) ------------
            modelBuilder.Entity<Employee>().HasData(
                new { 
                    EmployeeId = 1, FirstName = "Sten", LastName = "Hård", PhoneNumber = "0701000001", Email = "sten.hard@restonation.se", RestaurantId = 1, EmployeeType = "VD", CanManageEmployees = false,
                    PasswordSalt = Convert.FromBase64String("t+Il6zeMctlQZ89LxYwtOw=="),
                    PasswordHash = Convert.FromBase64String("PbfTTdUek4fQXhjCfufO5AV4MDalMsiOvbVnEn1FWm4=")
                },
                new { 
                    EmployeeId = 2, FirstName = "Lars", LastName = "Nilsson", PhoneNumber = "0701000002", Email = "lars.nilsson@restonation.se", RestaurantId = 1, EmployeeType = "RestaurantManager", CanManageEmployees = false,
                    PasswordSalt = Convert.FromBase64String("oECpZvG2GhEL4pJDbyq3Gg=="),
                    PasswordHash = Convert.FromBase64String("GRkEvlLlolzmVRwo37ChsU7KhyhlrjUmQXhy94pFmbc=")
                },
                new { 
                    EmployeeId = 3, FirstName = "Eva", LastName = "Johansson", PhoneNumber = "0701000003", Email = "eva.johansson@restonation.se", RestaurantId = 1, EmployeeType = "RestaurantManager", CanManageEmployees = false,
                    PasswordSalt = Convert.FromBase64String("Ipim5wnagGBvD5rMPKi/VQ=="),
                    PasswordHash = Convert.FromBase64String("ZKlmWr3YoIW2xIzfTp19d5JEnLnGvTOygYEnY8Kbn6o=")
                },
                new { 
                    EmployeeId = 4, FirstName = "Oskar", LastName = "Lind", PhoneNumber = "0701000004", Email = "oskar.lind@restonation.se", RestaurantId = 1, EmployeeType = "Waiter", CanManageEmployees = false,
                    PasswordSalt = Convert.FromBase64String("In0GqYwXeAuF5/dFKgR2Lg=="),
                    PasswordHash = Convert.FromBase64String("4/yVgccoXa5lDtX+6VbR+LMDSaG5jtVVEPEMdEtVmRA=")
                },
                new { 
                    EmployeeId = 5, FirstName = "Maria", LastName = "Svensson", PhoneNumber = "0701000005", Email = "maria.svensson@restonation.se", RestaurantId = 1, EmployeeType = "Waiter", CanManageEmployees = false,
                    PasswordSalt = Convert.FromBase64String("nRe899hbs9oecgIUxPA4GA=="),
                    PasswordHash = Convert.FromBase64String("2qSs0ILFJ37jGBKKtSGRfPYrpxv1QgLmsWFr6HIvl0k=")
                },
                new { 
                    EmployeeId = 6, FirstName = "Love", LastName = "Holmgren", PhoneNumber = "0723010845", Email = "love@restonation.se", RestaurantId = 2, EmployeeType = "Admin", CanManageEmployees = true,
                    PasswordSalt = Convert.FromBase64String("BtMtYZY4UrOidpch3dsGzQ=="),
                    PasswordHash = Convert.FromBase64String("VnlBH58U6MK3cCp5b1d6fRNG5iQKNXbSBUgSoeKEhto="),
                },               
                new { 
                    EmployeeId = 7, FirstName = "Sam", LastName = "Airey", PhoneNumber = "0723290787", Email = "sam@restonation.se", RestaurantId = 2, EmployeeType = "Waiter", CanManageEmployees = false,
                    PasswordSalt = Convert.FromBase64String("BtMtYZY4UrOidpch3dsGzQ=="),
                    PasswordHash = Convert.FromBase64String("VnlBH58U6MK3cCp5b1d6fRNG5iQKNXbSBUgSoeKEhto="),
                }
            );

            // ------------ Customers ------------
            modelBuilder.Entity<Customer>().HasData(
                new { CustomerId = 1, FirstName = "Peter", LastName = "Andersson", PhoneNumber = "0702000001", Email = "peter.andersson@example.com", LoyaltyLevel = Customer.Loyalty.Bronze, RestaurantId = 1 },
                new { CustomerId = 2, FirstName = "Karin", LastName = "Holm", PhoneNumber = "0702000002", Email = "karin.holm@example.com", LoyaltyLevel = Customer.Loyalty.Gold, RestaurantId = 2 }
            );

            // ------------ Tables ------------
            // OBS: Din enum heter Table.Status – inte Table.TableStatus
            modelBuilder.Entity<Table>().HasData(
                new { TableId = 1, RestaurantId = 1, NumberOfSeats = 4, Status = Table.TableStatus.Ledigt },
                new { TableId = 2, RestaurantId = 1, NumberOfSeats = 2, Status = Table.TableStatus.Ledigt },
                new { TableId = 3, RestaurantId = 2, NumberOfSeats = 6, Status = Table.TableStatus.Aktivt }
            );

            // ------------ MenuItems ------------
            // Dina egenskaper heter (Name, Price, VAT, Type) – inte Category
            modelBuilder.Entity<MenuItem>().HasData(
                new { MenuItemId = 1, Name = "Grillad lax med citronpotatis", Price = 179.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsAlcoholic = false },
                new { MenuItemId = 2, Name = "Renskavsgryta med kantareller", Price = 189.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsAlcoholic = false },
                new { MenuItemId = 3, Name = "Vegetarisk lasagne", Price = 165.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsAlcoholic = false },
                new { MenuItemId = 4, Name = "Biff Tartar med pommes", Price = 189.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsAlcoholic = false },
                new { MenuItemId = 5, Name = "Ryggbiff med pom chatue", Price = 189.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsAlcoholic = false },
                new { MenuItemId = 6, Name = "Köttbullar med potatismos", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsAlcoholic = false },
                new { MenuItemId = 7, Name = "Fiskgratäng med dillsås", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsAlcoholic = false },
                new { MenuItemId = 8, Name = "Ärtsoppa och pannkakor", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsAlcoholic = false },
                new { MenuItemId = 9, Name = "Fläsk med löksås", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsAlcoholic = false },
                new { MenuItemId = 10, Name = "Fläskkarré och potatis", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsAlcoholic = false },
                new { MenuItemId = 11, Name = "Läsk 33cl", Price = 25.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Dryck, IsAlcoholic = false },
                new { MenuItemId = 12, Name = "Kaffe/te", Price = 20.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Dryck, IsAlcoholic = false },
                new { MenuItemId = 13, Name = "Husets vin (glas)", Price = 65.00m, VAT = 25.00m, Category = MenuItem.MenuItemCategory.Dryck, IsAlcoholic = true },
                new { MenuItemId = 14, Name = "Öl (tap)", Price = 55.00m, VAT = 25.00m, Category = MenuItem.MenuItemCategory.Dryck, IsAlcoholic = true }
            );

            // ------------ RestaurantMenuItems (ny seed data) ------------
            modelBuilder.Entity<RestaurantMenuItem>().HasData(
                // Restaurant 1
                new { RestaurantMenuItemId = 1, RestaurantId = 1, MenuItemId = 1 },
                new { RestaurantMenuItemId = 2, RestaurantId = 1, MenuItemId = 2 },
                new { RestaurantMenuItemId = 3, RestaurantId = 1, MenuItemId = 3 },
                new { RestaurantMenuItemId = 4, RestaurantId = 1, MenuItemId = 4 },
                new { RestaurantMenuItemId = 5, RestaurantId = 1, MenuItemId = 5 },
                // Restaurant 2
                new { RestaurantMenuItemId = 6, RestaurantId = 2, MenuItemId = 6 },
                new { RestaurantMenuItemId = 7, RestaurantId = 2, MenuItemId = 7 },
                new { RestaurantMenuItemId = 8, RestaurantId = 2, MenuItemId = 8 },
                new { RestaurantMenuItemId = 9, RestaurantId = 2, MenuItemId = 9 },
                new { RestaurantMenuItemId = 10, RestaurantId = 2, MenuItemId = 10 },
                // Restaurant 3
                new { RestaurantMenuItemId = 11, RestaurantId = 3, MenuItemId = 1 },
                new { RestaurantMenuItemId = 12, RestaurantId = 3, MenuItemId = 2 },
                new { RestaurantMenuItemId = 13, RestaurantId = 3, MenuItemId = 9 },
                new { RestaurantMenuItemId = 14, RestaurantId = 3, MenuItemId = 4 }
            );
            // ------------ Orders ------------
            var orderCreated1 = new DateTime(2025, 01, 01, 12, 00, 00, DateTimeKind.Utc);
            var orderCreated2 = new DateTime(2025, 01, 01, 12, 10, 00, DateTimeKind.Utc);
            var orderCreated3 = new DateTime(2025, 10, 05, 13, 30, 00, DateTimeKind.Utc);

            modelBuilder.Entity<Order>().HasData(
                new { OrderId = 1, EmployeeId = 4, TableId = 1, CreatedAt = orderCreated1, ClosedAt = (DateTime?)null },
                new { OrderId = 2, EmployeeId = 5, TableId = 2, CreatedAt = orderCreated2, ClosedAt = (DateTime?)null },
                new { OrderId = 3, EmployeeId = 7, TableId = 3, CreatedAt = orderCreated3, ClosedAt = (DateTime?)null }
            );

            // ------------ OrderItems ------------
            modelBuilder.Entity<OrderItem>().HasData(
                new { OrderItemId = 1, OrderId = 1, MenuItemId = 1, Quantity = 1 },
                new { OrderItemId = 2, OrderId = 1, MenuItemId = 2, Quantity = 2 },
                new { OrderItemId = 3, OrderId = 2, MenuItemId = 3, Quantity = 1 },
                new { OrderItemId = 4, OrderId = 3, MenuItemId = 6, Quantity = 2 },
                new { OrderItemId = 5, OrderId = 3, MenuItemId = 7, Quantity = 1 },
                new { OrderItemId = 6, OrderId = 3, MenuItemId = 11, Quantity = 3 }
            );

            // ------------ Bookings ------------
            modelBuilder.Entity<Booking>().HasData(
                new { BookingId = 1, CustomerId = 1, RestaurantId = 2, EmployeeId = 7, Date = new DateOnly(2025, 10, 02), NumberOfGuests = 2, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null },
                new { BookingId = 2, CustomerId = 2, RestaurantId = 1, EmployeeId = 5, Date = new DateOnly(2025, 01, 03), NumberOfGuests = 4, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null },
                new { BookingId = 3, CustomerId = 1, RestaurantId = 1, EmployeeId = 4, Date = new DateOnly(2025, 01, 05), NumberOfGuests = 3, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null },
                new { BookingId = 4, CustomerId = 2, RestaurantId = 1, EmployeeId = 5, Date = new DateOnly(2025, 01, 07), NumberOfGuests = 2, Type = Booking.BookingType.Takeaway, Delivery = Booking.DeliveryService.Foodora },
                new { BookingId = 5, CustomerId = 1, RestaurantId = 1, EmployeeId = 4, Date = new DateOnly(2025, 01, 10), NumberOfGuests = 6, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null },
                new { BookingId = 6, CustomerId = 2, RestaurantId = 2, EmployeeId = 7, Date = new DateOnly(2025, 10, 06), NumberOfGuests = 4, Type = Booking.BookingType.Dinner, Delivery = (Booking.DeliveryService?)null }
            );

            // ------------ Logging ------------
            modelBuilder.Entity<Logging>().HasData(
                new { LoggingId = 1, EmployeeId = 4, DateTime = orderCreated1.AddMinutes(5), Module = Logging.LoggingModule.Order, Event = "Skapade Order #1" },
                new { LoggingId = 2, EmployeeId = 5, DateTime = orderCreated2.AddMinutes(3), Module = Logging.LoggingModule.Booking, Event = "Bekräftade Booking #1" }
            );
        }
    }
}
