using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class LeaveType_Table_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaveTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    QuotaDays = table.Column<decimal>(type: "numeric", nullable: false),
                    IsYearlyAllocation = table.Column<bool>(type: "boolean", nullable: false),
                    IsProRata = table.Column<bool>(type: "boolean", nullable: false),
                    IsPaid = table.Column<bool>(type: "boolean", nullable: false),
                    MaxPerMonth = table.Column<int>(type: "integer", nullable: true),
                    MinServiceMonths = table.Column<int>(type: "integer", nullable: false),
                    MinNoticeDays = table.Column<int>(type: "integer", nullable: false),
                    GenderRestriction = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    RequiresAttachment = table.Column<bool>(type: "boolean", nullable: false),
                    OncePerEmployment = table.Column<bool>(type: "boolean", nullable: false),
                    AllowCarryForward = table.Column<bool>(type: "boolean", nullable: false),
                    MaxCarryForwardDays = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ChangeLogs = table.Column<string>(type: "text", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTypes", x => x.Id);
                });

            // Seed the policy-defined leave categories (HR Policies & Procedure - Lahore Centre,
            // section 10.x). Quotas/flags are editable later from the HR config screen; this is
            // only the starting point. Pending HR confirmation: separate Casual/Sick types.
            migrationBuilder.InsertData(
                table: "LeaveTypes",
                columns: new[]
                {
                    "Name", "Description",
                    "QuotaDays", "IsYearlyAllocation", "IsProRata", "IsPaid",
                    "MaxPerMonth", "MinServiceMonths", "MinNoticeDays", "GenderRestriction",
                    "RequiresAttachment", "OncePerEmployment", "AllowCarryForward", "MaxCarryForwardDays",
                    "IsActive", "ChangeLogs", "CreationDate", "CreatedBy", "Status"
                },
                values: new object[,]
                {
                    // 10.1 - Annual: 26/year, max 4/month, carry forward up to 10.
                    { "Annual", "Annual leave (policy 10.1) - 26 days per year, max 4 per month, up to 10 carried forward.",
                      26m, true, true, true,
                      4, 0, 0, null,
                      false, false, true, 10,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 },

                    // 10.2 - Immediate family death: 5 days per occurrence, death certificate required.
                    { "Immediate Family Death", "Bereavement leave (policy 10.2) - 5 days per occurrence, death certificate required.",
                      5m, false, false, true,
                      null, 0, 0, null,
                      true, false, false, 0,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 },

                    // 10.3 - Umrah: max 15 days per occurrence.
                    { "Umrah", "Umrah leave (policy 10.3) - maximum 15 days.",
                      15m, false, false, true,
                      null, 0, 0, null,
                      false, false, false, 0,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 },

                    // 10.4 - Hajj: max 30 days, once per employment, after 1 year of service.
                    { "Hajj", "Hajj leave (policy 10.4) - maximum 30 days, once per employment, requires 1 year of service.",
                      30m, false, false, true,
                      null, 12, 0, null,
                      false, true, false, 0,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 },

                    // 10.5 - Maternity: max 60 days, female employees, medical certificate required.
                    { "Maternity", "Maternity leave (policy 10.5) - maximum 60 days, medical certificate required.",
                      60m, false, false, true,
                      null, 0, 0, "Female",
                      true, false, false, 0,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 },

                    // 10.6 - Marriage: 10 days, once per employment, after 1 year of service, card required.
                    { "Marriage", "Marriage leave (policy 10.6) - 10 days, once per employment, requires 1 year of service and marriage card.",
                      10m, false, false, true,
                      null, 12, 0, null,
                      true, true, false, 0,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 },

                    // Unpaid: no quota; days beyond any balance land here (salary deduction).
                    { "Unpaid", "Unpaid leave - no quota, deducted from salary (balance exhausted or probation, policy 10.7.2).",
                      0m, false, false, false,
                      null, 0, 0, null,
                      false, false, false, 0,
                      true, "[]", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0 }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveTypes");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9e20e6cf-f1b7-499a-9f3b-ea9463d8afb0", "c1935f4f-4c06-442a-8446-bb9e026895b7" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 9, 12, 55, 46, 719, DateTimeKind.Utc).AddTicks(4339));
        }
    }
}
