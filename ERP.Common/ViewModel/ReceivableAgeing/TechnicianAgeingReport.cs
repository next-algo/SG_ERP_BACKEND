namespace ERP.Common
{

    public class TechnicianAgeingReport
    {
        public string InstallerCode { get; set; } = string.Empty;

        public string? InstallerName { get; set; }

        public string? BranchName { get; set; }

        public string? TransactionNumber { get; set; }

        public DateTime? CreationDate { get; set; }
        public DateTime? ForwardOn { get; set; }
        public DateTime? CompletedOn { get; set; }
        public DateTime? ToDate { get; set; }

        public double Amount { get; set; }

        public int? Quantity { get; set; }

        public bool IsCompleted { get; set; }

        private double GetBusinessHours(DateTime start, DateTime end)
        {
            TimeSpan businessStart = new TimeSpan(10, 0, 0); // 10 AM
            TimeSpan businessEnd = new TimeSpan(20, 0, 0); // 8 PM

            double totalHours = 0;
            DateTime current = start;

            while (current < end)
            {
                // Skip Sundays
                if (current.DayOfWeek == DayOfWeek.Sunday)
                {
                    current = current.Date.AddDays(1);
                    continue;
                }

                DateTime workStart = current.Date.Add(businessStart);
                DateTime workEnd = current.Date.Add(businessEnd);

                if (end < workStart)
                    break;

                DateTime validStart = current > workStart ? current : workStart;
                DateTime validEnd = end < workEnd ? end : workEnd;

                if (validStart < validEnd)
                    totalHours += (validEnd - validStart).TotalHours;

                current = current.Date.AddDays(1);
            }

            return totalHours;
        }

        public double Hours
        {
            //get
            //{
            //    if (Status == CustomerStatus.FORWARD)
            //    {
            //        return (DateTime.UtcNow - CreationDate.Value).TotalHours;
            //    }
            //    else
            //    {
            //        return (StatusDate.Value - CreationDate.Value).TotalHours;
            //    }
            //}

            //set { Hours = value; }

            get
            {
                DateTime start = ForwardOn!.Value;
                DateTime end = CompletedOn ?? ToDate!.Value;

                return Math.Floor(GetBusinessHours(start, end));
            }
            set { Hours = value; }
        }
    }
}
