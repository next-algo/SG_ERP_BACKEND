using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class QuotationHeaderVM
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? MobileNumber { get; set; }
        public string? NTN { get; set; }

        public double? GSTPercentage { get; set; }
        public double? GSTAmount { get; set; }
        public double? IncomeTaxPercentage { get; set; }
        public double? IncomeTaxAmount { get; set; }
        public double Total { get; set; }

        public ICollection<QuotationDetailVM> Details { get; set; } = new List<QuotationDetailVM>();

        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
