using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    MenuItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VAT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsRestaurantSpecific = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.MenuItemId);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    RegionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.RegionId);
                });

            migrationBuilder.CreateTable(
                name: "Restaurants",
                columns: table => new
                {
                    RestaurantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpeningHours = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restaurants", x => x.RestaurantId);
                    table.ForeignKey(
                        name: "FK_Restaurants_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "RegionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoyaltyLevel = table.Column<int>(type: "int", nullable: false),
                    LoyaltyPoints = table.Column<int>(type: "int", nullable: false),
                    IsLoyaltyMember = table.Column<bool>(type: "bit", nullable: false),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_Customers_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "RestaurantId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CanManageEmployees = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PasswordHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "binary(16)", nullable: false),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    EmployeeType = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_Employees_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "RestaurantId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RestaurantMenuItems",
                columns: table => new
                {
                    RestaurantMenuItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    MenuItemId = table.Column<int>(type: "int", nullable: false),
                    LocalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LocalDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestaurantMenuItems", x => x.RestaurantMenuItemId);
                    table.ForeignKey(
                        name: "FK_RestaurantMenuItems_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "MenuItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RestaurantMenuItems_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "RestaurantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tables",
                columns: table => new
                {
                    TableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    NumberOfSeats = table.Column<int>(type: "int", nullable: false),
                    GridRow = table.Column<int>(type: "int", nullable: false),
                    GridColumn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.TableId);
                    table.ForeignKey(
                        name: "FK_Tables_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "RestaurantId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Loggings",
                columns: table => new
                {
                    LoggingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Module = table.Column<int>(type: "int", nullable: false),
                    Event = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loggings", x => x.LoggingId);
                    table.ForeignKey(
                        name: "FK_Loggings_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Loggings_Employees_EmployeeId1",
                        column: x => x.EmployeeId1,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId");
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    TableId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    TimeSlot = table.Column<TimeOnly>(type: "time", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Delivery = table.Column<int>(type: "int", nullable: true),
                    SpecialRequests = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Bookings_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "RestaurantId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Tables_TableId",
                        column: x => x.TableId,
                        principalTable: "Tables",
                        principalColumn: "TableId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    TableId = table.Column<int>(type: "int", nullable: true),
                    BookingId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    TipAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId");
                    table.ForeignKey(
                        name: "FK_Orders_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Tables_TableId",
                        column: x => x.TableId,
                        principalTable: "Tables",
                        principalColumn: "TableId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    MenuItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_OrderItems_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "MenuItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "MenuItemId", "Category", "IsDeleted", "IsRestaurantSpecific", "Name", "Price", "VAT" },
                values: new object[,]
                {
                    { 1, 0, false, false, "Grillad lax med citronpotatis", 179.00m, 12.00m },
                    { 2, 0, false, false, "Renskavsgryta med kantareller", 189.00m, 12.00m },
                    { 3, 0, false, false, "Vegetarisk lasagne", 165.00m, 12.00m },
                    { 4, 0, false, false, "Biff Tartar med pommes", 189.00m, 12.00m },
                    { 5, 0, false, false, "Ryggbiff med pom chatue", 189.00m, 12.00m },
                    { 6, 1, false, false, "Köttbullar med potatismos", 115.00m, 12.00m },
                    { 7, 1, false, false, "Fiskgratäng med dillsås", 115.00m, 12.00m },
                    { 8, 1, false, false, "Ärtsoppa och pannkakor", 115.00m, 12.00m },
                    { 9, 1, false, false, "Fläsk med löksås", 115.00m, 12.00m },
                    { 10, 1, false, false, "Fläskkarré och potatis", 115.00m, 12.00m },
                    { 11, 2, false, false, "Läsk 33cl", 25.00m, 12.00m },
                    { 12, 2, false, false, "Kaffe/te", 20.00m, 12.00m },
                    { 13, 3, false, false, "Husets vin (glas)", 65.00m, 25.00m },
                    { 14, 3, false, false, "Öl (tap)", 55.00m, 25.00m }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "RegionId", "Name" },
                values: new object[,]
                {
                    { 1, "Norr" },
                    { 2, "Öst" },
                    { 3, "Väst" },
                    { 4, "Syd" }
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "RestaurantId", "Address", "Name", "OpeningHours", "RegionId" },
                values: new object[,]
                {
                    { 1, "Hamngatan 3, Uppsala", "RestoNation N1", "10-23", 1 },
                    { 2, "Storgatan 21, Stockholm", "RestoNation N2", "10-23", 1 },
                    { 3, "Fjällgåtan 7, Åre", "RestoNation O1", "10-23", 2 },
                    { 4, "Storstugan 4, Vemdalen", "RestoNation O2", "10-23", 2 },
                    { 5, "Brektsgatan 6, Åre", "RestoNation O3", "10-23", 2 },
                    { 6, "Baldervägen 3, Skalet", "RestoNation O4", "10-23", 2 },
                    { 7, "Jupitergatan 10, Åre", "RestoNation O5", "10-23", 2 },
                    { 8, "Aletorp 11, Vemdalen", "RestoNation O6", "10-23", 2 },
                    { 9, "Östervägen 12, Åre", "RestoNation O7", "10-23", 2 },
                    { 10, "Bruksbyvägen 22, Bollebygd", "RestoNation V1", "10-23", 3 },
                    { 11, "Sturevägen 9, Göteborg", "RestoNation V2", "10-23", 3 },
                    { 12, "Gattorget 1, Borås", "RestoNation V3", "10-23", 3 },
                    { 13, "Alexandervägen 10, Göteborg", "RestoNation V4", "10-23", 3 },
                    { 14, "Västragötegatan 13, Göteborg", "RestoNation V5", "10-23", 3 },
                    { 15, "Citronévägen 55, Malmö", "RestoNation S1", "10-23", 4 },
                    { 16, "Sundagatan 12, Ljungby", "RestoNation S2", "10-23", 4 },
                    { 17, "Rakelspektakel 2, Kalmar", "RestoNation S3", "10-23", 4 },
                    { 18, "Velandagatan 5, Helsingborg", "RestoNation S4", "10-23", 4 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Email", "FirstName", "IsLoyaltyMember", "LastName", "LoyaltyLevel", "LoyaltyPoints", "PhoneNumber", "RestaurantId" },
                values: new object[] { 1, null, "Drop-in", false, "kund", -1, -1, "0000000000", 1 });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "Email", "EmployeeType", "FirstName", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "RestaurantId" },
                values: new object[,]
                {
                    { 1, "petra.mede@restonation.se", "RestaurantManager", "Petra", "Mede", new byte[] { 61, 183, 211, 77, 213, 30, 147, 135, 208, 94, 24, 194, 126, 231, 206, 228, 5, 120, 48, 54, 165, 50, 200, 142, 189, 181, 103, 18, 125, 69, 90, 110 }, new byte[] { 183, 226, 37, 235, 55, 140, 114, 217, 80, 103, 207, 75, 197, 140, 45, 59 }, "0701000001", 1 },
                    { 2, "lars.nilsson@restonation.se", "RestaurantManager", "Lars", "Nilsson", new byte[] { 25, 25, 4, 190, 82, 229, 162, 92, 230, 85, 28, 40, 223, 176, 161, 177, 78, 202, 135, 40, 101, 174, 53, 38, 65, 120, 114, 247, 138, 69, 153, 183 }, new byte[] { 160, 64, 169, 102, 241, 182, 26, 17, 11, 226, 146, 67, 111, 42, 183, 26 }, "0701000002", 1 },
                    { 3, "eva.johansson@restonation.se", "RestaurantManager", "Eva", "Johansson", new byte[] { 100, 169, 102, 90, 189, 216, 160, 133, 182, 196, 140, 223, 78, 157, 125, 119, 146, 68, 156, 185, 198, 189, 51, 178, 129, 129, 39, 99, 194, 155, 159, 170 }, new byte[] { 34, 152, 166, 231, 9, 218, 128, 96, 111, 15, 154, 204, 60, 168, 191, 85 }, "0701000003", 1 },
                    { 4, "oskar.lind@restonation.se", "Waiter", "Oskar", "Lind", new byte[] { 227, 252, 149, 129, 199, 40, 93, 174, 101, 14, 213, 254, 233, 86, 209, 248, 179, 3, 73, 161, 185, 142, 213, 85, 16, 241, 12, 116, 75, 85, 153, 16 }, new byte[] { 34, 125, 6, 169, 140, 23, 120, 11, 133, 231, 247, 69, 42, 4, 118, 46 }, "0701000004", 1 },
                    { 5, "maria.svensson@restonation.se", "Waiter", "Maria", "Svensson", new byte[] { 218, 164, 172, 208, 130, 197, 39, 126, 227, 24, 18, 138, 181, 33, 145, 124, 246, 43, 167, 27, 245, 66, 2, 230, 177, 97, 107, 232, 114, 47, 151, 73 }, new byte[] { 157, 23, 188, 247, 216, 91, 179, 218, 30, 114, 2, 20, 196, 240, 56, 24 }, "0701000005", 1 }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "CanManageEmployees", "Email", "EmployeeType", "FirstName", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "RestaurantId" },
                values: new object[] { 6, true, "love@restonation.se", "Admin", "Love", "Holmgren", new byte[] { 86, 121, 65, 31, 159, 20, 232, 194, 183, 112, 42, 121, 111, 87, 122, 125, 19, 70, 230, 36, 10, 53, 118, 210, 5, 72, 18, 161, 226, 132, 134, 218 }, new byte[] { 6, 211, 45, 97, 150, 56, 82, 179, 162, 118, 151, 33, 221, 219, 6, 205 }, "0723010845", 2 });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "TableId", "GridColumn", "GridRow", "NumberOfSeats", "RestaurantId" },
                values: new object[,]
                {
                    { 1, 2, 0, 2, 1 },
                    { 2, 5, 3, 2, 1 },
                    { 3, 1, 6, 2, 1 },
                    { 4, 7, 2, 2, 1 },
                    { 5, 3, 4, 2, 1 },
                    { 6, 5, 1, 2, 1 },
                    { 7, 0, 3, 4, 1 },
                    { 8, 4, 5, 4, 1 },
                    { 9, 1, 1, 4, 1 },
                    { 10, 6, 4, 4, 1 },
                    { 11, 3, 2, 4, 1 },
                    { 12, 5, 6, 4, 1 },
                    { 13, 6, 0, 4, 1 },
                    { 14, 1, 5, 4, 1 },
                    { 15, 0, 2, 8, 1 },
                    { 16, 1, 4, 8, 1 },
                    { 17, 7, 6, 8, 1 },
                    { 18, 7, 1, 8, 1 },
                    { 19, 4, 2, 2, 2 },
                    { 20, 2, 5, 2, 2 },
                    { 21, 7, 0, 2, 2 },
                    { 22, 0, 4, 2, 2 },
                    { 23, 4, 6, 2, 2 },
                    { 24, 3, 1, 2, 2 },
                    { 25, 6, 3, 2, 2 },
                    { 26, 6, 5, 2, 2 },
                    { 27, 1, 0, 4, 2 },
                    { 28, 6, 2, 4, 2 },
                    { 29, 2, 3, 4, 2 },
                    { 30, 5, 4, 4, 2 },
                    { 31, 6, 1, 4, 2 },
                    { 32, 0, 6, 4, 2 },
                    { 33, 0, 5, 4, 2 },
                    { 34, 1, 2, 4, 2 },
                    { 35, 4, 0, 8, 2 },
                    { 36, 4, 3, 8, 2 },
                    { 37, 2, 4, 8, 2 },
                    { 38, 0, 1, 8, 2 },
                    { 39, 6, 6, 8, 2 },
                    { 40, 7, 5, 8, 2 },
                    { 41, 4, 1, 2, 3 },
                    { 42, 7, 4, 2, 3 },
                    { 43, 2, 6, 2, 3 },
                    { 44, 5, 0, 2, 3 },
                    { 45, 1, 3, 2, 3 },
                    { 46, 5, 5, 2, 3 },
                    { 47, 3, 2, 2, 3 },
                    { 48, 1, 4, 2, 3 },
                    { 49, 2, 0, 4, 3 },
                    { 50, 0, 2, 4, 3 },
                    { 51, 5, 3, 4, 3 },
                    { 52, 2, 5, 4, 3 },
                    { 53, 7, 1, 4, 3 },
                    { 54, 4, 6, 4, 3 },
                    { 55, 6, 2, 4, 3 },
                    { 56, 4, 4, 4, 3 },
                    { 57, 0, 0, 4, 3 },
                    { 58, 3, 3, 4, 3 },
                    { 59, 2, 1, 8, 3 },
                    { 60, 0, 5, 8, 3 },
                    { 61, 6, 6, 8, 3 },
                    { 62, 5, 2, 8, 3 },
                    { 63, 3, 4, 8, 3 },
                    { 64, 7, 0, 8, 3 },
                    { 65, 3, 0, 2, 4 },
                    { 66, 2, 2, 2, 4 },
                    { 67, 5, 1, 2, 4 },
                    { 68, 6, 4, 2, 4 },
                    { 69, 3, 6, 2, 4 },
                    { 70, 7, 3, 2, 4 },
                    { 71, 1, 5, 2, 4 },
                    { 72, 7, 2, 2, 4 },
                    { 73, 1, 1, 2, 4 },
                    { 74, 2, 4, 2, 4 },
                    { 75, 5, 6, 2, 4 },
                    { 76, 0, 3, 2, 4 },
                    { 77, 0, 0, 4, 4 },
                    { 78, 4, 5, 4, 4 },
                    { 79, 4, 2, 4, 4 },
                    { 80, 3, 1, 4, 4 },
                    { 81, 0, 4, 4, 4 },
                    { 82, 4, 3, 4, 4 },
                    { 83, 1, 6, 4, 4 },
                    { 84, 6, 0, 4, 4 },
                    { 85, 7, 5, 4, 4 },
                    { 86, 7, 1, 4, 4 },
                    { 87, 2, 3, 4, 4 },
                    { 88, 5, 2, 4, 4 },
                    { 89, 4, 4, 4, 4 },
                    { 90, 7, 6, 4, 4 },
                    { 91, 1, 0, 4, 4 },
                    { 92, 2, 5, 4, 4 },
                    { 93, 0, 2, 4, 4 },
                    { 94, 5, 4, 4, 4 },
                    { 95, 0, 6, 4, 4 },
                    { 96, 6, 1, 4, 4 },
                    { 97, 4, 0, 8, 4 },
                    { 98, 5, 3, 8, 4 },
                    { 99, 1, 2, 8, 4 },
                    { 100, 3, 5, 8, 4 },
                    { 101, 0, 1, 8, 4 },
                    { 102, 7, 4, 8, 4 },
                    { 103, 4, 6, 8, 4 },
                    { 104, 6, 3, 8, 4 },
                    { 105, 4, 1, 8, 4 },
                    { 106, 6, 6, 8, 4 },
                    { 107, 3, 0, 2, 5 },
                    { 108, 4, 3, 2, 5 },
                    { 109, 1, 6, 2, 5 },
                    { 110, 6, 2, 2, 5 },
                    { 111, 0, 4, 2, 5 },
                    { 112, 5, 5, 2, 5 },
                    { 113, 2, 1, 4, 5 },
                    { 114, 3, 4, 4, 5 },
                    { 115, 0, 2, 4, 5 },
                    { 116, 2, 5, 4, 5 },
                    { 117, 5, 0, 4, 5 },
                    { 118, 6, 3, 4, 5 },
                    { 119, 4, 6, 4, 5 },
                    { 120, 5, 1, 4, 5 },
                    { 121, 3, 2, 8, 5 },
                    { 122, 6, 4, 8, 5 },
                    { 123, 0, 5, 8, 5 },
                    { 124, 7, 6, 8, 5 },
                    { 125, 3, 1, 2, 6 },
                    { 126, 5, 4, 2, 6 },
                    { 127, 0, 6, 2, 6 },
                    { 128, 7, 2, 2, 6 },
                    { 129, 2, 0, 4, 6 },
                    { 130, 1, 3, 4, 6 },
                    { 131, 6, 5, 4, 6 },
                    { 132, 3, 2, 4, 6 },
                    { 133, 2, 4, 4, 6 },
                    { 134, 5, 6, 4, 6 },
                    { 135, 6, 1, 4, 6 },
                    { 136, 0, 0, 8, 6 },
                    { 137, 4, 3, 8, 6 },
                    { 138, 2, 5, 8, 6 },
                    { 139, 4, 0, 2, 7 },
                    { 140, 2, 3, 2, 7 },
                    { 141, 6, 6, 2, 7 },
                    { 142, 1, 2, 2, 7 },
                    { 143, 4, 4, 2, 7 },
                    { 144, 5, 1, 2, 7 },
                    { 145, 1, 5, 4, 7 },
                    { 146, 5, 2, 4, 7 },
                    { 147, 0, 4, 4, 7 },
                    { 148, 7, 0, 4, 7 },
                    { 149, 5, 3, 4, 7 },
                    { 150, 3, 6, 4, 7 },
                    { 151, 0, 1, 4, 7 },
                    { 152, 1, 0, 8, 7 },
                    { 153, 4, 5, 8, 7 },
                    { 154, 6, 4, 8, 7 },
                    { 155, 4, 2, 2, 8 },
                    { 156, 6, 0, 2, 8 },
                    { 157, 1, 4, 2, 8 },
                    { 158, 5, 6, 2, 8 },
                    { 159, 2, 1, 2, 8 },
                    { 160, 6, 3, 2, 8 },
                    { 161, 3, 5, 2, 8 },
                    { 162, 7, 2, 2, 8 },
                    { 163, 5, 4, 2, 8 },
                    { 164, 0, 6, 2, 8 },
                    { 165, 1, 0, 4, 8 },
                    { 166, 2, 3, 4, 8 },
                    { 167, 5, 5, 4, 8 },
                    { 168, 7, 1, 4, 8 },
                    { 169, 2, 6, 4, 8 },
                    { 170, 0, 2, 4, 8 },
                    { 171, 4, 1, 8, 8 },
                    { 172, 3, 0, 8, 8 },
                    { 173, 4, 3, 8, 8 },
                    { 174, 3, 4, 8, 8 },
                    { 175, 0, 5, 8, 8 },
                    { 176, 7, 6, 8, 8 },
                    { 177, 3, 1, 2, 9 },
                    { 178, 5, 4, 2, 9 },
                    { 179, 1, 6, 2, 9 },
                    { 180, 4, 0, 2, 9 },
                    { 181, 0, 3, 2, 9 },
                    { 182, 6, 5, 2, 9 },
                    { 183, 6, 2, 2, 9 },
                    { 184, 2, 4, 2, 9 },
                    { 185, 4, 6, 2, 9 },
                    { 186, 0, 0, 4, 9 },
                    { 187, 2, 2, 4, 9 },
                    { 188, 6, 1, 4, 9 },
                    { 189, 1, 5, 4, 9 },
                    { 190, 5, 3, 4, 9 },
                    { 191, 4, 2, 4, 9 },
                    { 192, 0, 4, 4, 9 },
                    { 193, 7, 0, 8, 9 },
                    { 194, 2, 3, 8, 9 },
                    { 195, 4, 5, 8, 9 },
                    { 196, 6, 6, 8, 9 },
                    { 197, 2, 0, 2, 10 },
                    { 198, 5, 2, 2, 10 },
                    { 199, 1, 4, 2, 10 },
                    { 200, 3, 6, 2, 10 },
                    { 201, 0, 1, 2, 10 },
                    { 202, 4, 3, 2, 10 },
                    { 203, 6, 5, 2, 10 },
                    { 204, 7, 1, 2, 10 },
                    { 205, 2, 3, 2, 10 },
                    { 206, 5, 6, 2, 10 },
                    { 207, 5, 0, 4, 10 },
                    { 208, 0, 2, 4, 10 },
                    { 209, 4, 4, 4, 10 },
                    { 210, 3, 5, 4, 10 },
                    { 211, 7, 2, 4, 10 },
                    { 212, 6, 4, 4, 10 },
                    { 213, 1, 0, 4, 10 },
                    { 214, 6, 3, 4, 10 },
                    { 215, 0, 6, 4, 10 },
                    { 216, 4, 1, 4, 10 },
                    { 217, 7, 0, 8, 10 },
                    { 218, 2, 2, 8, 10 },
                    { 219, 0, 4, 8, 10 },
                    { 220, 1, 5, 8, 10 },
                    { 221, 2, 1, 8, 10 },
                    { 222, 7, 3, 8, 10 },
                    { 223, 5, 5, 8, 10 },
                    { 224, 6, 6, 8, 10 },
                    { 225, 1, 1, 2, 11 },
                    { 226, 3, 3, 2, 11 },
                    { 227, 5, 5, 2, 11 },
                    { 228, 6, 0, 2, 11 },
                    { 229, 1, 4, 2, 11 },
                    { 230, 0, 2, 4, 11 },
                    { 231, 4, 4, 4, 11 },
                    { 232, 2, 6, 4, 11 },
                    { 233, 4, 1, 4, 11 },
                    { 234, 6, 3, 4, 11 },
                    { 235, 2, 0, 4, 11 },
                    { 236, 0, 5, 4, 11 },
                    { 237, 5, 2, 4, 11 },
                    { 238, 0, 0, 8, 11 },
                    { 239, 0, 3, 8, 11 },
                    { 240, 5, 6, 8, 11 },
                    { 241, 7, 4, 8, 11 },
                    { 242, 3, 0, 2, 12 },
                    { 243, 1, 2, 2, 12 },
                    { 244, 5, 4, 2, 12 },
                    { 245, 2, 6, 2, 12 },
                    { 246, 6, 1, 2, 12 },
                    { 247, 0, 3, 2, 12 },
                    { 248, 4, 5, 2, 12 },
                    { 249, 2, 1, 4, 12 },
                    { 250, 4, 3, 4, 12 },
                    { 251, 1, 5, 4, 12 },
                    { 252, 5, 0, 4, 12 },
                    { 253, 6, 2, 4, 12 },
                    { 254, 0, 4, 4, 12 },
                    { 255, 4, 2, 8, 12 },
                    { 256, 6, 6, 8, 12 },
                    { 257, 0, 0, 8, 12 },
                    { 258, 2, 1, 2, 13 },
                    { 259, 5, 3, 2, 13 },
                    { 260, 0, 5, 2, 13 },
                    { 261, 6, 0, 2, 13 },
                    { 262, 3, 4, 2, 13 },
                    { 263, 4, 6, 2, 13 },
                    { 264, 1, 2, 2, 13 },
                    { 265, 6, 4, 2, 13 },
                    { 266, 1, 0, 4, 13 },
                    { 267, 4, 2, 4, 13 },
                    { 268, 1, 4, 4, 13 },
                    { 269, 5, 6, 4, 13 },
                    { 270, 5, 1, 4, 13 },
                    { 271, 2, 3, 4, 13 },
                    { 272, 3, 0, 8, 13 },
                    { 273, 6, 2, 8, 13 },
                    { 274, 5, 5, 8, 13 },
                    { 275, 1, 6, 8, 13 },
                    { 276, 2, 0, 2, 14 },
                    { 277, 4, 2, 2, 14 },
                    { 278, 1, 4, 2, 14 },
                    { 279, 5, 6, 2, 14 },
                    { 280, 6, 1, 2, 14 },
                    { 281, 0, 3, 2, 14 },
                    { 282, 1, 2, 4, 14 },
                    { 283, 4, 4, 4, 14 },
                    { 284, 2, 5, 4, 14 },
                    { 285, 5, 0, 4, 14 },
                    { 286, 5, 3, 8, 14 },
                    { 287, 1, 0, 2, 15 },
                    { 288, 3, 2, 2, 15 },
                    { 289, 5, 4, 2, 15 },
                    { 290, 2, 6, 2, 15 },
                    { 291, 5, 1, 2, 15 },
                    { 292, 6, 3, 2, 15 },
                    { 293, 0, 5, 2, 15 },
                    { 294, 0, 2, 2, 15 },
                    { 295, 2, 4, 2, 15 },
                    { 296, 6, 6, 2, 15 },
                    { 297, 4, 0, 4, 15 },
                    { 298, 2, 1, 4, 15 },
                    { 299, 2, 3, 4, 15 },
                    { 300, 6, 2, 4, 15 },
                    { 301, 0, 4, 4, 15 },
                    { 302, 4, 5, 4, 15 },
                    { 303, 4, 3, 4, 15 },
                    { 304, 7, 1, 4, 15 },
                    { 305, 6, 5, 4, 15 },
                    { 306, 6, 0, 4, 15 },
                    { 307, 0, 6, 4, 15 },
                    { 308, 7, 4, 4, 15 },
                    { 309, 0, 1, 8, 15 },
                    { 310, 5, 2, 8, 15 },
                    { 311, 0, 3, 8, 15 },
                    { 312, 2, 5, 8, 15 },
                    { 313, 7, 0, 8, 15 },
                    { 314, 4, 6, 8, 15 },
                    { 315, 7, 3, 8, 15 },
                    { 316, 1, 1, 2, 16 },
                    { 317, 3, 3, 2, 16 },
                    { 318, 5, 5, 2, 16 },
                    { 319, 6, 0, 2, 16 },
                    { 320, 2, 2, 2, 16 },
                    { 321, 4, 4, 2, 16 },
                    { 322, 1, 6, 2, 16 },
                    { 323, 7, 2, 2, 16 },
                    { 324, 2, 0, 4, 16 },
                    { 325, 5, 1, 4, 16 },
                    { 326, 0, 3, 4, 16 },
                    { 327, 2, 4, 4, 16 },
                    { 328, 0, 5, 4, 16 },
                    { 329, 4, 6, 4, 16 },
                    { 330, 3, 1, 4, 16 },
                    { 331, 6, 4, 4, 16 },
                    { 332, 4, 0, 8, 16 },
                    { 333, 0, 2, 8, 16 },
                    { 334, 5, 3, 8, 16 },
                    { 335, 3, 5, 8, 16 },
                    { 336, 6, 6, 8, 16 },
                    { 337, 7, 1, 8, 16 },
                    { 338, 2, 0, 2, 17 },
                    { 339, 4, 2, 2, 17 },
                    { 340, 1, 4, 2, 17 },
                    { 341, 5, 6, 2, 17 },
                    { 342, 5, 1, 2, 17 },
                    { 343, 0, 3, 2, 17 },
                    { 344, 3, 5, 2, 17 },
                    { 345, 5, 0, 4, 17 },
                    { 346, 1, 2, 4, 17 },
                    { 347, 4, 4, 4, 17 },
                    { 348, 2, 6, 4, 17 },
                    { 349, 3, 1, 8, 17 },
                    { 350, 6, 3, 8, 17 },
                    { 351, 2, 1, 2, 18 },
                    { 352, 4, 3, 2, 18 },
                    { 353, 1, 5, 2, 18 },
                    { 354, 6, 0, 2, 18 },
                    { 355, 1, 2, 2, 18 },
                    { 356, 3, 4, 2, 18 },
                    { 357, 5, 6, 2, 18 },
                    { 358, 6, 2, 2, 18 },
                    { 359, 1, 0, 4, 18 },
                    { 360, 5, 1, 4, 18 },
                    { 361, 2, 3, 4, 18 },
                    { 362, 5, 4, 4, 18 },
                    { 363, 3, 5, 4, 18 },
                    { 364, 1, 6, 4, 18 },
                    { 365, 4, 0, 8, 18 },
                    { 366, 6, 5, 8, 18 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EmployeeId",
                table: "Bookings",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RestaurantId",
                table: "Bookings",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_TableId",
                table: "Bookings",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_RestaurantId",
                table: "Customers",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_RestaurantId",
                table: "Employees",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_Loggings_EmployeeId",
                table: "Loggings",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Loggings_EmployeeId1",
                table: "Loggings",
                column: "EmployeeId1");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_MenuItemId",
                table: "OrderItems",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_BookingId",
                table: "Orders",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_EmployeeId",
                table: "Orders",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TableId",
                table: "Orders",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantMenuItems_MenuItemId",
                table: "RestaurantMenuItems",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RestaurantMenuItems_RestaurantId",
                table: "RestaurantMenuItems",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_Restaurants_RegionId",
                table: "Restaurants",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_RestaurantId",
                table: "Tables",
                column: "RestaurantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Loggings");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "RestaurantMenuItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Tables");

            migrationBuilder.DropTable(
                name: "Restaurants");

            migrationBuilder.DropTable(
                name: "Regions");
        }
    }
}
