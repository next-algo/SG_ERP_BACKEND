using ERP.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class CustomerComplaint : BaseEntity
    {
        public int Id { get; set; }

        public required string TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        public string? Remarks { get; set; }

        public string? CustomerName { get; set; }
        public string? CustomerAddress { get; set; }
        public string? MobileNumber { get; set; }
        public string? WhatsAppNumber { get; set; }
        public string? CustomerRemarks { get; set; }
        public string? Source { get; set; }
        public string? Location { get; set; }


        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        public bool? IsInvoiceNumberAvailable { get; set; }
        public string? InvoiceNo { get; set; }
        public int? InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Header? Invoice { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }
        public string? SerialNumber { get; set; }
        public string? Warranty { get; set; }

        public int? ComplaintTypeId { get; set; }
        [ForeignKey("ComplaintTypeId")]
        public BasicMaintenance? ComplaintType { get; set; }


        public int? TechnicianId { get; set; }

        [ForeignKey("TechnicianId")]
        public BasicMaintenance? Technician { get; set; }
        public string? TechnicianRemarks { get; set; }
        public List<MessageVM>? Chat { get; set; }
        public string? CompanyComplaintNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? ForwardOn { get; set; }
        public DateTime? AttendedOn { get; set; }
        public DateTime? CompletedOn { get; set; }

        public DateTime? FollowUp1Date { get; set; }
        public string? FollowUp1Remarks { get; set; }

        public DateTime? FollowUp2Date { get; set; }
        public string? FollowUp2Remarks { get; set; }

        public DateTime? FollowUp3Date { get; set; }
        public string? FollowUp3Remarks { get; set; }

        public DateTime? FollowUp4Date { get; set; }
        public string? FollowUp4Remarks { get; set; }


        public string? ComplaintStatus { get; set; }
        public bool? IsCustomerSatisfied { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();

        public List<ChangeLog>? StatusChangeLogs { get; set; } = new List<ChangeLog>();

        public ICollection<BasicMaintenance> ComplaintTypes { get; set; } = new List<BasicMaintenance>();
    }
}
