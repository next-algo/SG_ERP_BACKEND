namespace ERP.Common
{
    public class CommissionDetailVM
    {
        public int Id { get; set; }
        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public string? ItemDescription
        {
            get => string.IsNullOrEmpty(_itemDescription?.Trim()) ? null : _itemDescription?.Trim();
            set => _itemDescription = value;
        }
        private string? _itemDescription;

        public double? Amount { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }

}
