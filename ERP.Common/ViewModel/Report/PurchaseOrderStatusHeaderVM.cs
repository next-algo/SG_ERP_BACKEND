namespace ERP.Common.ViewModel.Report
{
    public class PurchaseOrderStatusHeaderVM
    {
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? ReferenceCode { get; set; }
        public string? ReferenceAccountName
        {
            get => string.IsNullOrEmpty(_referenceAccountName?.Trim()) ? null : _referenceAccountName?.Trim();
            set => _referenceAccountName = value;
        }
        private string? _referenceAccountName;
        public string? Remarks { get; set; }

        public IEnumerable<PurchaseOrderStatusDetailVM>? Details { get; set; }

    }
}
