namespace ERP.Common.ViewModel.DataMigrationModels
{
    //public class CommissionDetailDVM
    //{
    //    public string? ItemCode { get; set; }
    //    public double? Amount { get; set; }
    //}

    public class CommissionDetailDVM
    {
        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public double? Amount { get; set; }
    }

}
