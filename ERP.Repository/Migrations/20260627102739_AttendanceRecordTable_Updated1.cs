using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AttendanceRecordTable_Updated1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AttendanceType",
                table: "EmployeeAttendanceRecords",
                newName: "ClockOutAttendanceType");

            migrationBuilder.AddColumn<string>(
                name: "ClockInAttendanceType",
                table: "EmployeeAttendanceRecords",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "adbbbd11-8cf3-4a66-b777-72458c95a7bc", "3871c1d6-6349-4b1b-9f54-c9e6a7e42f3b" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 27, 10, 27, 37, 903, DateTimeKind.Utc).AddTicks(4060));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClockInAttendanceType",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "ClockOutAttendanceType",
                table: "EmployeeAttendanceRecords",
                newName: "AttendanceType");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a4f7ebac-103e-4400-b68d-802e2db9b884", "cda31aaa-0f23-45b6-95ac-f05da55ea169" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 27, 8, 21, 15, 899, DateTimeKind.Utc).AddTicks(7317));
        }
    }
}
