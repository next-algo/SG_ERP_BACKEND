namespace ERP.Common
{
    public class UserPriviligiesVM
    {
        public string? Code { get; set; }
        public string? UserId { get; set; }
        public string? WebCode { get; set; }
        public bool[]? Permission { get; set; }
        public int Status { get; set; }
    }
}
