using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class ledgerTableUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdvanceAmount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "EOBAmount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "EmployeeDay",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "GrossAmount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "IncentiveAmount",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "LoanDeduction",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "OverTime",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "SalaryAmount",
                table: "Ledgers");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ChequeDate",
                table: "Ledgers",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChequeNumber",
                table: "Ledgers",
                type: "character varying(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionMode",
                table: "APIFaultLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "APIFaultLogs",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6f01c7bc-e160-4ba6-9624-dbc191d58da0", "a05675ad-c048-45f4-b9de-b9815b4b643f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 26, 10, 27, 54, 610, DateTimeKind.Utc).AddTicks(1734));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChequeDate",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "ChequeNumber",
                table: "Ledgers");

            migrationBuilder.DropColumn(
                name: "TransactionMode",
                table: "APIFaultLogs");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "APIFaultLogs");

            migrationBuilder.AddColumn<double>(
                name: "AdvanceAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "EOBAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "EmployeeDay",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GrossAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "IncentiveAmount",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "LoanDeduction",
                table: "Ledgers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "OverTime",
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
                values: new object[] { "0464a8b5-2e6f-408f-a768-a26270da0d60", "42bb4894-5d4a-4aae-aef3-39a3c296d51d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2024, 2, 23, 10, 17, 8, 755, DateTimeKind.Utc).AddTicks(9997));
        }
    }
}
