using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class MasterEmployee_Feild_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReportTo",
                table: "MasterEmployees",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MasterEmployeeId",
                table: "AspNetUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "MasterEmployeeId", "SecurityStamp" },
                values: new object[] { "2dc805ff-80bf-4769-967e-e8ca9d354a99", null, "854f1168-21b4-42cb-b869-9e238211bcfd" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 11, 14, 4, 477, DateTimeKind.Utc).AddTicks(3048));

            migrationBuilder.CreateIndex(
                name: "IX_MasterEmployees_ReportTo",
                table: "MasterEmployees",
                column: "ReportTo");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MasterEmployeeId",
                table: "AspNetUsers",
                column: "MasterEmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_MasterEmployees_MasterEmployeeId",
                table: "AspNetUsers",
                column: "MasterEmployeeId",
                principalTable: "MasterEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterEmployees_MasterEmployees_ReportTo",
                table: "MasterEmployees",
                column: "ReportTo",
                principalTable: "MasterEmployees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_MasterEmployees_MasterEmployeeId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_MasterEmployees_MasterEmployees_ReportTo",
                table: "MasterEmployees");

            migrationBuilder.DropIndex(
                name: "IX_MasterEmployees_ReportTo",
                table: "MasterEmployees");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_MasterEmployeeId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ReportTo",
                table: "MasterEmployees");

            migrationBuilder.DropColumn(
                name: "MasterEmployeeId",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "63dba0e7-bcc8-41a1-a5dc-7a0158914bb9", "3824d69c-798c-4707-bb1d-93826a01d57d" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 9, 43, 53, 582, DateTimeKind.Utc).AddTicks(6149));
        }
    }
}
