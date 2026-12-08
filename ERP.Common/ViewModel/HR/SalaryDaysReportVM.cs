namespace ERP.Common
{
    /// <summary>Salary Days Report filters — same set as the other attendance reports, by month, no branch.</summary>
    public class SalaryDaysReportParameters
    {
        // Any date inside the salary month (the month is always counted as 30 days).
        public DateTime Month { get; set; }
        public string? EmpNo { get; set; } = Constants.ALLDATA;
        public string? DepartmentCode { get; set; } = Constants.ALLDATA;
        public string? DesignationCode { get; set; } = Constants.ALLDATA;
        // Employee's HR work location code — "ALL" / blank = no filter; comma-separated codes supported.
        public string? LocationCode { get; set; } = Constants.ALLDATA;
        // Same meaning as AttendanceReportParameters.EmployeeStatuses (blank = on staff during the month).
        public string? EmployeeStatuses { get; set; } = string.Empty;
        // Detail popup: also send each deduction's dates and the month day by day (one employee).
        public bool IncludeDays { get; set; }
        // Month before HR go-live: count the policy rules anyway (compare with the old software). Read-only.
        public bool PreviewRules { get; set; }

        /// <summary>The caller's Location + Department Access — always overwritten by the controller (null = Super Admin).</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public HrAccessScope? AccessScope { get; set; }
    }

    /// <summary>
    /// One employee's salary days for a month. Salary Days = Base Days − Absent − Unpaid Leave −
    /// rule deductions taken from salary. Base Days is 30 for a full month on staff (whatever the
    /// month's length), otherwise the calendar days on staff (max 30).
    /// </summary>
    public class SalaryDaysReportRowVM
    {
        public int MasterEmployeeId { get; set; }
        public string? EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? LocationName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? PolicyName { get; set; }

        public int DaysOnStaff { get; set; }         // calendar days of the month on staff
        public decimal BaseDays { get; set; }        // 30 for a full month, else days on staff (max 30)
        public decimal NotEmployedDays { get; set; } // 30 − Base Days: before joining / after leaving

        // Day statuses counted over the month (days not yet reached are not counted)
        public int Present { get; set; }             // on time
        public int Late { get; set; }
        public int HalfDay { get; set; }
        public int Absent { get; set; }
        public decimal PaidLeave { get; set; }
        public decimal UnpaidLeave { get; set; }
        public int OffDays { get; set; }             // weekly off + holiday
        public int Exempt { get; set; }

        // Policy deduction rules for the month (same counting the EOD engine deducts with)
        public int EarlyCount { get; set; }          // short + early leaves that count
        public int MissingPunchCount { get; set; }   // missing clock-in + clock-out that count
        public decimal RuleDeductionDays { get; set; }
        public decimal FromLeaveBalance { get; set; }
        public decimal FromSalary { get; set; }

        public decimal SalaryDays { get; set; }

        // Salary = total of the employee's active branch accounts; per day = salary / 30.
        public decimal? MonthlySalary { get; set; }
        public decimal? PayableSalary { get; set; }

        public bool MonthInProgress { get; set; }    // month not over yet — figures are to date
        // HR go-live date when the month starts before it (rules not counted unless PreviewRules), else null.
        public DateTime? GoLiveDate { get; set; }
        public bool RulesPreview { get; set; }       // rule days are a preview — nothing was deducted
        public List<string> Notes { get; set; } = new();

        // What was deducted and why: each policy rule that counted this month, plus absent and
        // unpaid leave. Dates only when IncludeDays is asked for.
        public List<SalaryDaysDeductionItemVM> Deductions { get; set; } = new();

        // The month day by day — only when IncludeDays is asked for.
        public List<SalaryDaysDayVM> Days { get; set; } = new();
    }

    public class SalaryDaysDeductionItemVM
    {
        // Late / HalfDay / EarlyLeave / ShortLeave / MissingClockIn / MissingClockOut / Absent / UnpaidLeave
        public string? Counter { get; set; }
        public string? Label { get; set; }
        public decimal Occurrences { get; set; }
        // The rule in plain words: "Every 3 = 1 day", "2 free, then each = 0.5 day".
        public string? RuleText { get; set; }
        // "salary" / "leave balance" / "leave, then salary" / "not deducted"
        public string? Source { get; set; }
        public decimal Days { get; set; }
        public List<DateTime> Dates { get; set; } = new();
    }

    public class SalaryDaysDayVM
    {
        public DateTime Date { get; set; }
        // Attendance status code (P / LT / HD / A / L / W / H / EX); "NE" = not on staff, "-" = still to come.
        public string? Status { get; set; }
        public string? Note { get; set; }
        // Punches (HH:mm) and what they add up to; null / 0 when there is no punch.
        public string? In { get; set; }
        public string? Out { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyMinutes { get; set; }
        public decimal WorkedHours { get; set; }
    }

    /// <summary>A month's policy deductions for one employee (EOD engine, read-only).</summary>
    public class MonthDeductionVM
    {
        public decimal RuleDays { get; set; }
        public decimal FromLeaveBalance { get; set; }
        public decimal FromSalary { get; set; }
        public int EarlyCount { get; set; }
        public int MissingPunchCount { get; set; }
        public List<string> Reasons { get; set; } = new();
        // One entry per rule that counted something this month.
        public List<SalaryDaysDeductionItemVM> Items { get; set; } = new();
        // The ESS-style rule note for each day of the month that counted ("3rd late arrival in October 2026 — …").
        public Dictionary<DateTime, string> DayNotes { get; set; } = new();
    }
}
