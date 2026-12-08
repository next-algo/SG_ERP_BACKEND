using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class InstallmentDocumentTransaction : BaseEntity
    {
        public int Id { get; set; }

        public int? InstallmentDocumentHeaderId { get; set; }
        [ForeignKey("InstallmentDocumentHeaderId")]
        public InstallmentDocumentHeader? InstallmentDocumentHeader { get; set; }

        public required string InstallmentDocumentCode { get; set; }
        [ForeignKey("InstallmentDocumentCode")]
        public InstallmentDocument? InstallmentDocument { get; set; }

        public int Quantity { get; set; }

        [StringLength(3)]
        public string? InstallmentStoreCode { get; set; }
        [ForeignKey("InstallmentStoreCode")]
        public InstallmentStore? InstallmentStore { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
