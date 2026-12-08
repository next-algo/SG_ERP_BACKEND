using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Category : BaseEntity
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

        [StringLength(8)]
        public string? PCTCode { get; set; }

        [StringLength(4)]
        public string? TypeCode { get; set; }
        [ForeignKey("TypeCode")]
        public Type? Type { get; set; }
    }
}
