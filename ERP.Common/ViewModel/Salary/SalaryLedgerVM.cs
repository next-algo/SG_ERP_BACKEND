using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SalaryLedgerVM
    {
        public int Id { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }
        [StringLength(9)]
        public string? ReferenceCode { get; set; }
        [StringLength(40)]
        public string? Description { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
    }
}
