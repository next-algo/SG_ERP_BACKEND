namespace ERP.Common
{
    // =====================================================================
    // HR Workforce Demographics Dashboard
    //
    // Two endpoints drive the whole screen:
    //   1. GetWorkforceDemographics -> every card (name + count + %)
    //   2. GetWorkforceEmployees    -> the employee grid behind one slice
    //
    // Both take the SAME WorkforceFilterParameters. Every slice tells the UI
    // which query-string parameter to set (FilterName) and what to set it to
    // (Key), so clicking a slice is just: params[card.FilterName] = slice.Key
    // then call GetWorkforceEmployees. Filters stack, so a user can drill from
    // Religion into Department without any extra endpoint.
    // =====================================================================

    /// <summary>One clickable row / arc of a card (e.g. "Islam - 76 - 71.7%").</summary>
    public class DemographicSliceVM
    {
        /// <summary>
        /// Value to send back on the card's <see cref="DemographicCardVM.FilterName"/> parameter.
        /// Empty on the "Not Set" slice - those rows have no code to filter on, so the slice is
        /// shown but is not drillable.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>Ready-to-render label ("Islam", "25-34", "Marketing").</summary>
        public string Label { get; set; } = string.Empty;

        public int Count { get; set; }

        /// <summary>Share of the card's <see cref="DemographicCardVM.Total"/>, 1 decimal place.</summary>
        public decimal Percentage { get; set; }
    }

    /// <summary>One box of the dashboard (Religion, Gender, Tenure, ...).</summary>
    public class DemographicCardVM
    {
        /// <summary>Card heading ("Religion", "By Department").</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Query-string parameter this card drills down through ("religion", "ageBand", ...).</summary>
        public string FilterName { get; set; } = string.Empty;

        /// <summary>Top-right caption ("106 staff", "Avg 41 yrs", "Top 7", "14 total").</summary>
        public string? Caption { get; set; }

        /// <summary>Denominator the percentages are calculated against.</summary>
        public int Total { get; set; }

        public List<DemographicSliceVM> Slices { get; set; } = new List<DemographicSliceVM>();
    }

    /// <summary>Payload of the whole dashboard - one call, every card.</summary>
    public class WorkforceDemographicsVM
    {
        /// <summary>Current headcount (everyone who has not left).</summary>
        public int TotalStaff { get; set; }

        /// <summary>Employees who left (Resigned / Terminated / Retired).</summary>
        public int TotalExits { get; set; }

        public decimal AverageAge { get; set; }
        public decimal AverageTenureYears { get; set; }

        public List<DemographicCardVM> Cards { get; set; } = new List<DemographicCardVM>();
    }

    /// <summary>
    /// One row of the drill-down grid. Gender / Religion / MaritalStatus / Status come back
    /// as the same labels the cards use ("Male", "Islam", "Married", "Permanent") so the grid
    /// can print them straight out; an unrecognised code is passed through as stored.
    /// </summary>
    public class WorkforceEmployeeVM
    {
        public int EmpNo { get; set; }
        public string? Name { get; set; }
        public string? Cnic { get; set; }
        public DateTime? CnicExpiry { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? JoinDate { get; set; }
        public string? Gender { get; set; }
        public string? Religion { get; set; }
        public string? MaritalStatus { get; set; }
        public string? BloodGroup { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? BranchCode { get; set; }
        public string? MobileNumber { get; set; }
        public int? ProbationMonths { get; set; }

        /// <summary>ApplicationStatus - the employment type / exit reason code.</summary>
        public string? Status { get; set; }

        /// <summary>Attendance-exempt: the policy in force (assigned + active, else the default) has AttendanceRequired off.</summary>
        public bool IsExempt { get; set; }
    }

    /// <summary>
    /// Filters shared by both workforce endpoints. Every one of them follows the system
    /// convention - "ALL" (or blank / "null") means the filter is not applied - so the
    /// dashboard call and the drill-down call use one identical query object.
    /// </summary>
    public class WorkforceFilterParameters : QueryParameters
    {
        /// <summary>Religion code - I / C / H / S / O, or "ALL".</summary>
        public string? Religion { get; set; } = Constants.ALLDATA;

        /// <summary>Gender code - M / F, or "ALL".</summary>
        public string? Gender { get; set; } = Constants.ALLDATA;

        /// <summary>Marital status code - S / M / D, or "ALL".</summary>
        public string? MaritalStatus { get; set; } = Constants.ALLDATA;

        /// <summary>Blood group as stored ("AB+"), or "ALL". Send "+" url-encoded as %2B.</summary>
        public string? BloodGroup { get; set; } = Constants.ALLDATA;

        /// <summary>Department code, or "ALL". Multi-select = comma-joined codes (this is how the "Others" slice drills down).</summary>
        public string? DepartmentCode { get; set; } = Constants.ALLDATA;

        /// <summary>Designation code, or "ALL". Multi-select = comma-joined codes.</summary>
        public string? DesignationCode { get; set; } = Constants.ALLDATA;

        /// <summary>Age bucket key - U25 / 25-34 / 35-44 / 45-54 / 55P, or "ALL".</summary>
        public string? AgeBand { get; set; } = Constants.ALLDATA;

        /// <summary>Tenure bucket key - LT1 / 1-3 / 3-5 / 5-10 / 10P, or "ALL".</summary>
        public string? TenureBand { get; set; } = Constants.ALLDATA;

        /// <summary>ApplicationStatus code - employment type (PR, PB, CT, ...), exit reason (RS, TM, RT), or "ALL".</summary>
        public string? Status { get; set; } = Constants.ALLDATA;

        /// <summary>
        /// true = also return resigned / terminated / retired rows. The HR Dashboard sends it: it
        /// loads everyone once and applies its own Employment Status filter (and needs the exits
        /// for attrition). Off by default so the drill-down grids keep leavers out.
        /// </summary>
        public bool IncludeExits { get; set; }
    }
}
