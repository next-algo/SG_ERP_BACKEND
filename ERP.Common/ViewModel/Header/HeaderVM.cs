using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class HeaderVM
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        [StringLength(40)]
        public string? Remarks { get; set; }
        public double Total { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        [StringLength(40)]
        public string? CustomerName { get; set; }

        [StringLength(40)]
        public string? Address1 { get; set; }

        [StringLength(40)]
        public string? Address2 { get; set; }

        [StringLength(11)]
        public string? MobileNumber { get; set; }

        public double? CashReceived { get; set; }
        public double? TotalInstallments { get; set; }
        public double? InstallmentAmount { get; set; }
        public DateTime? PromiseDate { get; set; }

        [StringLength(25)]
        public string? ChequeNumber { get; set; }
        public DateOnly? ChequeDate { get; set; }

        public ICollection<TransactionVM> Transactions { get; set; } = new List<TransactionVM>();
        public ICollection<LedgerVM> Ledgers { get; set; } = new List<LedgerVM>();
    }
}
