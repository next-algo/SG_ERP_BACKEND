using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Relation_Created_Of_Employee_To_EmployeeForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "JobApplications",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpNo",
                table: "Employees",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "63222d57-7d1a-4b29-8883-c772f531e9f0", "bb5a1234-5db8-4876-b182-b33637aa95d2" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 1, 8, 0, 16, 896, DateTimeKind.Utc).AddTicks(9976));

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees",
                column: "EmpNo");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_EmployeeForms_EmpNo",
                table: "Employees",
                column: "EmpNo",
                principalTable: "EmployeeForms",
                principalColumn: "EmpNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_EmployeeForms_EmpNo",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "EmpNo",
                table: "Employees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f61823f4-f113-47d9-966d-a67346acd0a5", "9fa256ba-6450-404f-a7fd-c5cafaabc2c0" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 1, 5, 39, 25, 1, DateTimeKind.Utc).AddTicks(9374));
        }
    }
}
