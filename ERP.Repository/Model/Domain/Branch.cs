using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Branch : BaseEntity
    {
        [Key]
        [StringLength(3)]
        public string? Code { get; set; }

        [StringLength(40)]
        public string? Name { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }

        [StringLength(10)]
        public string? Abbreviation { get; set; }

        [StringLength(2)]
        public string? ZoneCode { get; set; }

        [ForeignKey("ZoneCode")]
        public Zone? Zone { get; set; }
        public string? BranchAccount { get; set; }

        public int? POSId { get; set; }
        public string? FBRToken { get; set; }
        public string? NTN { get; set; }
        public string? STRN { get; set; }

        public string? GroupCode { get; set; }

        //Branch Manager Turnover
        public double? BMTurnoverPercentage_Part2 { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
