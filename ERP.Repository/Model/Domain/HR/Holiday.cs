using ERP.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// A single company-wide (or department/branch-scoped) NON-WORKING day, e.g. national
    /// holidays (14 Aug Independence Day, 23 Mar Pakistan Day, 25 Dec) and religious gazetted
    /// holidays (Eid-ul-Fitr, Eid-ul-Azha, Ashura).
    ///
    /// One row = one holiday occurrence (a single day, or a date range for multi-day holidays
    /// such as the 3 days of Eid). The attendance engine checks this table BEFORE classifying a
    /// day: if a date falls inside a holiday, the day is neither Absent nor Late, and is paid
    /// when <see cref="IsPaid"/> is true.
    ///
    /// NOTE on Hajj / Umrah: per policy 10.3 (Umrah, max 15 days) and 10.4 (Hajj, max 30 days
    /// after 1 year service) these are INDIVIDUAL LEAVES an employee applies for, NOT company
    /// holidays. They are intentionally NOT modelled here; they belong to a LeaveType / leave
    /// application table. This entity only covers calendar holidays that apply to everyone in
    /// the scope.
    ///
    /// Scope resolution (most specific wins): DepartmentId / Region -> company-wide
    /// (both null). Mirrors the scoping approach used in <see cref="AttendancePolicy"/>.
    /// </summary>
    public class Holiday : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // e.g. "Independence Day", "Eid-ul-Azha (Day 1)", "Ashura".
        public string? Name { get; set; }
        public string? Description { get; set; }

        // ---------------- Classification ----------------
        public HolidayType Type { get; set; } = HolidayType.National;

        // Optional holidays (HolidayType.Optional) are not granted to everyone automatically;
        // an employee may choose them. When true the attendance engine should only treat it as
        // a holiday for employees who opted in (otherwise it is a normal working day).
        public bool IsOptional { get; set; } = false;

        // ---------------- Date / range ----------------
        // The actual calendar date of this occurrence. For a multi-day holiday (Eid) either
        // create one row per day OR set ToDate to the last day of the range.
        public DateTime FromDate { get; set; }

        // null => single-day holiday. Set => holiday spans [Date, ToDate] inclusive.
        public DateTime? ToDate { get; set; }

        // ---------------- Recurrence ----------------
        // Fixed-Gregorian holidays (14 Aug, 23 Mar, 25 Dec) recur on the same month/day every
        // year, so the calendar for the next year can be auto-generated.
        // Religious holidays follow the lunar calendar and are announced per year, so they are
        // entered as one-off dated rows (IsRecurringAnnually = false).
        public bool IsRecurringAnnually { get; set; } = false;

        // Only used when IsRecurringAnnually = true (1-12 / 1-31). Lets the system roll the
        // holiday forward to the next leave year without re-entry.
        public int? RecurMonth { get; set; }
        public int? RecurDay { get; set; }

        // ---------------- Scope ----------------
        // Both null => applies company-wide.
        public int? DepartmentId { get; set; }

        // Optional branch/city scope (e.g. a local holiday observed only at the Lahore Centre).
        // null => not region-specific.
        public string? Region { get; set; }

        // ---------------- Status ----------------
        // Lifecycle state of the holiday (Active / Cancelled / Postponed). Replaces the old
        // IsActive flag: the attendance engine only treats a holiday as a non-working day when
        // HolidayStatus = Active.
        public HolidayStatus HolidayStatus { get; set; } = HolidayStatus.Active;

        public List<ChangeLog> ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
