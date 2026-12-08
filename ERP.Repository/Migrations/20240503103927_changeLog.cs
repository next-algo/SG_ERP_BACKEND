using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class changeLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Ledgers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeLogs",
                table: "Details",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "333f5b14-fcd5-4f83-884a-29ca954fa171", "4c585064-e9e2-4f34-9ce0-83844e0b0050" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 5, 3, 10, 39, 23, 649, DateTimeKind.Utc).AddTicks(1080));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ChangeLogs",
                table: "Details");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7d7038ed-281e-490a-80c5-9ae253d8ef88", "577d9ee0-dacc-413a-b10a-6ea2fff56998" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 4, 29, 10, 47, 54, 617, DateTimeKind.Utc).AddTicks(7537));
        }
    }
}
