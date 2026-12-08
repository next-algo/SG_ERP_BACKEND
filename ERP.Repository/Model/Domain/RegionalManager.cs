using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class RegionalManager : BaseEntity
    {
        [Key]
        [StringLength(4)]
        public required string Code { get; set; }

        [StringLength(40)]
        public required string Name { get; set; }
    }
}
