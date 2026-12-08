using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class WACompaign : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        public List<string>? Attachments { get; set; }
        public string? Name { get; set; }
        public string? Message { get; set; }

        public string? FailedReason { get; set; }
        public int? TotalMobileNumbers { get; set; }
    }
}
