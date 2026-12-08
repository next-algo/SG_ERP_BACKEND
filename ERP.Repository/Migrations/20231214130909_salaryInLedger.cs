using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class salaryInLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<string>(
                name: "SalaryCode",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SalaryType",
                table: "Headers",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f345bec3-2a36-46b9-a21c-cc4dc530a16c", "1caf5b19-e251-43ee-9333-556248bb81b5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 14, 13, 9, 7, 769, DateTimeKind.Utc).AddTicks(3589));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "SalaryCode",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "SalaryType",
                table: "Headers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "06e6ed70-396b-41ab-aed9-632dd8828b35", "103ae962-7504-4c12-af42-4df5895031f6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2023, 12, 13, 16, 0, 19, 356, DateTimeKind.Utc).AddTicks(5461));
        }
    }
}
