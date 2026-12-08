using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Installer
{
    public class InstallerHeaderVM
    {
        public int Id { get; set; }

        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        public string? CustomerName { get; set; }
        public string? CustomerAddress { get; set; }
        public string? MobileNumber { get; set; }
        public string? SalesMan { get; set; }
        public string? ItemDescription { get; set; }
        public string? ItemCode { get; set; }


        public int? InvoiceId { get; set; }
        public string? InvoiceNo { get; set; }
        public int? InstallerId { get; set; }
        public string? InstallerName { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? Remarks { get; set; }

        public DateTime? ForwardOn { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime? ClosedOn { get; set; }
        public DateTime? CancelOn { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();

        public DateTime? FollowUp1Date { get; set; }
        public string? FollowUp1Remarks { get; set; }

        public DateTime? FollowUp2Date { get; set; }
        public string? FollowUp2Remarks { get; set; }

        public DateTime? FollowUp3Date { get; set; }
        public string? FollowUp3Remarks { get; set; }

        public DateTime? FollowUp4Date { get; set; }
        public string? FollowUp4Remarks { get; set; }
        public List<InstallerDetailVM> InstallerDetails { get; set; } = new List<InstallerDetailVM>();
        public string? InstallerStatus { get; set; }
        public List<ChangeLogVM>? StatusChangeLogs { get; set; } = new List<ChangeLogVM>();

        public bool? IsCustomerSatisfied { get; set; }
        public string? CustomerRemarks { get; set; }
        public string? UserName { get; set; }
        public int Status { get; set; }
    }
}
