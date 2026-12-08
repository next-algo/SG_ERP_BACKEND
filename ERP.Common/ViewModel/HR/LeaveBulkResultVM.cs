namespace ERP.Common
{
    /// <summary>
    /// One row of a BulkApprove / BulkReject answer. Each request is actioned on its own,
    /// so one failure (not pending any more, no rights) does not stop the others.
    /// </summary>
    public class LeaveBulkResultVM
    {
        public int Id { get; set; }

        public bool Success { get; set; }

        // Failure reason (the same message the single Approve / Reject would give).
        public string? Message { get; set; }

        // The actioned request — set on success, used to notify the employee.
        public LeaveVM? Leave { get; set; }
    }
}
