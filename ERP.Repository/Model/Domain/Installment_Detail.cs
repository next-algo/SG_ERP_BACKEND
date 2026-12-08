using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Installment_Detail : BaseEntity
    {
        [Column(Order = 1)]
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Branch? Company { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        public string? Description { get; set; }

        public double? DebitAmount { get; set; }

        public double? CreditAmount { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public int? Quantity { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        public double? PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
        public double? RetailRate { get; set; }


        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }

        [ForeignKey("StoreCode")]
        public Store? Store { get; set; }

        public string? TransactionStatus { get; set; }
        //Installment Related Fields
        [StringLength(9)]
        public string? InstallmentCode { get; set; }
        public double? InstallmentAmount { get; set; }
    }
}
