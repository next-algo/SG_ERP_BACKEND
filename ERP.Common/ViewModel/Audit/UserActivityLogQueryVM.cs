namespace ERP.Common
{
    public class UserActivityLogQueryVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Type { get; set; } = Constants.ALLDATA;
        public string Username { get; set; } = Constants.ALLDATA;
        public string Search { get; set; } = Constants.ALLDATA;
        public string Branch { get; set; } = Constants.ALLDATA;
    }
}
