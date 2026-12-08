using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Installer
{
    public class InstallerDetailVM
    {
        public int Id { get; set; }
        public string? TransactionNumber { get; set; }
        public string? TransactionYear { get; set; }
        public DateTime TransactionDate { get; set; }
        public int? HeaderId { get; set; }
        public string? CustomerName { get; set; }
        public string? InstallerName { get; set; }
        public string? InstallerStatus { get; set; }
        public int? InstallerId { get; set; }
        public string? InvoiceNo { get; set; }
        [StringLength(4)]
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemCompanyCode { get; set; }
        public string? ItemDescription { get; set; }
        public double? Rate { get; set; }
        public int? Quantity { get; set; }
        public double? Amount { get; set; }
        public DateTime? CompletedOn { get; set; }
        public int? Days
        {
            get
            {
                if (!CompletedOn.HasValue)
                    return null;

                return (CompletedOn.Value.Date - TransactionDate.Date).Days;
            }
        }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
        public int Status { get; set; }
    }
}
