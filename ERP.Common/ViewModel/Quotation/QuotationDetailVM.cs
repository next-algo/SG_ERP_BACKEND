namespace ERP.Common.ViewModel.Header
{
    public class QuotationDetailVM
    {
        public int Id { get; set; }
        public string? ItemCode { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public double? SalemanRate { get; set; }
        public double? LockRate { get; set; }
        public double? SaleRate { get; set; }
        public double TotalAmount { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
