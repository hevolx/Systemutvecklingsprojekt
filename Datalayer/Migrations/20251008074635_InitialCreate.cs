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
                    Category = table.Column<int>(type: "int", nullable: false)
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
                    IsLoyaltyMember = table.Column<bool>(type: "bit", nullable: false),
                    HomeRestaurantId = table.Column<int>(type: "int", nullable: true),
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
                    MenuItemId = table.Column<int>(type: "int", nullable: false)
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
                    Status = table.Column<int>(type: "int", nullable: false),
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
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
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
                    TableId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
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
                columns: new[] { "MenuItemId", "Category", "Name", "Price", "VAT" },
                values: new object[,]
                {
                    { 1, 0, "Grillad lax med citronpotatis", 179.00m, 12.00m },
                    { 2, 0, "Renskavsgryta med kantareller", 189.00m, 12.00m },
                    { 3, 0, "Vegetarisk lasagne", 165.00m, 12.00m },
                    { 4, 0, "Biff Tartar med pommes", 189.00m, 12.00m },
                    { 5, 0, "Ryggbiff med pom chatue", 189.00m, 12.00m },
                    { 6, 1, "Köttbullar med potatismos", 115.00m, 12.00m },
                    { 7, 1, "Fiskgratäng med dillsås", 115.00m, 12.00m },
                    { 8, 1, "Ärtsoppa och pannkakor", 115.00m, 12.00m },
                    { 9, 1, "Fläsk med löksås", 115.00m, 12.00m },
                    { 10, 1, "Fläskkarré och potatis", 115.00m, 12.00m },
                    { 11, 2, "Läsk 33cl", 25.00m, 12.00m },
                    { 12, 2, "Kaffe/te", 20.00m, 12.00m },
                    { 13, 2, "Husets vin (glas)", 65.00m, 25.00m },
                    { 14, 2, "Öl (tap)", 55.00m, 25.00m }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "RegionId", "Name" },
                values: new object[,]
                {
                    { 1, "Södra Sverige" },
                    { 2, "Norra Sverige" }
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "RestaurantId", "Address", "Name", "OpeningHours", "RegionId" },
                values: new object[,]
                {
                    { 1, "Hamngatan 1, Malmö", "Havsbris", "10-22", 1 },
                    { 2, "Storgatan 5, Lund", "Grillmästaren", "11-23", 1 },
                    { 3, "Fjällvägen 12, Åre", "Fjällkrogen", "12-21", 2 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Email", "FirstName", "HomeRestaurantId", "IsLoyaltyMember", "LastName", "LoyaltyLevel", "PhoneNumber", "RestaurantId" },
                values: new object[,]
                {
                    { 1, "peter.andersson@example.com", "Peter", 1, true, "Andersson", 0, "0702000001", 1 },
                    { 2, "karin.holm@example.com", "Karin", 2, true, "Holm", 75, "0702000002", 2 }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "Email", "EmployeeType", "FirstName", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "RestaurantId" },
                values: new object[,]
                {
                    { 1, "sten.hard@restonation.se", "VD", "Sten", "Hård", new byte[] { 61, 183, 211, 77, 213, 30, 147, 135, 208, 94, 24, 194, 126, 231, 206, 228, 5, 120, 48, 54, 165, 50, 200, 142, 189, 181, 103, 18, 125, 69, 90, 110 }, new byte[] { 183, 226, 37, 235, 55, 140, 114, 217, 80, 103, 207, 75, 197, 140, 45, 59 }, "0701000001", 1 },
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
                table: "RestaurantMenuItems",
                columns: new[] { "RestaurantMenuItemId", "MenuItemId", "RestaurantId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 1 },
                    { 4, 4, 1 },
                    { 5, 5, 1 },
                    { 6, 6, 2 },
                    { 7, 7, 2 },
                    { 8, 8, 2 },
                    { 9, 9, 2 },
                    { 10, 10, 2 },
                    { 11, 1, 3 },
                    { 12, 2, 3 },
                    { 13, 9, 3 },
                    { 14, 4, 3 }
                });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "TableId", "GridColumn", "GridRow", "NumberOfSeats", "RestaurantId", "Status" },
                values: new object[,]
                {
                    { 1, 0, 0, 4, 1, 0 },
                    { 2, 1, 0, 2, 1, 0 },
                    { 3, 0, 1, 6, 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "CustomerId", "Date", "Delivery", "NumberOfGuests", "RestaurantId", "SpecialRequests", "Status", "TableId", "TimeSlot", "Type" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2025, 1, 2), null, 2, 2, null, 0, null, new TimeOnly(18, 0, 0), 0 },
                    { 2, 2, new DateOnly(2025, 1, 3), null, 4, 1, "Glutenfri kost", 0, null, new TimeOnly(19, 0, 0), 0 }
                });

            migrationBuilder.InsertData(
                table: "Loggings",
                columns: new[] { "LoggingId", "DateTime", "EmployeeId", "EmployeeId1", "Event", "Module" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 12, 5, 0, 0, DateTimeKind.Utc), 4, null, "Skapade Order #1", 2 },
                    { 2, new DateTime(2025, 1, 1, 12, 13, 0, 0, DateTimeKind.Utc), 5, null, "Bekräftade Booking #1", 3 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "ClosedAt", "CreatedAt", "EmployeeId", "IsPaid", "TableId" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2025, 1, 1, 12, 0, 0, 0, DateTimeKind.Utc), 4, false, 1 },
                    { 2, null, new DateTime(2025, 1, 1, 12, 10, 0, 0, DateTimeKind.Utc), 5, false, 2 }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "OrderItemId", "MenuItemId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 2, 1, 2 },
                    { 3, 3, 2, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                table: "Bookings",
                column: "CustomerId");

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
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Loggings");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "RestaurantMenuItems");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "MenuItems");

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
