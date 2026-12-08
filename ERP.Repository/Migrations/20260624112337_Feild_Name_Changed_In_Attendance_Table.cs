using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class Feild_Name_Changed_In_Attendance_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "State",
                table: "AttendanceLogs");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "AttendanceLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "AttendanceLogs",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c8dcea59-d050-46bc-b1f5-c5aa7ba80a42", "759b930a-c7e6-444c-9c41-42f75c83578c" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 24, 11, 23, 32, 325, DateTimeKind.Utc).AddTicks(1655));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Source",
                table: "AttendanceLogs");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "AttendanceLogs");

            migrationBuilder.AddColumn<int>(
                name: "State",
                table: "AttendanceLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b1217d58-d2a3-4790-8d70-33de5bea03cd", "02515b08-0951-46e2-8d81-a4008788e7a7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 6, 23, 9, 50, 27, 796, DateTimeKind.Utc).AddTicks(8537));
        }
    }
}
