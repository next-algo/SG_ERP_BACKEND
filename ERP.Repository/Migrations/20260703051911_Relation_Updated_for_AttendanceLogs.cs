using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Relation_Updated_for_AttendanceLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_Employees_EmployeeId",
                table: "AttendanceLogs");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "AttendanceLogs",
                newName: "EmpNo");

            migrationBuilder.RenameIndex(
                name: "IX_AttendanceLogs_EmployeeId",
                table: "AttendanceLogs",
                newName: "IX_AttendanceLogs_EmpNo");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e46067bf-0a23-485d-b38c-7dd5425389b3", "3bdf04f7-408c-4800-94df-ecc6f09f2f7c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 3, 5, 19, 5, 731, DateTimeKind.Utc).AddTicks(5079));

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_EmployeeForms_EmpNo",
                table: "AttendanceLogs",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "EmpNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_EmployeeForms_EmpNo",
                table: "AttendanceLogs");

            migrationBuilder.RenameColumn(
                name: "EmpNo",
                table: "AttendanceLogs",
                newName: "EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs",
                newName: "IX_AttendanceLogs_EmployeeId");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "014f4492-bad2-48b1-bdb1-1fd1c5b397b5", "90e38d6d-2a8b-4a2e-9392-ea39f68717f6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 1, 13, 15, 38, 69, DateTimeKind.Utc).AddTicks(7387));

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_Employees_EmployeeId",
                table: "AttendanceLogs",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id");
        }
    }
}
