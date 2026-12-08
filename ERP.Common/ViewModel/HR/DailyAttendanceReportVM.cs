namespace ERP.Common
{
    /// <summary>Filters for the Daily Attendance Report (one day, one row per employee).</summary>
    public class DailyAttendanceParameters
    {
        public DateTime Date { get; set; }

        // "All" or a comma-separated list for each filter.
        public string? BranchCode { get; set; } = Constants.ALLDATA;
        public string? DepartmentCode { get; set; } = Constants.ALLDATA;
        public string? DesignationCode { get; set; } = Constants.ALLDATA;
        public string? LocationCode { get; set; } = Constants.ALLDATA;
        public string? EmpNo { get; set; } = Constants.ALLDATA;

        /// <summary>Attendance status codes to keep (P, LT, HD, A, L, H, W, EX) — "All" = every status.</summary>
        public string? Statuses { get; set; } = Constants.ALLDATA;

        /// <summary>
        /// Employment statuses (MasterEmployee.ApplicationStatus) to include. Blank = the default
        /// set (still employed on that day); "ALL" = everyone; a comma list = exactly those.
        /// </summary>
        public string? EmployeeStatuses { get; set; } = string.Empty;

        /// <summary>The caller's Location + Department Access — always overwritten by the controller (null = Super Admin).</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public HrAccessScope? AccessScope { get; set; }
    }

    /// <summary>
    /// One employee's attendance for the report day. Department / designation roll-ups are built
    /// by the UI from these rows, so all three levels always agree.
    /// </summary>
    public class DailyAttendanceRowVM
    {
        public int MasterEmployeeId { get; set; }
        public string EmpNo { get; set; } = "";
        public string EmployeeName { get; set; } = "";

        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationCode { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationName { get; set; }
        public string? LocationCode { get; set; }

        // Real shift for the day (no grace), 'HH:mm'.
        public string? ShiftStart { get; set; }
        public string? ShiftEnd { get; set; }

        // Punches, 'HH:mm' local time.
        public string? TimeIn { get; set; }
        public string? TimeOut { get; set; }
        public string? InMachineName { get; set; }
        public string? OutMachineName { get; set; }

        public decimal WorkedHours { get; set; }
        public int LateMinutes { get; set; }       // past the late grace (what status / deductions use)
        public int LateFromShiftMinutes { get; set; } // past the real shift start, grace NOT applied
        public int EarlyMinutes { get; set; }      // left before shift end, past the early-out grace
        public bool EarlyNotCounted { get; set; }  // left early, but the late arrival is already counted (one penalty per day)
        public int OvertimeMinutes { get; set; }   // past the real shift end
        public bool OnDuty { get; set; }           // clocked in, shift not over yet (a night shift runs into the next day)

        public string Status { get; set; } = AttendanceStatus.ABSENT;
        public string? Remarks { get; set; }
    }
}
