using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Datalayer.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Email", "FirstName", "LastName", "LoyaltyLevel", "PhoneNumber", "RestaurantId" },
                values: new object[,]
                {
                    { 3, "elsa.rudmyr@example.com", "Elsa", "Rudmyr", 40, "0702000003", 1 },
                    { 4, "malin.carlander@example.com", "Malin", "Carlander", 75, "0702000004", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);
        }
    }
}
