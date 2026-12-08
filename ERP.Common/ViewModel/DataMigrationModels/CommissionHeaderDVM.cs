using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.DataMigrationModels
{
    //public class CommissionHeaderDVM
    //{
    //    [StringLength(6)]
    //    public string? TransactionNumber { get; set; }
    //    public DateTime? TransactionDate { get; set; }

    //    [StringLength(9)]
    //    public string? TransactionYear { get; set; }

    //    [StringLength(3)]
    //    public string? Type { get; set; }


    //    [StringLength(40)]
    //    public string? Remarks { get; set; }

    //    public List<CommissionDetailDVM>? CommissionDetails { get; set; }

    //    public string? CommissionStatus { get; set; }
    //}

    public class CommissionHeaderDVM
    {
        [StringLength(6)]
        public string? TransactionNumber
        {
            get => string.IsNullOrEmpty(_transactionNumber?.Trim()) ? null : _transactionNumber?.Trim();
            set => _transactionNumber = value;
        }
        private string? _transactionNumber;

        public DateTime? TransactionDate { get; set; }
        public string? Time
        {
            get => string.IsNullOrEmpty(_time?.Trim()) ? null : _time?.Trim();
            set => _time = value;
        }
        private string? _time;

        [StringLength(9)]
        public string? TransactionYear
        {
            get => string.IsNullOrEmpty(_transactionYear?.Trim()) ? null : _transactionYear?.Trim();
            set => _transactionYear = value;
        }
        private string? _transactionYear;

        [StringLength(3)]
        public string? Type
        {
            get => string.IsNullOrEmpty(_type?.Trim()) ? null : _type?.Trim();
            set => _type = value;
        }
        private string? _type;

        [StringLength(40)]
        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        public List<CommissionDetailDVM>? CommissionDetails { get; set; }

        public string? CommissionStatus
        {
            get => string.IsNullOrEmpty(_commissionStatus?.Trim()) ? null : _commissionStatus?.Trim();
            set => _commissionStatus = value;
        }
        private string? _commissionStatus;
    }

}
