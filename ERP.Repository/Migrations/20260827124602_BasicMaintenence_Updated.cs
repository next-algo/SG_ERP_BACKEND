using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class BasicMaintenence_Updated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CNIC",
                table: "BasicMaintenances",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vehicle",
                table: "BasicMaintenances",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c894fbbe-56a8-4067-bac7-485f9ec792ea", "e36efc83-7eb2-47cf-99e2-64390601a018" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 27, 12, 45, 59, 590, DateTimeKind.Utc).AddTicks(5178));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CNIC",
                table: "BasicMaintenances");

            migrationBuilder.DropColumn(
                name: "Vehicle",
                table: "BasicMaintenances");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "c35cb254-dc65-43e2-961d-486e18296ee9", "34a2e6a7-5afd-4efa-8ff4-434bf64801ea" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 8, 27, 8, 16, 31, 115, DateTimeKind.Utc).AddTicks(1824));
        }
    }
}
