namespace ERP.Common
{
    /// <summary>
    /// One configurable HR rule-set (mirror of the HRPolicy entity). Behaviour is fully
    /// data-driven: event outcomes are enums, deduction thresholds and weekly offs and
    /// late-classification bands are ROW collections — see the entity for the design notes.
    /// </summary>
    public class HRPolicyVM
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;

        // ---------- Attendance ----------
        public bool AttendanceRequired { get; set; } = true;

        // ---------- Shift ----------
        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }
        public int LateGraceMinutes { get; set; }
        public int EarlyLeaveGraceMinutes { get; set; }
        public int ShortLeaveMinutes { get; set; }
        public bool OnePenaltyPerDay { get; set; } = true;

        // ---------- Event outcomes (AttendanceEventOutcome values) ----------
        public int MissingClockInOutcome { get; set; }
        public int MissingClockOutOutcome { get; set; }
        public decimal? MinimumWorkingHours { get; set; }
        public int MinimumWorkingHoursOutcome { get; set; }

        // ---------- Overtime / late sitting ----------
        public bool OvertimeAllowed { get; set; } = true;
        public int MinOvertimeUnitMinutes { get; set; }
        public int MaxOvertimeMinutesPerDay { get; set; }
        public decimal OvertimeRateWorkingDay { get; set; }
        public decimal OvertimeRateOffDay { get; set; }
        public decimal OvertimeRateHoliday { get; set; }

        // ---------- Leave workflow ----------
        public int SandwichMode { get; set; }
        public int MaxLeavesPerMonth { get; set; }
        public int BackdatedLeaveAllowedDays { get; set; }
        public bool BackdatedNeedsHrApproval { get; set; }
        public int HalfDayNoShowDeductionSource { get; set; }
        public int LeaveYearStartMonth { get; set; }

        // ---------- Probation ----------
        public int ProbationMonths { get; set; }
        public bool ProbationLeavesAllowed { get; set; }
        public int ProbationDeductionSource { get; set; }

        // ---------- Approval ----------
        public int ApprovalLevels { get; set; }
        public int StaleApprovalReminderDays { get; set; }

        // ---------- Rule rows ----------
        public List<HRPolicyWeeklyOffVM> WeeklyOffs { get; set; } = new List<HRPolicyWeeklyOffVM>();
        public List<HRPolicyLateBandVM> LateBands { get; set; } = new List<HRPolicyLateBandVM>();
        public List<HRPolicyDeductionRuleVM> DeductionRules { get; set; } = new List<HRPolicyDeductionRuleVM>();

        // Read-only: how many active employees are assigned this policy (config grid).
        public int AssignedEmployeeCount { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }

    public class HRPolicyWeeklyOffVM
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }

        // .NET DayOfWeek value (0 = Sunday ... 6 = Saturday).
        public int DayOfWeek { get; set; }

        // WeeklyOffType: 1 FullDay, 2 HalfDay.
        public int OffType { get; set; } = 1;

        // Half-day rows only: the time the day ends. null = the middle of the shift.
        public TimeSpan? HalfDayEndTime { get; set; }

        // WeekPattern: 1 All, 2 First ... 6 Last, 7 Odd (1st/3rd/5th), 8 Even (2nd/4th).
        public int WeekPattern { get; set; } = 1;
    }

    public class HRPolicyLateBandVM
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }

        public int FromMinutes { get; set; }

        // null = no upper bound (∞).
        public int? ToMinutes { get; set; }

        // AttendanceEventOutcome value.
        public int Result { get; set; }
    }

    public class HRPolicyDeductionRuleVM
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }

        // AttendanceCounterType value.
        public int CounterType { get; set; }

        // CounterPeriod: 1 Month, 2 LeaveYear.
        public int Period { get; set; } = 1;

        public int FreeAllowance { get; set; }

        // DeductionTriggerMode: 1 EveryN, 2 AtCount.
        public int TriggerMode { get; set; } = 1;

        public int TriggerCount { get; set; } = 1;

        public decimal DeductionDays { get; set; } = 1;

        // DeductionSource value.
        public int DeductionSource { get; set; }

        public int? DeductLeaveTypeId { get; set; }
        public string? DeductLeaveTypeName { get; set; }

        public int Sequence { get; set; }
    }

    public class HRPolicyCountVM
    {
        public int All { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public List<HRPolicyVM>? HRPolicy { get; set; }
    }

    /// <summary>
    /// Bulk policy assignment: set (or clear, PolicyId = null) the policy of the given
    /// employees. Cleared employees fall back to the IsDefault policy.
    /// </summary>
    public class HRPolicyAssignVM
    {
        public int? PolicyId { get; set; }
        public List<int> MasterEmployeeIds { get; set; } = new List<int>();
        public string? UserName { get; set; }
    }

    /// <summary>
    /// One row of the assignment screen: an active employee and the policy that
    /// currently applies (explicit assignment or default fallback).
    /// </summary>
    public class HRPolicyEmployeeAssignmentVM
    {
        public int MasterEmployeeId { get; set; }
        public int EmpNo { get; set; }
        public string? FullName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }

        // Explicit assignment; null => falls back to the default policy.
        public int? PolicyId { get; set; }
        public string? PolicyName { get; set; }

        // The policy actually in effect (assigned ?? default).
        public int? EffectivePolicyId { get; set; }
        public string? EffectivePolicyName { get; set; }
    }
}
