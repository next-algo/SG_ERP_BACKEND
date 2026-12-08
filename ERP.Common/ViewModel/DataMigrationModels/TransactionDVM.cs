using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class TransactionDVM
    //{
    //    [StringLength(9)]
    //    public string? ReferenceCode { get; set; }

    //    [StringLength(40)]
    //    public string? Description { get; set; }
    //    public double DebitAmount { get; set; }
    //    public double CreditAmount { get; set; }

    //    public string? ItemCode { get; set; }
    //    public int Quantity { get; set; }

    //    [StringLength(3)]
    //    public string? EmployeeCode { get; set; }

    //    public double? PurchaseRate { get; set; }
    //    public double? SaleRate { get; set; }
    //    public double? SalemanRate { get; set; }
    //    public double? FixRate { get; set; }
    //    public double? ActualRate { get; set; }
    //    public double? AverageRate { get; set; }
    //    public double? HalafRate { get; set; }
    //    public double? LockRate { get; set; }

    //    public double? CashCommission { get; set; }
    //    public double? FixCommission { get; set; }

    //    [StringLength(2)]
    //    public string? StoreCode { get; set; }
    //}

    public class TransactionDVM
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

        [StringLength(3)]
        public string? EmployeeCode
        {
            get => string.IsNullOrEmpty(_employeeCode?.Trim()) ? null : _employeeCode?.Trim();
            set => _employeeCode = value;
        }
        private string? _employeeCode;

        public double? TaxAmount { get; set; }
        public double? FurtherTax { get; set; }
        public double? IncomeTax { get; set; }
        public double? DiscountAmount { get; set; }
        public string? OrderNumber
        {
            get => string.IsNullOrEmpty(_orderNumber?.Trim()) ? null : _orderNumber?.Trim();
            set => _orderNumber = value;
        }
        private string? _orderNumber;
        public DateTime? OrderDate { get; set; }

        public double? PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? AverageRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
        public double? RetailRate { get; set; }

        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        [StringLength(2)]
        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }
        private string? _storeCode;
    }


}
