using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class BankTransaction : BaseEntity
    {
        public int Id { get; set; }
        public double? Amount { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? AccountTitle { get; set; }
        public string? FromBank { get; set; }
        public string? ToBank { get; set; }
        public int? InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Header? Invoice { get; set; }
    }
}
