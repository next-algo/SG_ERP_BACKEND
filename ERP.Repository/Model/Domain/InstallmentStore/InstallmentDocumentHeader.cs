using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class InstallmentDocumentHeader : BaseEntity
    {
        public int Id { get; set; }

        public string? TransactionNumber { get; set; }
        [StringLength(3)]
        public string? TransactionType { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }
        public string? CustomerName { get; set; }
        public string? Remarks { get; set; }
        public double Total { get; set; }

        public string? Attachment { get; set; }

        [StringLength(3)]
        public string? InstallmentStoreCode { get; set; }
        [ForeignKey("InstallmentStoreCode")]
        public InstallmentStore? InstallmentStore { get; set; }

        public ICollection<InstallmentDocumentTransaction> InstallmentDocumentTransactions { get; set; } = new List<InstallmentDocumentTransaction>();
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
