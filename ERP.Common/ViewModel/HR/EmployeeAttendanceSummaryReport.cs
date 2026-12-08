namespace ERP.Common
{
    public class EmployeeAttendanceSummaryReport
    {
        public required List<string> MonthDaysKey { get; set; }
        public required List<int> MonthDateKey { get; set; }
        public List<EmployeeAttendanceReport>? AttendanceSheetEmployeeWise { get; set; }
    }
    public class EmployeeAttendanceReport
    {
        public int? MasterEmployeeId { get; set; }
        public string? EmployeeCode { get; set; } = string.Empty;
        public string? EmployeeName { get; set; } = string.Empty;
        public string? BranchCode { get; set; } = string.Empty;
        public string? BranchName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationCode { get; set; }
        public string? LocationName { get; set; }
        public List<string>? AttendanceSheet { get; set; }

        // Per-day early-out marker aligned with AttendanceSheet: "" = none, "S" = short leave,
        // "E" = early leave. Lets the report flag "came but left early" without changing the day's
        // status (which stays Present/Late). Populated from EarlyLeaveBy vs the policy threshold.
        public List<string>? EarlyMarkers { get; set; }

        // Range totals of the above — how many days the employee left early, split at the policy's
        // Short-Leave threshold.
        public int ShortLeaveDays { get; set; }
        // Hours between check-in and check-out across the range (one record per day).
        public decimal TotalWorkedHours { get; set; }
        public int EarlyLeaveDays { get; set; }

        public int DaysElapsed { get; set; }
        public decimal TotalWorkDays
        {
            get
            {
                if (AttendanceSheet == null || AttendanceSheet.Count == 0)
                    return 0;

                var totalPresentDays = AttendanceSheet.Count(x => x == AttendanceStatus.PRESENT);
                var totalAbsentDays = AttendanceSheet.Count(x => x == AttendanceStatus.ABSENT);
                var totalHalfDays = AttendanceSheet.Count(x => x == AttendanceStatus.HALF_DAY);

                // Critical HR Rule
                if (totalPresentDays == 0)
                    return 0;

                decimal deductions = totalAbsentDays + (totalHalfDays * 0.5m);

                var payableDays = DaysElapsed - deductions;

                return payableDays < 0 ? 0 : payableDays;
            }
        }
        public int TotalHalfsDays
        {
            get
            {
                if (AttendanceSheet == null)
                    return 0;

                return AttendanceSheet.Count(x => x == AttendanceStatus.HALF_DAY);
            }
        }
        public int TotalLeaves
        {
            get
            {
                if (AttendanceSheet == null)
                    return 0;

                return AttendanceSheet.Count(x => x == AttendanceStatus.LEAVE);
            }
        }
        public int TotalAbsentDays
        {
            get
            {
                if (AttendanceSheet == null)
                    return 0;

                return AttendanceSheet.Count(x => x == AttendanceStatus.ABSENT);
            }
        }
        public int TotalPresents
        {
            get
            {
                if (AttendanceSheet == null)
                    return 0;

                return AttendanceSheet.Count(x => x == AttendanceStatus.PRESENT);
            }
        }
        public int TotalLates
        {
            get
            {
                if (AttendanceSheet == null)
                    return 0;

                return AttendanceSheet.Count(x => x == AttendanceStatus.LATE);
            }
        }
    }
}