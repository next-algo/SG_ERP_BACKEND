using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SaleTypeDetailsVM
    {
        public string? AccountCode { get; set; }
        public double? Amount { get; set; }
        public string? ChequeNumber { get; set; }
        public string? FromBankName { get; set; }
        public string? ToBankName { get; set; }
        [StringLength(20)]
        public string? TransactionId { get; set; }
        public double? CardChargesPercentage { get; set; }
        public int? ReferenceTransactionId { get; set; }
    }

    public class SaleTypeHeaderVM
    {
        public string? AccountCode { get; set; }
        public double? Amount { get; set; }
        public string? ChequeNumber { get; set; }
        public string? FromBankName { get; set; }
        public string? ToBankName { get; set; }
        public string? TransactionId { get; set; }
        public double? CardChargesPercentage { get; set; }
        public List<SaleTypeDetailsVM>? SaleTypeDetails { get; set; }

    }
}
