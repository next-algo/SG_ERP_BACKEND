using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class KNS_Store : BaseEntity
    {
        [Key]
        [StringLength(2)]
        public required string Code { get; set; }

        [StringLength(20)]
        public string? Description { get; set; }

        [StringLength(40)]
        public string? Remarks { get; set; }

        [StringLength(6)]
        public string? Abbrivation { get; set; }
        public bool? Stock { get; set; }

    }
}
