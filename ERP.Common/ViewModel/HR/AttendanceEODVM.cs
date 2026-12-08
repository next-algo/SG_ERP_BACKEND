namespace ERP.Common
{
    /// <summary>Result of one RunDayClose call — one entry per date processed.</summary>
    public class AttendanceEODResultVM
    {
        public List<DayCloseResultVM> Days { get; set; } = new();
    }

    public class DayCloseResultVM
    {
        public DateTime Date { get; set; }
        public int EmployeesConsidered { get; set; }
        public int RecordsCreated { get; set; }
        public int MissingPunchOutcomesApplied { get; set; }
        public int LeaveDaysAutoReversed { get; set; }
        public int DeductionAdjustments { get; set; }
    }

    /// <summary>Result of one ReclassifyRange call.</summary>
    public class ReclassifyResultVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int RecordsChecked { get; set; }
        public int RecordsUpdated { get; set; }
        public int StatusChanged { get; set; }
        public int EmployeesReevaluated { get; set; }
    }

    /// <summary>
    /// Live-derived "has EOD run for this date" check — NOT a stored flag. Compares the
    /// count of active employees expected to have a record against how many actually do.
    /// </summary>
    public class DayCloseStatusVM
    {
        public DateTime Date { get; set; }
        public int ExpectedEmployees { get; set; }
        public int RecordsPresent { get; set; }
        public bool IsClosed { get; set; }
    }

    /// <summary>
    /// "Where do I stand right now" for one deduction-rule counter (Late/HalfDay/
    /// ShortLeave/…) — read-only, for ESS visibility so an employee can see e.g.
    /// "2 of 2 free used this month" BEFORE a deduction silently fires, instead of only
    /// finding out retroactively via the DeductionNote on the day it happens.
    /// </summary>
    public class AttendanceCounterStatusVM
    {
        public int CounterType { get; set; }
        public string CounterLabel { get; set; } = "";
        public int Count { get; set; }
        public int FreeAllowance { get; set; }
        public string PeriodWord { get; set; } = "";
        public string StatusText { get; set; } = "";
    }
}
