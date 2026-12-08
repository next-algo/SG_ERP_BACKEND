using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class ComplaintVM
    {
        public int Id { get; set; }

        public string? TransactionNumber { get; set; }
        public string? TransactionYear { get; set; }
        public DateTime? TransactionDate { get; set; }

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
        public string? BranchName { get; set; }

        public bool? IsInvoiceNumberAvailable { get; set; }
        public int? InvoiceId { get; set; }
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDate { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public string? SerialNumber { get; set; }
        public string? Warranty { get; set; }

        public string? ComplaintTypeName { get; set; }

        public int? TechnicianId { get; set; }
        public string? TechnicianName { get; set; }
        public string? TechnicianNumber { get; set; }
        public List<MessageVM>? Chat { get; set; }
        public string? TechnicianRemarks { get; set; }
        public string? CompanyComplaintNumber { get; set; }

        public DateTime? ForwardOn { get; set; }
        public DateTime? AttendedOn { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime? LastUpdatedDate { get; set; }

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

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
        public List<ChangeLogVM>? StatusChangeLogs { get; set; } = new List<ChangeLogVM>();
        public string? UserName { get; set; }
        public int Status { get; set; }
        public List<int> ComplaintTypeIds { get; set; } = new();
    }
}
