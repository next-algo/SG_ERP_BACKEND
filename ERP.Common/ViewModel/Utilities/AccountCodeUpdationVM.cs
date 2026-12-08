namespace ERP.Common.ViewModel
{
    /// <summary>
    /// One row of the account picker. Kept light - the chart of accounts runs into tens of
    /// thousands of rows, so balances are fetched only for the account the user actually picks.
    /// </summary>
    public class AccountCodeOptionVM
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountDescription { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
    }

    /// <summary>
    /// The account card shown once a code is picked: what it is, what it holds, and whether it
    /// may be moved at all.
    /// </summary>
    public class AccountCodeDetailVM
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountDescription { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        /// <summary>Debit minus credit for the chosen branch and period - not the all-time balance.</summary>
        public double Balance { get; set; }

        /// <summary>Entries in the chosen branch and period, as account or reference code.</summary>
        public int LedgerEntries { get; set; }

        /// <summary>Set when this account may not be moved at all. Empty means it may.</summary>
        public string? BlockedReason { get; set; }
    }

    /// <summary>
    /// What the user asked to move. Null branch/year means "everything".
    /// </summary>
    public class AccountCodeUpdationQueryVM
    {
        public string OldAccountCode { get; set; } = string.Empty;
        public string NewAccountCode { get; set; } = string.Empty;
        public string? BranchCode { get; set; }
        public string? FinancialYear { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        /// <summary>Set by the user after reading the warnings the preview returned.</summary>
        public bool WarningsAcknowledged { get; set; }
    }

    public class CountByKeyVM
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public int Rows { get; set; }
    }

    public class LedgerEntryPreviewVM
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public string? BranchCode { get; set; }

        /// <summary>Which column matched - "ACCOUNT", "REFERENCE" or "BOTH".</summary>
        public string MatchedOn { get; set; } = string.Empty;
    }

    /// <summary>
    /// Everything the review step shows. Nothing is written until the user comes back with Execute.
    /// </summary>
    public class AccountCodeUpdationPreviewVM
    {
        public AccountCodeDetailVM? OldAccount { get; set; }
        public AccountCodeDetailVM? NewAccount { get; set; }

        public int AccountCodeRows { get; set; }
        public int ReferenceCodeRows { get; set; }
        public int TotalRows => AccountCodeRows + ReferenceCodeRows;

        public double OldBalanceAfter { get; set; }
        public double NewBalanceAfter { get; set; }

        public List<CountByKeyVM> BranchWise { get; set; } = new();
        public List<CountByKeyVM> YearWise { get; set; } = new();
        public List<CountByKeyVM> TypeWise { get; set; } = new();

        public DateTime? FirstEntryDate { get; set; }
        public DateTime? LastEntryDate { get; set; }

        public int OpeningEntryRows { get; set; }
        public double OpeningEntryAmount { get; set; }

        public List<LedgerEntryPreviewVM> SampleEntries { get; set; } = new();

        /// <summary>Hard stops. Any entry here means Execute will refuse.</summary>
        public List<string> Blocks { get; set; } = new();

        /// <summary>Things the user must read and accept before Execute is allowed.</summary>
        public List<string> Warnings { get; set; } = new();

        public bool CanProceed => Blocks.Count == 0 && TotalRows > 0;
    }

    public class AccountCodeUpdationResultVM
    {
        public int RunId { get; set; }
        public int RowsMoved { get; set; }
        public double OldBalanceAfter { get; set; }
        public double NewBalanceAfter { get; set; }
    }

    /// <summary>
    /// A past run, for the log screen. <see cref="CanUndo"/> is false once any later run has
    /// touched the same ledger rows - reversing then would undo someone else's work too.
    /// </summary>
    public class AccountCodeUpdationLogVM
    {
        public int RunId { get; set; }
        public string? OldAccountCode { get; set; }
        public string? OldAccountDescription { get; set; }
        public string? NewAccountCode { get; set; }
        public string? NewAccountDescription { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? FinancialYear { get; set; }
        public int RowsMoved { get; set; }
        public string? RunBy { get; set; }
        public DateTime RunAt { get; set; }
        public bool IsUndone { get; set; }
        public DateTime? UndoneAt { get; set; }
        public string? UndoneBy { get; set; }
        public bool CanUndo { get; set; }
    }
}
