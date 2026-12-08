namespace ERP.Common
{
    /// <summary>
    /// One rolled-up attendance record per employee per day
    /// (built from the raw <c>AttendanceLog</c> punches).
    /// </summary>
    public class EmployeeAttendanceRecordVM
    {
        public int Id { get; set; }

        public int? EmployeeId { get; set; }          // EmpNo (Unique Employee #) — display only
        public int? MasterEmployeeId { get; set; }    // MasterEmployees.Id — the key logs / records join on
        public string? EmployeeName { get; set; }

        public DateTime AttendanceDate { get; set; }

        // ---------- ClockIn ----------
        public string? ClockInMachineId { get; set; }
        public string? ClockInMachineName { get; set; }
        public DateTime? ClockInTime { get; set; }
        public string? ClockInMachineLocation { get; set; } // Where Machine is Located and Where Use
        public TimeSpan? ClockInAllowedTime { get; set; }
        public TimeSpan? ShiftStartTime { get; set; }   // real shift start (no grace)
        public string? ClockInSource { get; set; }
        public string? ClockInAttendanceType { get; set; }

        // ---------- ClockOut ----------
        public string? ClockOutMachineId { get; set; }
        public string? ClockOutMachineName { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public string? ClockOutMachineLocation { get; set; } // Where Machine is Located and Where Use
        public TimeSpan? ClockOutAllowedTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }     // real shift end (no grace)
        public string? ClockOutSource { get; set; }
        public string? ClockOutAttendanceType { get; set; }

        public string? MachineName { get; set; }
        public string? MachineStatus { get; set; } // Online / Offline

        // ---------- Calculated ----------
        public TimeSpan? TotalWorkingHours { get; set; }
        public TimeSpan? Overtime { get; set; }
        public TimeSpan? LateBy { get; set; }
        public TimeSpan? EarlyLeaveBy { get; set; }
        public bool? IsLate { get; set; }
        public bool? IsOvertime { get; set; }
        public string? AttendanceStatus { get; set; }

        // Plain-words note when a policy deduction rule fired because of this day
        // (e.g. "3rd late arrival this month — 0.5 day(s) deducted from your leave balance.").
        public string? DeductionNote { get; set; }

        // Plain-words note whenever live classification landed on a status the raw punch
        // times alone wouldn't explain — an extreme-late-arrival band, or the
        // minimum-working-hours rule (e.g. "Marked Absent — arrived 4h45m late (policy
        // marks 241+ min late as Absent)." or "...only 3h worked (policy requires 4h min).").
        public string? MinimumHoursNote { get; set; }

        // Official late (set from Update Attendance Record; reason required).
        public bool IsOfficialLate { get; set; }
        public string? OfficialLateReason { get; set; }

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
    }
}
