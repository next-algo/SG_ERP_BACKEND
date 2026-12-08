using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class DesignationDVM
    //{
    //    [StringLength(3)]
    //    public string? Code { get; set; }

    //    [StringLength(40)]
    //    public string? Description { get; set; }

    //    public string? DesignationStatus { get; set; }
    //}

    public class DesignationDVM
    {
        [StringLength(3)]
        public string? Code
        {
            get => string.IsNullOrEmpty(_code?.Trim()) ? null : _code?.Trim();
            set => _code = value;
        }
        private string? _code;

        [StringLength(40)]
        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public string? DesignationStatus
        {
            get => string.IsNullOrEmpty(_designationStatus?.Trim()) ? null : _designationStatus?.Trim();
            set => _designationStatus = value;
        }
        private string? _designationStatus;
    }

}
