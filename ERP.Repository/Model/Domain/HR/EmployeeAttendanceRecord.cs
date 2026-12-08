using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    public class EmployeeAttendanceRecord : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        // FK to MasterEmployees.Id (one daily record per employee per day).
        public int? MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }
        public DateOnly Date { get; set; }

        //-------------- ClockIn --------------
        public DateTime? ClockInTime { get; set; }
        public string? ClockInMachineLocation { get; set; } // Where Machine is Located and Where Use
        public TimeSpan? ClockInAllowedTime { get; set; }

        // The day's REAL shift start (policy / seasonal window, no grace) — what screens show
        // as "Shift Start". ClockInAllowedTime above is the late threshold (start + grace).
        public TimeSpan? ShiftStartTime { get; set; }
        public string? ClockInMachineId { get; set; }
        public string? ClockInSource { get; set; }
        public string? ClockInAttendanceType { get; set; }

        [ForeignKey("ClockInMachineId")]
        public Machine? Machine0 { get; set; }

        //-------------- ClockOut --------------

        public string? ClockOutMachineId { get; set; }

        [ForeignKey("ClockOutMachineId")]
        public Machine? Machine1 { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public string? ClockOutMachineLocation { get; set; } //Where Machine is Located and Where Use
        public TimeSpan? ClockOutAllowedTime { get; set; }

        // The day's REAL shift end (half-day offs already halved, no grace) — what screens show
        // as "Shift End" and what overtime is measured from. ClockOutAllowedTime above is the
        // early-out threshold (end − grace).
        public TimeSpan? ShiftEndTime { get; set; }
        public string? ClockOutAttendanceType { get; set; }
        public string? ClockOutSource { get; set; }
        public DateTime AttendanceDate { get; set; }

        //-------------- Calculatable Fields --------------

        public TimeSpan? TotalWorkingHours { get; set; }
        public TimeSpan? Overtime { get; set; }
        public TimeSpan? LateBy { get; set; }
        public TimeSpan? EarlyLeaveBy { get; set; }
        public bool? IsLate { get; set; }
        public bool? IsOvertime { get; set; }
        public string? AttendanceStatus { get; set; }

        // Plain-words explanation when a deduction rule fired because of THIS specific
        // day (e.g. "3rd late arrival this month — 0.5 day(s) deducted from your leave
        // balance."). Set/cleared by AttendanceEODRepo.ReevaluateDeductions — recomputed
        // fresh every run, so it self-corrects if this day's classification later changes.
        public string? DeductionNote { get; set; }

        // Plain-words explanation whenever LIVE classification (not the EOD counter-rule
        // cycle) landed on a status an employee wouldn't expect from the raw punch times
        // alone — a late-band pushing an on-time-looking day to Half Day/Absent, or the
        // minimum-working-hours rule overriding a day with both punches present (e.g.
        // "Marked Absent — arrived 4h45m late (policy marks 241+ min late as Absent)."
        // or "Marked Absent — only 3h worked (policy requires 4h minimum)."). Separate
        // from DeductionNote on purpose: that field belongs to the EOD counter-rule cycle
        // and gets wiped/recomputed for the whole year on every ReevaluateDeductions run,
        // which would erase this note on any day that isn't also a counter-rule trigger.
        // Set/cleared by HRAttendanceClassifier.ApplyPolicyClassification, fresh every
        // classify call — never touched by the EOD engine.
        public string? MinimumHoursNote { get; set; }

        // HR marked this day's late arrival as OFFICIAL (late on company work) from Update
        // Attendance Record. The classifier then treats the day as on time everywhere: LateBy 0,
        // IsLate false, status Present (no late band, no minimum-hours rule), so no report,
        // counter or deduction can see it as late. The reason is required and shown as the day's note.
        public bool IsOfficialLate { get; set; }

        [StringLength(250)]
        public string? OfficialLateReason { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
        public void CalculateAttendance()
        {
            // Reset values
            TotalWorkingHours = TimeSpan.Zero;
            Overtime = TimeSpan.Zero;
            LateBy = TimeSpan.Zero;
            EarlyLeaveBy = TimeSpan.Zero;
            IsLate = false;
            IsOvertime = false;

            // Overnight shift (e.g. 21:00 → 09:00, record dated the night it starts): times are
            // measured from this record's midnight, so next morning's 09:30 reads 33:30, and a
            // shift time before the shift start (09:00 end, 00:05 grace) sits on the next day too.
            // Day shifts keep the plain time-of-day comparison, exactly as before.
            var _overnight = ShiftStartTime.HasValue && ShiftEndTime.HasValue && ShiftEndTime.Value < ShiftStartTime.Value;
            TimeSpan Actual(DateTime t) => _overnight ? t - AttendanceDate.Date : t.TimeOfDay;
            TimeSpan OnShiftDay(TimeSpan v) => _overnight && v < ShiftStartTime!.Value ? v + TimeSpan.FromDays(1) : v;

            // ---------------------------
            // Late Calculation
            // ---------------------------
            if (ClockInTime.HasValue && ClockInAllowedTime.HasValue)
            {
                TimeSpan actualClockIn = Actual(ClockInTime.Value);
                TimeSpan allowedClockIn = OnShiftDay(ClockInAllowedTime.Value);

                if (actualClockIn > allowedClockIn)
                {
                    LateBy = actualClockIn - allowedClockIn;
                    IsLate = true;
                }
            }

            // ---------------------------
            // Early Leave + Overtime
            // ---------------------------
            if (ClockOutTime.HasValue && ClockOutAllowedTime.HasValue)
            {
                TimeSpan actualClockOut = Actual(ClockOutTime.Value);
                TimeSpan allowedClockOut = OnShiftDay(ClockOutAllowedTime.Value);

                if (actualClockOut < allowedClockOut)
                {
                    EarlyLeaveBy = allowedClockOut - actualClockOut;
                }

                // Overtime runs from the REAL shift end, not the grace-adjusted allowed time —
                // otherwise leaving exactly at shift end counts the early-out grace as overtime.
                var shiftEnd = OnShiftDay(ShiftEndTime ?? ClockOutAllowedTime.Value);
                if (actualClockOut > shiftEnd)
                {
                    Overtime = actualClockOut - shiftEnd;
                    IsOvertime = true;
                }
            }

            // ---------------------------
            // Total Working Hours
            // ---------------------------
            if (ClockInTime.HasValue && ClockOutTime.HasValue)
            {
                TotalWorkingHours = ClockOutTime.Value - ClockInTime.Value;
            }
        }
    }
}