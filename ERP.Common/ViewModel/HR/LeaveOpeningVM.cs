namespace ERP.Common
{
    // ═══════════════ Leave Opening Balance (HR go-live) ═══════════════
    // One grid: a row per employee, a column per leave type that needs an opening.
    // What a column holds depends on the type (Mode):
    //   "Left"    yearly types (Annual)        — days LEFT on the cut-off date
    //   "Used"    whole-job types (Umrah)      — days already USED before go-live
    //   "Availed" once types (Hajj, Marriage)  — already availed? (1 / 0)
    // Per-request types (Death, Maternity) need no opening — a fresh quota every time.

    public static class LeaveOpeningMode
    {
        public const string Left = "Left";
        public const string Used = "Used";
        public const string Availed = "Availed";
    }

    public static class LeaveOpeningSource
    {
        public const string Import = "Excel import";
        public const string Manual = "Manual entry";
    }

    public class LeaveOpeningGridParameters
    {
        public string? Search { get; set; }
        // "ALL" | "ENTERED" | "NOTENTERED" | "LOCKED"
        public string? Filter { get; set; }
        public string? DepartmentCode { get; set; }
        public int? LocationId { get; set; }
        // Filter by the names the screen shows; NONE_FILTER = not tagged.
        public string? DepartmentName { get; set; }
        public string? LocationName { get; set; }
        public const string NONE_FILTER = "__none__";
        public int Skip { get; set; }
        public int PageCount { get; set; } = 50;
    }

    public class LeaveOpeningTypeColumnVM
    {
        public int LeaveTypeId { get; set; }
        public string? Name { get; set; }
        public string? Mode { get; set; }
        public decimal QuotaDays { get; set; }
        // Left mode: quota + carry-forward cap (null = no cap) — above it is only a warning.
        public decimal? MaxSensible { get; set; }
        public string? GenderRestriction { get; set; }
    }

    public class LeaveOpeningCellVM
    {
        public int LeaveTypeId { get; set; }
        // Left / Used: days. Availed: 1 = availed, 0 = not. null = not entered yet.
        public decimal? Value { get; set; }
        // Leaves / adjustments already posted against this balance — edits go through Adjust.
        public bool Locked { get; set; }
        // "Imported" | "Manual" | "Edited" (manual change after an import) | null
        public string? Source { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        // Gender-restricted type that doesn't apply to this employee.
        public bool NotApplicable { get; set; }
    }

    public class LeaveOpeningRowVM
    {
        public int MasterEmployeeId { get; set; }
        public int EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public string? LocationName { get; set; }
        public DateTime? JoinDate { get; set; }
        public List<LeaveOpeningCellVM> Cells { get; set; } = new();
    }

    public class LeaveOpeningGridVM
    {
        // null => HR Live From not set yet (screen shows a "set it first" state).
        public DateTime? LiveFrom { get; set; }
        public DateTime? Cutoff { get; set; }
        public int? Year { get; set; }
        public string? YearLabel { get; set; }
        public bool AllowNegative { get; set; }

        // Before go-live HR can enter / import / test freely and wipe it all (CanClear);
        // once live, corrections go through Adjust.
        public bool IsLive { get; set; }
        public bool CanClear { get; set; }

        public List<LeaveOpeningTypeColumnVM> Types { get; set; } = new();
        public List<LeaveOpeningRowVM> Rows { get; set; } = new();
        public int TotalCount { get; set; }

        // Chip counts over ALL eligible employees (not just this page).
        public int AllCount { get; set; }
        public int EnteredCount { get; set; }
        public int NotEnteredCount { get; set; }
        public int LockedCount { get; set; }
    }

    /// <summary>One cell to save. Grid sends MasterEmployeeId; Excel import sends EmpNo.</summary>
    public class LeaveOpeningEntryVM
    {
        public int? MasterEmployeeId { get; set; }
        public int? EmpNo { get; set; }
        public int LeaveTypeId { get; set; }
        public decimal? Value { get; set; }
        // Excel row number — echoed back so the preview can point at the line.
        public int? RowNo { get; set; }
    }

    public class LeaveOpeningSaveVM
    {
        public List<LeaveOpeningEntryVM> Entries { get; set; } = new();
        // LeaveOpeningSource.Import | Manual
        public string? Source { get; set; }
        // true = validate + preview only, nothing saved (import step 2).
        public bool DryRun { get; set; }
        public string? UserName { get; set; }
    }

    public class LeaveOpeningEntryResultVM
    {
        public int? RowNo { get; set; }
        public int? MasterEmployeeId { get; set; }
        public int? EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public int LeaveTypeId { get; set; }
        public string? LeaveTypeName { get; set; }
        public decimal? OldValue { get; set; }
        public decimal? NewValue { get; set; }
        // "New" | "Changed" | "Unchanged" | "Error"
        public string? Result { get; set; }
        // Errors block the row; warnings are saved but flagged.
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
    }

    public class LeaveOpeningSaveResultVM
    {
        public bool Saved { get; set; }
        public int NewCount { get; set; }
        public int ChangedCount { get; set; }
        public int UnchangedCount { get; set; }
        public int ErrorCount { get; set; }
        public int WarningCount { get; set; }
        public List<LeaveOpeningEntryResultVM> Rows { get; set; } = new();

        // Excel preview only: employee rows read from the file, and the readable, error-free
        // entries the screen sends back to SaveOpenings when HR confirms the import.
        public int RowsRead { get; set; }
        public List<LeaveOpeningEntryVM>? Entries { get; set; }
    }

    /// <summary>HR correction after the opening is in use: + / − days with a mandatory reason.</summary>
    public class LeaveAdjustVM
    {
        public int MasterEmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public decimal Days { get; set; }
        public string? Reason { get; set; }
        public string? UserName { get; set; }
    }

    /// <summary>One opening / adjustment entry in an employee's history popup.</summary>
    public class LeaveOpeningHistoryVM
    {
        public int Id { get; set; }
        public string? LeaveTypeName { get; set; }
        public string? EntryType { get; set; }
        public decimal Days { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
