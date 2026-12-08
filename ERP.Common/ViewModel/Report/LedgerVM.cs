namespace ERP.Common
{
    public class LedgerVM
    {
        public DateTime? DateTime { get; set; }
        public string? Reference { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }
        public string? AccountCode { get; set; }
        public string? ControlCode { get; set; }
        public string? Description { get; set; }
        public double? Debit { get; set; } = 0;
        public double? Credit { get; set; } = 0;
        public double? Balance { get; set; } = 0;
        public double? Quantity { get; set; } = 0;
        public double? TaxAmount { get; set; } = 0;
        public double? TaxPercentage { get; set; } = 0;
        public double? NetAmount
        {
            get
            {
                return Debit - TaxAmount;
            }
        }
        public double? Rate
        {

            get
            {

                if (Type == Common.TransactionType.ISS || Type == Common.TransactionType.INV || Type == Common.TransactionType.PRN)
                    return Debit / Quantity;
                else if (Type == Common.TransactionType.REC || Type == Common.TransactionType.SRN || Type == Common.TransactionType.BIL)
                    return Credit / Quantity;
                else return 0;
            }

            set
            {
                Rate = value;
            }
        }

        public string? GstInvoiceNumber { get; set; }
        public string? ReferenceOrDo { get; set; }
        public DateTime? GstInvoiceDate { get; set; }
        public string? CategoryName { get; set; }
    }
}
