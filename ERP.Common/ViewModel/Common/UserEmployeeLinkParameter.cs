namespace ERP.Common
{
    /// <summary>
    /// Payload of the bulk "Employee Link" screen (Master User Privileges - Employee Link tab):
    /// one entry per user whose HR employee link was changed.
    /// </summary>
    public class UserEmployeeLinkParameter
    {
        public List<UserEmployeeLinkObject>? Object { get; set; } = new();
        public string? ModifiedBy { get; set; } = string.Empty;
    }
}
