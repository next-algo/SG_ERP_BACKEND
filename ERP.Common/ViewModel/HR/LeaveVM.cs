namespace ERP.Common
{
    public class LeaveVM
    {
        public int Id { get; set; }

        // The employee who applied (MasterEmployee.EmpNo).
        public int? EmpNo { get; set; }
        public string? EmployeeName { get; set; }

        // Display-only, filled where the employee's Designation/Location are loaded
        // (Master Leave list). EmployeeCode = MasterEmployee.EmpNo (EmpNo above is the Id).
        public int? EmployeeCode { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationName { get; set; }

        // ---------- Classification ----------
        // FK to the LeaveType master (HR-configurable quotas/rules).
        public int? LeaveTypeId { get; set; }
        public string? LeaveTypeName { get; set; }

        // LEGACY: old enum-name string (Annual / Umrah / ...). Still accepted on Insert —
        // the repo resolves it to LeaveTypeId by name when LeaveTypeId is not sent — so the
        // old screens keep working until the new Apply screen (Step 4) replaces them.
        public string? Type { get; set; }

        // ---------- Date / range ----------
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal TotalDays { get; set; }

        // LEGACY: replaced by per-day DayFraction on LeaveDay (0.5 = half day).
        public bool IsHalfDay { get; set; }
        public bool IsShortLeave { get; set; }

        // ---------- Detail ----------
        public string? Reason { get; set; }

        // LEGACY on the header: paid/unpaid is now resolved PER DAY (LeaveDay.IsPaid).
        // Kept as the initial value applied to the generated day rows.
        public bool IsPaid { get; set; } = true;
        public string? AttachmentUrl { get; set; }

        // ---------- Approval workflow ----------
        // Frozen at apply time from MasterEmployee.ReportTo; null => HR fallback.
        public int? ApproverEmpNo { get; set; }
        public string? ApproverName { get; set; }

        // Enum name (Pending / Approved / PartiallyApproved / Rejected / Cancelled).
        // AutoMapper converts to/from the LeaveStatus enum on the entity.
        public string? LeaveStatus { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? RejectionReason { get; set; }

        // ---------- Day-wise detail ----------
        public List<LeaveDayVM>? LeaveDays { get; set; } = new List<LeaveDayVM>();

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }
}
