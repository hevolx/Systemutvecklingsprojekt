using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class SyncDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RestaurantMenuItems",
                keyColumn: "RestaurantMenuItemId",
                keyValue: 14);

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "RestaurantMenuItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LocalDescription",
                table: "RestaurantMenuItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LocalPrice",
                table: "RestaurantMenuItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRestaurantSpecific",
                table: "MenuItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "Email", "EmployeeType", "FirstName", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "RestaurantId" },
                values: new object[] { 1, "petra.mede@restonation.se", "RestaurantManager", "Petra", "Mede", new byte[] { 61, 183, 211, 77, 213, 30, 147, 135, 208, 94, 24, 194, 126, 231, 206, 228, 5, 120, 48, 54, 165, 50, 200, 142, 189, 181, 103, 18, 125, 69, 90, 110 }, new byte[] { 183, 226, 37, 235, 55, 140, 114, 217, 80, 103, 207, 75, 197, 140, 45, 59 }, "0701000001", 1 });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 1,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 2,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 3,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 4,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 5,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 6,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 7,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 8,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 9,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 10,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 11,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 12,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 13,
                column: "IsRestaurantSpecific",
                value: false);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 14,
                column: "IsRestaurantSpecific",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "EmployeeId",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "RestaurantMenuItems");

            migrationBuilder.DropColumn(
                name: "LocalDescription",
                table: "RestaurantMenuItems");

            migrationBuilder.DropColumn(
                name: "LocalPrice",
                table: "RestaurantMenuItems");

            migrationBuilder.DropColumn(
                name: "IsRestaurantSpecific",
                table: "MenuItems");

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeId", "Email", "EmployeeType", "FirstName", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "RestaurantId" },
                values: new object[] { 1, "sten.hard@restonation.se", "VD", "Sten", "Hård", new byte[] { 61, 183, 211, 77, 213, 30, 147, 135, 208, 94, 24, 194, 126, 231, 206, 228, 5, 120, 48, 54, 165, 50, 200, 142, 189, 181, 103, 18, 125, 69, 90, 110 }, new byte[] { 183, 226, 37, 235, 55, 140, 114, 217, 80, 103, 207, 75, 197, 140, 45, 59 }, "0701000001", 1 });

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
        }
    }
}
