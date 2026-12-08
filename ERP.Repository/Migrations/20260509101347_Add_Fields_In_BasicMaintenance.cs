using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Add_Fields_In_BasicMaintenance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<char>(
                name: "TechnicianType",
                table: "BasicMaintenances",
                type: "character(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsappNumber",
                table: "BasicMaintenances",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4788b4ab-e6c3-4bc6-853a-e1d1983106e8", "0ab35643-8b78-447a-a191-f12ba542438b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 9, 10, 13, 44, 478, DateTimeKind.Utc).AddTicks(2665));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TechnicianType",
                table: "BasicMaintenances");

            migrationBuilder.DropColumn(
                name: "WhatsappNumber",
                table: "BasicMaintenances");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "afeefd60-69d0-4d61-98c7-0f3355364212", "74399e88-67dd-4fe3-b54b-3b477749c778" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 5, 7, 12, 45, 10, 420, DateTimeKind.Utc).AddTicks(2183));
        }
    }
}
