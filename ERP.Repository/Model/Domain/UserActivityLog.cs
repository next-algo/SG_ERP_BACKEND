using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class UserActivityLog
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }
        public string? Username { get; set; }
        public string? Description { get; set; }
        public int? Priority { get; set; }
        public List<ChangeLogDetail>? ChangeLogs { get; set; } = new();
    }
}
