namespace ERP.Common
{
    public class LeaveTypeVM
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        // ---------- Quota ----------
        public decimal QuotaDays { get; set; }
        public bool IsYearlyAllocation { get; set; } = true;
        // Event types: true = total for the whole job (Umrah), false = fresh quota per request.
        public bool IsLifetimeQuota { get; set; }
        public bool IsProRata { get; set; }

        // ---------- Pay ----------
        public bool IsPaid { get; set; } = true;

        // ---------- Limits ----------
        public int? MaxPerMonth { get; set; }
        public int MinServiceMonths { get; set; }
        public int MinNoticeDays { get; set; }
        public string? GenderRestriction { get; set; }
        public bool RequiresAttachment { get; set; }
        public bool OncePerEmployment { get; set; }

        // ---------- Carry forward ----------
        public bool AllowCarryForward { get; set; }
        // null => no cap: ALL remaining days carry forward.
        public int? MaxCarryForwardDays { get; set; }

        // ---------- Status ----------
        public bool IsActive { get; set; } = true;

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
