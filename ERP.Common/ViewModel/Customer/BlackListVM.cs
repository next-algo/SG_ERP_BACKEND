namespace ERP.Common
{
    public class BlackListVM
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? MobileNumber { get; set; }
        public int? Status { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();    }
}
