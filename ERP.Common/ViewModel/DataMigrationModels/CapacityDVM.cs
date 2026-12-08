using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class CapacityDVM
    //{
    //    [StringLength(4)]
    //    public string Code { get; set; } = string.Empty;
    //    public string Description { get; set; } = string.Empty;
    //    public string? CapacityStatus { get; set; }
    //}


    public class CapacityDVM
    {
        [StringLength(4)]
        public string Code
        {
            get => string.IsNullOrEmpty(_code?.Trim()) ? null : _code?.Trim();
            set => _code = value;
        }
        private string? _code;

        public string Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public string? CapacityStatus
        {
            get => string.IsNullOrEmpty(_capacityStatus?.Trim()) ? null : _capacityStatus?.Trim();
            set => _capacityStatus = value;
        }
        private string? _capacityStatus;
    }

}
