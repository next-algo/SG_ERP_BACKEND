using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class Franchise : BaseEntity
    {
        [Key]
        [StringLength(2)]
        public required string Code { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }
    }
}
