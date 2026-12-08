using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HRPolicy_Table_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PolicyId",
                table: "MasterEmployees",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HRPolicies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    WeeklyOffDay1 = table.Column<int>(type: "integer", nullable: false),
                    WeeklyOffDay2 = table.Column<int>(type: "integer", nullable: true),
                    IsWeeklyOff2HalfDay = table.Column<bool>(type: "boolean", nullable: false),
                    ShiftStartTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ShiftEndTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    LateGraceMinutes = table.Column<int>(type: "integer", nullable: false),
                    LateUpperLimitMinutes = table.Column<int>(type: "integer", nullable: false),
                    HalfDayAfterMinutes = table.Column<int>(type: "integer", nullable: false),
                    MissingClockInIsHalfDay = table.Column<bool>(type: "boolean", nullable: false),
                    MissingClockOutIsEarlyLeave = table.Column<bool>(type: "boolean", nullable: false),
                    LateWithInfoAllowedPerMonth = table.Column<int>(type: "integer", nullable: false),
                    LateCountForOneLeaveDeduction = table.Column<int>(type: "integer", nullable: false),
                    DeductFromSalaryWhenNoLeaveLeft = table.Column<bool>(type: "boolean", nullable: false),
                    HalfDayLimitPerMonth = table.Column<int>(type: "integer", nullable: false),
                    FirstHalfDayNoDeduction = table.Column<bool>(type: "boolean", nullable: false),
                    HalfDayCountForOneLeaveDeduction = table.Column<int>(type: "integer", nullable: false),
                    ShortLeaveFractionOfShift = table.Column<decimal>(type: "numeric", nullable: false),
                    ShortLeaveLimitPerMonth = table.Column<int>(type: "integer", nullable: false),
                    ShortLeaveNoDeductionUpTo = table.Column<int>(type: "integer", nullable: false),
                    ShortLeaveHalfDayDeductionAt = table.Column<int>(type: "integer", nullable: false),
                    ShortLeaveFullDayDeductionAt = table.Column<int>(type: "integer", nullable: false),
                    MinOvertimeUnitMinutes = table.Column<int>(type: "integer", nullable: false),
                    MaxOvertimeMinutesPerDay = table.Column<int>(type: "integer", nullable: false),
                    OvertimeRequiresApproval = table.Column<bool>(type: "boolean", nullable: false),
                    LateSittingMealAfterHours = table.Column<int>(type: "integer", nullable: false),
                    SandwichRule = table.Column<bool>(type: "boolean", nullable: false),
                    MaxLeavesPerMonth = table.Column<int>(type: "integer", nullable: false),
                    BackdatedLeaveAllowedDays = table.Column<int>(type: "integer", nullable: false),
                    BackdatedNeedsHrApproval = table.Column<bool>(type: "boolean", nullable: false),
                    HalfDayNoShowDeductFromBalance = table.Column<bool>(type: "boolean", nullable: false),
                    LeaveYearStartMonth = table.Column<int>(type: "integer", nullable: false),
                    ProbationMonths = table.Column<int>(type: "integer", nullable: false),
                    ProbationLeavesAllowed = table.Column<bool>(type: "boolean", nullable: false),
                    ProbationDeductFromSalary = table.Column<bool>(type: "boolean", nullable: false),
                    ApprovalLevels = table.Column<int>(type: "integer", nullable: false),
                    StaleApprovalReminderDays = table.Column<int>(type: "integer", nullable: false),
                    ChangeLogs = table.Column<string>(type: "text", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRPolicies", x => x.Id);
                });

            // Policy names must stay unique among live rows (soft-deleted rows excluded),
            // same pattern as LeaveTypes.
            migrationBuilder.Sql(
                @"CREATE UNIQUE INDEX ""IX_HRPolicies_Name_Unique"" ON ""HRPolicies"" (UPPER(""Name"")) WHERE ""Status"" <> 5;");

            // Seed the single default policy. Values mirror the "HR Policies and Procedure -
            // Lahore Centre" document (9.x attendance, 10.x leaves, 14.5 overtime); every one
            // of them is editable from the HR config screen. Unassigned employees resolve to
            // this row (IsDefault = TRUE).
            migrationBuilder.InsertData(
                table: "HRPolicies",
                columns: new[]
                {
                    "Name", "Description", "IsDefault", "IsActive",
                    "WeeklyOffDay1", "WeeklyOffDay2", "IsWeeklyOff2HalfDay", "ShiftStartTime", "ShiftEndTime",
                    "LateGraceMinutes", "LateUpperLimitMinutes", "HalfDayAfterMinutes",
                    "MissingClockInIsHalfDay", "MissingClockOutIsEarlyLeave",
                    "LateWithInfoAllowedPerMonth", "LateCountForOneLeaveDeduction", "DeductFromSalaryWhenNoLeaveLeft",
                    "HalfDayLimitPerMonth", "FirstHalfDayNoDeduction", "HalfDayCountForOneLeaveDeduction",
                    "ShortLeaveFractionOfShift", "ShortLeaveLimitPerMonth", "ShortLeaveNoDeductionUpTo",
                    "ShortLeaveHalfDayDeductionAt", "ShortLeaveFullDayDeductionAt",
                    "MinOvertimeUnitMinutes", "MaxOvertimeMinutesPerDay", "OvertimeRequiresApproval", "LateSittingMealAfterHours",
                    "SandwichRule", "MaxLeavesPerMonth", "BackdatedLeaveAllowedDays", "BackdatedNeedsHrApproval",
                    "HalfDayNoShowDeductFromBalance", "LeaveYearStartMonth",
                    "ProbationMonths", "ProbationLeavesAllowed", "ProbationDeductFromSalary",
                    "ApprovalLevels", "StaleApprovalReminderDays",
                    "ChangeLogs", "CreationDate", "CreatedBy", "Status"
                },
                values: new object[]
                {
                    "Default Policy", "Company-wide default rule-set seeded from the HR Policies & Procedure document (Lahore Centre). Applies to every employee without an explicit policy assignment.", true, true,
                    0, null, false, new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0),
                    0, 119, 120,
                    true, true,
                    2, 3, true,
                    1, true, 2,
                    0.5m, 2, 2,
                    3, 4,
                    60, 0, true, 3,
                    false, 4, 7, true,
                    true, 1,
                    3, false, true,
                    1, 3,
                    "[]", new DateTime(2026, 7, 11, 0, 0, 0, DateTimeKind.Utc), "SYSTEM", 0
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "0617bc4f-da0b-48b1-95f7-f5462848d583", "9ae779cf-6142-4301-bd3e-839942664bf5" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 19, 32, 9, 999, DateTimeKind.Utc).AddTicks(2867));

            migrationBuilder.CreateIndex(
                name: "IX_MasterEmployees_PolicyId",
                table: "MasterEmployees",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicies_IsDefault",
                table: "HRPolicies",
                column: "IsDefault",
                unique: true,
                filter: "\"IsDefault\" = TRUE AND \"Status\" <> 5");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterEmployees_HRPolicies_PolicyId",
                table: "MasterEmployees",
                column: "PolicyId",
                principalTable: "HRPolicies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MasterEmployees_HRPolicies_PolicyId",
                table: "MasterEmployees");

            migrationBuilder.DropTable(
                name: "HRPolicies");

            migrationBuilder.DropIndex(
                name: "IX_MasterEmployees_PolicyId",
                table: "MasterEmployees");

            migrationBuilder.DropColumn(
                name: "PolicyId",
                table: "MasterEmployees");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "357440bf-4ffe-424c-8a43-50407b8a2a57",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "7e036fc8-264b-418f-8556-65186be82d54", "0b38ae8b-779d-4c36-aae0-824cd4f4a297" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "001",
                column: "CreationDate",
                value: new DateTime(2026, 7, 10, 11, 43, 31, 835, DateTimeKind.Utc).AddTicks(9142));
        }
    }
}
