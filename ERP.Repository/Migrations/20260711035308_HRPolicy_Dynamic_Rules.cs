using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class HRPolicy_Dynamic_Rules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ═══════════════════════════════════════════════════════════════════
            // Restructure HRPolicy from fixed booleans/thresholds to fully dynamic
            // rule ROWS. Order matters: create the rule tables first, convert the
            // old columns' data into rows, fix the renamed columns' values, and
            // only then drop the old columns. Runs per policy row, so any policies
            // created since the first migration convert too — not just the seed.
            // ═══════════════════════════════════════════════════════════════════

            migrationBuilder.CreateTable(
                name: "HRPolicyDeductionRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PolicyId = table.Column<int>(type: "integer", nullable: false),
                    CounterType = table.Column<int>(type: "integer", nullable: false),
                    Period = table.Column<int>(type: "integer", nullable: false),
                    FreeAllowance = table.Column<int>(type: "integer", nullable: false),
                    TriggerMode = table.Column<int>(type: "integer", nullable: false),
                    TriggerCount = table.Column<int>(type: "integer", nullable: false),
                    DeductionDays = table.Column<decimal>(type: "numeric", nullable: false),
                    DeductionSource = table.Column<int>(type: "integer", nullable: false),
                    DeductLeaveTypeId = table.Column<int>(type: "integer", nullable: true),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRPolicyDeductionRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HRPolicyDeductionRules_HRPolicies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "HRPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HRPolicyDeductionRules_LeaveTypes_DeductLeaveTypeId",
                        column: x => x.DeductLeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HRPolicyLateBands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PolicyId = table.Column<int>(type: "integer", nullable: false),
                    FromMinutes = table.Column<int>(type: "integer", nullable: false),
                    ToMinutes = table.Column<int>(type: "integer", nullable: true),
                    Result = table.Column<int>(type: "integer", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRPolicyLateBands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HRPolicyLateBands_HRPolicies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "HRPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HRPolicyWeeklyOffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PolicyId = table.Column<int>(type: "integer", nullable: false),
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    OffType = table.Column<int>(type: "integer", nullable: false),
                    WeekPattern = table.Column<int>(type: "integer", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HRPolicyWeeklyOffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HRPolicyWeeklyOffs_HRPolicies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "HRPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ---- Convert old fixed columns into rule rows (per policy) ----

            // Weekly offs: day 1 always full; day 2 full/half per the old flag.
            migrationBuilder.Sql(@"
                INSERT INTO ""HRPolicyWeeklyOffs"" (""PolicyId"", ""DayOfWeek"", ""OffType"", ""WeekPattern"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", ""WeeklyOffDay1"", 1, 1, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0 FROM ""HRPolicies"";

                INSERT INTO ""HRPolicyWeeklyOffs"" (""PolicyId"", ""DayOfWeek"", ""OffType"", ""WeekPattern"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", ""WeeklyOffDay2"", CASE WHEN ""IsWeeklyOff2HalfDay"" THEN 2 ELSE 1 END, 1, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0
                FROM ""HRPolicies"" WHERE ""WeeklyOffDay2"" IS NOT NULL;");

            // Late bands: 0..LateUpperLimit => Late (1); HalfDayAfter..∞ => HalfDay (2).
            migrationBuilder.Sql(@"
                INSERT INTO ""HRPolicyLateBands"" (""PolicyId"", ""FromMinutes"", ""ToMinutes"", ""Result"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", 0, ""LateUpperLimitMinutes"", 1, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0 FROM ""HRPolicies"";

                INSERT INTO ""HRPolicyLateBands"" (""PolicyId"", ""FromMinutes"", ""ToMinutes"", ""Result"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", ""HalfDayAfterMinutes"", NULL, 2, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0 FROM ""HRPolicies"";");

            // Deduction rules. Deductions debit the Annual balance by default (nullable —
            // the engine resolves the company's main type at run time when NULL).
            //   Late:       first N free, then every M lates = 1 day.
            //   Half day:   first one free per the old flag, then every M = 1 day.
            //   Short leave: tiered — at count X = half day, at count Y = full day.
            migrationBuilder.Sql(@"
                INSERT INTO ""HRPolicyDeductionRules"" (""PolicyId"", ""CounterType"", ""Period"", ""FreeAllowance"", ""TriggerMode"", ""TriggerCount"", ""DeductionDays"", ""DeductionSource"", ""DeductLeaveTypeId"", ""Sequence"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", 1, 1, ""LateWithInfoAllowedPerMonth"", 1, GREATEST(""LateCountForOneLeaveDeduction"", 1), 1.0,
                       CASE WHEN ""DeductFromSalaryWhenNoLeaveLeft"" THEN 3 ELSE 1 END,
                       (SELECT lt.""Id"" FROM ""LeaveTypes"" lt WHERE UPPER(lt.""Name"") = 'ANNUAL' AND lt.""Status"" <> 5 LIMIT 1),
                       1, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0
                FROM ""HRPolicies"";

                INSERT INTO ""HRPolicyDeductionRules"" (""PolicyId"", ""CounterType"", ""Period"", ""FreeAllowance"", ""TriggerMode"", ""TriggerCount"", ""DeductionDays"", ""DeductionSource"", ""DeductLeaveTypeId"", ""Sequence"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", 2, 1, CASE WHEN ""FirstHalfDayNoDeduction"" THEN 1 ELSE 0 END, 1, GREATEST(""HalfDayCountForOneLeaveDeduction"", 1), 1.0,
                       CASE WHEN ""DeductFromSalaryWhenNoLeaveLeft"" THEN 3 ELSE 1 END,
                       (SELECT lt.""Id"" FROM ""LeaveTypes"" lt WHERE UPPER(lt.""Name"") = 'ANNUAL' AND lt.""Status"" <> 5 LIMIT 1),
                       1, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0
                FROM ""HRPolicies"";

                INSERT INTO ""HRPolicyDeductionRules"" (""PolicyId"", ""CounterType"", ""Period"", ""FreeAllowance"", ""TriggerMode"", ""TriggerCount"", ""DeductionDays"", ""DeductionSource"", ""DeductLeaveTypeId"", ""Sequence"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", 3, 1, ""ShortLeaveNoDeductionUpTo"", 2, GREATEST(""ShortLeaveHalfDayDeductionAt"", 1), 0.5,
                       CASE WHEN ""DeductFromSalaryWhenNoLeaveLeft"" THEN 3 ELSE 1 END,
                       (SELECT lt.""Id"" FROM ""LeaveTypes"" lt WHERE UPPER(lt.""Name"") = 'ANNUAL' AND lt.""Status"" <> 5 LIMIT 1),
                       1, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0
                FROM ""HRPolicies"";

                INSERT INTO ""HRPolicyDeductionRules"" (""PolicyId"", ""CounterType"", ""Period"", ""FreeAllowance"", ""TriggerMode"", ""TriggerCount"", ""DeductionDays"", ""DeductionSource"", ""DeductLeaveTypeId"", ""Sequence"", ""CreationDate"", ""CreatedBy"", ""Status"")
                SELECT ""Id"", 3, 1, ""ShortLeaveNoDeductionUpTo"", 2, GREATEST(""ShortLeaveFullDayDeductionAt"", 1), 1.0,
                       CASE WHEN ""DeductFromSalaryWhenNoLeaveLeft"" THEN 3 ELSE 1 END,
                       (SELECT lt.""Id"" FROM ""LeaveTypes"" lt WHERE UPPER(lt.""Name"") = 'ANNUAL' AND lt.""Status"" <> 5 LIMIT 1),
                       2, NOW() AT TIME ZONE 'UTC', 'MIGRATION', 0
                FROM ""HRPolicies"";");

            // ---- Repurpose columns for the new enum fields ----
            // The renames reuse existing int columns; their OLD values are a different
            // meaning entirely, so each is recomputed from the original flags right after.

            migrationBuilder.RenameColumn(
                name: "WeeklyOffDay1",
                table: "HRPolicies",
                newName: "SandwichMode");

            migrationBuilder.RenameColumn(
                name: "ShortLeaveNoDeductionUpTo",
                table: "HRPolicies",
                newName: "ProbationDeductionSource");

            migrationBuilder.RenameColumn(
                name: "ShortLeaveLimitPerMonth",
                table: "HRPolicies",
                newName: "MissingClockOutOutcome");

            migrationBuilder.RenameColumn(
                name: "ShortLeaveHalfDayDeductionAt",
                table: "HRPolicies",
                newName: "MissingClockInOutcome");

            migrationBuilder.RenameColumn(
                name: "ShortLeaveFullDayDeductionAt",
                table: "HRPolicies",
                newName: "HalfDayNoShowDeductionSource");

            migrationBuilder.Sql(@"
                UPDATE ""HRPolicies"" SET
                    ""SandwichMode""                 = CASE WHEN ""SandwichRule"" THEN 1 ELSE 0 END,
                    ""MissingClockInOutcome""        = CASE WHEN ""MissingClockInIsHalfDay"" THEN 2 ELSE 0 END,
                    ""MissingClockOutOutcome""       = CASE WHEN ""MissingClockOutIsEarlyLeave"" THEN 5 ELSE 0 END,
                    ""HalfDayNoShowDeductionSource"" = CASE WHEN ""HalfDayNoShowDeductFromBalance"" THEN 1 ELSE 2 END,
                    ""ProbationDeductionSource""     = CASE WHEN ""ProbationDeductFromSalary"" THEN 2 ELSE 1 END;");

            // ---- Old fixed columns are now fully represented as rows/enums: drop ----

            migrationBuilder.DropColumn(
                name: "DeductFromSalaryWhenNoLeaveLeft",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "FirstHalfDayNoDeduction",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "HalfDayAfterMinutes",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "HalfDayCountForOneLeaveDeduction",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "HalfDayLimitPerMonth",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "HalfDayNoShowDeductFromBalance",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "IsWeeklyOff2HalfDay",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "LateCountForOneLeaveDeduction",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "LateUpperLimitMinutes",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "LateWithInfoAllowedPerMonth",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "MissingClockInIsHalfDay",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "MissingClockOutIsEarlyLeave",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "ProbationDeductFromSalary",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "SandwichRule",
                table: "HRPolicies");

            migrationBuilder.DropColumn(
                name: "WeeklyOffDay2",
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

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicyDeductionRules_DeductLeaveTypeId",
                table: "HRPolicyDeductionRules",
                column: "DeductLeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicyDeductionRules_PolicyId",
                table: "HRPolicyDeductionRules",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicyLateBands_PolicyId",
                table: "HRPolicyLateBands",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_HRPolicyWeeklyOffs_PolicyId",
                table: "HRPolicyWeeklyOffs",
                column: "PolicyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HRPolicyDeductionRules");

            migrationBuilder.DropTable(
                name: "HRPolicyLateBands");

            migrationBuilder.DropTable(
                name: "HRPolicyWeeklyOffs");

            migrationBuilder.RenameColumn(
                name: "SandwichMode",
                table: "HRPolicies",
                newName: "WeeklyOffDay1");

            migrationBuilder.RenameColumn(
                name: "ProbationDeductionSource",
                table: "HRPolicies",
                newName: "ShortLeaveNoDeductionUpTo");

            migrationBuilder.RenameColumn(
                name: "MissingClockOutOutcome",
                table: "HRPolicies",
                newName: "ShortLeaveLimitPerMonth");

            migrationBuilder.RenameColumn(
                name: "MissingClockInOutcome",
                table: "HRPolicies",
                newName: "ShortLeaveHalfDayDeductionAt");

            migrationBuilder.RenameColumn(
                name: "HalfDayNoShowDeductionSource",
                table: "HRPolicies",
                newName: "ShortLeaveFullDayDeductionAt");

            migrationBuilder.AddColumn<bool>(
                name: "DeductFromSalaryWhenNoLeaveLeft",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FirstHalfDayNoDeduction",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "HalfDayAfterMinutes",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HalfDayCountForOneLeaveDeduction",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HalfDayLimitPerMonth",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "HalfDayNoShowDeductFromBalance",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWeeklyOff2HalfDay",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LateCountForOneLeaveDeduction",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LateUpperLimitMinutes",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LateWithInfoAllowedPerMonth",
                table: "HRPolicies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "MissingClockInIsHalfDay",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MissingClockOutIsEarlyLeave",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ProbationDeductFromSalary",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SandwichRule",
                table: "HRPolicies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WeeklyOffDay2",
                table: "HRPolicies",
                type: "integer",
                nullable: true);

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
        }
    }
}
