namespace ERP.Common
{
    public class UserBasicInfoVM
    {
        public string? Id { get; set; }
        public string? UserCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public bool IsOnline { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsEmailConfirm { get; set; }
        public string? UserName { get; set; }
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        //HR Employee Link - MasterEmployees.Id this login is attached to (null = not linked).
        //EmployeeNo / EmployeeName are read-only labels for the linked employee, so the
        //Master User Privileges "Employee Link" grid can show the current link without a
        //second call per user.
        public int? MasterEmployeeId { get; set; }
        public int? EmployeeNo { get; set; }
        public string? EmployeeName { get; set; }

    }
}
