using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class AreaDVM
    //{
    //    [StringLength(4)]
    //    public required string Code { get; set; }

    //    [StringLength(40)]
    //    public required string Name { get; set; }

    //    public string? RegionalManagerCode { get; set; }

    //    public string? AreaStatus { get; set; }
    //}

    public class AreaDVM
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

        public string? RegionalManagerCode
        {
            get => string.IsNullOrEmpty(_regionalManagerCode?.Trim()) ? null : _regionalManagerCode?.Trim();
            set => _regionalManagerCode = value;
        }
        private string? _regionalManagerCode;

        public string? AreaStatus
        {
            get => string.IsNullOrEmpty(_areaStatus?.Trim()) ? null : _areaStatus?.Trim();
            set => _areaStatus = value;
        }
        private string? _areaStatus;
    }

}
