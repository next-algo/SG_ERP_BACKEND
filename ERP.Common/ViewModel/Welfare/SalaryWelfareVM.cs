using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SalaryWelfareVM
    {
        public int Id { get; set; }
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Type { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        [StringLength(40)]
        public string? Remarks { get; set; }

        [StringLength(40)]
        public string? Subject { get; set; }

        public string? SalaryType { get; set; }
        public double? Total { get; set; }
        public double? WelfareAmount { get; set; }
        public int? GroupId { get; set; }

        public ICollection<SalaryWelfareLedgerVM>? Ledgers { get; set; } = new List<SalaryWelfareLedgerVM>();

        public int? Status { get; set; }

        public string? UserName { get; set; }

        public bool IsPosted { get; set; } = false;

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
