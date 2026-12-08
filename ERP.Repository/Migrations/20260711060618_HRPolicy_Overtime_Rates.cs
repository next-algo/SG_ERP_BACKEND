using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HRPolicy_Overtime_Rates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "OvertimeRateHoliday",
                table: "HRPolicies",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OvertimeRateOffDay",
                table: "HRPolicies",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OvertimeRateWorkingDay",
                table: "HRPolicies",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            // Existing policies get the common defaults (1.5x working day, 2x off
            // day/holiday) instead of 0 (= unpaid overtime); each stays editable.
            migrationBuilder.Sql(@"
                UPDATE ""HRPolicies"" SET
                    ""OvertimeRateWorkingDay"" = 1.5,
                    ""OvertimeRateOffDay""     = 2.0,
                    ""OvertimeRateHoliday""    = 2.0;");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OvertimeRateHoliday",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "OvertimeRateOffDay",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "OvertimeRateWorkingDay",
                table: "HRPolicies");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "38216706-569c-40cd-ad27-61a66fc41bc8", "9a07da3c-5c97-4683-baf3-ee716943c8b6" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 11, 3, 53, 5, 976, DateTimeKind.Utc).AddTicks(3776));
        }
    }
}
