using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class Department : BaseEntity
    {
        [Key]
        [StringLength(3)]
        public string? Code { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }

    }
}
