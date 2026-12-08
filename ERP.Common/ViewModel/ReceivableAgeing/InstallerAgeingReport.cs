namespace ERP.Common
{

    public class InstallerAgeingReport
    {
        public string InstallerCode { get; set; } = string.Empty;

        public string? InstallerName { get; set; }

        public string? BranchName { get; set; }

        public string? TransactionNumber { get; set; }

        public DateTime CreationDate { get; set; }
        public DateTime ForwardOn { get; set; }
        public DateTime ToDate { get; set; }

        public double Amount { get; set; }

        public int? Quantity { get; set; }

        public bool IsCompleted { get; set; }

        public double TotalDays
        {
            get
            {
                return (ForwardOn.Date - ToDate.Date).TotalDays;
            }
        }
    }
}
