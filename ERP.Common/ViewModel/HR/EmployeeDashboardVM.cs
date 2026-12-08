namespace ERP.Common
{
    // =====================================================================
    // HR Employee Dashboard (CNIC Compliance, Blood Group, People Operations,
    // Record Completeness)
    //
    // Two endpoints drive the whole screen, exactly like Workforce Demographics:
    //   1. GetEmployeeDashboard          -> every card (label + count + %)
    //   2. GetEmployeeDashboardEmployees -> the employee grid behind one slice
    //
    // The card / slice / employee shapes are the SAME ones the demographics screen
    // uses, so the front end has one contract to render everywhere:
    // params[card.FilterName] = slice.Key, then call the grid endpoint.
    // =====================================================================

    /// <summary>Payload of the whole dashboard - one call, every card.</summary>
    public class EmployeeDashboardVM
    {
        /// <summary>Headcount every card is measured against (everyone who has not left).</summary>
        public int TotalStaff { get; set; }

        public List<DemographicCardVM> Cards { get; set; } = new List<DemographicCardVM>();
    }

    /// <summary>
    /// Filters for both dashboard endpoints - everything WorkforceFilterParameters
    /// carries, plus the bucket a card slice drills down through. Every filter follows
    /// the system convention: "ALL" (or blank / "null") means it is not applied.
    /// </summary>
    public class EmployeeDashboardFilterParameters : WorkforceFilterParameters
    {
        /// <summary>
        /// Bucket key taken from a slice - CNIC-EXPIRED / CNIC-EXP30 / BIRTHDAY30 /
        /// MISSING-BLOODGROUP and so on (see <see cref="EmployeeDashboardBucket"/>), or "ALL".
        /// </summary>
        public string? Bucket { get; set; } = Constants.ALLDATA;
    }
}
