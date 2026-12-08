using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class companyMaintenance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncentiveCategory",
                table: "Ledgers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncentiveType",
                table: "Ledgers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsIncentiveAllowed",
                table: "Companies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4bab30e6-20f4-452e-a409-f006044fc586", "7eb44903-40e6-4461-a897-ee37a698d61b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 20, 4, 21, 15, 720, DateTimeKind.Utc).AddTicks(2704));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncentiveCategory",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "IncentiveType",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "IsIncentiveAllowed",
                table: "Companies");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a6e60f52-fe69-4e37-a86a-acaf39c9d069", "01de2100-7728-4419-b09e-5962bf1e09d8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2025, 10, 17, 11, 54, 24, 277, DateTimeKind.Utc).AddTicks(1863));
        }
    }
}
