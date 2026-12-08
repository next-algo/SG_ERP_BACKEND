using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class Capacity : BaseEntity
    {
        [Key]
        [StringLength(4)]
        public string? Code { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }

    }
}
