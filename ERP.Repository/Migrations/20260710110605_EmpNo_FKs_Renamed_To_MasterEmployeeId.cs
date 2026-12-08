using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class EmpNo_FKs_Renamed_To_MasterEmployeeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_MasterEmployees_ApproverEmpNo",
                table: "Leaves");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_MasterEmployees_EmpNo",
                table: "Leaves");

            migrationBuilder.RenameColumn(
                name: "EmpNo",
                table: "Leaves",
                newName: "MasterEmployeeId");

            migrationBuilder.RenameColumn(
                name: "ApproverEmpNo",
                table: "Leaves",
                newName: "ApproverId");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_EmpNo",
                table: "Leaves",
                newName: "IX_Leaves_MasterEmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_ApproverEmpNo",
                table: "Leaves",
                newName: "IX_Leaves_ApproverId");

            migrationBuilder.RenameColumn(
                name: "EmpNo",
                table: "Employees",
                newName: "MasterEmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_EmpNo",
                table: "Employees",
                newName: "IX_Employees_MasterEmployeeId");

            migrationBuilder.RenameColumn(
                name: "EmpNo",
                table: "EmployeeAttendanceRecords",
                newName: "MasterEmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeAttendanceRecords_EmpNo_Date",
                table: "EmployeeAttendanceRecords",
                newName: "IX_EmployeeAttendanceRecords_MasterEmployeeId_Date");

            migrationBuilder.RenameColumn(
                name: "EmpNo",
                table: "AttendanceLogs",
                newName: "MasterEmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_AttendanceLogs_EmpNo",
                table: "AttendanceLogs",
                newName: "IX_AttendanceLogs_MasterEmployeeId");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b633967a-e8a6-4cea-9c04-493b535abaa5", "7e7eb675-fc8c-4ee6-bdc5-4fe0d2ebffc5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 11, 6, 4, 49, DateTimeKind.Utc).AddTicks(2897));

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_MasterEmployees_MasterEmployeeId",
                table: "AttendanceLogs",
                column: "MasterEmployeeId",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAttendanceRecords_MasterEmployees_MasterEmployeeId",
                table: "EmployeeAttendanceRecords",
                column: "MasterEmployeeId",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_MasterEmployees_MasterEmployeeId",
                table: "Employees",
                column: "MasterEmployeeId",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_MasterEmployees_ApproverId",
                table: "Leaves",
                column: "ApproverId",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_MasterEmployees_MasterEmployeeId",
                table: "Leaves",
                column: "MasterEmployeeId",
                principalTable: "MasterEmployees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceLogs_MasterEmployees_MasterEmployeeId",
                table: "AttendanceLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAttendanceRecords_MasterEmployees_MasterEmployeeId",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_Employees_MasterEmployees_MasterEmployeeId",
                table: "Employees");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_MasterEmployees_ApproverId",
                table: "Leaves");

            migrationBuilder.DropForeignKey(
                name: "FK_Leaves_MasterEmployees_MasterEmployeeId",
                table: "Leaves");

            migrationBuilder.RenameColumn(
                name: "MasterEmployeeId",
                table: "Leaves",
                newName: "EmpNo");

            migrationBuilder.RenameColumn(
                name: "ApproverId",
                table: "Leaves",
                newName: "ApproverEmpNo");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_MasterEmployeeId",
                table: "Leaves",
                newName: "IX_Leaves_EmpNo");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_ApproverId",
                table: "Leaves",
                newName: "IX_Leaves_ApproverEmpNo");

            migrationBuilder.RenameColumn(
                name: "MasterEmployeeId",
                table: "Employees",
                newName: "EmpNo");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_MasterEmployeeId",
                table: "Employees",
                newName: "IX_Employees_EmpNo");

            migrationBuilder.RenameColumn(
                name: "MasterEmployeeId",
                table: "EmployeeAttendanceRecords",
                newName: "EmpNo");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeAttendanceRecords_MasterEmployeeId_Date",
                table: "EmployeeAttendanceRecords",
                newName: "IX_EmployeeAttendanceRecords_EmpNo_Date");

            migrationBuilder.RenameColumn(
                name: "MasterEmployeeId",
                table: "AttendanceLogs",
                newName: "EmpNo");

            migrationBuilder.RenameIndex(
                name: "IX_AttendanceLogs_MasterEmployeeId",
                table: "AttendanceLogs",
                newName: "IX_AttendanceLogs_EmpNo");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "6a1a91b4-bf95-41a1-a1bb-1fa7608bb5dd", "a57de858-faec-4e06-892e-dc8c348cc90f" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 10, 37, 4, 168, DateTimeKind.Utc).AddTicks(9539));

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

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_MasterEmployees_ApproverEmpNo",
                table: "Leaves",
                column: "ApproverEmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leaves_MasterEmployees_EmpNo",
                table: "Leaves",
                column: "EmpNo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");
        }
    }
}
