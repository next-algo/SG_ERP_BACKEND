using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    public class BlackListNumber : BaseEntity
    {
        [Key]
        public string? MobileNumber { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();    }
}
