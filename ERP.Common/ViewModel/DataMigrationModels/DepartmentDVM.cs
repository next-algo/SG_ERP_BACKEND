using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class DepartmentDVM
    //{
    //    [StringLength(3)]
    //    public string? Code { get; set; }

    //    [StringLength(40)]
    //    public string? Description { get; set; }

    //    public string? DepartmentStatus { get; set; }
    //}

    public class DepartmentDVM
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

        public string? DepartmentStatus
        {
            get => string.IsNullOrEmpty(_departmentStatus?.Trim()) ? null : _departmentStatus?.Trim();
            set => _departmentStatus = value;
        }
        private string? _departmentStatus;
    }

}
