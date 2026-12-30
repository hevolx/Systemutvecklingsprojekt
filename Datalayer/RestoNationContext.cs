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

        /// <summary>
        /// Gör det möjligt att välja databas utifrån, t.ex. SQLite i webbversionen (WebGUI).
        /// Är den inte satt används SQL Server som tidigare.
        /// </summary>
        public static Action<DbContextOptionsBuilder>? Configure { get; set; }

        /// <summary>
        /// Valfria konventioner för en annan databas, t.ex. decimal som REAL i SQLite
        /// (som annars inte kan summera decimal). Används inte av SQL Server.
        /// </summary>
        public static Action<ModelConfigurationBuilder>? ConfigureConventionsHook { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            ConfigureConventionsHook?.Invoke(configurationBuilder);
        }

        // Skapar en connection till databasen
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (Configure != null)
            {
                Configure(optionsBuilder);
            }
            else
            {
                UseSqlServer(optionsBuilder);
            }
            base.OnConfiguring(optionsBuilder);
        }

        // Egen metod så att SqlServer-providern bara laddas när den faktiskt används
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void UseSqlServer(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=sqlutb2-db.hb.se,56077;Database=suht2508;User Id=suht2508;Password=AMV061;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
            .ToTable("Employees") // namnet som efterfrågas
            .HasDiscriminator<string>("EmployeeType")
            .HasValue<Waiter>("Waiter")
            .HasValue<RestaurantManager>("RestaurantManager")
            .HasValue<Admin>("Admin");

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

            // Table -> Bookings (nya relationen)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Table)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TableId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restaurant -> Tables
            modelBuilder.Entity<Table>()
                .HasOne(t => t.Restaurant)
                .WithMany(r => r.Tables)
                .HasForeignKey(t => t.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Table -> Orders (TableId kan vara null för Takeaway)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Table)
                .WithMany(t => t.Orders)
                .HasForeignKey(o => o.TableId)
                .IsRequired(false) // Tillåt null för Takeaway-bokningar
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
                .WithMany()
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee -> Bookings (bokningar skapade av anställd)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Employee)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // ------------ Regions ------------
            modelBuilder.Entity<Region>().HasData(
                new { RegionId = 1, Name = "Norr" },
                new { RegionId = 2, Name = "Öst" },
                new { RegionId = 3, Name = "Väst" },
                new { RegionId = 4, Name = "Syd" }
            );

            // ------------ Restaurants ------------
            modelBuilder.Entity<Restaurant>().HasData(

                #region Norr
                new { RestaurantId = 1, RegionId = 1, Name = "RestoNation N1", Address = "Hamngatan 3, Uppsala", OpeningHours = "10-23" },
                new { RestaurantId = 2, RegionId = 1, Name = "RestoNation N2", Address = "Storgatan 21, Stockholm", OpeningHours = "10-23" },
                #endregion

                #region Öst
                new { RestaurantId = 3, RegionId = 2, Name = "RestoNation O1", Address = "Fjällgåtan 7, Åre", OpeningHours = "10-23" },
                new { RestaurantId = 4, RegionId = 2, Name = "RestoNation O2", Address = "Storstugan 4, Vemdalen", OpeningHours = "10-23" },
                new { RestaurantId = 5, RegionId = 2, Name = "RestoNation O3", Address = "Brektsgatan 6, Åre", OpeningHours = "10-23" },
                new { RestaurantId = 6, RegionId = 2, Name = "RestoNation O4", Address = "Baldervägen 3, Skalet", OpeningHours = "10-23" },
                new { RestaurantId = 7, RegionId = 2, Name = "RestoNation O5", Address = "Jupitergatan 10, Åre", OpeningHours = "10-23" },
                new { RestaurantId = 8, RegionId = 2, Name = "RestoNation O6", Address = "Aletorp 11, Vemdalen", OpeningHours = "10-23" },
                new { RestaurantId = 9, RegionId = 2, Name = "RestoNation O7", Address = "Östervägen 12, Åre", OpeningHours = "10-23" },
            #endregion

                #region Väst
                new { RestaurantId = 10, RegionId = 3, Name = "RestoNation V1", Address = "Bruksbyvägen 22, Bollebygd", OpeningHours = "10-23" },
                new { RestaurantId = 11, RegionId = 3, Name = "RestoNation V2", Address = "Sturevägen 9, Göteborg", OpeningHours = "10-23" },
                new { RestaurantId = 12, RegionId = 3, Name = "RestoNation V3", Address = "Gattorget 1, Borås", OpeningHours = "10-23" },
                new { RestaurantId = 13, RegionId = 3, Name = "RestoNation V4", Address = "Alexandervägen 10, Göteborg", OpeningHours = "10-23" },
                new { RestaurantId = 14, RegionId = 3, Name = "RestoNation V5", Address = "Västragötegatan 13, Göteborg", OpeningHours = "10-23" },
                #endregion

                #region Syd
                new { RestaurantId = 15, RegionId = 4, Name = "RestoNation S1", Address = "Citronévägen 55, Malmö", OpeningHours = "10-23" },
                new { RestaurantId = 16, RegionId = 4, Name = "RestoNation S2", Address = "Sundagatan 12, Ljungby", OpeningHours = "10-23" },
                new { RestaurantId = 17, RegionId = 4, Name = "RestoNation S3", Address = "Rakelspektakel 2, Kalmar", OpeningHours = "10-23" },
                new { RestaurantId = 18, RegionId = 4, Name = "RestoNation S4", Address = "Velandagatan 5, Helsingborg", OpeningHours = "10-23" }
                #endregion
            );

            // ------------ Employees (TPH) ------------
            modelBuilder.Entity<Employee>().HasData(
                new
                {
                    EmployeeId = 1,
                    FirstName = "Petra",
                    LastName = "Mede",
                    PhoneNumber = "0701000001",
                    Email = "petra.mede@restonation.se",
                    RestaurantId = 1,
                    EmployeeType = "RestaurantManager",
                    PasswordSalt = Convert.FromBase64String("t+Il6zeMctlQZ89LxYwtOw=="),
                    PasswordHash = Convert.FromBase64String("PbfTTdUek4fQXhjCfufO5AV4MDalMsiOvbVnEn1FWm4=")
                },
                new
                {
                    EmployeeId = 2,
                    FirstName = "Lars",
                    LastName = "Nilsson",
                    PhoneNumber = "0701000002",
                    Email = "lars.nilsson@restonation.se",
                    RestaurantId = 1,
                    EmployeeType = "RestaurantManager",
                    PasswordSalt = Convert.FromBase64String("oECpZvG2GhEL4pJDbyq3Gg=="),
                    PasswordHash = Convert.FromBase64String("GRkEvlLlolzmVRwo37ChsU7KhyhlrjUmQXhy94pFmbc=")
                },
                new
                {
                    EmployeeId = 3,
                    FirstName = "Eva",
                    LastName = "Johansson",
                    PhoneNumber = "0701000003",
                    Email = "eva.johansson@restonation.se",
                    RestaurantId = 1,
                    EmployeeType = "RestaurantManager",
                    PasswordSalt = Convert.FromBase64String("Ipim5wnagGBvD5rMPKi/VQ=="),
                    PasswordHash = Convert.FromBase64String("ZKlmWr3YoIW2xIzfTp19d5JEnLnGvTOygYEnY8Kbn6o=")
                },
                new
                {
                    EmployeeId = 4,
                    FirstName = "Oskar",
                    LastName = "Lind",
                    PhoneNumber = "0701000004",
                    Email = "oskar.lind@restonation.se",
                    RestaurantId = 1,
                    EmployeeType = "Waiter",
                    PasswordSalt = Convert.FromBase64String("In0GqYwXeAuF5/dFKgR2Lg=="),
                    PasswordHash = Convert.FromBase64String("4/yVgccoXa5lDtX+6VbR+LMDSaG5jtVVEPEMdEtVmRA=")
                },
                new
                {
                    EmployeeId = 5,
                    FirstName = "Maria",
                    LastName = "Svensson",
                    PhoneNumber = "0701000005",
                    Email = "maria.svensson@restonation.se",
                    RestaurantId = 1,
                    EmployeeType = "Waiter",
                    PasswordSalt = Convert.FromBase64String("nRe899hbs9oecgIUxPA4GA=="),
                    PasswordHash = Convert.FromBase64String("2qSs0ILFJ37jGBKKtSGRfPYrpxv1QgLmsWFr6HIvl0k=")
                },
                new
                {
                    EmployeeId = 6,
                    FirstName = "Love",
                    LastName = "Holmgren",
                    PhoneNumber = "0723010845",
                    Email = "love@restonation.se",
                    RestaurantId = 2,
                    EmployeeType = "Admin",
                    PasswordSalt = Convert.FromBase64String("BtMtYZY4UrOidpch3dsGzQ=="),
                    PasswordHash = Convert.FromBase64String("VnlBH58U6MK3cCp5b1d6fRNG5iQKNXbSBUgSoeKEhto="),
                }
            );

            // ------------ Customers ------------
            modelBuilder.Entity<Customer>().HasData(
                new
                {
                    CustomerId = 1,
                    FirstName = "Drop-in",
                    LastName = "kund",
                    PhoneNumber = "0000000000",
                    Email = (string?)null,
                    LoyaltyLevel = Customer.Loyalty.None,
                    LoyaltyPoints = -1,
                    RestaurantId = 1,  // Hemmarestaurang
                    IsLoyaltyMember = false,
                    // Drop-in kunder är inte medlemmar initialt
                }
            );

            // ------------ Tables ------------
            // OBS: Din enum heter Table.Status – inte Table.TableStatus
            // Unika randomiserade positioner per restaurang (8 kolumner, 7 rader)
            modelBuilder.Entity<Table>().HasData(
                #region RestoNation N1 (RestaurantId = 1) - 18 bord
                new { TableId = 1, RestaurantId = 1, NumberOfSeats = 2, GridRow = 0, GridColumn = 2 },
                new { TableId = 2, RestaurantId = 1, NumberOfSeats = 2, GridRow = 3, GridColumn = 5 },
                new { TableId = 3, RestaurantId = 1, NumberOfSeats = 2, GridRow = 6, GridColumn = 1 },
                new { TableId = 4, RestaurantId = 1, NumberOfSeats = 2, GridRow = 2, GridColumn = 7 },
                new { TableId = 5, RestaurantId = 1, NumberOfSeats = 2, GridRow = 4, GridColumn = 3 },
                new { TableId = 6, RestaurantId = 1, NumberOfSeats = 2, GridRow = 1, GridColumn = 5 },
                new { TableId = 7, RestaurantId = 1, NumberOfSeats = 4, GridRow = 3, GridColumn = 0 },
                new { TableId = 8, RestaurantId = 1, NumberOfSeats = 4, GridRow = 5, GridColumn = 4 },
                new { TableId = 9, RestaurantId = 1, NumberOfSeats = 4, GridRow = 1, GridColumn = 1 },
                new { TableId = 10, RestaurantId = 1, NumberOfSeats = 4, GridRow = 4, GridColumn = 6 },
                new { TableId = 11, RestaurantId = 1, NumberOfSeats = 4, GridRow = 2, GridColumn = 3 },
                new { TableId = 12, RestaurantId = 1, NumberOfSeats = 4, GridRow = 6, GridColumn = 5 },
                new { TableId = 13, RestaurantId = 1, NumberOfSeats = 4, GridRow = 0, GridColumn = 6 },
                new { TableId = 14, RestaurantId = 1, NumberOfSeats = 4, GridRow = 5, GridColumn = 1 },
                new { TableId = 15, RestaurantId = 1, NumberOfSeats = 8, GridRow = 2, GridColumn = 0 },
                new { TableId = 16, RestaurantId = 1, NumberOfSeats = 8, GridRow = 4, GridColumn = 1 },
                new { TableId = 17, RestaurantId = 1, NumberOfSeats = 8, GridRow = 6, GridColumn = 7 },
                new { TableId = 18, RestaurantId = 1, NumberOfSeats = 8, GridRow = 1, GridColumn = 7 },
                #endregion

                #region RestoNation N2 (RestaurantId = 2) - 22 bord
                new { TableId = 19, RestaurantId = 2, NumberOfSeats = 2, GridRow = 2, GridColumn = 4 },
                new { TableId = 20, RestaurantId = 2, NumberOfSeats = 2, GridRow = 5, GridColumn = 2 },
                new { TableId = 21, RestaurantId = 2, NumberOfSeats = 2, GridRow = 0, GridColumn = 7 },
                new { TableId = 22, RestaurantId = 2, NumberOfSeats = 2, GridRow = 4, GridColumn = 0 },
                new { TableId = 23, RestaurantId = 2, NumberOfSeats = 2, GridRow = 6, GridColumn = 4 },
                new { TableId = 24, RestaurantId = 2, NumberOfSeats = 2, GridRow = 1, GridColumn = 3 },
                new { TableId = 25, RestaurantId = 2, NumberOfSeats = 2, GridRow = 3, GridColumn = 6 },
                new { TableId = 26, RestaurantId = 2, NumberOfSeats = 2, GridRow = 5, GridColumn = 6 },
                new { TableId = 27, RestaurantId = 2, NumberOfSeats = 4, GridRow = 0, GridColumn = 1 },
                new { TableId = 28, RestaurantId = 2, NumberOfSeats = 4, GridRow = 2, GridColumn = 6 },
                new { TableId = 29, RestaurantId = 2, NumberOfSeats = 4, GridRow = 3, GridColumn = 2 },
                new { TableId = 30, RestaurantId = 2, NumberOfSeats = 4, GridRow = 4, GridColumn = 5 },
                new { TableId = 31, RestaurantId = 2, NumberOfSeats = 4, GridRow = 1, GridColumn = 6 },
                new { TableId = 32, RestaurantId = 2, NumberOfSeats = 4, GridRow = 6, GridColumn = 0 },
                new { TableId = 33, RestaurantId = 2, NumberOfSeats = 4, GridRow = 5, GridColumn = 0 },
                new { TableId = 34, RestaurantId = 2, NumberOfSeats = 4, GridRow = 2, GridColumn = 1 },
                new { TableId = 35, RestaurantId = 2, NumberOfSeats = 8, GridRow = 0, GridColumn = 4 },
                new { TableId = 36, RestaurantId = 2, NumberOfSeats = 8, GridRow = 3, GridColumn = 4 },
                new { TableId = 37, RestaurantId = 2, NumberOfSeats = 8, GridRow = 4, GridColumn = 2 },
                new { TableId = 38, RestaurantId = 2, NumberOfSeats = 8, GridRow = 1, GridColumn = 0 },
                new { TableId = 39, RestaurantId = 2, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                new { TableId = 40, RestaurantId = 2, NumberOfSeats = 8, GridRow = 5, GridColumn = 7 },
                #endregion

                #region RestoNation O1 (RestaurantId = 3) - 24 bord
                new { TableId = 41, RestaurantId = 3, NumberOfSeats = 2, GridRow = 1, GridColumn = 4 },
                new { TableId = 42, RestaurantId = 3, NumberOfSeats = 2, GridRow = 4, GridColumn = 7 },
                new { TableId = 43, RestaurantId = 3, NumberOfSeats = 2, GridRow = 6, GridColumn = 2 },
                new { TableId = 44, RestaurantId = 3, NumberOfSeats = 2, GridRow = 0, GridColumn = 5 },
                new { TableId = 45, RestaurantId = 3, NumberOfSeats = 2, GridRow = 3, GridColumn = 1 },
                new { TableId = 46, RestaurantId = 3, NumberOfSeats = 2, GridRow = 5, GridColumn = 5 },
                new { TableId = 47, RestaurantId = 3, NumberOfSeats = 2, GridRow = 2, GridColumn = 3 },
                new { TableId = 48, RestaurantId = 3, NumberOfSeats = 2, GridRow = 4, GridColumn = 1 },
                new { TableId = 49, RestaurantId = 3, NumberOfSeats = 4, GridRow = 0, GridColumn = 2 },
                new { TableId = 50, RestaurantId = 3, NumberOfSeats = 4, GridRow = 2, GridColumn = 0 },
                new { TableId = 51, RestaurantId = 3, NumberOfSeats = 4, GridRow = 3, GridColumn = 5 },
                new { TableId = 52, RestaurantId = 3, NumberOfSeats = 4, GridRow = 5, GridColumn = 2 },
                new { TableId = 53, RestaurantId = 3, NumberOfSeats = 4, GridRow = 1, GridColumn = 7 },
                new { TableId = 54, RestaurantId = 3, NumberOfSeats = 4, GridRow = 6, GridColumn = 4 },
                new { TableId = 55, RestaurantId = 3, NumberOfSeats = 4, GridRow = 2, GridColumn = 6 },
                new { TableId = 56, RestaurantId = 3, NumberOfSeats = 4, GridRow = 4, GridColumn = 4 },
                new { TableId = 57, RestaurantId = 3, NumberOfSeats = 4, GridRow = 0, GridColumn = 0 },
                new { TableId = 58, RestaurantId = 3, NumberOfSeats = 4, GridRow = 3, GridColumn = 3 },
                new { TableId = 59, RestaurantId = 3, NumberOfSeats = 8, GridRow = 1, GridColumn = 2 },
                new { TableId = 60, RestaurantId = 3, NumberOfSeats = 8, GridRow = 5, GridColumn = 0 },
                new { TableId = 61, RestaurantId = 3, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                new { TableId = 62, RestaurantId = 3, NumberOfSeats = 8, GridRow = 2, GridColumn = 5 },
                new { TableId = 63, RestaurantId = 3, NumberOfSeats = 8, GridRow = 4, GridColumn = 3 },
                new { TableId = 64, RestaurantId = 3, NumberOfSeats = 8, GridRow = 0, GridColumn = 7 },
                #endregion

                #region RestoNation O2 (RestaurantId = 4) - 42 bord
                new { TableId = 65, RestaurantId = 4, NumberOfSeats = 2, GridRow = 0, GridColumn = 3 },
                new { TableId = 66, RestaurantId = 4, NumberOfSeats = 2, GridRow = 2, GridColumn = 2 },
                new { TableId = 67, RestaurantId = 4, NumberOfSeats = 2, GridRow = 1, GridColumn = 5 },
                new { TableId = 68, RestaurantId = 4, NumberOfSeats = 2, GridRow = 4, GridColumn = 6 },
                new { TableId = 69, RestaurantId = 4, NumberOfSeats = 2, GridRow = 6, GridColumn = 3 },
                new { TableId = 70, RestaurantId = 4, NumberOfSeats = 2, GridRow = 3, GridColumn = 7 },
                new { TableId = 71, RestaurantId = 4, NumberOfSeats = 2, GridRow = 5, GridColumn = 1 },
                new { TableId = 72, RestaurantId = 4, NumberOfSeats = 2, GridRow = 2, GridColumn = 7 },
                new { TableId = 73, RestaurantId = 4, NumberOfSeats = 2, GridRow = 1, GridColumn = 1 },
                new { TableId = 74, RestaurantId = 4, NumberOfSeats = 2, GridRow = 4, GridColumn = 2 },
                new { TableId = 75, RestaurantId = 4, NumberOfSeats = 2, GridRow = 6, GridColumn = 5 },
                new { TableId = 76, RestaurantId = 4, NumberOfSeats = 2, GridRow = 3, GridColumn = 0 },
                new { TableId = 77, RestaurantId = 4, NumberOfSeats = 4, GridRow = 0, GridColumn = 0 },
                new { TableId = 78, RestaurantId = 4, NumberOfSeats = 4, GridRow = 5, GridColumn = 4 },
                new { TableId = 79, RestaurantId = 4, NumberOfSeats = 4, GridRow = 2, GridColumn = 4 },
                new { TableId = 80, RestaurantId = 4, NumberOfSeats = 4, GridRow = 1, GridColumn = 3 },
                new { TableId = 81, RestaurantId = 4, NumberOfSeats = 4, GridRow = 4, GridColumn = 0 },
                new { TableId = 82, RestaurantId = 4, NumberOfSeats = 4, GridRow = 3, GridColumn = 4 },
                new { TableId = 83, RestaurantId = 4, NumberOfSeats = 4, GridRow = 6, GridColumn = 1 },
                new { TableId = 84, RestaurantId = 4, NumberOfSeats = 4, GridRow = 0, GridColumn = 6 },
                new { TableId = 85, RestaurantId = 4, NumberOfSeats = 4, GridRow = 5, GridColumn = 7 },
                new { TableId = 86, RestaurantId = 4, NumberOfSeats = 4, GridRow = 1, GridColumn = 7 },
                new { TableId = 87, RestaurantId = 4, NumberOfSeats = 4, GridRow = 3, GridColumn = 2 },
                new { TableId = 88, RestaurantId = 4, NumberOfSeats = 4, GridRow = 2, GridColumn = 5 },
                new { TableId = 89, RestaurantId = 4, NumberOfSeats = 4, GridRow = 4, GridColumn = 4 },
                new { TableId = 90, RestaurantId = 4, NumberOfSeats = 4, GridRow = 6, GridColumn = 7 },
                new { TableId = 91, RestaurantId = 4, NumberOfSeats = 4, GridRow = 0, GridColumn = 1 },
                new { TableId = 92, RestaurantId = 4, NumberOfSeats = 4, GridRow = 5, GridColumn = 2 },
                new { TableId = 93, RestaurantId = 4, NumberOfSeats = 4, GridRow = 2, GridColumn = 0 },
                new { TableId = 94, RestaurantId = 4, NumberOfSeats = 4, GridRow = 4, GridColumn = 5 },
                new { TableId = 95, RestaurantId = 4, NumberOfSeats = 4, GridRow = 6, GridColumn = 0 },
                new { TableId = 96, RestaurantId = 4, NumberOfSeats = 4, GridRow = 1, GridColumn = 6 },
                new { TableId = 97, RestaurantId = 4, NumberOfSeats = 8, GridRow = 0, GridColumn = 4 },
                new { TableId = 98, RestaurantId = 4, NumberOfSeats = 8, GridRow = 3, GridColumn = 5 },
                new { TableId = 99, RestaurantId = 4, NumberOfSeats = 8, GridRow = 2, GridColumn = 1 },
                new { TableId = 100, RestaurantId = 4, NumberOfSeats = 8, GridRow = 5, GridColumn = 3 },
                new { TableId = 101, RestaurantId = 4, NumberOfSeats = 8, GridRow = 1, GridColumn = 0 },
                new { TableId = 102, RestaurantId = 4, NumberOfSeats = 8, GridRow = 4, GridColumn = 7 },
                new { TableId = 103, RestaurantId = 4, NumberOfSeats = 8, GridRow = 6, GridColumn = 4 },
                new { TableId = 104, RestaurantId = 4, NumberOfSeats = 8, GridRow = 3, GridColumn = 6 },
                new { TableId = 105, RestaurantId = 4, NumberOfSeats = 8, GridRow = 1, GridColumn = 4 },
                new { TableId = 106, RestaurantId = 4, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                #endregion

                #region RestoNation O3 (RestaurantId = 5) - 18 bord
                new { TableId = 107, RestaurantId = 5, NumberOfSeats = 2, GridRow = 0, GridColumn = 3 },
                new { TableId = 108, RestaurantId = 5, NumberOfSeats = 2, GridRow = 3, GridColumn = 4 },
                new { TableId = 109, RestaurantId = 5, NumberOfSeats = 2, GridRow = 6, GridColumn = 1 },
                new { TableId = 110, RestaurantId = 5, NumberOfSeats = 2, GridRow = 2, GridColumn = 6 },
                new { TableId = 111, RestaurantId = 5, NumberOfSeats = 2, GridRow = 4, GridColumn = 0 },
                new { TableId = 112, RestaurantId = 5, NumberOfSeats = 2, GridRow = 5, GridColumn = 5 },
                new { TableId = 113, RestaurantId = 5, NumberOfSeats = 4, GridRow = 1, GridColumn = 2 },
                new { TableId = 114, RestaurantId = 5, NumberOfSeats = 4, GridRow = 4, GridColumn = 3 },
                new { TableId = 115, RestaurantId = 5, NumberOfSeats = 4, GridRow = 2, GridColumn = 0 },
                new { TableId = 116, RestaurantId = 5, NumberOfSeats = 4, GridRow = 5, GridColumn = 2 },
                new { TableId = 117, RestaurantId = 5, NumberOfSeats = 4, GridRow = 0, GridColumn = 5 },
                new { TableId = 118, RestaurantId = 5, NumberOfSeats = 4, GridRow = 3, GridColumn = 6 },
                new { TableId = 119, RestaurantId = 5, NumberOfSeats = 4, GridRow = 6, GridColumn = 4 },
                new { TableId = 120, RestaurantId = 5, NumberOfSeats = 4, GridRow = 1, GridColumn = 5 },
                new { TableId = 121, RestaurantId = 5, NumberOfSeats = 8, GridRow = 2, GridColumn = 3 },
                new { TableId = 122, RestaurantId = 5, NumberOfSeats = 8, GridRow = 4, GridColumn = 6 },
                new { TableId = 123, RestaurantId = 5, NumberOfSeats = 8, GridRow = 5, GridColumn = 0 },
                new { TableId = 124, RestaurantId = 5, NumberOfSeats = 8, GridRow = 6, GridColumn = 7 },
                #endregion

                #region RestoNation O4 (RestaurantId = 6) - 14 bord
                new { TableId = 125, RestaurantId = 6, NumberOfSeats = 2, GridRow = 1, GridColumn = 3 },
                new { TableId = 126, RestaurantId = 6, NumberOfSeats = 2, GridRow = 4, GridColumn = 5 },
                new { TableId = 127, RestaurantId = 6, NumberOfSeats = 2, GridRow = 6, GridColumn = 0 },
                new { TableId = 128, RestaurantId = 6, NumberOfSeats = 2, GridRow = 2, GridColumn = 7 },
                new { TableId = 129, RestaurantId = 6, NumberOfSeats = 4, GridRow = 0, GridColumn = 2 },
                new { TableId = 130, RestaurantId = 6, NumberOfSeats = 4, GridRow = 3, GridColumn = 1 },
                new { TableId = 131, RestaurantId = 6, NumberOfSeats = 4, GridRow = 5, GridColumn = 6 },
                new { TableId = 132, RestaurantId = 6, NumberOfSeats = 4, GridRow = 2, GridColumn = 3 },
                new { TableId = 133, RestaurantId = 6, NumberOfSeats = 4, GridRow = 4, GridColumn = 2 },
                new { TableId = 134, RestaurantId = 6, NumberOfSeats = 4, GridRow = 6, GridColumn = 5 },
                new { TableId = 135, RestaurantId = 6, NumberOfSeats = 4, GridRow = 1, GridColumn = 6 },
                new { TableId = 136, RestaurantId = 6, NumberOfSeats = 8, GridRow = 0, GridColumn = 0 },
                new { TableId = 137, RestaurantId = 6, NumberOfSeats = 8, GridRow = 3, GridColumn = 4 },
                new { TableId = 138, RestaurantId = 6, NumberOfSeats = 8, GridRow = 5, GridColumn = 2 },
                #endregion

                #region RestoNation O5 (RestaurantId = 7) - 16 bord
                new { TableId = 139, RestaurantId = 7, NumberOfSeats = 2, GridRow = 0, GridColumn = 4 },
                new { TableId = 140, RestaurantId = 7, NumberOfSeats = 2, GridRow = 3, GridColumn = 2 },
                new { TableId = 141, RestaurantId = 7, NumberOfSeats = 2, GridRow = 6, GridColumn = 6 },
                new { TableId = 142, RestaurantId = 7, NumberOfSeats = 2, GridRow = 2, GridColumn = 1 },
                new { TableId = 143, RestaurantId = 7, NumberOfSeats = 2, GridRow = 4, GridColumn = 4 },
                new { TableId = 144, RestaurantId = 7, NumberOfSeats = 2, GridRow = 1, GridColumn = 5 },
                new { TableId = 145, RestaurantId = 7, NumberOfSeats = 4, GridRow = 5, GridColumn = 1 },
                new { TableId = 146, RestaurantId = 7, NumberOfSeats = 4, GridRow = 2, GridColumn = 5 },
                new { TableId = 147, RestaurantId = 7, NumberOfSeats = 4, GridRow = 4, GridColumn = 0 },
                new { TableId = 148, RestaurantId = 7, NumberOfSeats = 4, GridRow = 0, GridColumn = 7 },
                new { TableId = 149, RestaurantId = 7, NumberOfSeats = 4, GridRow = 3, GridColumn = 5 },
                new { TableId = 150, RestaurantId = 7, NumberOfSeats = 4, GridRow = 6, GridColumn = 3 },
                new { TableId = 151, RestaurantId = 7, NumberOfSeats = 4, GridRow = 1, GridColumn = 0 },
                new { TableId = 152, RestaurantId = 7, NumberOfSeats = 8, GridRow = 0, GridColumn = 1 },
                new { TableId = 153, RestaurantId = 7, NumberOfSeats = 8, GridRow = 5, GridColumn = 4 },
                new { TableId = 154, RestaurantId = 7, NumberOfSeats = 8, GridRow = 4, GridColumn = 6 },
                #endregion

                #region RestoNation O6 (RestaurantId = 8) - 22 bord
                new { TableId = 155, RestaurantId = 8, NumberOfSeats = 2, GridRow = 2, GridColumn = 4 },
                new { TableId = 156, RestaurantId = 8, NumberOfSeats = 2, GridRow = 0, GridColumn = 6 },
                new { TableId = 157, RestaurantId = 8, NumberOfSeats = 2, GridRow = 4, GridColumn = 1 },
                new { TableId = 158, RestaurantId = 8, NumberOfSeats = 2, GridRow = 6, GridColumn = 5 },
                new { TableId = 159, RestaurantId = 8, NumberOfSeats = 2, GridRow = 1, GridColumn = 2 },
                new { TableId = 160, RestaurantId = 8, NumberOfSeats = 2, GridRow = 3, GridColumn = 6 },
                new { TableId = 161, RestaurantId = 8, NumberOfSeats = 2, GridRow = 5, GridColumn = 3 },
                new { TableId = 162, RestaurantId = 8, NumberOfSeats = 2, GridRow = 2, GridColumn = 7 },
                new { TableId = 163, RestaurantId = 8, NumberOfSeats = 2, GridRow = 4, GridColumn = 5 },
                new { TableId = 164, RestaurantId = 8, NumberOfSeats = 2, GridRow = 6, GridColumn = 0 },
                new { TableId = 165, RestaurantId = 8, NumberOfSeats = 4, GridRow = 0, GridColumn = 1 },
                new { TableId = 166, RestaurantId = 8, NumberOfSeats = 4, GridRow = 3, GridColumn = 2 },
                new { TableId = 167, RestaurantId = 8, NumberOfSeats = 4, GridRow = 5, GridColumn = 5 },
                new { TableId = 168, RestaurantId = 8, NumberOfSeats = 4, GridRow = 1, GridColumn = 7 },
                new { TableId = 169, RestaurantId = 8, NumberOfSeats = 4, GridRow = 6, GridColumn = 2 },
                new { TableId = 170, RestaurantId = 8, NumberOfSeats = 4, GridRow = 2, GridColumn = 0 },
                new { TableId = 171, RestaurantId = 8, NumberOfSeats = 8, GridRow = 1, GridColumn = 4 },
                new { TableId = 172, RestaurantId = 8, NumberOfSeats = 8, GridRow = 0, GridColumn = 3 },
                new { TableId = 173, RestaurantId = 8, NumberOfSeats = 8, GridRow = 3, GridColumn = 4 },
                new { TableId = 174, RestaurantId = 8, NumberOfSeats = 8, GridRow = 4, GridColumn = 3 },
                new { TableId = 175, RestaurantId = 8, NumberOfSeats = 8, GridRow = 5, GridColumn = 0 },
                new { TableId = 176, RestaurantId = 8, NumberOfSeats = 8, GridRow = 6, GridColumn = 7 },
                #endregion

                #region RestoNation O7 (RestaurantId = 9) - 20 bord
                new { TableId = 177, RestaurantId = 9, NumberOfSeats = 2, GridRow = 1, GridColumn = 3 },
                new { TableId = 178, RestaurantId = 9, NumberOfSeats = 2, GridRow = 4, GridColumn = 5 },
                new { TableId = 179, RestaurantId = 9, NumberOfSeats = 2, GridRow = 6, GridColumn = 1 },
                new { TableId = 180, RestaurantId = 9, NumberOfSeats = 2, GridRow = 0, GridColumn = 4 },
                new { TableId = 181, RestaurantId = 9, NumberOfSeats = 2, GridRow = 3, GridColumn = 0 },
                new { TableId = 182, RestaurantId = 9, NumberOfSeats = 2, GridRow = 5, GridColumn = 6 },
                new { TableId = 183, RestaurantId = 9, NumberOfSeats = 2, GridRow = 2, GridColumn = 6 },
                new { TableId = 184, RestaurantId = 9, NumberOfSeats = 2, GridRow = 4, GridColumn = 2 },
                new { TableId = 185, RestaurantId = 9, NumberOfSeats = 2, GridRow = 6, GridColumn = 4 },
                new { TableId = 186, RestaurantId = 9, NumberOfSeats = 4, GridRow = 0, GridColumn = 0 },
                new { TableId = 187, RestaurantId = 9, NumberOfSeats = 4, GridRow = 2, GridColumn = 2 },
                new { TableId = 188, RestaurantId = 9, NumberOfSeats = 4, GridRow = 1, GridColumn = 6 },
                new { TableId = 189, RestaurantId = 9, NumberOfSeats = 4, GridRow = 5, GridColumn = 1 },
                new { TableId = 190, RestaurantId = 9, NumberOfSeats = 4, GridRow = 3, GridColumn = 5 },
                new { TableId = 191, RestaurantId = 9, NumberOfSeats = 4, GridRow = 2, GridColumn = 4 },
                new { TableId = 192, RestaurantId = 9, NumberOfSeats = 4, GridRow = 4, GridColumn = 0 },
                new { TableId = 193, RestaurantId = 9, NumberOfSeats = 8, GridRow = 0, GridColumn = 7 },
                new { TableId = 194, RestaurantId = 9, NumberOfSeats = 8, GridRow = 3, GridColumn = 2 },
                new { TableId = 195, RestaurantId = 9, NumberOfSeats = 8, GridRow = 5, GridColumn = 4 },
                new { TableId = 196, RestaurantId = 9, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                #endregion

                #region RestoNation V1 (RestaurantId = 10) - 28 bord
                new { TableId = 197, RestaurantId = 10, NumberOfSeats = 2, GridRow = 0, GridColumn = 2 },
                new { TableId = 198, RestaurantId = 10, NumberOfSeats = 2, GridRow = 2, GridColumn = 5 },
                new { TableId = 199, RestaurantId = 10, NumberOfSeats = 2, GridRow = 4, GridColumn = 1 },
                new { TableId = 200, RestaurantId = 10, NumberOfSeats = 2, GridRow = 6, GridColumn = 3 },
                new { TableId = 201, RestaurantId = 10, NumberOfSeats = 2, GridRow = 1, GridColumn = 0 },
                new { TableId = 202, RestaurantId = 10, NumberOfSeats = 2, GridRow = 3, GridColumn = 4 },
                new { TableId = 203, RestaurantId = 10, NumberOfSeats = 2, GridRow = 5, GridColumn = 6 },
                new { TableId = 204, RestaurantId = 10, NumberOfSeats = 2, GridRow = 1, GridColumn = 7 },
                new { TableId = 205, RestaurantId = 10, NumberOfSeats = 2, GridRow = 3, GridColumn = 2 },
                new { TableId = 206, RestaurantId = 10, NumberOfSeats = 2, GridRow = 6, GridColumn = 5 },
                new { TableId = 207, RestaurantId = 10, NumberOfSeats = 4, GridRow = 0, GridColumn = 5 },
                new { TableId = 208, RestaurantId = 10, NumberOfSeats = 4, GridRow = 2, GridColumn = 0 },
                new { TableId = 209, RestaurantId = 10, NumberOfSeats = 4, GridRow = 4, GridColumn = 4 },
                new { TableId = 210, RestaurantId = 10, NumberOfSeats = 4, GridRow = 5, GridColumn = 3 },
                new { TableId = 211, RestaurantId = 10, NumberOfSeats = 4, GridRow = 2, GridColumn = 7 },
                new { TableId = 212, RestaurantId = 10, NumberOfSeats = 4, GridRow = 4, GridColumn = 6 },
                new { TableId = 213, RestaurantId = 10, NumberOfSeats = 4, GridRow = 0, GridColumn = 1 },
                new { TableId = 214, RestaurantId = 10, NumberOfSeats = 4, GridRow = 3, GridColumn = 6 },
                new { TableId = 215, RestaurantId = 10, NumberOfSeats = 4, GridRow = 6, GridColumn = 0 },
                new { TableId = 216, RestaurantId = 10, NumberOfSeats = 4, GridRow = 1, GridColumn = 4 },
                new { TableId = 217, RestaurantId = 10, NumberOfSeats = 8, GridRow = 0, GridColumn = 7 },
                new { TableId = 218, RestaurantId = 10, NumberOfSeats = 8, GridRow = 2, GridColumn = 2 },
                new { TableId = 219, RestaurantId = 10, NumberOfSeats = 8, GridRow = 4, GridColumn = 0 },
                new { TableId = 220, RestaurantId = 10, NumberOfSeats = 8, GridRow = 5, GridColumn = 1 },
                new { TableId = 221, RestaurantId = 10, NumberOfSeats = 8, GridRow = 1, GridColumn = 2 },
                new { TableId = 222, RestaurantId = 10, NumberOfSeats = 8, GridRow = 3, GridColumn = 7 },
                new { TableId = 223, RestaurantId = 10, NumberOfSeats = 8, GridRow = 5, GridColumn = 5 },
                new { TableId = 224, RestaurantId = 10, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                #endregion

                #region RestoNation V2 (RestaurantId = 11) - 17 bord
                new { TableId = 225, RestaurantId = 11, NumberOfSeats = 2, GridRow = 1, GridColumn = 1 },
                new { TableId = 226, RestaurantId = 11, NumberOfSeats = 2, GridRow = 3, GridColumn = 3 },
                new { TableId = 227, RestaurantId = 11, NumberOfSeats = 2, GridRow = 5, GridColumn = 5 },
                new { TableId = 228, RestaurantId = 11, NumberOfSeats = 2, GridRow = 0, GridColumn = 6 },
                new { TableId = 229, RestaurantId = 11, NumberOfSeats = 2, GridRow = 4, GridColumn = 1 },
                new { TableId = 230, RestaurantId = 11, NumberOfSeats = 4, GridRow = 2, GridColumn = 0 },
                new { TableId = 231, RestaurantId = 11, NumberOfSeats = 4, GridRow = 4, GridColumn = 4 },
                new { TableId = 232, RestaurantId = 11, NumberOfSeats = 4, GridRow = 6, GridColumn = 2 },
                new { TableId = 233, RestaurantId = 11, NumberOfSeats = 4, GridRow = 1, GridColumn = 4 },
                new { TableId = 234, RestaurantId = 11, NumberOfSeats = 4, GridRow = 3, GridColumn = 6 },
                new { TableId = 235, RestaurantId = 11, NumberOfSeats = 4, GridRow = 0, GridColumn = 2 },
                new { TableId = 236, RestaurantId = 11, NumberOfSeats = 4, GridRow = 5, GridColumn = 0 },
                new { TableId = 237, RestaurantId = 11, NumberOfSeats = 4, GridRow = 2, GridColumn = 5 },
                new { TableId = 238, RestaurantId = 11, NumberOfSeats = 8, GridRow = 0, GridColumn = 0 },
                new { TableId = 239, RestaurantId = 11, NumberOfSeats = 8, GridRow = 3, GridColumn = 0 },
                new { TableId = 240, RestaurantId = 11, NumberOfSeats = 8, GridRow = 6, GridColumn = 5 },
                new { TableId = 241, RestaurantId = 11, NumberOfSeats = 8, GridRow = 4, GridColumn = 7 },
                #endregion

                #region RestoNation V3 (RestaurantId = 12) - 16 bord
                new { TableId = 242, RestaurantId = 12, NumberOfSeats = 2, GridRow = 0, GridColumn = 3 },
                new { TableId = 243, RestaurantId = 12, NumberOfSeats = 2, GridRow = 2, GridColumn = 1 },
                new { TableId = 244, RestaurantId = 12, NumberOfSeats = 2, GridRow = 4, GridColumn = 5 },
                new { TableId = 245, RestaurantId = 12, NumberOfSeats = 2, GridRow = 6, GridColumn = 2 },
                new { TableId = 246, RestaurantId = 12, NumberOfSeats = 2, GridRow = 1, GridColumn = 6 },
                new { TableId = 247, RestaurantId = 12, NumberOfSeats = 2, GridRow = 3, GridColumn = 0 },
                new { TableId = 248, RestaurantId = 12, NumberOfSeats = 2, GridRow = 5, GridColumn = 4 },
                new { TableId = 249, RestaurantId = 12, NumberOfSeats = 4, GridRow = 1, GridColumn = 2 },
                new { TableId = 250, RestaurantId = 12, NumberOfSeats = 4, GridRow = 3, GridColumn = 4 },
                new { TableId = 251, RestaurantId = 12, NumberOfSeats = 4, GridRow = 5, GridColumn = 1 },
                new { TableId = 252, RestaurantId = 12, NumberOfSeats = 4, GridRow = 0, GridColumn = 5 },
                new { TableId = 253, RestaurantId = 12, NumberOfSeats = 4, GridRow = 2, GridColumn = 6 },
                new { TableId = 254, RestaurantId = 12, NumberOfSeats = 4, GridRow = 4, GridColumn = 0 },
                new { TableId = 255, RestaurantId = 12, NumberOfSeats = 8, GridRow = 2, GridColumn = 4 },
                new { TableId = 256, RestaurantId = 12, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                new { TableId = 257, RestaurantId = 12, NumberOfSeats = 8, GridRow = 0, GridColumn = 0 },
                #endregion

                #region RestoNation V4 (RestaurantId = 13) - 18 bord
                new { TableId = 258, RestaurantId = 13, NumberOfSeats = 2, GridRow = 1, GridColumn = 2 },
                new { TableId = 259, RestaurantId = 13, NumberOfSeats = 2, GridRow = 3, GridColumn = 5 },
                new { TableId = 260, RestaurantId = 13, NumberOfSeats = 2, GridRow = 5, GridColumn = 0 },
                new { TableId = 261, RestaurantId = 13, NumberOfSeats = 2, GridRow = 0, GridColumn = 6 },
                new { TableId = 262, RestaurantId = 13, NumberOfSeats = 2, GridRow = 4, GridColumn = 3 },
                new { TableId = 263, RestaurantId = 13, NumberOfSeats = 2, GridRow = 6, GridColumn = 4 },
                new { TableId = 264, RestaurantId = 13, NumberOfSeats = 2, GridRow = 2, GridColumn = 1 },
                new { TableId = 265, RestaurantId = 13, NumberOfSeats = 2, GridRow = 4, GridColumn = 6 },
                new { TableId = 266, RestaurantId = 13, NumberOfSeats = 4, GridRow = 0, GridColumn = 1 },
                new { TableId = 267, RestaurantId = 13, NumberOfSeats = 4, GridRow = 2, GridColumn = 4 },
                new { TableId = 268, RestaurantId = 13, NumberOfSeats = 4, GridRow = 4, GridColumn = 1 },
                new { TableId = 269, RestaurantId = 13, NumberOfSeats = 4, GridRow = 6, GridColumn = 5 },
                new { TableId = 270, RestaurantId = 13, NumberOfSeats = 4, GridRow = 1, GridColumn = 5 },
                new { TableId = 271, RestaurantId = 13, NumberOfSeats = 4, GridRow = 3, GridColumn = 2 },
                new { TableId = 272, RestaurantId = 13, NumberOfSeats = 8, GridRow = 0, GridColumn = 3 },
                new { TableId = 273, RestaurantId = 13, NumberOfSeats = 8, GridRow = 2, GridColumn = 6 },
                new { TableId = 274, RestaurantId = 13, NumberOfSeats = 8, GridRow = 5, GridColumn = 5 },
                new { TableId = 275, RestaurantId = 13, NumberOfSeats = 8, GridRow = 6, GridColumn = 1 },
                #endregion

                #region RestoNation V5 (RestaurantId = 14) - 11 bord
                new { TableId = 276, RestaurantId = 14, NumberOfSeats = 2, GridRow = 0, GridColumn = 2 },
                new { TableId = 277, RestaurantId = 14, NumberOfSeats = 2, GridRow = 2, GridColumn = 4 },
                new { TableId = 278, RestaurantId = 14, NumberOfSeats = 2, GridRow = 4, GridColumn = 1 },
                new { TableId = 279, RestaurantId = 14, NumberOfSeats = 2, GridRow = 6, GridColumn = 5 },
                new { TableId = 280, RestaurantId = 14, NumberOfSeats = 2, GridRow = 1, GridColumn = 6 },
                new { TableId = 281, RestaurantId = 14, NumberOfSeats = 2, GridRow = 3, GridColumn = 0 },
                new { TableId = 282, RestaurantId = 14, NumberOfSeats = 4, GridRow = 2, GridColumn = 1 },
                new { TableId = 283, RestaurantId = 14, NumberOfSeats = 4, GridRow = 4, GridColumn = 4 },
                new { TableId = 284, RestaurantId = 14, NumberOfSeats = 4, GridRow = 5, GridColumn = 2 },
                new { TableId = 285, RestaurantId = 14, NumberOfSeats = 4, GridRow = 0, GridColumn = 5 },
                new { TableId = 286, RestaurantId = 14, NumberOfSeats = 8, GridRow = 3, GridColumn = 5 },
                #endregion

                #region RestoNation S1 (RestaurantId = 15) - 29 bord
                new { TableId = 287, RestaurantId = 15, NumberOfSeats = 2, GridRow = 0, GridColumn = 1 },
                new { TableId = 288, RestaurantId = 15, NumberOfSeats = 2, GridRow = 2, GridColumn = 3 },
                new { TableId = 289, RestaurantId = 15, NumberOfSeats = 2, GridRow = 4, GridColumn = 5 },
                new { TableId = 290, RestaurantId = 15, NumberOfSeats = 2, GridRow = 6, GridColumn = 2 },
                new { TableId = 291, RestaurantId = 15, NumberOfSeats = 2, GridRow = 1, GridColumn = 5 },
                new { TableId = 292, RestaurantId = 15, NumberOfSeats = 2, GridRow = 3, GridColumn = 6 },
                new { TableId = 293, RestaurantId = 15, NumberOfSeats = 2, GridRow = 5, GridColumn = 0 },
                new { TableId = 294, RestaurantId = 15, NumberOfSeats = 2, GridRow = 2, GridColumn = 0 },
                new { TableId = 295, RestaurantId = 15, NumberOfSeats = 2, GridRow = 4, GridColumn = 2 },
                new { TableId = 296, RestaurantId = 15, NumberOfSeats = 2, GridRow = 6, GridColumn = 6 },
                new { TableId = 297, RestaurantId = 15, NumberOfSeats = 4, GridRow = 0, GridColumn = 4 },
                new { TableId = 298, RestaurantId = 15, NumberOfSeats = 4, GridRow = 1, GridColumn = 2 },
                new { TableId = 299, RestaurantId = 15, NumberOfSeats = 4, GridRow = 3, GridColumn = 2 },
                new { TableId = 300, RestaurantId = 15, NumberOfSeats = 4, GridRow = 2, GridColumn = 6 },
                new { TableId = 301, RestaurantId = 15, NumberOfSeats = 4, GridRow = 4, GridColumn = 0 },
                new { TableId = 302, RestaurantId = 15, NumberOfSeats = 4, GridRow = 5, GridColumn = 4 },
                new { TableId = 303, RestaurantId = 15, NumberOfSeats = 4, GridRow = 3, GridColumn = 4 },
                new { TableId = 304, RestaurantId = 15, NumberOfSeats = 4, GridRow = 1, GridColumn = 7 },
                new { TableId = 305, RestaurantId = 15, NumberOfSeats = 4, GridRow = 5, GridColumn = 6 },
                new { TableId = 306, RestaurantId = 15, NumberOfSeats = 4, GridRow = 0, GridColumn = 6 },
                new { TableId = 307, RestaurantId = 15, NumberOfSeats = 4, GridRow = 6, GridColumn = 0 },
                new { TableId = 308, RestaurantId = 15, NumberOfSeats = 4, GridRow = 4, GridColumn = 7 },
                new { TableId = 309, RestaurantId = 15, NumberOfSeats = 8, GridRow = 1, GridColumn = 0 },
                new { TableId = 310, RestaurantId = 15, NumberOfSeats = 8, GridRow = 2, GridColumn = 5 },
                new { TableId = 311, RestaurantId = 15, NumberOfSeats = 8, GridRow = 3, GridColumn = 0 },
                new { TableId = 312, RestaurantId = 15, NumberOfSeats = 8, GridRow = 5, GridColumn = 2 },
                new { TableId = 313, RestaurantId = 15, NumberOfSeats = 8, GridRow = 0, GridColumn = 7 },
                new { TableId = 314, RestaurantId = 15, NumberOfSeats = 8, GridRow = 6, GridColumn = 4 },
                new { TableId = 315, RestaurantId = 15, NumberOfSeats = 8, GridRow = 3, GridColumn = 7 },
                #endregion

                #region RestoNation S2 (RestaurantId = 16) - 22 bord
                new { TableId = 316, RestaurantId = 16, NumberOfSeats = 2, GridRow = 1, GridColumn = 1 },
                new { TableId = 317, RestaurantId = 16, NumberOfSeats = 2, GridRow = 3, GridColumn = 3 },
                new { TableId = 318, RestaurantId = 16, NumberOfSeats = 2, GridRow = 5, GridColumn = 5 },
                new { TableId = 319, RestaurantId = 16, NumberOfSeats = 2, GridRow = 0, GridColumn = 6 },
                new { TableId = 320, RestaurantId = 16, NumberOfSeats = 2, GridRow = 2, GridColumn = 2 },
                new { TableId = 321, RestaurantId = 16, NumberOfSeats = 2, GridRow = 4, GridColumn = 4 },
                new { TableId = 322, RestaurantId = 16, NumberOfSeats = 2, GridRow = 6, GridColumn = 1 },
                new { TableId = 323, RestaurantId = 16, NumberOfSeats = 2, GridRow = 2, GridColumn = 7 },
                new { TableId = 324, RestaurantId = 16, NumberOfSeats = 4, GridRow = 0, GridColumn = 2 },
                new { TableId = 325, RestaurantId = 16, NumberOfSeats = 4, GridRow = 1, GridColumn = 5 },
                new { TableId = 326, RestaurantId = 16, NumberOfSeats = 4, GridRow = 3, GridColumn = 0 },
                new { TableId = 327, RestaurantId = 16, NumberOfSeats = 4, GridRow = 4, GridColumn = 2 },
                new { TableId = 328, RestaurantId = 16, NumberOfSeats = 4, GridRow = 5, GridColumn = 0 },
                new { TableId = 329, RestaurantId = 16, NumberOfSeats = 4, GridRow = 6, GridColumn = 4 },
                new { TableId = 330, RestaurantId = 16, NumberOfSeats = 4, GridRow = 1, GridColumn = 3 },
                new { TableId = 331, RestaurantId = 16, NumberOfSeats = 4, GridRow = 4, GridColumn = 6 },
                new { TableId = 332, RestaurantId = 16, NumberOfSeats = 8, GridRow = 0, GridColumn = 4 },
                new { TableId = 333, RestaurantId = 16, NumberOfSeats = 8, GridRow = 2, GridColumn = 0 },
                new { TableId = 334, RestaurantId = 16, NumberOfSeats = 8, GridRow = 3, GridColumn = 5 },
                new { TableId = 335, RestaurantId = 16, NumberOfSeats = 8, GridRow = 5, GridColumn = 3 },
                new { TableId = 336, RestaurantId = 16, NumberOfSeats = 8, GridRow = 6, GridColumn = 6 },
                new { TableId = 337, RestaurantId = 16, NumberOfSeats = 8, GridRow = 1, GridColumn = 7 },
                #endregion

                #region RestoNation S3 (RestaurantId = 17) - 13 bord
                new { TableId = 338, RestaurantId = 17, NumberOfSeats = 2, GridRow = 0, GridColumn = 2 },
                new { TableId = 339, RestaurantId = 17, NumberOfSeats = 2, GridRow = 2, GridColumn = 4 },
                new { TableId = 340, RestaurantId = 17, NumberOfSeats = 2, GridRow = 4, GridColumn = 1 },
                new { TableId = 341, RestaurantId = 17, NumberOfSeats = 2, GridRow = 6, GridColumn = 5 },
                new { TableId = 342, RestaurantId = 17, NumberOfSeats = 2, GridRow = 1, GridColumn = 5 },
                new { TableId = 343, RestaurantId = 17, NumberOfSeats = 2, GridRow = 3, GridColumn = 0 },
                new { TableId = 344, RestaurantId = 17, NumberOfSeats = 2, GridRow = 5, GridColumn = 3 },
                new { TableId = 345, RestaurantId = 17, NumberOfSeats = 4, GridRow = 0, GridColumn = 5 },
                new { TableId = 346, RestaurantId = 17, NumberOfSeats = 4, GridRow = 2, GridColumn = 1 },
                new { TableId = 347, RestaurantId = 17, NumberOfSeats = 4, GridRow = 4, GridColumn = 4 },
                new { TableId = 348, RestaurantId = 17, NumberOfSeats = 4, GridRow = 6, GridColumn = 2 },
                new { TableId = 349, RestaurantId = 17, NumberOfSeats = 8, GridRow = 1, GridColumn = 3 },
                new { TableId = 350, RestaurantId = 17, NumberOfSeats = 8, GridRow = 3, GridColumn = 6 },
                #endregion

                #region RestoNation S4 (RestaurantId = 18) - 16 bord
                new { TableId = 351, RestaurantId = 18, NumberOfSeats = 2, GridRow = 1, GridColumn = 2 },
                new { TableId = 352, RestaurantId = 18, NumberOfSeats = 2, GridRow = 3, GridColumn = 4 },
                new { TableId = 353, RestaurantId = 18, NumberOfSeats = 2, GridRow = 5, GridColumn = 1 },
                new { TableId = 354, RestaurantId = 18, NumberOfSeats = 2, GridRow = 0, GridColumn = 6 },
                new { TableId = 355, RestaurantId = 18, NumberOfSeats = 2, GridRow = 2, GridColumn = 1 },
                new { TableId = 356, RestaurantId = 18, NumberOfSeats = 2, GridRow = 4, GridColumn = 3 },
                new { TableId = 357, RestaurantId = 18, NumberOfSeats = 2, GridRow = 6, GridColumn = 5 },
                new { TableId = 358, RestaurantId = 18, NumberOfSeats = 2, GridRow = 2, GridColumn = 6 },
                new { TableId = 359, RestaurantId = 18, NumberOfSeats = 4, GridRow = 0, GridColumn = 1 },
                new { TableId = 360, RestaurantId = 18, NumberOfSeats = 4, GridRow = 1, GridColumn = 5 },
                new { TableId = 361, RestaurantId = 18, NumberOfSeats = 4, GridRow = 3, GridColumn = 2 },
                new { TableId = 362, RestaurantId = 18, NumberOfSeats = 4, GridRow = 4, GridColumn = 5 },
                new { TableId = 363, RestaurantId = 18, NumberOfSeats = 4, GridRow = 5, GridColumn = 3 },
                new { TableId = 364, RestaurantId = 18, NumberOfSeats = 4, GridRow = 6, GridColumn = 1 },
                new { TableId = 365, RestaurantId = 18, NumberOfSeats = 8, GridRow = 0, GridColumn = 4 },
                new { TableId = 366, RestaurantId = 18, NumberOfSeats = 8, GridRow = 5, GridColumn = 6 }
                #endregion
            );

            // ------------ MenuItems ------------
            // Dina egenskaper heter (Name, Price, VAT, Type) – inte Category
            modelBuilder.Entity<MenuItem>().HasData(
                new { MenuItemId = 1, Name = "Grillad lax med citronpotatis", Price = 179.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 2, Name = "Renskavsgryta med kantareller", Price = 189.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 3, Name = "Vegetarisk lasagne", Price = 165.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 4, Name = "Biff Tartar med pommes", Price = 189.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 5, Name = "Ryggbiff med pom chatue", Price = 189.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Middag, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 6, Name = "Köttbullar med potatismos", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 7, Name = "Fiskgratäng med dillsås", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 8, Name = "Ärtsoppa och pannkakor", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 9, Name = "Fläsk med löksås", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 10, Name = "Fläskkarré och potatis", Price = 115.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Lunch, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 11, Name = "Läsk 33cl", Price = 25.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Dryck, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 12, Name = "Kaffe/te", Price = 20.00m, VAT = 12.00m, Category = MenuItem.MenuItemCategory.Dryck, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 13, Name = "Husets vin (glas)", Price = 65.00m, VAT = 25.00m, Category = MenuItem.MenuItemCategory.Alkoholdryck, IsDeleted = false, IsRestaurantSpecific = false },
                new { MenuItemId = 14, Name = "Öl (tap)", Price = 55.00m, VAT = 25.00m, Category = MenuItem.MenuItemCategory.Alkoholdryck, IsDeleted = false, IsRestaurantSpecific = false }
            );
        }
    }
}