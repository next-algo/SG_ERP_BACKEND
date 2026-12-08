using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class newfieldInLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountTitle",
                table: "Details");

            migrationBuilder.DropColumn(
                name: "BankAccount",
                table: "Details");

            migrationBuilder.AddColumn<string>(
                name: "AccountTitle",
                table: "Ledgers",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankAccount",
                table: "Ledgers",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GrossAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SalaryAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "925fe024-60b9-4ff9-9a71-91e93fe36050", "8c2abd32-c129-4a0c-8198-1e095bdcc1f2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 7, 13, 30, 49, 50, DateTimeKind.Utc).AddTicks(1254));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountTitle",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "BankAccount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "GrossAmount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "SalaryAmount",
                table: "Ledgers");

            migrationBuilder.AddColumn<string>(
                name: "AccountTitle",
                table: "Details",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankAccount",
                table: "Details",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8fb570f5-c7e7-4149-aad8-215f2d29e4c8", "b026eab4-aa30-45de-9eab-b5b9dde45687" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 3, 7, 12, 25, 59, 915, DateTimeKind.Utc).AddTicks(3036));
        }
    }
}
