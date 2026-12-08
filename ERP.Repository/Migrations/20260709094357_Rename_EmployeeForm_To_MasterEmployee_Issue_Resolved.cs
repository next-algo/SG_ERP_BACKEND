using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Rename_EmployeeForm_To_MasterEmployee_Issue_Resolved : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "Employees",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "EmployeeAttendanceRecords",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "AttendanceLogs",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "63dba0e7-bcc8-41a1-a5dc-7a0158914bb9", "3824d69c-798c-4707-bb1d-93826a01d57d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 9, 43, 53, 582, DateTimeKind.Utc).AddTicks(6149));

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees",
                column: "EmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs",
                column: "EmpNo");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_MasterEmployees_EmpNo",
                table: "AttendanceLogs",
                column: "EmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendanceRecords_MasterEmployees_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_MasterEmployees_EmpNo",
                table: "Employees",
                column: "EmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_MasterEmployees_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendanceRecords_MasterEmployees_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_MasterEmployees_EmpNo",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "04e023ef-9fb1-41bc-b234-e083b9c779a9", "7f598a1e-ebab-44a3-8610-415f924b12f8" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 8, 25, 37, 985, DateTimeKind.Utc).AddTicks(5532));
        }
    }
}
