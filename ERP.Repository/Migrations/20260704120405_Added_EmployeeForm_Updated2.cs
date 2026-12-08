using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Added_EmployeeForm_Updated2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "EmployeeAttendanceRecords",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "816c0add-0328-4d17-ba3a-0f28187104be", "a9406efe-932d-40b4-8718-c9ad768708d4" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 4, 12, 4, 3, 237, DateTimeKind.Utc).AddTicks(5567));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendanceRecords_EmployeeForms_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendanceRecords_EmployeeForms_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "EmpNo",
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
    }
}
