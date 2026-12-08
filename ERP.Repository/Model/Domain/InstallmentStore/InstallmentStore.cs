using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class InstallmentStore : BaseEntity
    {
        [Key]
        [StringLength(3)]
        public required string Code { get; set; }
        public required string Description { get; set; }

    }
}
