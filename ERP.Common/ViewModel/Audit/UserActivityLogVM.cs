namespace ERP.Common
{
    public class UserActivityLogVM
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; set; }
        public string? BranchCode { get; set; }

        private string? branchName;
        public string? BranchName
        {
            get => branchName?.Trim();
            set => branchName = value;
        }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }
        public string? TransactionYear { get; set; }
        public string? Username { get; set; }
        public string? Description { get; set; }
        public int? Priority { get; set; }

        public string? OldValue
        {
            get
            {
                if (ChangeLogs?.Where(x => x.VariableName == "Total").Count() > 0)
                {
                    return ChangeLogs?.FirstOrDefault(x => x.VariableName == "Total").OldValue;
                }

                return "";
            }
        }

        public string? NewValue
        {
            get
            {
                if (ChangeLogs?.Where(x => x.VariableName == "Total").Count() > 0)
                {
                    return ChangeLogs?.FirstOrDefault(x => x.VariableName == "Total").NewValue;
                }

                return "";
            }
        }
        public List<ChangeLogDetailVM>? ChangeLogs { get; set; } = new List<ChangeLogDetailVM>();
    }
}
