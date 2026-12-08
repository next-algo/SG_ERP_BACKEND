using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class KNS_Transaction : BaseEntity
    {
        [Column(Order = 1)]
        public int Id { get; set; }

        public int? HeaderId { get; set; }

        [Column(Order = 2)]
        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }
        [Column(Order = 3)]
        [StringLength(4)]
        public string? CompanyCode { get; set; }

        [Column(Order = 4)]
        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [Column(Order = 5)]
        [StringLength(3)]
        public string? Type { get; set; }

        [Column(Order = 6)]
        [StringLength(9)]
        public string? AccountCode { get; set; }

        [Column(Order = 7)]
        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        [Column(Order = 8)]
        public string? Description { get; set; }

        [Column(Order = 9)]
        public double DebitAmount { get; set; }

        [Column(Order = 10)]
        public double CreditAmount { get; set; }

        public double TaxAmount { get; set; }
        public double FurtherTax { get; set; }
        public double IncomeTax { get; set; }
        public double DiscountAmount { get; set; }

        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemSerial { get; set; }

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
        public double? RetailRate { get; set; }


        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }

        [ForeignKey("StoreCode")]
        public KNS_Store? Store { get; set; }

        //This fields is used in Item Movement
        public string? TransactionStatus { get; set; }
    }
}
