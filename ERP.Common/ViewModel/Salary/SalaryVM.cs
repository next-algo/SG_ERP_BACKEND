using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SalaryVM
    {
        public int Id { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }

        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Type { get; set; }


        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        [StringLength(40)]
        public string? Remarks { get; set; }

        [StringLength(40)]
        public string? Subject { get; set; }
        public double Total { get; set; }

        public string? SalaryCode { get; set; }
        public string? SalaryType { get; set; }
        public string? OvertimeCode { get; set; }


        //To Store Salary Month
        public int? GroupId { get; set; }

        public ICollection<SalaryDetailVM> Details { get; set; } = new List<SalaryDetailVM>();
        public ICollection<SalaryLedgerVM>? Ledgers { get; set; } = new List<SalaryLedgerVM>();

        public int? Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }

    }
}
