using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeAttendancerecord_Updated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9e20e6cf-f1b7-499a-9f3b-ea9463d8afb0", "c1935f4f-4c06-442a-8446-bb9e026895b7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 12, 55, 46, 719, DateTimeKind.Utc).AddTicks(4339));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo_Date",
                table: "EmployeeAttendanceRecords",
                columns: new[] { "EmpNo", "Date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo_Date",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "2dc805ff-80bf-4769-967e-e8ca9d354a99", "854f1168-21b4-42cb-b869-9e238211bcfd" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 11, 14, 4, 477, DateTimeKind.Utc).AddTicks(3048));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo",
                table: "EmployeeAttendanceRecords",
                column: "EmpNo");
        }
    }
}
