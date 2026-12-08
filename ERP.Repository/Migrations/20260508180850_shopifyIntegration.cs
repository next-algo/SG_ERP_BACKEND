using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class shopifyIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShopifyIds",
                table: "Items",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WebDiscountRate",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WebRate",
                table: "Items",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7f796199-215c-4196-955d-7382acc985b0", "a08f99a6-ba0e-4005-b43f-7695f098b670" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 8, 18, 8, 45, 525, DateTimeKind.Utc).AddTicks(2829));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShopifyIds",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "WebDiscountRate",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "WebRate",
                table: "Items");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "778fc9dd-7e11-4990-ad71-dc244ee54eb3", "cfcd4b80-6e12-4e21-af76-a060f9ad0914" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 4, 22, 18, 44, 29, 335, DateTimeKind.Utc).AddTicks(1684));
        }
    }
}
