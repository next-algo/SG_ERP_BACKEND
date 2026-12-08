namespace ERP.Common
{
    public class ChangeLogVM
    {
        public DateTime DateTime { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public List<ChangeLogDetailVM> Details { get; set; } = new List<ChangeLogDetailVM>();
    }
}
