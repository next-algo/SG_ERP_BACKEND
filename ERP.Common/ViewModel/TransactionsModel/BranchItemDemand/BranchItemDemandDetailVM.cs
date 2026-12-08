namespace ERP.Common.ViewModel.Header
{
    public class BranchItemDemandDetailVM
    {
        public int Id { get; set; }

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }

        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }
        private string? _storeCode;

        public int Quantity { get; set; }
        public double? PurchaseRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? SaleRate { get; set; }

        public List<string>? SerialNumbers { get; set; } = new List<string>();

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
