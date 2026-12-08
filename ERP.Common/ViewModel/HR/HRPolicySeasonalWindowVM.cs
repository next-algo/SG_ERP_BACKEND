namespace ERP.Common
{
    /// <summary>
    /// Date-bound shift / weekly-off override (Ramzan timings, winter timings ...).
    /// Null shift/grace = policy's own values keep applying; WindowOffs rows REPLACE
    /// the policy's weekly offs for the window's duration (empty = keep policy's).
    /// </summary>
    public class HRPolicySeasonalWindowVM
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        // null = all policies; set = only this policy.
        public int? PolicyId { get; set; }
        public string? PolicyName { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }

        public int? LateGraceMinutes { get; set; }
        public int? EarlyLeaveGraceMinutes { get; set; }

        public List<HRPolicySeasonalWindowOffVM> WindowOffs { get; set; } = new List<HRPolicySeasonalWindowOffVM>();

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }

    public class HRPolicySeasonalWindowOffVM
    {
        public int Id { get; set; }
        public int WindowId { get; set; }

        // .NET DayOfWeek value (0 = Sunday ... 6 = Saturday).
        public int DayOfWeek { get; set; }

        // WeeklyOffType: 1 FullDay, 2 HalfDay.
        public int OffType { get; set; } = 1;

        // Half-day rows only: the time the day ends. null = the middle of the shift.
        public TimeSpan? HalfDayEndTime { get; set; }

        // WeekPattern: 1 All ... 7 Odd, 8 Even.
        public int WeekPattern { get; set; } = 1;
    }
}
