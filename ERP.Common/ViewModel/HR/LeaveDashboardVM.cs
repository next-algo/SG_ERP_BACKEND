namespace ERP.Common
{
    /// <summary>One employee currently on an Approved leave day (today).</summary>
    public class OnLeaveTodayVM
    {
        public int MasterEmployeeId { get; set; }
        public int EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationName { get; set; }
        public string? LeaveTypeName { get; set; }
        public decimal DayFraction { get; set; }
        public bool IsPaid { get; set; }
    }

    /// <summary>One Approved leave day falling in the upcoming window (tomorrow onward).</summary>
    public class UpcomingLeaveVM
    {
        public int MasterEmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public string? LocationName { get; set; }
        public string? LeaveTypeName { get; set; }
        public DateTime Date { get; set; }
        public decimal DayFraction { get; set; }
    }

    /// <summary>One employee's position for a single (HR-selected) leave type — the
    /// company-wide row behind the HR Leave Dashboard's balance report grid.</summary>
    public class LeaveBalanceReportRowVM
    {
        public int MasterEmployeeId { get; set; }
        public int EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationName { get; set; }
        public string? LeaveTypeName { get; set; }
        public decimal QuotaDays { get; set; }

        // How the balance was built (selected leave year for yearly types, lifetime otherwise):
        // Opening (go-live, signed) + Allocated + CarriedForward − Used − Deducted + Adjusted = Balance.
        // Event types: Allocated = the quota itself (it is never credited as a ledger row).
        public decimal Opening { get; set; }
        public decimal Allocated { get; set; }
        public decimal CarriedForward { get; set; }
        public decimal Used { get; set; }
        public decimal Deducted { get; set; }
        public decimal Adjusted { get; set; }
        public decimal PendingBlocked { get; set; }
        public decimal Balance { get; set; }
        public decimal Available { get; set; }
    }

    /// <summary>Column totals of the balance report over ALL filtered employees (not just the page).</summary>
    public class LeaveBalanceReportTotalsVM
    {
        public int Employees { get; set; }
        public decimal Opening { get; set; }
        public decimal Allocated { get; set; }
        public decimal CarriedForward { get; set; }
        public decimal Used { get; set; }
        public decimal Deducted { get; set; }
        public decimal Adjusted { get; set; }
        public decimal PendingBlocked { get; set; }
        public decimal Balance { get; set; }
        public decimal Available { get; set; }
    }

    /// <summary>Balance report filters on top of paging / search / sort.</summary>
    public class LeaveBalanceReportFilterVM
    {
        public int LeaveTypeId { get; set; }
        // Leave year (the calendar year it starts in); null = the current leave year.
        public int? Year { get; set; }
        // Shown names; "__none__" = not tagged.
        public string? DepartmentName { get; set; }
        public string? LocationName { get; set; }
    }

    /// <summary>Balance report drop-downs: department / location names actually tagged on employees.</summary>
    public class LeaveReportFilterOptionsVM
    {
        // "__none__" (last) when some employees aren't tagged.
        public List<string> Departments { get; set; } = new();
        public List<string> Locations { get; set; } = new();
    }
}
