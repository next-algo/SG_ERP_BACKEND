using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class StoreDVM
    //{
    //    [StringLength(2)]
    //    public required string Code { get; set; }

    //    [StringLength(20)]
    //    public string? Description { get; set; }

    //    [StringLength(40)]
    //    public string? Remarks { get; set; }

    //    [StringLength(6)]
    //    public string? Abbrivation { get; set; }
    //    public string? StoreStock { get; set; }
    //    public string? StoreStatus { get; set; }
    //}


    public class StoreDVM
    {
        [StringLength(2)]
        public string Code
        {
            get => string.IsNullOrEmpty(_code?.Trim()) ? null : _code?.Trim();
            set => _code = value;
        }
        private string _code;

        [StringLength(20)]
        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        [StringLength(40)]
        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        [StringLength(6)]
        public string? Abbrivation
        {
            get => string.IsNullOrEmpty(_abbrivation?.Trim()) ? null : _abbrivation?.Trim();
            set => _abbrivation = value;
        }
        private string? _abbrivation;

        public string? StoreStock
        {
            get => string.IsNullOrEmpty(_storeStock?.Trim()) ? null : _storeStock?.Trim();
            set => _storeStock = value;
        }
        private string? _storeStock;

        public string? StoreStatus
        {
            get => string.IsNullOrEmpty(_storeStatus?.Trim()) ? null : _storeStatus?.Trim();
            set => _storeStatus = value;
        }
        private string? _storeStatus;
    }


}
