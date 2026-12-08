using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class Area : BaseEntity
    {
        [Key]
        [StringLength(4)]
        public required string Code { get; set; }

        [StringLength(40)]
        public required string Name { get; set; }

        public string? RegionalManagerCode { get; set; }
        [ForeignKey("RegionalManagerCode")]
        public RegionalManager? RegionalManager { get; set; }
    }
}
