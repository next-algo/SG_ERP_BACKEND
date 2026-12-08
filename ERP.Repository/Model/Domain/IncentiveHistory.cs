using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class IncentiveHistory : BaseEntity
    {
        public int Id { get; set; }

        public int? HeaderId { get; set; }

        [ForeignKey("HeaderId")]
        public Header? Header { get; set; }

        /// <summary>
        /// Row of the Transactions table this snapshot line was taken from. It is what the snapshot is
        /// matched on when the JV is updated, so a line keeps its history instead of being dropped and re-added.
        /// Deliberately NOT the primary key - the same transaction can legitimately land in two snapshots
        /// (e.g. an invoice date edited into the next month), and using it as the key made the second save
        /// fail with "duplicate key value violates unique constraint PK_IncentiveHistories".
        /// Null on rows booked before this column existed.
        /// </summary>
        public int? TransactionId { get; set; }

        public string? PurchaseField { get; set; }
        public DateTime Date { get; set; }

        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Type { get; set; }

        public string? AccountCode { get; set; }
        public string? RefOrDO { get; set; }

        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public int Quantity { get; set; }
        public double PurchaseRate { get; set; }
        public double? SaleRate { get; set; }

        public double TaxAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double IncomeTax { get; set; }

        //Discount Columns
        public double EarlyPaymentDiscount { get; set; }
        public double RebateDiscount { get; set; }
        public double SpecialDiscount { get; set; }
        public double SlabDiscount { get; set; }
        public double SellInIncentive { get; set; }
        public double QuarterDiscount { get; set; }
        public double TourDiscount { get; set; }
        public double Other1 { get; set; }
        public double Other2 { get; set; }
        public double Other3 { get; set; }
        public double Other4 { get; set; }
        public double Other5 { get; set; }
        public double AnnualIncentive { get; set; }
        //Incentive Columns - Linked With Secondary Sale
        public double SellOutIncentive { get; set; }
        public double? SalesmanCommission { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
