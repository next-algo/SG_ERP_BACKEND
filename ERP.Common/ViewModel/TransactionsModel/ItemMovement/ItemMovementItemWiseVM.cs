using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class ItemMovementItemWiseVM
    {
        public int Id { get; set; }

        #region Header Fields
        [StringLength(6)]
        public string? TransactionNumber
        {
            get => string.IsNullOrEmpty(_transactionNumber?.Trim()) ? null : _transactionNumber?.Trim();
            set => _transactionNumber = value;
        }
        private string? _transactionNumber;

        public DateTime TransactionDate { get; set; }

        [StringLength(2)]
        public string? FromStoreCode
        {
            get => string.IsNullOrEmpty(_fromStoreCode?.Trim()) ? null : _fromStoreCode?.Trim();
            set => _fromStoreCode = value;
        }
        private string? _fromStoreCode;
        #endregion

        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public int Quantity { get; set; }
        public string? ItemSerial
        {
            get => string.IsNullOrEmpty(_itemSerial?.Trim()) ? null : _itemSerial?.Trim();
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
    }
}
