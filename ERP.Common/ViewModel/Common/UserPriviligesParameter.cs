namespace ERP.Common
{
    public class UserPriviligesParameter
    {
        public string? WebCode { get; set; }
        public List<UserPriviligesObject> Object { get; set; }
        public string? ModifiedBy { get; set; } = string.Empty;
    }
}
