using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class LeaveType_CarryForward_Nullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "MaxCarryForwardDays",
                table: "LeaveTypes",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            // Event/once types never had a real cap (AllowCarryForward = false); now that
            // null means "no cap", normalise their placeholder 0 to NULL.
            migrationBuilder.Sql(
                @"UPDATE ""LeaveTypes"" SET ""MaxCarryForwardDays"" = NULL WHERE ""AllowCarryForward"" = false;");

            // DB-level duplicate-name guard (the repo also checks, but only app-side).
            // Filtered on soft-delete so a deleted type's name can be reused (Status 5 = Deleted).
            migrationBuilder.Sql(
                @"CREATE UNIQUE INDEX ""IX_LeaveTypes_Name_Unique"" ON ""LeaveTypes"" (UPPER(""Name"")) WHERE ""Status"" <> 5;");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "63282031-314b-4bc6-8af8-00f90d502edc", "201d574b-a1bb-4217-a78d-dff86968b059" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 10, 9, 37, 642, DateTimeKind.Utc).AddTicks(9157));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ""IX_LeaveTypes_Name_Unique"";");

            migrationBuilder.Sql(
                @"UPDATE ""LeaveTypes"" SET ""MaxCarryForwardDays"" = 0 WHERE ""MaxCarryForwardDays"" IS NULL;");

            migrationBuilder.AlterColumn<int>(
                name: "MaxCarryForwardDays",
                table: "LeaveTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "2a27d029-b35a-4951-aacb-56db12a7e704", "277344a4-f4d7-4145-ad68-3f78ab740cf5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 7, 54, 45, 240, DateTimeKind.Utc).AddTicks(6206));
        }
    }
}
