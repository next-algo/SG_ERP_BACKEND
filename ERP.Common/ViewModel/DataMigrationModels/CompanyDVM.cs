using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class CompanyDVM
    //{
    //    [StringLength(4)]
    //    public string? Code { get; set; }

    //    [StringLength(40)]
    //    public string? Description { get; set; }

    //    [StringLength(10)]
    //    public string? Abbreviation { get; set; }

    //    public string? ControlCode { get; set; }
    //    public string? CompanyStatus { get; set; }
    //}

    public class CompanyDVM
    {
        [StringLength(4)]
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

        [StringLength(10)]
        public string? Abbreviation
        {
            get => string.IsNullOrEmpty(_abbreviation?.Trim()) ? null : _abbreviation?.Trim();
            set => _abbreviation = value;
        }
        private string? _abbreviation;

        public string? ControlCode
        {
            get => string.IsNullOrEmpty(_controlCode?.Trim()) ? null : _controlCode?.Trim();
            set => _controlCode = value;
        }
        private string? _controlCode;

        public string? CompanyStatus
        {
            get => string.IsNullOrEmpty(_companyStatus?.Trim()) ? null : _companyStatus?.Trim();
            set => _companyStatus = value;
        }
        private string? _companyStatus;
    }

}
