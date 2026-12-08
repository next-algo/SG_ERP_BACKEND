using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Columns_AddedIn_EmployeeForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "EmployeeForms");

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelOn",
                table: "InstallerHeader",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClosedOn",
                table: "InstallerHeader",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4a8365b1-0669-49e5-8f2f-205c4b132b45", "7c6b4d1c-057a-4b6f-8391-4dddc753fd2c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 20, 11, 38, 42, 919, DateTimeKind.Utc).AddTicks(8388));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancelOn",
                table: "InstallerHeader");

            migrationBuilder.DropColumn(
                name: "ClosedOn",
                table: "InstallerHeader");

            migrationBuilder.AddColumn<string>(
                name: "EmpNo",
                table: "EmployeeForms",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a4168a6d-dd06-4d19-ac53-5161c7eadf16", "1e7e25ed-50ed-468f-a03f-545b1fff0346" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 20, 10, 7, 52, 757, DateTimeKind.Utc).AddTicks(8990));
        }
    }
}
