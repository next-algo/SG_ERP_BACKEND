using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Indexes_Added_In_AttendanceLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9fc0eb22-5817-44a3-a1ab-eec9000aa2c4", "e118de3e-ccd9-438a-b8a0-81d79e16a21c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 14, 11, 43, 51, 757, DateTimeKind.Utc).AddTicks(6662));

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceLogs_Timestamp_MasterEmployeeId_AttendanceState",
                table: "AttendanceLogs",
                columns: new[] { "Timestamp", "MasterEmployeeId", "AttendanceState" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AttendanceLogs_Timestamp_MasterEmployeeId_AttendanceState",
                table: "AttendanceLogs");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e62c7ded-8319-4161-b63a-898954e9fc2d", "1bc1f90f-3a44-4ee5-8262-8231551e2340" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 8, 45, 48, 28, DateTimeKind.Utc).AddTicks(3968));
        }
    }
}
