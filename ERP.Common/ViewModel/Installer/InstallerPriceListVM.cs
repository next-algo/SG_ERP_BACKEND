using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class InstallerPriceListVM
    {
        public int Id { get; set; }
        public int? InstallerId { get; set; }
        public string? InstallerName { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
        public double? Rate { get; set; }
        public int Status { get; set; }
        public string? UserName { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
    }
}
