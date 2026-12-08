using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Installment_Header : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        public string? Remarks { get; set; }
        public double Total { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }


        [StringLength(40)]
        public string? CustomerName { get; set; }

        public string? Address { get; set; }

        [StringLength(11)]
        public string? MobileNumber { get; set; }

        public double? CashReceived { get; set; }
        public double? TotalInstallments { get; set; }
        public double? InstallmentAmount { get; set; }
        public DateTime? PromiseDate { get; set; }
    }
}
