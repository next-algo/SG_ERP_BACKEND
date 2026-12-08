namespace ERP.Common
{
    /// <summary>
    /// Employee self-service leave application (ESS dashboard). The SAME payload also
    /// drives the live preview: DryRun = true runs the full validation + day-expansion
    /// and returns the result WITHOUT saving, so the popup can show "6 days will be
    /// charged: 5 paid + 1 unpaid (Sunday sandwiched)" before the employee commits.
    /// </summary>
    public class LeaveApplyVM
    {
        public int LeaveTypeId { get; set; }

        public DateTime FromDate { get; set; }

        // null => single-day leave.
        public DateTime? ToDate { get; set; }

        // 1.0 = full day, 0.5 = half day. Only meaningful for single-day requests.
        public decimal DayFraction { get; set; } = 1.0m;

        public string? Reason { get; set; }
        public string? AttachmentUrl { get; set; }

        // Over-quota consent (policy 9.7.4 soft block): days beyond the balance are
        // allowed only when the employee has explicitly accepted they will be unpaid.
        public bool AcceptUnpaid { get; set; } = false;

        // true = validate + expand + price, but do NOT save.
        public bool DryRun { get; set; } = false;

        // A head applying for a direct report (employee with no login). null = the caller themselves.
        public int? ForMasterEmployeeId { get; set; }

        public string? UserName { get; set; }
    }

    /// <summary>A direct report the head may apply leave for (ESS "Apply for").</summary>
    public class LeaveTeamMemberVM
    {
        public int MasterEmployeeId { get; set; }
        public int? EmpNo { get; set; }
        public string? Name { get; set; }
        public string? Designation { get; set; }
    }

    /// <summary>One expanded day of the request, as priced by the apply engine.</summary>
    public class LeaveApplyDayVM
    {
        public DateTime Date { get; set; }
        public decimal Fraction { get; set; } = 1.0m;
        public bool IsPaid { get; set; }

        // true => this is an off day / holiday charged because of the sandwich rule.
        public bool IsSandwiched { get; set; }
    }

    /// <summary>
    /// Outcome of Apply (both dry-run and real). Saved = false with
    /// RequiresUnpaidConsent = true means the popup must ask for consent and re-send
    /// with AcceptUnpaid = true.
    /// </summary>
    public class LeaveApplyResultVM
    {
        // Set when the request was actually saved.
        public int? LeaveId { get; set; }
        public bool Saved { get; set; }

        public decimal TotalDays { get; set; }
        public decimal PaidDays { get; set; }
        public decimal UnpaidDays { get; set; }

        public bool RequiresUnpaidConsent { get; set; }

        // Who the request routes to; null => HR pool.
        public string? ApproverName { get; set; }
        public int? ApproverEmployeeId { get; set; }
        public bool RoutedToHr { get; set; }

        // The head applied for their own direct report, so the request was approved at once.
        public bool AutoApproved { get; set; }

        public List<LeaveApplyDayVM> Days { get; set; } = new List<LeaveApplyDayVM>();

        // Human-readable notes for the preview card ("Sunday 20-Jul charged — sandwich
        // rule", "2 days beyond balance will be unpaid", ...).
        public List<string> Notes { get; set; } = new List<string>();
    }
}
