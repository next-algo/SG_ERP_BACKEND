namespace ERP.Common
{
    public class InvoicePaymentReportVM
    {
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? BranchAbbreviation { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? InvoiceType { get; set; }
        public int? InvoiceId { get; set; }
        public int CreditDays { get; set; } = 0;
        public int InvoiceDueDays { get; set; } = 0;
        public DateTime? TransactionDate { get; set; }
        public double DueAmount { get; set; } = 0;
        public double CashAmount { get; set; } = 0;
        public double OnlineAmount { get; set; } = 0;
        public double CreditCardAmount { get; set; } = 0;
        public double ChequeAmount { get; set; } = 0;
        public double SaleReturnAdjustment { get; set; } = 0;
        public double Remaining { get { return (DueAmount - (CashAmount + OnlineAmount + CreditCardAmount + ChequeAmount)) - SaleReturnAdjustment; } }
        public int? DueDays { get; set; }
        public DateTime? LastPaymentReceived { get; set; }
        public bool? IsSaleReturnAdded { get; set; }

        public string? ReferenceCode { get; set; }
        public SaleTypeHeaderVM? TemporaryPaymentDetail { get; set; }
        public double Total { get; set; } = 0;
        public int Status
        {
            get
            {
                return Remaining <= 0 ? InvoiceStatus.DONE :
                    ((InvoiceDueDays > 0) ?
                                           InvoiceStatus.OVERDUE : InvoiceStatus.PENDING);
            }
        }
    }
}
