using ERP.Common;
using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class SoftwareInvoice : BaseEntity
    {
        [Key]
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Subject { get; set; }
        public string? PaymentMode { get; set; }
        public int? DueAmount { get; set; }
        public int? PaidAmount { get; set; }
        public int? InvoiceStatus { get; set; }
        public DocumentVM? Documents { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
