using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AttendanceRecordShiftTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "ShiftEndTime",
                table: "EmployeeAttendanceRecords",
                type: "interval",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "ShiftStartTime",
                table: "EmployeeAttendanceRecords",
                type: "interval",
                nullable: true);

            // Backfill the REAL shift on existing records from the grace-adjusted allowed times
            // they already carry. The effective shift + grace come from where the classifier took
            // them — the employee's active policy (else the default), overridden by a seasonal
            // window in force on that date (policy-specific window beats a global one).
            //
            // Grace values changed over time (Early Out Grace only exists since 2026-09-22), so
            // the current grace can't simply be added back. Per side, in order:
            //   allowed ∓ grace = policy shift  → the policy shift
            //   allowed = policy shift          → it (grace was 0 when classified)
            //   otherwise (shift changed since) → allowed ∓ current grace; no early grace
            //                                     before 2026-09-22, so the end is allowed-out as is
            migrationBuilder.Sql(@"
UPDATE ""EmployeeAttendanceRecords"" r
SET ""ShiftStartTime"" = CASE
        WHEN x.ain - x.lg = x.es OR x.ain = x.es THEN x.es
        ELSE x.ain - x.lg END,
    ""ShiftEndTime"" = CASE
        WHEN x.aout IS NULL THEN NULL
        WHEN x.aout + x.eg = x.ee OR x.aout = x.ee THEN x.ee
        WHEN x.d < DATE '2026-09-22' THEN x.aout
        ELSE x.aout + x.eg END
FROM (
    SELECT r2.""Id"",
           r2.""ClockInAllowedTime""  AS ain,
           r2.""ClockOutAllowedTime"" AS aout,
           (r2.""AttendanceDate"" AT TIME ZONE 'Asia/Karachi')::date AS d,
           COALESCE(w.""ShiftStartTime"", p.""ShiftStartTime"") AS es,
           COALESCE(w.""ShiftEndTime"", p.""ShiftEndTime"")     AS ee,
           make_interval(mins => COALESCE(w.""LateGraceMinutes"", p.""LateGraceMinutes"", 0))             AS lg,
           make_interval(mins => COALESCE(w.""EarlyLeaveGraceMinutes"", p.""EarlyLeaveGraceMinutes"", 0)) AS eg
    FROM ""EmployeeAttendanceRecords"" r2
    JOIN ""MasterEmployees"" me ON me.""Id"" = r2.""MasterEmployeeId""
    JOIN ""HRPolicies"" p ON p.""Id"" = COALESCE(
            (SELECT pp.""Id"" FROM ""HRPolicies"" pp WHERE pp.""Id"" = me.""PolicyId"" AND pp.""IsActive""),
            (SELECT pd.""Id"" FROM ""HRPolicies"" pd WHERE pd.""IsDefault"" LIMIT 1))
    LEFT JOIN LATERAL (
        SELECT w1.""ShiftStartTime"", w1.""ShiftEndTime"", w1.""LateGraceMinutes"", w1.""EarlyLeaveGraceMinutes""
        FROM ""HRPolicySeasonalWindows"" w1
        WHERE (w1.""FromDate"" AT TIME ZONE 'Asia/Karachi')::date <= (r2.""AttendanceDate"" AT TIME ZONE 'Asia/Karachi')::date
          AND (r2.""AttendanceDate"" AT TIME ZONE 'Asia/Karachi')::date <= (w1.""ToDate"" AT TIME ZONE 'Asia/Karachi')::date
          AND (w1.""PolicyId"" IS NULL OR w1.""PolicyId"" = p.""Id"")
        ORDER BY (w1.""PolicyId"" IS NOT NULL) DESC
        LIMIT 1
    ) w ON true
    WHERE r2.""ClockInAllowedTime"" IS NOT NULL
) x
WHERE x.""Id"" = r.""Id"";
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShiftEndTime",
                table: "EmployeeAttendanceRecords");

            migrationBuilder.DropColumn(
                name: "ShiftStartTime",
                table: "EmployeeAttendanceRecords");
        }
    }
}
