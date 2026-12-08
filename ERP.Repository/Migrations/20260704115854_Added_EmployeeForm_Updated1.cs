using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Added_EmployeeForm_Updated1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendanceRecords_Employees_EmployeeId",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendanceRecords_EmployeeId",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8b52e62f-0c2a-44f0-a746-7ee663dcb89b", "3b2012e8-18ba-4398-bbe5-613e7629b1fb" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 4, 11, 58, 51, 947, DateTimeKind.Utc).AddTicks(6775));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "EmployeeAttendanceRecords",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d1ebd022-0940-4f7b-b780-44644c74a319", "b0ddcdc8-3984-469a-a86b-47ad05c4c824" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 4, 5, 0, 14, 973, DateTimeKind.Utc).AddTicks(5131));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmployeeId",
                table: "EmployeeAttendanceRecords",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendanceRecords_Employees_EmployeeId",
                table: "EmployeeAttendanceRecords",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
