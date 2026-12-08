using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class changeLogTableInPriceChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "PriceChangeHeaders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "PriceChangeDetails",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "794dac9e-ac4f-4576-b91b-6d8cb2284b34", "2fc2cb8e-1ab9-4e15-b92b-4b3d393fe61c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 10, 17, 47, 18, 880, DateTimeKind.Utc).AddTicks(5814));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "PriceChangeHeaders");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "PriceChangeDetails");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "5cfada70-976e-4b37-9edb-481f9206924d", "9ba8bc58-da77-48bf-92e4-d43f7b60f3c5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 10, 13, 43, 20, 730, DateTimeKind.Utc).AddTicks(3029));
        }
    }
}
