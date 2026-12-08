using ERP.Common;
using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class SoftwareComplaint : BaseEntity
    {
        [Key]
        public string TicketNumber { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? Type { get; set; }
        public string? Subject { get; set; }
        public string? Detail { get; set; }
        public string? ContactNumber { get; set; }
        public int Priority { get; set; }
        public string? AdminRemarks { get; set; }
        public List<DocumentVM>? Documents { get; set; }
        public List<MessageVM>? Chats { get; set; }

        public string? ApprovedBy { get; set; }
        public string? ApprovedRemarks { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? CloseDate { get; set; }

        public string? InternalRemarks { get; set; }

        public List<ChangeLog>? StatusChangeLogs { get; set; } = new List<ChangeLog>();
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
