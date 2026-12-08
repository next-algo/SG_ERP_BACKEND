namespace ERP.Repository
{
    public class ChangeLog
    {
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
        public string UpdatedBy { get; set; } = string.Empty;
        public List<ChangeLogDetail> Details { get; set; } = new List<ChangeLogDetail>();
    }
}
