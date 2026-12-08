using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class KNS_User : IdentityUser
    {
        public string? UserCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserImage { get; set; }
        [NotMapped]
        public string? Token { get; set; }
        [NotMapped]
        public string? Role { get; set; }
        [NotMapped]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public string? IRoleId { get; set; }



        //Security Related Attributes
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsOnline { get; set; }
        public int Status { get; set; }
        public int ExpiryDays { get; set; }

        public int EditDays { get; set; }
        public int SessionExpireTime { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }
        public string? IP { get; set; }
        public string? DefaultCashInHandCode { get; set; }

        [StringLength(10)]
        public string? MenuType { get; set; }
        public bool? SMSAlert { get; set; }

        [NotMapped]
        public bool[]? UserPriviligesArray { get; set; }

        public string? AllowedSaleType { get; set; } //ALL, PS, SS

        public bool TicketApproval { get; set; }
    }
}
