using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SalaryWelfareLedgerVM
    {
        public int Id { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }
        [StringLength(9)]
        public string? ReferenceCode { get; set; }
        [StringLength(40)]
        public string? Description { get; set; }
        public double DebitAmount
        {
            get
            {
                return GrossAmount;
            }

            //set { DebitAmount = value; }
        }


        public double CreditAmount { get; set; }

        //Employee Salary Fields
        [StringLength(3)]
        public string? EmployeeCode { get; set; }
        public string? BranchCode1 { get; set; }
        public double? SalaryAmount { get; set; }
        public double GrossAmount { get; set; }
        public double TaxAmount { get; set; }
        public double NetAmount { get; set; }

        [StringLength(30)]
        public string? BankAccount { get; set; }

        [StringLength(40)]
        public string? AccountTitle { get; set; }

        public string? CNIC { get; set; }

        //Just added because in data migration I'm getting Installment Amount - 0
        [StringLength(9)]
        public string? InstallmentCode
        {
            get => string.IsNullOrEmpty(_installmentCode?.Trim()) ? null : _installmentCode?.Trim();
            set => _installmentCode = value;
        }
        private string? _installmentCode;

        public double InstallmentAmount { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
