using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Company : BaseEntity
    {
        [Key]
        [StringLength(4)]
        public string Code { get; set; }

        [StringLength(40)]
        public string Description { get; set; }

        [StringLength(10)]
        public string? Abbreviation { get; set; }

        [StringLength(10)]
        public string? IncentiveAbbreviation { get; set; }

        public string? ControlCode { get; set; }
        [ForeignKey("ControlCode")]
        public Control? Control { get; set; }

        public string? IncentiveDebitCode { get; set; }
        public string? IncentiveCreditCode { get; set; }
        public bool IsIncentiveAllowed { get; set; }
        public string? IncentiveApplicableOn { get; set; }

    }
}
