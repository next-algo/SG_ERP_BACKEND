namespace ERP.Common
{
    public class UserVM
    {
        public string? Id { get; set; }
        public string? UserCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserImage { get; set; }

        public string? Email { get; set; }
        public bool IsEmailConfirm { get; set; }

        public string? UserName { get; set; }
        public string? Password { get; set; }
        public int? MasterEmployeeId { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsPhoneNumberConfirm { get; set; }

        public string? RoleId { get; set; }
        public string? RoleName { get; set; }

        public string? MenuType { get; set; }
        public bool? SMSAlert { get; set; }

        public List<UserPriviligiesVM>? Priviligies { get; set; }
        public List<BranchVM>? Branches { get; set; }
        public List<ViewModel.BasicMaintenance.LocationVM>? Locations { get; set; }

        public string? DefaultCashInHandCode { get; set; }
        public bool TicketApproval { get; set; }
        public bool CreateTicket { get; set; }

        public int? TechnicianId { get; set; }


        public int EditDays { get; set; }
        public int SessionExpireTime { get; set; }
        public string? TimeFrom { get; set; }
        public string? TimeTo { get; set; }
        public string? IP { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsOnline { get; set; }
        public string? AllowedSaleType { get; set; } //ALL, PS, SS

        public string? Token { get; set; }

        public int Status { get; set; }
        public string? ModifyBy { get; set; }
        public bool? TwoFactorEnabled { get; set; }
        public DateTime? JoinDate { get; set; }
        public DateTime? Dob { get; set; }

        public List<FranchiseVM>? FranchiseList { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
    }
}
