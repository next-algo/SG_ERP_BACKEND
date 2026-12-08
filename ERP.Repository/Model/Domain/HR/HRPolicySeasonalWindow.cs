using ERP.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// A date-bound, auto-expiring override of a policy's shift and/or weekly offs —
    /// Ramzan timings, winter/summer timings, temporary Saturday-off arrangements.
    ///
    /// Scope: PolicyId null = applies to EVERY policy; set = that policy only.
    /// A policy-specific window beats a global one on the same date.
    ///
    /// Per-date resolution (EOD engine):
    ///   window  = policy-specific window containing the date ?? global window containing it
    ///   shift   = window.ShiftStart/End   ?? policy shift        (null = keep policy's)
    ///   grace   = window.LateGraceMinutes ?? policy grace
    ///   offs    = window has WindowOffs rows ? they REPLACE the policy's weekly offs
    ///             : policy's own weekly offs
    ///
    /// Dates are frozen in the row, so history stays correct: recalculating a day
    /// months later still applies the window that covered that day. Next year = new row.
    /// </summary>
    public class HRPolicySeasonalWindow : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(60)]
        public string? Name { get; set; }
        public string? Description { get; set; }

        // null = all policies; set = only this policy's employees.
        public int? PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public HRPolicy? Policy { get; set; }

        // Inclusive window.
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // null = the policy's own shift keeps applying.
        public TimeSpan? ShiftStartTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }

        // null = the policy's own grace keeps applying.
        public int? LateGraceMinutes { get; set; }

        // null = the policy's own early-out grace keeps applying.
        public int? EarlyLeaveGraceMinutes { get; set; }

        // Empty = the policy's own weekly offs keep applying; any rows REPLACE them
        // for the window's duration (replace, not merge — so offs can also be removed).
        public List<HRPolicySeasonalWindowOff> WindowOffs { get; set; } = new List<HRPolicySeasonalWindowOff>();

        public List<ChangeLog> ChangeLogs { get; set; } = new List<ChangeLog>();
    }

    /// <summary>One weekly-off row of a seasonal window (same shape as HRPolicyWeeklyOff).</summary>
    public class HRPolicySeasonalWindowOff : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int WindowId { get; set; }

        [ForeignKey("WindowId")]
        public HRPolicySeasonalWindow? Window { get; set; }

        // .NET DayOfWeek value (0 = Sunday ... 6 = Saturday).
        public int DayOfWeek { get; set; }

        public WeeklyOffType OffType { get; set; } = WeeklyOffType.FullDay;

        // Half-day rows only: the time the day ends. Empty = the middle of the shift.
        public TimeSpan? HalfDayEndTime { get; set; }

        public WeekPattern WeekPattern { get; set; } = WeekPattern.All;
    }
}
