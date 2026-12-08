namespace ERP.Repository
{
    /// <summary>
    /// One run of the A/C Code Updation utility. The utility rewrites AccountCode and ReferenceCode
    /// on the Ledgers table in bulk, so every run records exactly which rows it touched - that is
    /// what makes an undo possible, and it is the only trail there is: the ledger rows themselves
    /// carry no history of the code they used to hold.
    /// </summary>
    public class AccountCodeUpdationLog : BaseEntity
    {
        public int Id { get; set; }

        public string? OldAccountCode { get; set; }
        public string? NewAccountCode { get; set; }

        /// <summary>Null when the run covered every branch.</summary>
        public string? BranchCode { get; set; }

        /// <summary>Null when the run covered every financial year.</summary>
        public string? FinancialYear { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int AccountCodeRows { get; set; }
        public int ReferenceCodeRows { get; set; }

        /// <summary>
        /// Ledger ids whose AccountCode was rewritten, as JSON. Stored per column because one row
        /// can hold the old code in both, and an undo has to put back only what it changed.
        /// </summary>
        public string? AccountCodeLedgerIds { get; set; }

        /// <summary>Ledger ids whose ReferenceCode was rewritten, as JSON.</summary>
        public string? ReferenceCodeLedgerIds { get; set; }

        public bool IsUndone { get; set; }
        public DateTime? UndoneDate { get; set; }
        public string? UndoneBy { get; set; }
    }
}
