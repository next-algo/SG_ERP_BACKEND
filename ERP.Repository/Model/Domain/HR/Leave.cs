using ERP.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// HEADER of a single leave application, as governed by the Leaves Policy (section 10).
    ///
    /// One row = one request raised by one employee for a date (or date range) of a given
    /// LeaveType (FK to the LeaveType master, HR-configurable). The requested range is
    /// expanded into one <see cref="LeaveDay"/> DETAIL row per day, each carrying its own
    /// status — that is what makes day-wise PARTIAL approval possible (HR approves 1-3,
    /// 4-5 auto-reject). The header's <see cref="LeaveStatus"/> is derived from the days:
    /// all Approved => Approved, mixed => PartiallyApproved, all Rejected => Rejected.
    ///
    /// Paid/unpaid is resolved PER DAY (LeaveDay.IsPaid) against the LeaveLedger balance,
    /// not on the header: days within the available balance are paid, days beyond it are
    /// unpaid (salary deduction, policy 9.7.4 / 10.7.2).
    ///
    /// NOTE: company-wide calendar holidays (14 Aug, Eid, ...) are NOT leaves; they live in
    /// the <see cref="Holiday"/> entity. This entity is only for per-employee applications.
    /// </summary>
    public class Leave : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // The employee who applied for this leave (FK to MasterEmployees.Id).
        // Nullable: legacy rows that predate the MasterEmployee link carry no value.
        public int? MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }

        // ---------------- Classification ----------------
        // FK to the LeaveType master (Annual / Umrah / Hajj / Maternity ... with quotas and
        // rules configured by HR). Replaces the old hard-coded LeaveTypeEnum.
        public int? LeaveTypeId { get; set; }

        [ForeignKey("LeaveTypeId")]
        public LeaveType? LeaveType { get; set; }

        // ---------------- Date / range ----------------
        // First day of the leave.
        public DateTime FromDate { get; set; }

        // null => single-day leave. Set => leave spans [FromDate, ToDate] inclusive.
        public DateTime? ToDate { get; set; }

        // Total number of leave days requested. Decimal so half days (0.5) are supported;
        // per-day fractions live on LeaveDay.DayFraction.
        public decimal TotalDays { get; set; }

        // ---------------- Detail ----------------
        // Reason / description supplied by the employee on the leave form.
        public string? Reason { get; set; }

        // Supporting document required by policy for certain types: death certificate (10.2),
        // medical certificate (10.5.4), marriage card (10.6.3). null => none attached.
        public string? AttachmentUrl { get; set; }

        // ---------------- Approval workflow ----------------
        // Who should action this request (FK to MasterEmployees.Id) — resolved from
        // MasterEmployee.ReportTo at apply time and FROZEN here, so a later manager change
        // can't orphan pending requests. null => routed to the HR role fallback.
        public int? ApproverId { get; set; }

        [ForeignKey("ApproverId")]
        public MasterEmployee? Approver { get; set; }

        // Lifecycle state of the request, derived from the day rows
        // (Pending / Approved / PartiallyApproved / Rejected / Cancelled). The payroll /
        // attendance engine only honours APPROVED LeaveDay rows, never the header alone.
        public LeaveStatus LeaveStatus { get; set; } = LeaveStatus.Pending;

        // HOD / HR who actioned the request (10.1.6: form not acceptable without HOD signature).
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        // Reason captured when the request is Rejected.
        public string? RejectionReason { get; set; }

        // ---------------- Day-wise detail ----------------
        // One row per requested day; each day approves/rejects independently.
        public List<LeaveDay> LeaveDays { get; set; } = new List<LeaveDay>();

        public List<ChangeLog> ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
