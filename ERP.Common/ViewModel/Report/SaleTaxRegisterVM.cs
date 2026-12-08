namespace ERP.Common
{
    public class SaleTaxRegisterVM
    {
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
        public string? HS_Code { get; set; }

        public DateTime? DateTime { get; set; }
        public DateTime? SendToFBR { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }
        public string? CNIC { get; set; }
        public string? NTN { get; set; }
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public int? Quantity { get; set; }
        public string? POSNumber { get; set; }
        public double? MRPExclusiveTax { get { return MRPInclusiveTax - SalesTax; } }
        public double? SalesTax { get; set; }
        public double? MRPInclusiveTax { get; set; }
        public double? Discount { get { return MRPInclusiveTax - SalesAmount; } }
        public double? SalesAmount { get; set; }
        public double? NetSaleAmount { get { return SalesAmount - SalesTax; } }
    }
}
