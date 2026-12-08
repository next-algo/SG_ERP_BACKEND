using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class employeeComFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FixCommissionStatus",
                table: "Employees",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GreaterThanFixStatus",
                table: "Employees",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstallmentCommissionStatus",
                table: "Employees",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalesCommissionStatus",
                table: "Employees",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TurnOverCommissionStatus",
                table: "Employees",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e36c64be-d08c-4f14-839b-7f89fb295810", "a61b9b06-4cc7-41c9-a664-201e03a63bc2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 8, 20, 10, 33, 59, 809, DateTimeKind.Utc).AddTicks(121));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FixCommissionStatus",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "GreaterThanFixStatus",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "InstallmentCommissionStatus",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SalesCommissionStatus",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "TurnOverCommissionStatus",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c073936a-d801-4c68-a4cc-a5974fa7e544", "5ac51a97-291b-4be2-9f54-030b8e9c6ed8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 8, 12, 7, 26, 0, 724, DateTimeKind.Utc).AddTicks(7553));
        }
    }
}
