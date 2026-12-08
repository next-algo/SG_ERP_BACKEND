using ERP.Common;
using ERP.Repository.Model;
using ERP.Repository.Model.Domain.HR;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class User : IdentityUser
    {
        public string? UserCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        [NotMapped]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public string? UserImage { get; set; }

        [NotMapped]
        public string? Role { get; set; }

        public string? IRoleId { get; set; }
        [ForeignKey("IRoleId")]
        public virtual IdentityRole? IRole { get; set; }

        [StringLength(10)]
        public string? MenuType { get; set; }
        public bool? SMSAlert { get; set; }
        public ICollection<UserBranch>? UserBranches { get; set; }
        public ICollection<UserLocation>? UserLocations { get; set; }
        public ICollection<UserPrivilige>? UserPriviliges { get; set; }

        [NotMapped]
        public bool[]? UserPriviligesArray { get; set; }

        public List<FranchiseVM>? FranchiseList { get; set; }

        public string? DefaultCashInHandCode { get; set; }

        public bool TicketApproval { get; set; }
        public bool CreateTicket { get; set; }

        public int? TechnicianId { get; set; }

        [ForeignKey("TechnicianId")]
        public BasicMaintenance? Technician { get; set; }
        public int? MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }

        #region Security Fields
        public int ExpiryDays { get; set; }
        public int EditDays { get; set; }
        public int SessionExpireTime { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }
        public string? IP { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsOnline { get; set; }
        public string? AllowedSaleType { get; set; } //ALL, PS, SS

        /// <summary>User Security Center: a new sign-in on another device ends the old one. On for everyone by default.</summary>
        public bool SingleSession { get; set; } = true;

        /// <summary>User Security Center: only devices an admin approved (by code) may sign in. Off until an admin turns it on.</summary>
        public bool DeviceLock { get; set; }
        #endregion

        [NotMapped]
        public string? Token { get; set; }

        //Security Related Attributes
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
