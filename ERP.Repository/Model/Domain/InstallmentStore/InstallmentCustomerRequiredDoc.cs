using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class InstallmentCustomerRequiredDoc : BaseEntity
    {
        public int Id { get; set; }

        public required string BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(9)]
        public required string AccountCode { get; set; }

        public required string InstallmentDocumentCode { get; set; }
        [ForeignKey("InstallmentDocumentCode")]
        public InstallmentDocument? InstallmentDocument { get; set; }

        public string? DocumentUrl { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
