using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class Zone : BaseEntity
    {
        [Key]
        [StringLength(2)]
        public string Code { get; set; } = "99";

        [StringLength(40)]
        public string? Description { get; set; }
    }
}
