using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class changelogInEmployee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Employees",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "20f30d6d-1009-451c-804c-fcb6b5c735d1", "0a751a9d-7963-4007-92b0-d43e2be9f8e0" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 7, 27, 10, 4, 24, 123, DateTimeKind.Utc).AddTicks(3579));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "48261043-a96e-4786-9912-4791e6669c46", "5a7f4df7-d765-4b3a-b7f4-2c168fa4e505" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 7, 25, 10, 47, 55, 257, DateTimeKind.Utc).AddTicks(4475));
        }
    }
}
