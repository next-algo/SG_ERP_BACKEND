namespace ERP.Common
{
    public class UserSessionVM
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public bool IsChangeLogAllow { get; set; }
        public string CUser()
        {
            return UserName + ", " + UserId;
        }

    }
}
