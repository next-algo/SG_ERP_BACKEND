using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class OrderTransactionDVM
    {
        [StringLength(9)]
        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }
        private string? _referenceCode;

        [StringLength(40)]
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

        public int Quantity { get; set; }
        public string? OrderNumber
        {
            get => string.IsNullOrEmpty(_orderNumber?.Trim()) ? null : _orderNumber?.Trim();
            set => _orderNumber = value;
        }
        private string? _orderNumber;

        public double? PurchaseRate { get; set; }
        public double? ActualRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? HalafRate { get; set; }
        public double? RetailRate { get; set; }

        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }
    }


}
