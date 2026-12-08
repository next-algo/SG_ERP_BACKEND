using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class TypeDVM
    //{
    //    [StringLength(4)]
    //    public string Code { get; set; } = string.Empty;
    //    public string Description { get; set; } = string.Empty;
    //    public string? TypeStatus { get; set; }
    //}

    public class TypeDVM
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

        public string? TypeStatus
        {
            get => string.IsNullOrEmpty(_typeStatus?.Trim()) ? null : _typeStatus?.Trim();
            set => _typeStatus = value;
        }
        private string? _typeStatus;
    }


}
