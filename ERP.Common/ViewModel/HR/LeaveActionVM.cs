namespace ERP.Common
{
    /// <summary>
    /// Body of the leave Approve / Reject / Cancel actions (Leave Approvals inbox).
    /// </summary>
    public class LeaveActionVM
    {
        public int Id { get; set; }

        // BulkApprove / BulkReject: the requests to action in one go (Id is ignored).
        // Bulk approve takes every pending day of each request — no day-wise choice.
        public List<int>? Ids { get; set; }

        // Approve: the days (of the request's Pending days) to APPROVE. Every other
        // pending day of the request is auto-rejected — that's the partial approval.
        public List<DateTime>? ApprovedDates { get; set; }

        // Approve: optional note. Reject: the mandatory rejection reason.
        public string? Remarks { get; set; }

        // Approve, HR only: pay days beyond the monthly paid-leave limit (balance permitting).
        // Ignored for line managers — they always follow the limit.
        public bool PayBeyondMonthlyLimit { get; set; }

        public string? UserName { get; set; }
    }
}
