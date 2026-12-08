using ClosedXML.Excel;
using ERP.Common;
using System.Globalization;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// Excel side of the Leave Opening Balance: builds the pre-filled template and reads an
    /// uploaded copy back into entries. Business rules (quota, negative, lock, duplicates…)
    /// are NOT here — the parsed entries go through LeaveLedgerRepo.SaveOpenings (DryRun) so
    /// the grid and the import validate exactly the same way. This class only owns the file
    /// format: which column is which, and whether a cell holds a usable value at all.
    ///
    /// Layout (sheet "Opening Balance"):
    ///   1 title · 2 as-of line · 3 how-to line
    ///   4 HIDDEN key row — "EMPNO", "LT:{LeaveTypeId}" … (how the reader finds the columns,
    ///     so renaming a header or a leave type never breaks an upload)
    ///   5 group header · 6 column headers · 7+ one row per employee
    /// </summary>
    public static class LeaveOpeningExcel
    {
        public const string SHEET = "Opening Balance";
        private const string KEY_EMPNO = "EMPNO";
        private const string KEY_TYPE = "LT:";
        private const int KEY_ROW = 4;
        private const int HEADER_ROW = 6;
        private const int FIRST_DATA_ROW = 7;
        private const int REF_COLS = 5;                 // Emp # · Name · Department · Location · Join Date
        public const long MAX_FILE_BYTES = 5 * 1024 * 1024;

        private static readonly XLColor Primary = XLColor.FromHtml("#274265");
        private static readonly XLColor PrimarySoft = XLColor.FromHtml("#E8EEF6");
        private static readonly XLColor RefFill = XLColor.FromHtml("#F1F5F9");
        private static readonly XLColor RefText = XLColor.FromHtml("#475569");
        private static readonly XLColor LockFill = XLColor.FromHtml("#E2E8F0");
        private static readonly XLColor NoteFill = XLColor.FromHtml("#FFF7E6");
        private static readonly XLColor Border = XLColor.FromHtml("#CBD5E1");

        // ═════════════════════════════ Template ═════════════════════════════

        public static byte[] BuildTemplate(LeaveOpeningGridVM grid, string? generatedBy)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(SHEET);
            var lists = wb.Worksheets.Add("Lists");
            lists.Cell(1, 1).Value = "Yes";
            lists.Cell(2, 1).Value = "No";
            lists.Visibility = XLWorksheetVisibility.VeryHidden;
            var yesNo = lists.Range(1, 1, 2, 1);

            var types = grid.Types;
            var lastCol = REF_COLS + types.Count;
            var cutoff = grid.Cutoff!.Value;

            // ── 1–3: title, as-of line, how-to ──
            var title = ws.Range(1, 1, 1, lastCol).Merge();
            title.FirstCell().Value = "Leave Opening Balance";
            title.Style.Font.SetBold().Font.SetFontSize(16).Font.SetFontColor(XLColor.White)
                 .Fill.SetBackgroundColor(Primary).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            ws.Row(1).Height = 28;

            var asOf = ws.Range(2, 1, 2, lastCol).Merge();
            asOf.FirstCell().Value = $"Balances as of {cutoff:dd MMM yyyy}   ·   HR live from {grid.LiveFrom:dd MMM yyyy}   ·   Leave year {grid.YearLabel}" +
                         $"   ·   Generated {DateTime.Now:dd MMM yyyy h:mm tt}{(string.IsNullOrWhiteSpace(generatedBy) ? "" : " by " + generatedBy)}";
            asOf.Style.Font.SetItalic().Font.SetFontColor(Primary).Fill.SetBackgroundColor(PrimarySoft);

            var how = ws.Range(3, 1, 3, lastCol).Merge();
            how.FirstCell().Value = "Fill the WHITE columns only. Leave a cell EMPTY to skip it (nothing changes). Grey cells are reference / locked. " +
                        "Use whole or half days (12 or 12.5). See the 'How to fill' sheet.";
            how.Style.Font.SetFontColor(XLColor.FromHtml("#92400E")).Fill.SetBackgroundColor(NoteFill)
               .Alignment.SetWrapText(true);
            ws.Row(3).Height = 30;

            // ── 4: hidden key row (how the reader maps columns) ──
            ws.Cell(KEY_ROW, 1).Value = KEY_EMPNO;
            for (int i = 0; i < types.Count; i++)
                ws.Cell(KEY_ROW, REF_COLS + 1 + i).Value = KEY_TYPE + types[i].LeaveTypeId;
            ws.Row(KEY_ROW).Hide();

            // ── 5: group header ──
            var gRef = ws.Range(5, 1, 5, REF_COLS).Merge();
            gRef.FirstCell().Value = "EMPLOYEE  (reference — don't change)";
            gRef.Style.Font.SetBold().Font.SetFontColor(RefText).Fill.SetBackgroundColor(RefFill);
            if (types.Count > 0)
            {
                var gIn = ws.Range(5, REF_COLS + 1, 5, lastCol).Merge();
                gIn.FirstCell().Value = $"OPENING BALANCE ON {cutoff:dd MMM yyyy}  (fill these)";
                gIn.Style.Font.SetBold().Font.SetFontColor(Primary).Fill.SetBackgroundColor(PrimarySoft);
            }
            ws.Range(5, 1, 5, lastCol).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // ── 6: column headers ──
            string[] refHeads = { "Emp #", "Employee Name", "Department", "Location", "Join Date" };
            for (int c = 0; c < REF_COLS; c++) ws.Cell(HEADER_ROW, c + 1).Value = refHeads[c];
            for (int i = 0; i < types.Count; i++)
            {
                var t = types[i];
                ws.Cell(HEADER_ROW, REF_COLS + 1 + i).Value = t.Mode switch
                {
                    LeaveOpeningMode.Left => $"{t.Name}\nDays LEFT",
                    LeaveOpeningMode.Used => $"{t.Name}\nDays USED (of {t.QuotaDays:0.#})",
                    _ => $"{t.Name}\nAlready availed?",
                };
            }
            var head = ws.Range(HEADER_ROW, 1, HEADER_ROW, lastCol);
            head.Style.Font.SetBold().Font.SetFontColor(XLColor.White).Fill.SetBackgroundColor(Primary)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true);
            ws.Row(HEADER_ROW).Height = 34;

            // ── 7+: employees ──
            var r = FIRST_DATA_ROW;
            foreach (var row in grid.Rows)
            {
                ws.Cell(r, 1).Value = row.EmpNo;
                ws.Cell(r, 2).Value = row.EmployeeName ?? "";
                ws.Cell(r, 3).Value = row.DepartmentName ?? "";
                ws.Cell(r, 4).Value = row.LocationName ?? "";
                if (row.JoinDate.HasValue) ws.Cell(r, 5).Value = row.JoinDate.Value;

                for (int i = 0; i < types.Count; i++)
                {
                    var cell = ws.Cell(r, REF_COLS + 1 + i);
                    var data = row.Cells.FirstOrDefault(x => x.LeaveTypeId == types[i].LeaveTypeId);
                    if (data == null) continue;

                    if (data.NotApplicable)
                    {
                        cell.Value = "N/A";
                        cell.Style.Fill.SetBackgroundColor(LockFill).Font.SetFontColor(RefText);
                        continue;
                    }
                    if (data.Value.HasValue)
                    {
                        if (types[i].Mode == LeaveOpeningMode.Availed) cell.Value = data.Value.Value > 0 ? "Yes" : "No";
                        else cell.Value = data.Value.Value;
                    }
                    if (data.Locked)
                    {
                        cell.Style.Fill.SetBackgroundColor(LockFill).Font.SetFontColor(RefText);
                        cell.CreateComment().AddText("Locked — leave is already posted against this balance. Change it with Adjust in the software.");
                    }
                }
                r++;
            }
            var lastRow = Math.Max(r - 1, FIRST_DATA_ROW);

            // Reference columns grey; input columns bordered.
            ws.Range(FIRST_DATA_ROW, 1, lastRow, REF_COLS).Style.Fill.SetBackgroundColor(RefFill).Font.SetFontColor(RefText);
            ws.Range(FIRST_DATA_ROW, 5, lastRow, 5).Style.DateFormat.Format = "dd-MMM-yyyy";
            ws.Range(FIRST_DATA_ROW, 1, lastRow, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            var all = ws.Range(HEADER_ROW, 1, lastRow, lastCol);
            all.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorderColor(Border)
               .Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetOutsideBorderColor(Border);

            // ── Validation per input column ──
            for (int i = 0; i < types.Count; i++)
            {
                var t = types[i];
                var col = REF_COLS + 1 + i;
                var range = ws.Range(FIRST_DATA_ROW, col, lastRow, col);
                range.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                var dv = range.CreateDataValidation();
                dv.IgnoreBlanks = true;
                dv.ShowErrorMessage = true;
                dv.ErrorStyle = XLErrorStyle.Stop;
                dv.ErrorTitle = $"{t.Name} — invalid value";

                if (t.Mode == LeaveOpeningMode.Availed)
                {
                    dv.List(yesNo, true);
                    dv.ErrorMessage = "Pick Yes (already availed) or No — or leave it empty.";
                    dv.InputTitle = t.Name;
                    dv.InputMessage = "Yes = already availed before go-live (can't be applied again).";
                }
                else
                {
                    range.Style.NumberFormat.Format = "0.0#";
                    var min = t.Mode == LeaveOpeningMode.Left && grid.AllowNegative ? -366 : 0;
                    var max = t.Mode == LeaveOpeningMode.Used && !grid.AllowNegative ? t.QuotaDays : 366;
                    dv.Decimal.Between(min.ToString(CultureInfo.InvariantCulture), max.ToString(CultureInfo.InvariantCulture));
                    dv.ErrorMessage = t.Mode == LeaveOpeningMode.Left
                        ? $"Days LEFT on {cutoff:dd MMM yyyy}: a number from {min} to {max} (half days allowed, e.g. 12.5)."
                        : $"Days USED before go-live: a number from 0 to {max:0.#}.";
                    dv.InputTitle = t.Name;
                    dv.InputMessage = t.Mode == LeaveOpeningMode.Left
                        ? $"Days still LEFT on {cutoff:dd MMM yyyy}."
                        : $"Days already USED before go-live (quota {t.QuotaDays:0.#}).";
                }
            }

            // ── Sheet behaviour ──
            ws.Column(1).Width = 9;
            ws.Column(2).Width = 30;
            ws.Column(3).Width = 20;
            ws.Column(4).Width = 18;
            ws.Column(5).Width = 13;
            for (int i = 0; i < types.Count; i++) ws.Column(REF_COLS + 1 + i).Width = 16;
            ws.SheetView.Freeze(HEADER_ROW, 2);
            ws.Range(HEADER_ROW, 1, lastRow, lastCol).SetAutoFilter();
            ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
            ws.PageSetup.FitToPages(1, 0);
            ws.PageSetup.SetRowsToRepeatAtTop(HEADER_ROW, HEADER_ROW);

            AddInstructions(wb, grid);
            ws.SetTabActive();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        private static void AddInstructions(XLWorkbook wb, LeaveOpeningGridVM grid)
        {
            var ws = wb.Worksheets.Add("How to fill");
            var cutoff = grid.Cutoff!.Value;
            var lines = new List<(string Text, bool Head)>
            {
                ("Leave Opening Balance — how to fill", true),
                ($"These are each employee's leave balances from the old records, as of {cutoff:dd MMM yyyy} (the day before HR goes live on {grid.LiveFrom:dd MMM yyyy}).", false),
                ("From go-live onwards every leave is applied in the software — don't include leave taken on or after the go-live date.", false),
                ("", false),
                ("Columns", true),
            };
            foreach (var t in grid.Types)
            {
                lines.Add((t.Mode switch
                {
                    LeaveOpeningMode.Left => $"• {t.Name} — Days LEFT: what the employee still had on {cutoff:dd MMM yyyy}. " +
                                             $"It replaces the {grid.YearLabel} allocation; unused days carry forward next year as usual." +
                                             (t.MaxSensible.HasValue ? $" Above {t.MaxSensible:0.#} is flagged for a second look." : ""),
                    LeaveOpeningMode.Used => $"• {t.Name} — Days USED: days of the {t.QuotaDays:0.#}-day quota already taken before go-live. The rest stays available.",
                    _ => $"• {t.Name} — Already availed?: Yes if taken before go-live (it can then never be applied again), otherwise No.",
                }, false));
            }
            lines.AddRange(new[]
            {
                ("", false),
                ("Rules", true),
                ("• Leave a cell EMPTY to skip it — nothing changes for that leave type.", false),
                ("• Whole or half days only (12 or 12.5).", false),
                (grid.AllowNegative
                    ? "• Negative balances are ALLOWED (leave taken in advance) — they are flagged for review."
                    : "• Negative balances are NOT allowed (Global Settings → Allow Negative Leave Balance is off).", false),
                ("• Grey cells with a note are LOCKED — leave is already posted against them. Change those with Adjust in the software.", false),
                ("• 'N/A' cells don't apply to that employee (e.g. gender-specific leave).", false),
                ("• Don't change the Emp # column, and don't add, remove or reorder columns. Adding / deleting / sorting rows is fine.", false),
                ("• Upload it again any time before leave is used — only the cells you changed are updated, and every change is kept in the history.", false),
                ("", false),
                ("Uploading", true),
                ("HR → Leave Opening Balance → Import Excel. You'll see a preview (new / changed / unchanged / errors) before anything is saved.", false),
            });

            var r = 1;
            foreach (var (text, isHead) in lines)
            {
                var cell = ws.Cell(r, 1);
                cell.Value = text;
                cell.Style.Alignment.SetWrapText(true);
                if (isHead)
                {
                    cell.Style.Font.SetBold().Font.SetFontColor(r == 1 ? XLColor.White : Primary)
                        .Font.SetFontSize(r == 1 ? 14 : 12);
                    if (r == 1) cell.Style.Fill.SetBackgroundColor(Primary);
                }
                r++;
            }
            ws.Column(1).Width = 120;
        }

        // ═════════════════════════════ Read an upload ═════════════════════════════

        /// <summary>
        /// Reads an uploaded template into entries. Empty / "N/A" cells are skipped (they
        /// change nothing). Cells that can't be read at all come back as error rows; their
        /// business validation happens later in SaveOpenings.
        /// Throws (user-facing message) when the file isn't this template.
        /// </summary>
        public static (List<LeaveOpeningEntryVM> Entries, List<LeaveOpeningEntryResultVM> Errors, int RowsRead)
            Read(Stream stream, IList<LeaveOpeningTypeColumnVM> types)
        {
            XLWorkbook wb;
            try { wb = new XLWorkbook(stream); }
            catch { throw new Exception("This file can't be opened as Excel (.xlsx). Download the template again and fill that."); }

            using (wb)
            {
                if (!wb.Worksheets.TryGetWorksheet(SHEET, out var ws))
                    throw new Exception($"Sheet '{SHEET}' not found — this isn't the Leave Opening Balance template. Download it again.");

                // Key row → column map (search the first rows in case someone inserted a line above).
                int keyRow = 0, empCol = 0;
                for (int rr = 1; rr <= 12 && keyRow == 0; rr++)
                    foreach (var c in ws.Row(rr).CellsUsed())
                        if (string.Equals(c.GetString().Trim(), KEY_EMPNO, StringComparison.OrdinalIgnoreCase)) { keyRow = rr; empCol = c.Address.ColumnNumber; break; }
                if (keyRow == 0)
                    throw new Exception("The template's column map is missing (hidden row 4 was deleted or changed). Download the template again.");

                var typeById = types.ToDictionary(t => t.LeaveTypeId);
                var typeCols = new List<(int Col, LeaveOpeningTypeColumnVM? Type, string Key)>();
                foreach (var c in ws.Row(keyRow).CellsUsed())
                {
                    var key = c.GetString().Trim();
                    if (!key.StartsWith(KEY_TYPE, StringComparison.OrdinalIgnoreCase)) continue;
                    var ok = int.TryParse(key.Substring(KEY_TYPE.Length), out var id);
                    typeCols.Add((c.Address.ColumnNumber, ok && typeById.TryGetValue(id, out var t) ? t : null, key));
                }
                if (typeCols.Count == 0)
                    throw new Exception("No leave type columns found in the file. Download the template again.");

                // Header row = the row right under the group header; data starts after the first
                // row whose Emp # cell is a number (robust to an extra title line).
                var entries = new List<LeaveOpeningEntryVM>();
                var errors = new List<LeaveOpeningEntryResultVM>();
                var rowsRead = 0;
                var lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;

                for (int rr = keyRow + 1; rr <= lastRow; rr++)
                {
                    var empCell = ws.Cell(rr, empCol);
                    var empText = empCell.GetFormattedString().Trim();
                    var anyInput = typeCols.Any(tc => !IsBlank(ws.Cell(rr, tc.Col)));

                    if (string.IsNullOrEmpty(empText))
                    {
                        if (anyInput && rr > keyRow + 2)
                            errors.Add(Error(rr, null, null, "Values entered but Emp # is empty."));
                        continue;
                    }

                    if (!TryInt(empCell, out var empNo))
                    {
                        // Header / group-header lines above the data are text — skip quietly.
                        if (rr <= keyRow + 3) continue;
                        errors.Add(Error(rr, null, null, $"Emp # '{empText}' is not a number."));
                        continue;
                    }
                    rowsRead++;

                    foreach (var (col, type, key) in typeCols)
                    {
                        var cell = ws.Cell(rr, col);
                        if (IsBlank(cell)) continue;

                        if (type == null)
                        {
                            errors.Add(Error(rr, empNo, null, $"Column '{ws.Cell(keyRow + 2, col).GetString().Replace("\n", " ")}' is not a leave type that takes an opening balance any more. Download the template again."));
                            continue;
                        }

                        decimal? value = type.Mode == LeaveOpeningMode.Availed ? ReadYesNo(cell) : ReadNumber(cell);
                        if (value == null)
                        {
                            errors.Add(Error(rr, empNo, type, type.Mode == LeaveOpeningMode.Availed
                                ? $"'{cell.GetFormattedString()}' — use Yes or No."
                                : $"'{cell.GetFormattedString()}' is not a number of days."));
                            continue;
                        }

                        entries.Add(new LeaveOpeningEntryVM { EmpNo = empNo, LeaveTypeId = type.LeaveTypeId, Value = value, RowNo = rr });
                    }
                }

                return (entries, errors, rowsRead);
            }
        }

        private static bool IsBlank(IXLCell cell)
        {
            var s = cell.GetFormattedString().Trim();
            return s.Length == 0 || s.Equals("N/A", StringComparison.OrdinalIgnoreCase) || s == "—" || s == "-";
        }

        private static bool TryInt(IXLCell cell, out int value)
        {
            value = 0;
            if (cell.DataType == XLDataType.Number)
            {
                var d = cell.GetDouble();
                if (d != Math.Floor(d)) return false;
                value = (int)d;
                return true;
            }
            return int.TryParse(cell.GetFormattedString().Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static decimal? ReadNumber(IXLCell cell)
        {
            if (cell.DataType == XLDataType.Number) return Math.Round((decimal)cell.GetDouble(), 4);
            var s = cell.GetFormattedString().Trim().Replace(",", "");
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;
        }

        private static decimal? ReadYesNo(IXLCell cell)
        {
            var s = cell.GetFormattedString().Trim().ToUpperInvariant();
            return s switch
            {
                "YES" or "Y" or "1" or "TRUE" => 1m,
                "NO" or "N" or "0" or "FALSE" => 0m,
                _ => null,
            };
        }

        private static LeaveOpeningEntryResultVM Error(int rowNo, int? empNo, LeaveOpeningTypeColumnVM? type, string message)
            => new()
            {
                RowNo = rowNo,
                EmpNo = empNo,
                LeaveTypeId = type?.LeaveTypeId ?? 0,
                LeaveTypeName = type?.Name,
                Result = "Error",
                Errors = new List<string> { message },
            };
    }
}
