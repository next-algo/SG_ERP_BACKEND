namespace ERP.Common
{
    /// <summary>Overtime Report filters — the same set (and meaning) as the Salary Days Report.</summary>
    public class OvertimeReportParameters : SalaryDaysReportParameters { }

    /// <summary>
    /// One employee's overtime for a month. Working day: only time after the real shift end counts,
    /// minus the policy's "Overtime Starts After" minutes (60: 1 h 10 min late = 10 min). Weekly off /
    /// holiday: all time worked counts. The policy's daily cap applies to each day. Weighted = payable ×
    /// the policy's rate for that kind of day. Amount = weighted hours × (monthly salary / 30 / shift hours).
    /// </summary>
    public class OvertimeReportRowVM
    {
        public int MasterEmployeeId { get; set; }
        public string? EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? LocationName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? PolicyName { get; set; }

        public bool OvertimeAllowed { get; set; }
        public int StartsAfterMinutes { get; set; }   // policy "Overtime Starts After"
        public int MaxPerDayMinutes { get; set; }     // 0 = no cap

        public int OvertimeDays { get; set; }         // days with payable overtime
        public int RawMinutes { get; set; }           // before the threshold / cap
        public int WorkingDayMinutes { get; set; }    // payable, by kind of day
        public int OffDayMinutes { get; set; }
        public int HolidayMinutes { get; set; }
        public int PayableMinutes { get; set; }
        public decimal WeightedMinutes { get; set; }  // payable × day rate

        public decimal? MonthlySalary { get; set; }
        public decimal? HourlyRate { get; set; }      // salary / 30 / shift hours
        public decimal? Amount { get; set; }

        public bool MonthInProgress { get; set; }
        public List<OvertimeDayVM> Days { get; set; } = new();
    }

    /// <summary>One day that produced overtime, for the row's day-wise breakdown.</summary>
    public class OvertimeDayVM
    {
        public DateTime Date { get; set; }
        public string? DayType { get; set; }          // Working day / Weekly off / Holiday
        public TimeSpan? ShiftEnd { get; set; }
        public DateTime? ClockOut { get; set; }
        public int RawMinutes { get; set; }
        public int PayableMinutes { get; set; }
        public decimal Rate { get; set; }
        public string? Note { get; set; }             // why payable differs from raw
    }
}
