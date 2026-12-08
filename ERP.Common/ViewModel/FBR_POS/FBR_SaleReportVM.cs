namespace ERP.Common.ViewModel.FBR_POS
{
    public class FBR_SaleReportVM
    {
        public int Id { get; set; }
        public string? InvoiceNumber { get; set; }
        public int? RetryCount { get; set; }
        public DateTime? SendToFBR { get; set; }
        public DateTime? RetryDate { get; set; }
        public List<FBRLog>? FBRLogs { get; set; } = new List<FBRLog>();
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string TransactionNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public string? CustomerAddress { get; set; }
        public string? CustomerCNIC { get; set; }
        public string? CustomerNTN { get; set; }
        public string? MobileNumber { get; set; }
        public double SaleAmount { get { return TotalSaleAmount - TaxAmount; } }
        public int Quantity { get; set; }
        public double TaxAmount { get; set; }
        public double TotalSaleAmount { get; set; }
        public double MRPInclusiveTaxAmount { get; set; }

        public double Discount { get; set; }
        public char Status { get; set; }
        public IEnumerable<FBR_SaleReportDetailVM>? ReportDetailVM { get; set; }
    }

    public class FBR_SaleReportVM_Summary
    {
        public int Sent { get; set; }
        public int Failed { get; set; }
        public int NS_FBR { get; set; }
        public List<FBR_SaleReportVM>? Report { get; set; }
    }

    public class FBR_SaleReportDetailVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public string ItemPCTCode { get; set; } = string.Empty;
        public double Rate { get; set; }
        public int Quantity { get; set; }
        public double Amount { get; set; }
        public double TaxAmount { get; set; }
        public double Discount { get; set; }
        public double MRPInclusiveTax { get; set; }
    }

    public class FBRLog
    {
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
        public string? FBRCode { get; set; }
        public string? RetryBy { get; set; }
    }
}
