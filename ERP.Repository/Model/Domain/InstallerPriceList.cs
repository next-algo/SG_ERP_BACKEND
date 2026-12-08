using ERP.Repository.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class InstallerPriceList : BaseEntity
    {
        public int Id { get; set; }
        public int? InstallerId { get; set; }
        [ForeignKey("InstallerId")]
        public BasicMaintenance? Installer { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Company? Company { get; set; }

        [StringLength(4)]
        public string? CategoryCode { get; set; }
        [ForeignKey("CategoryCode")]
        public Category? Category { get; set; }
        public double? Rate { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
