using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class InstallmentDocument : BaseEntity
    {
        [Key]
        [StringLength(2)]
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public bool IsRequired { get; set; }

    }
}
