using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class InstallerHeader : BaseEntity
    {
        public int Id { get; set; }

        public required string TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        public string? Remarks { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerAddress { get; set; }
        public string? CustomerRemarks { get; set; }
        public string? MobileNumber { get; set; }
        public string? SalesMan { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }
        public int? InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Header? Invoice { get; set; }
        public int? InstallerId { get; set; }
        [ForeignKey("InstallerId")]
        public BasicMaintenance? Installer { get; set; }

        public DateTime? ForwardOn { get; set; }
        public DateTime? CompletedOn { get; set; }

        public DateTime? ClosedOn { get; set; }
        public DateTime? CancelOn { get; set; }

        public DateTime? FollowUp1Date { get; set; }
        public string? FollowUp1Remarks { get; set; }

        public DateTime? FollowUp2Date { get; set; }
        public string? FollowUp2Remarks { get; set; }

        public DateTime? FollowUp3Date { get; set; }
        public string? FollowUp3Remarks { get; set; }

        public DateTime? FollowUp4Date { get; set; }
        public string? FollowUp4Remarks { get; set; }

        public bool? IsCustomerSatisfied { get; set; }
        public string? InstallerStatus { get; set; }

        public List<ChangeLog>? StatusChangeLogs { get; set; } = new List<ChangeLog>();
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
        public List<InstallerDetails>? InstallerDetails { get; set; } = new List<InstallerDetails>();

    }
}
