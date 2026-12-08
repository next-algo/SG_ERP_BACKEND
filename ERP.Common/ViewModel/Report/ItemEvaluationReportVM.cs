namespace ERP.Common
{
    public class ItemEvaluationReportVM
    {
        public int? Id { get; set; }
        public DateTime? DateTime { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public double? Rate { get; set; } = 0;
        public double? Quantity { get; set; } = 0;
        public double? Purchase { get; set; } = 0;
        public double? PurchaseReturn { get; set; } = 0;
        public double? Sale { get; set; } = 0;
        public double? SaleReturn { get; set; } = 0;
        public double? Issue { get; set; } = 0;
        public double? Receive { get; set; } = 0;
        public double? Balance { get; set; } = 0;
        public double? Amount { get { return Quantity * Rate; } }
        public double? AverageRate { get; set; } = 0;
    }
}
