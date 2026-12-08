using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class CustomerComplaint_Chat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAccountTitle",
                table: "MasterEmployees");

            migrationBuilder.AddColumn<string>(
                name: "Chat",
                table: "CustomerComplaints",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "8fcbdff7-672e-453e-b02f-c330a2b25492", "5b1ee99f-3771-4018-8e5b-76c9506ab547" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 12, 2, 6, 8, 25, 572, DateTimeKind.Utc).AddTicks(9302));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Chat",
                table: "CustomerComplaints");

            migrationBuilder.AddColumn<string>(
                name: "BankAccountTitle",
                table: "MasterEmployees",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "50e936b8-4332-400e-9f50-7dc413cff0d7", "239403be-fba1-4b6a-9d98-ebc3897ade49" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 11, 30, 9, 56, 43, 304, DateTimeKind.Utc).AddTicks(7246));
        }
    }
}
