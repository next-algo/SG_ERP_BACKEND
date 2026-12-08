using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class Store : BaseEntity
    {
        [Key]
        [StringLength(2)]
        public required string Code { get; set; }

        [StringLength(60)]
        public string? Description { get; set; }

        [StringLength(60)]
        public string? Remarks { get; set; }

        [StringLength(6)]
        public string? Abbrivation { get; set; }
        public bool? Stock { get; set; }

    }
}
