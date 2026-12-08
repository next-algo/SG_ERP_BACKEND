using ERP.Common;
using ERP.Repository.Model.Domain.HR;

namespace ERP.Repository
{
    public interface IAttendanceEODRepo
    {
        /// <summary>
        /// Re-derives AttendanceStatus (and hours/late/overtime) from the record's current
        /// Clock In/Out times and the employee's HR policy — the exact same engine a live
        /// punch and the EOD gap-fill already use. Called after HR corrects times on
        /// "Update Attendance Record" so status can never be set independently of what the
        /// times actually say (no more editable status field — it's always policy-derived).
        /// </summary>
        Task ClassifyRecord(EmployeeAttendanceRecord record);

        /// <summary>
        /// Closes a single date, or — when date is null — a rolling catch-up window
        /// (last N days through yesterday; today is still live and never closed). Safe
        /// to re-run: every step is idempotent.
        /// </summary>
        Task<AttendanceEODResultVM> RunDayClose(DateTime? date, string? actedBy);

        /// <summary>
        /// Re-runs policy classification over already-punched records in a date range (one
        /// employee or all) — for when a classification rule is fixed or a policy changes and
        /// past days must follow. Status changes are change-logged; affected employees'
        /// deductions are re-evaluated. Idempotent.
        /// </summary>
        Task<ReclassifyResultVM> ReclassifyRange(DateTime from, DateTime to, int? masterEmployeeId, string? actedBy,
            string? departmentCodes = null, string? designationCodes = null, string? locationCodes = null);

        /// <summary>Live check (not a stored flag) of whether a date range looks closed.</summary>
        Task<List<DayCloseStatusVM>> GetDayCloseStatus(DateTime from, DateTime to);

        /// <summary>
        /// Recomputes this employee's whole-leave-year deduction total from current
        /// attendance data and adjusts the ledger by the difference against what is
        /// already charged (Debit) / returned (CreditBack) for AttendanceDeduction rows —
        /// idempotent, writes nothing when the two already match.
        /// </summary>
        /// <param name="year">LEAVE year (see LeaveYear) — the year a date falls in under the
        /// Global Settings start month, not necessarily its calendar year.</param>
        Task ReevaluateDeductions(int masterEmployeeId, int year, string? actedBy);

        /// <summary>
        /// Called when a punch lands on a date that carries an Approved, full-day
        /// LeaveDay: the employee actually attended despite the approved leave, so that
        /// day's leave is reversed (Cancelled + IsAutoReversed, CreditBack if it was
        /// paid) rather than deducted. Returns true if a reversal was made.
        /// </summary>
        Task<bool> ReverseLeaveIfAttended(int masterEmployeeId, DateTime date, string? actedBy);

        /// <summary>Still-outstanding attendance-driven salary deductions (not yet consumed
        /// by a Salary Sheet), newest first — for the employee's own ESS visibility.</summary>
        Task<List<AttendanceSalaryDeduction>> GetPendingSalaryDeductions(int masterEmployeeId);

        /// <summary>
        /// Read-only "where do I stand right now" for every configured deduction-rule
        /// counter (Late/HalfDay/ShortLeave/…) — one entry per rule on the employee's
        /// policy, current month/leave-year count + free allowance + a plain-words status.
        /// </summary>
        Task<List<AttendanceCounterStatusVM>> GetCounterStatus(int masterEmployeeId);

        /// <summary>Read-only: a month's policy deductions per employee, split leave balance / salary (Salary Days report).</summary>
        Task<Dictionary<int, MonthDeductionVM>> GetMonthDeductions(List<int> masterEmployeeIds, DateTime month, bool previewBeforeGoLive = false);
    }
}
