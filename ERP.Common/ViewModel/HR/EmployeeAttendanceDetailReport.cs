using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Common
{
    public class EmployeeAttendanceDetailReport
    {
        public int Id { get; set; }
        public string? EmployeeCode { get; set; }
        public string? BranchCode { get; set; }
      
        public DateOnly? AttendanceDate { get; set; }

        public TimeSpan? AllowedClockInTime { get; set; }
        public TimeSpan? ShiftStartTime { get; set; }   // real shift start (no grace)
        public DateTime? ClockInTime { get; set; }

        public TimeSpan? AllowedClockOutTime { get; set; }
        public TimeSpan? ShiftEndTime { get; set; }     // real shift end (no grace)
        public DateTime? ClockOutTime { get; set; }

       public TimeSpan? Late { get; set; }
        public TimeSpan? EarlyLeaveBy { get; set; }
        public TimeSpan? Overtime { get; set; }
        public TimeSpan? TotalWorkingHours { get; set; }
        public bool? IsLate { get; set; }
        public bool? IsOvertime { get; set; }

        public string? AttendanceStatus { get; set; }
        public string? HolidayName { get; set; }

        // The same plain-words explanations the employee sees in ESS My Attendance:
        // why a deduction fired / what it counted as, and why the day became Late / Half Day / Absent.
        public string? DeductionNote { get; set; }
        public string? MinimumHoursNote { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
    }
}