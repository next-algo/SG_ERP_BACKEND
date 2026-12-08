using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class RegionalManagerDVM
    //{
    //    [StringLength(4)]
    //    public required string Code { get; set; }

    //    [StringLength(40)]
    //    public required string Name { get; set; }

    //    public string? RegionalManagerStatus { get; set; }
    //}
    public class RegionalManagerDVM
    {
        [StringLength(4)]
        public string Code
        {
            get => string.IsNullOrEmpty(_code?.Trim()) ? null : _code?.Trim();
            set => _code = value;
        }
        private string _code;

        [StringLength(40)]
        public string Name
        {
            get => string.IsNullOrEmpty(_name?.Trim()) ? null : _name?.Trim();
            set => _name = value;
        }
        private string _name;

        public string? RegionalManagerStatus
        {
            get => string.IsNullOrEmpty(_regionalManagerStatus?.Trim()) ? null : _regionalManagerStatus?.Trim();
            set => _regionalManagerStatus = value;
        }
        private string? _regionalManagerStatus;
    }


}
