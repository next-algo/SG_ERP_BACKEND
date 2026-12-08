using ERP.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// One configurable HR rule-set. EVERY behavioural rule of the HR module lives here —
    /// nothing is hardcoded — because the product runs at many organizations and each has
    /// its own rules. HR creates as many policies as needed ("Head Office", "Factory", ...)
    /// and assigns them per employee (MasterEmployee.PolicyId); employees without an
    /// assignment fall back to the single IsDefault policy.
    ///
    /// Resolution: MasterEmployee.PolicyId ?? (the IsDefault row). Consumers (leave apply
    /// validations, approval flow, EOD attendance engine) must ALWAYS read rules through
    /// that resolution — never from constants.
    ///
    /// DESIGN — three data-driven layers (no booleans-with-baked-in-consequences):
    ///  1. Event outcomes: what a missing punch etc. TURNS INTO is an enum the company
    ///     picks (AttendanceEventOutcome), not a fixed consequence.
    ///  2. Deduction rules: counter thresholds → deductions live as HRPolicyDeductionRule
    ///     ROWS ("every 3 lates = 1 day from balance"), so any combination is data.
    ///  3. Classification bands: arrival-delay ranges → status live as HRPolicyLateBand
    ///     ROWS, so a company can have 2 bands or 5.
    /// Weekly offs are HRPolicyWeeklyOff rows (day + full/half + week pattern), covering
    /// arrangements like "alternate Saturdays off".
    ///
    /// The "HR Policies and Procedure - Lahore Centre" document is ONLY the seed data —
    /// the schema itself must fit any organization's policies.
    /// </summary>
    public class HRPolicy : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(60)]
        public string? Name { get; set; }
        public string? Description { get; set; }

        // Exactly one policy carries IsDefault = true — the fallback for unassigned employees.
        public bool IsDefault { get; set; } = false;

        // Inactive policies are hidden from the assignment dropdown but keep their history.
        public bool IsActive { get; set; } = true;

        // ═══════════════ Attendance ═══════════════

        // Master switch for the whole punch pipeline. OFF = attendance-exempt staff
        // (field managers, roaming roles): the EOD engine marks every working day
        // EXEMPT (payable — never ABSENT) and skips late bands, missing-punch
        // outcomes, attendance deductions and overtime for them. Leaves still work.
        public bool AttendanceRequired { get; set; } = true;

        // ═══════════════ Shift ═══════════════

        // Default shift window; drives the allowed clock-in/out times on attendance records.
        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }

        // Minutes of grace after shift start before the late bands apply at all (0 = none).
        public int LateGraceMinutes { get; set; } = 0;

        // Minutes of grace BEFORE shift end before an early departure is counted (0 = none).
        // Mirrors LateGraceMinutes on the way out — an employee allowed to leave, say, 15 min
        // early isn't flagged until they leave more than this before shift end.
        public int EarlyLeaveGraceMinutes { get; set; } = 0;

        // How early (in minutes) a departure still counts as a SHORT LEAVE rather than a bigger
        // early-leave / half-day; measured before shift end. Was a fraction of the shift — now a
        // direct minute value, which HR can set without knowing the shift length.
        public int ShortLeaveMinutes { get; set; } = 30;

        // One penalty per day: when the ARRIVAL is already penalised (late, a half day / absent
        // caused by lateness, or a missing clock-in), the DEPARTURE side that day (short leave,
        // early leave, missing clock-out) is not counted towards the deduction counters.
        // OFF = both sides count independently.
        public bool OnePenaltyPerDay { get; set; } = true;

        // ═══════════════ Event outcomes (configurable consequences) ═══════════════

        // What a missing IN punch turns into (Ignore / Late / HalfDay / Absent / ShortLeave).
        public AttendanceEventOutcome MissingClockInOutcome { get; set; } = AttendanceEventOutcome.CountAsHalfDay;

        // What a missing OUT punch turns into (Ignore / EarlyLeave / HalfDay / Absent).
        public AttendanceEventOutcome MissingClockOutOutcome { get; set; } = AttendanceEventOutcome.CountAsEarlyLeave;

        // Both punches present, but too little time between them (e.g. arrived very late
        // AND left at the normal time) is a genuinely different problem than lateness or a
        // missing punch — the day's total hours simply fell short. null = not enforced.
        public decimal? MinimumWorkingHours { get; set; }

        // What falling short of MinimumWorkingHours turns into — same vocabulary as every
        // other event outcome, HR's own choice (e.g. CountAsHalfDay or CountAsAbsent).
        public AttendanceEventOutcome MinimumWorkingHoursOutcome { get; set; } = AttendanceEventOutcome.Ignore;

        // ═══════════════ Overtime / late sitting ═══════════════

        // Master switch: when OFF the EOD engine never computes overtime for this
        // policy's employees — staying late simply counts for nothing. Employees
        // who don't get overtime are assigned a policy with this off.
        public bool OvertimeAllowed { get; set; } = true;

        public int MinOvertimeUnitMinutes { get; set; } = 60;

        // 0 = no daily cap configured.
        public int MaxOvertimeMinutesPerDay { get; set; } = 0;

        // Pay multipliers on the per-hour salary rate, by the kind of day the
        // overtime falls on (companies commonly pay 1.5x/2x/3x; holidays higher).
        // 0 = overtime on that kind of day is unpaid.
        public decimal OvertimeRateWorkingDay { get; set; } = 1.5m;
        public decimal OvertimeRateOffDay { get; set; } = 2.0m;
        public decimal OvertimeRateHoliday { get; set; } = 2.0m;

        // ═══════════════ Leave workflow ═══════════════

        // How off days inside a leave range are charged (None / Enclosed / Adjacent).
        public SandwichMode SandwichMode { get; set; } = SandwichMode.None;

        // Maximum leave days an employee can avail in a single month (all types). 0 = no cap.
        public int MaxLeavesPerMonth { get; set; } = 4;

        // How many days in the past a leave may still be applied for (regularization).
        public int BackdatedLeaveAllowedDays { get; set; } = 7;

        // Backdated applications need an HR-level role to approve.
        public bool BackdatedNeedsHrApproval { get; set; } = true;

        // Half-day leave but the employee never showed up: where the other half is
        // deducted from (LeaveBalance / Salary / BalanceThenSalary).
        public DeductionSource HalfDayNoShowDeductionSource { get; set; } = DeductionSource.LeaveBalance;

        // The month the leave year starts in (1 = January, 7 = July fiscal).
        public int LeaveYearStartMonth { get; set; } = 1;

        // ═══════════════ Probation ═══════════════

        public int ProbationMonths { get; set; } = 3;

        // Paid leaves allowed during probation at all (per-type eligibility is
        // additionally governed by LeaveType.MinServiceMonths).
        public bool ProbationLeavesAllowed { get; set; } = false;

        // During probation, where late/half-day/short-leave deductions go.
        public DeductionSource ProbationDeductionSource { get; set; } = DeductionSource.Salary;

        // ═══════════════ Approval ═══════════════

        // 1 = line manager only; 2 = manager then HR confirmation.
        public int ApprovalLevels { get; set; } = 1;

        // Remind HR when a request stays pending this many days (0 = never).
        public int StaleApprovalReminderDays { get; set; } = 3;

        // ═══════════════ Rule rows (the dynamic parts) ═══════════════

        // Weekly off days (day + full/half + week pattern; e.g. Sunday full + alternate Saturdays).
        public List<HRPolicyWeeklyOff> WeeklyOffs { get; set; } = new List<HRPolicyWeeklyOff>();

        // Arrival-delay classification bands (0-119 => Late, 120+ => HalfDay, ...).
        public List<HRPolicyLateBand> LateBands { get; set; } = new List<HRPolicyLateBand>();

        // Counter → deduction rules ("every 3 lates in a month = 1 day from balance").
        public List<HRPolicyDeductionRule> DeductionRules { get; set; } = new List<HRPolicyDeductionRule>();

        public List<ChangeLog> ChangeLogs { get; set; } = new List<ChangeLog>();
    }

    /// <summary>
    /// One weekly off arrangement of a policy. Multiple rows compose the full picture:
    /// (Sunday, FullDay, All) + (Saturday, FullDay, Even) = Sundays off + 2nd/4th Saturdays off.
    /// </summary>
    public class HRPolicyWeeklyOff : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public HRPolicy? Policy { get; set; }

        // .NET DayOfWeek value (0 = Sunday ... 6 = Saturday).
        public int DayOfWeek { get; set; }

        public WeeklyOffType OffType { get; set; } = WeeklyOffType.FullDay;

        // Half-day rows only: the time the day ends (e.g. Saturday till 4:00 PM).
        // Empty = the middle of the shift.
        public TimeSpan? HalfDayEndTime { get; set; }

        // Which weeks of the month this off applies to (All / First / ... / Odd / Even).
        public WeekPattern WeekPattern { get; set; } = WeekPattern.All;
    }

    /// <summary>
    /// One arrival-delay classification band. Minutes are measured AFTER the grace period.
    /// Bands must not overlap; ToMinutes null = open-ended (∞).
    /// Example rows: (0, 119, CountAsLate), (120, null, CountAsHalfDay).
    /// </summary>
    public class HRPolicyLateBand : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public HRPolicy? Policy { get; set; }

        public int FromMinutes { get; set; }

        // null = no upper bound.
        public int? ToMinutes { get; set; }

        // What an arrival inside this band counts as.
        public AttendanceEventOutcome Result { get; set; } = AttendanceEventOutcome.CountAsLate;
    }

    /// <summary>
    /// One counter → deduction rule. The EOD engine keeps per-employee counters
    /// (lates, half days, short leaves, missing punches ... per month or leave year)
    /// and applies these rules against them:
    ///
    ///  "First 2 lates free, then every 3 lates = 1 day from balance (salary when empty)"
    ///     = (Late, Month, FreeAllowance 2, EveryN 3, 1.0, BalanceThenSalary)
    ///  "3rd short leave = half day, 4th = full day"
    ///     = (ShortLeave, Month, 2, AtCount 3, 0.5, ...) + (ShortLeave, Month, 2, AtCount 4, 1.0, ...)
    ///  "Missing clock-in deducts a full day from salary immediately"
    ///     = (MissingClockIn, Month, 0, EveryN 1, 1.0, Salary)
    /// </summary>
    public class HRPolicyDeductionRule : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public HRPolicy? Policy { get; set; }

        // Which counter this rule watches.
        public AttendanceCounterType CounterType { get; set; }

        // The window the counter resets in (Month / LeaveYear).
        public CounterPeriod Period { get; set; } = CounterPeriod.Month;

        // First N occurrences in the period carry no deduction.
        public int FreeAllowance { get; set; } = 0;

        // EveryN = repeats every N beyond the allowance; AtCount = fires once at count N.
        public DeductionTriggerMode TriggerMode { get; set; } = DeductionTriggerMode.EveryN;

        public int TriggerCount { get; set; } = 1;

        // Days deducted when the rule fires (0.5, 1, 2 ...).
        public decimal DeductionDays { get; set; } = 1m;

        public DeductionSource DeductionSource { get; set; } = DeductionSource.BalanceThenSalary;

        // Which leave type's balance the deduction debits (ledger AttendanceDeduction
        // rows need a type). null = the company's main/annual type resolved at run time.
        public int? DeductLeaveTypeId { get; set; }

        [ForeignKey("DeductLeaveTypeId")]
        public LeaveType? DeductLeaveType { get; set; }

        // Display/evaluation order inside the policy (tiered AtCount rules).
        public int Sequence { get; set; } = 0;
    }
}
