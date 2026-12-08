using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class ItemSerialNumberHistory : BaseEntity
    {
        public int Id { get; set; }

        public int? TransactionId { get; set; }

        [ForeignKey("TransactionId")]
        public Transaction? Transaction { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public string? SerialNumber { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }
        [ForeignKey("StoreCode")]
        public Store? Store { get; set; }

        public int Quantity { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
