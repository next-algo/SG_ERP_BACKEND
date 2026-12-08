using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HRPolicy_AttendanceRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Existing policies keep requiring attendance — exemption is opt-in.
            migrationBuilder.AddColumn<bool>(
                name: "AttendanceRequired",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "a3f78569-2e9f-4ff0-a1e2-9954ffb2fbec", "5d501ca8-46c8-45b6-9953-ace31e169941" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 6, 29, 40, 16, DateTimeKind.Utc).AddTicks(460));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendanceRequired",
                table: "HRPolicies");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "ee044270-c66e-4228-a9fa-9aecb7aa5b1b", "786419ab-6183-4fca-a4a4-840a85d58330" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 6, 20, 17, 665, DateTimeKind.Utc).AddTicks(6845));
        }
    }
}
