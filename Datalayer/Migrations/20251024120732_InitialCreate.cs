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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "RestaurantMenuItems",
                columns: new[] { "RestaurantMenuItemId", "IsAvailable", "LocalDescription", "LocalPrice", "MenuItemId", "RestaurantId" },
                values: new object[,]
                {
                    { 1, true, null, null, 1, 1 },
                    { 2, true, null, null, 2, 1 },
                    { 3, true, null, null, 3, 1 },
                    { 4, true, null, null, 4, 1 },
                    { 5, true, null, null, 5, 1 },
                    { 6, true, null, null, 6, 2 },
                    { 7, true, null, null, 7, 2 },
                    { 8, true, null, null, 8, 2 },
                    { 9, true, null, null, 9, 2 },
                    { 10, true, null, null, 10, 2 },
                    { 11, true, null, null, 1, 3 },
                    { 12, true, null, null, 2, 3 },
                    { 13, true, null, null, 9, 3 },
                    { 14, true, null, null, 4, 3 }
                });
        }
    }
}
