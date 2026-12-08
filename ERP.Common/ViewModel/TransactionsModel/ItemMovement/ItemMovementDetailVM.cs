using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class ItemMovementDetailVM
    {
        public int Id { get; set; }

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public int ReceiveQuantity { get; set; }
        public int IssueQuantity { get; set; }


        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.ToUpper()?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public string? ItemSerial
        {
            get => string.IsNullOrEmpty(_itemSerial?.Trim()) ? null : _itemSerial?.ToUpper()?.Trim();
            set => _itemSerial = value;
        }
        private string? _itemSerial;


        [StringLength(2)]
        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }
        private string? _storeCode;

        public string? TransactionStatus
        {
            get => string.IsNullOrEmpty(_transactionStatus?.Trim()) ? null : _transactionStatus?.Trim();
            set => _transactionStatus = value;
        }
        private string? _transactionStatus;

        public List<ChangeLogVM>? ChangeLogs { get; set; }

        public List<string>? SerialNumbers { get; set; }

        private bool _isSerialNumberRequired;
        public bool IsSerialNumberRequired
        {
            get => _isSerialNumberRequired;
            set => _isSerialNumberRequired = value;
        }
    }
}
