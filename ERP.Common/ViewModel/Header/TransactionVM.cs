using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class TransactionVM
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? AccountCode { get; set; }
        [StringLength(9)]
        public string? ReferenceCode { get; set; }
        [StringLength(40)]
        public string? Description { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public string? ItemCode { get; set; }
        public int Quantity { get; set; }
        [StringLength(3)]
        public string? EmployeeCode { get; set; }
        public double? PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? AverageRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }
    }
}
