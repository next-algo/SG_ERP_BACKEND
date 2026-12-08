using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class Control : BaseEntity
    {
        [Key]
        [StringLength(4)]
        public required string Code { get; set; }

        [StringLength(40)]
        public required string Name { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Company? Company { get; set; }

        [StringLength(4)]
        public string? ControlGroupCode { get; set; }
        [ForeignKey("ControlGroupCode")]
        public ControlGroup? ControlGroup { get; set; }
    }
}
