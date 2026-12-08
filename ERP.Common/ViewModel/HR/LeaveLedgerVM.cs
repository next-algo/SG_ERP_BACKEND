namespace ERP.Common
{
    public class LeaveLedgerVM
    {
        public int Id { get; set; }

        public int MasterEmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        public int LeaveTypeId { get; set; }
        public string? LeaveTypeName { get; set; }

        public int Year { get; set; }

        // Enum name (Allocation / CarryForward / Debit / CreditBack / AttendanceDeduction).
        public string? EntryType { get; set; }

        // Signed day count: credits positive, debits negative.
        public decimal Days { get; set; }

        public int? RefLeaveId { get; set; }
        public string? Remarks { get; set; }

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }
}
