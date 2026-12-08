using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Ledger : BaseEntity
    {
        public int Id { get; set; }
        public int? HeaderId { get; set; }

        [ForeignKey("HeaderId")]
        public Header? Header { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Branch? Company { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        public string? Description { get; set; }

        //public double DebitAmount { get; set; }
        private double _debitAmount;
        public double DebitAmount
        {
            get => _debitAmount;
            set => _debitAmount = Math.Round(value);
        }

        //This Field Also Used in Booking JV to store AccountCode in Draft
        public string? ReceiptNumber { get; set; }
        public string? TransactionStatus { get; set; }
        //public double CreditAmount { get; set; }
        private double _creditAmount;
        public double CreditAmount
        {
            get => _creditAmount;
            set => _creditAmount = Math.Round(value);
        }
        //public double TaxPercentage { get; set; }
        private double _taxPercentage;
        public double TaxPercentage
        {
            get => _taxPercentage;
            //set => _taxPercentage = Math.Round(value);
            set => _taxPercentage = value;
        }

        //public double? GrossAmount { get; set; }
        private double? _grossAmount;
        public double? GrossAmount
        {
            get => _grossAmount;
            set => _grossAmount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }
        //public double TaxAmount { get; set; }
        private double _taxAmount;
        public double TaxAmount
        {
            get => _taxAmount;
            set => _taxAmount = Math.Round(value);
        }
        //public double NetAmount { get; set; }
        private double _netAmount;
        public double NetAmount
        {
            get => _netAmount;
            set => _netAmount = Math.Round(value);
        }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        [StringLength(25)]
        public string? ChequeNumber { get; set; }

        public DateOnly? ChequeDate { get; set; }


        //Installment Related Fields
        [StringLength(9)]
        public string? InstallmentCode { get; set; }

        //public double? InstallmentAmount { get; set; }
        private double? _installmentAmount;
        public double? InstallmentAmount
        {
            get => _installmentAmount;
            set => _installmentAmount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        [StringLength(30)]
        public string? BankAccount { get; set; }

        [StringLength(40)]
        public string? AccountTitle { get; set; }
        //public double? SalaryAmount { get; set; }
        private double? _salaryAmount;
        public double? SalaryAmount
        {
            get => _salaryAmount;
            set => _salaryAmount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        [StringLength(4)]
        public string? BranchCode1 { get; set; }
        [ForeignKey("BranchCode1")]
        public Branch? Branch { get; set; }


        public int? Installment_DetailId { get; set; }

        [ForeignKey("Installment_DetailId")]
        public Installment_Detail? Installment_Detail { get; set; }


        public int? ReferenceLedgerId { get; set; }

        [ForeignKey("ReferenceLedgerId")]
        public Ledger? ReferenceLedger { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();

        [StringLength(6)]
        public string? InvoiceNumber { get; set; }

        public string? IncentiveCategory { get; set; }
        public string? IncentiveType { get; set; }
        public string? IncentiveRemarks { get; set; }

    }
}
