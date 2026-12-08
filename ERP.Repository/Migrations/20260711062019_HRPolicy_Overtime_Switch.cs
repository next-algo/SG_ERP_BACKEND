using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HRPolicy_Overtime_Switch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LateSittingMealAfterHours",
                table: "HRPolicies");

            migrationBuilder.RenameColumn(
                name: "OvertimeRequiresApproval",
                table: "HRPolicies",
                newName: "OvertimeAllowed");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OvertimeAllowed",
                table: "HRPolicies",
                newName: "OvertimeRequiresApproval");

            migrationBuilder.AddColumn<int>(
                name: "LateSittingMealAfterHours",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "185b4014-fc81-481c-8f31-3d253b2b6f50", "a5b1dfce-2c4c-4c84-a10e-6c13a7138d28" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 6, 6, 15, 763, DateTimeKind.Utc).AddTicks(6150));
        }
    }
}
