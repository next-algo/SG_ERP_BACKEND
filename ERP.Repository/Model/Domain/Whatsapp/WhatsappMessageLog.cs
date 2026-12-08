using ERP.Common.ViewModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class WhatsappMessageLog : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        public string? AccountCode { get; set; }
        public string? CustomerName { get; set; }
        public string? MobileNumber { get; set; }
        public string? Attachment { get; set; }
        public string? Message { get; set; }
        public string? Subject { get; set; }
        public WhatsappAPIResponseVM? Response { get; set; }
        public int? RetryCount { get; set; }
    }
}
