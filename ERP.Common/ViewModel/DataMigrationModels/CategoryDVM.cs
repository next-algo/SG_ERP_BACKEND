using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class CategoryDVM
    //{
    //    [StringLength(4)]
    //    public string Code { get; set; } = string.Empty;
    //    public string Description { get; set; } = string.Empty;
    //    public string? Abbreviation { get; set; }

    //    [StringLength(8)]
    //    public string? PCTCode { get; set; }

    //    [StringLength(4)]
    //    public string? TypeCode { get; set; }

    //    public string? CategoryStatus { get; set; }
    //}

    public class CategoryDVM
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

        public string? Abbreviation
        {
            get => string.IsNullOrEmpty(_abbreviation?.Trim()) ? null : _abbreviation?.Trim();
            set => _abbreviation = value;
        }
        private string? _abbreviation;

        [StringLength(8)]
        public string? PCTCode
        {
            get => string.IsNullOrEmpty(_pctCode?.Trim()) ? null : _pctCode?.Trim();
            set => _pctCode = value;
        }
        private string? _pctCode;

        [StringLength(4)]
        public string? TypeCode
        {
            get => string.IsNullOrEmpty(_typeCode?.Trim()) ? null : _typeCode?.Trim();
            set => _typeCode = value;
        }
        private string? _typeCode;

        public string? CategoryStatus
        {
            get => string.IsNullOrEmpty(_categoryStatus?.Trim()) ? null : _categoryStatus?.Trim();
            set => _categoryStatus = value;
        }
        private string? _categoryStatus;
    }


}
