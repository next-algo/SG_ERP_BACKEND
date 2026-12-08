namespace ERP.Common
{
    public class HolidayVM
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        // ---------- Classification ----------
        // Enum name (National / Religious / Company / Optional / WeeklyOff).
        // AutoMapper converts to/from the HolidayType enum on the entity.
        public string? Type { get; set; }
        public bool IsOptional { get; set; }

        // ---------- Date / range ----------
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // ---------- Recurrence ----------
        public bool IsRecurringAnnually { get; set; }
        public int? RecurMonth { get; set; }
        public int? RecurDay { get; set; }

        // ---------- Scope ----------
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Region { get; set; }

        // ---------- Status ----------
        // Enum name (Active / Cancelled / Postponed). AutoMapper converts to/from the
        // HolidayStatus enum on the entity.
        //public string? HolidayStatus { get; set; }
        private string? _holidayStatus;

        public string? HolidayStatus
        {
            get => _holidayStatus;
            set => _holidayStatus = value;
        }

        public string HolidayDisplayStatus
        {
            get
            {
                // Recurring holidays repeat every year on the same month/day and never
                // expire — only a one-time (non-recurring) holiday can be past its date.
                if (!IsRecurringAnnually && (ToDate ?? FromDate).Date < DateTime.Today)
                {
                    return "Expired";
                }

                return HolidayStatus ?? "";
            }
        }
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
