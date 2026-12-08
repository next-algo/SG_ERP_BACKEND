using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeAttendanceRecord_Fields_Updated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MachineLocationClockIn",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "MachineLocationClockOut",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "MachineStatus",
                table: "EmployeeAttendanceRecords",
                newName: "ClockOutMachineLocation");

            migrationBuilder.RenameColumn(
                name: "MachineName",
                table: "EmployeeAttendanceRecords",
                newName: "ClockInMachineLocation");

            migrationBuilder.RenameColumn(
                name: "AllowedClockOutTime",
                table: "EmployeeAttendanceRecords",
                newName: "ClockOutAllowedTime");

            migrationBuilder.RenameColumn(
                name: "AllowedClockInTime",
                table: "EmployeeAttendanceRecords",
                newName: "ClockInAllowedTime");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "EmployeeAttendanceRecords",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "5d9d732a-b6e3-42e7-91b8-6435cf9cad65", "4b51263a-3d83-495d-a921-185ba322d096" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 30, 6, 52, 37, 743, DateTimeKind.Utc).AddTicks(6725));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "ClockOutMachineLocation",
                table: "EmployeeAttendanceRecords",
                newName: "MachineStatus");

            migrationBuilder.RenameColumn(
                name: "ClockOutAllowedTime",
                table: "EmployeeAttendanceRecords",
                newName: "AllowedClockOutTime");

            migrationBuilder.RenameColumn(
                name: "ClockInMachineLocation",
                table: "EmployeeAttendanceRecords",
                newName: "MachineName");

            migrationBuilder.RenameColumn(
                name: "ClockInAllowedTime",
                table: "EmployeeAttendanceRecords",
                newName: "AllowedClockInTime");

            migrationBuilder.AddColumn<string>(
                name: "MachineLocationClockIn",
                table: "EmployeeAttendanceRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MachineLocationClockOut",
                table: "EmployeeAttendanceRecords",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d4e46fc7-1f1f-46d2-bad6-3edd35353f4a", "0c568024-7bd0-425a-b0e5-89c33592bc6f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 29, 5, 54, 5, 302, DateTimeKind.Utc).AddTicks(886));
        }
    }
}
