namespace ERP.Common.ViewModel.BasicMaintenance
{
    /// <summary>
    /// HR work location an employee is tagged to (Head Office, a branch, a warehouse...).
    /// Stored as a BasicMaintenance row of Type "LOC" — same table and contract as HR Documents.
    /// </summary>
    public class LocationVM
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? UserCount { get; set; }
        public int Status { get; set; }
        public List<string?>? Users { get; set; }
        // Still-employed employees tagged to this location (list screen only; never stored).
        public int EmployeeCount { get; set; }
        // User Location Access only: departments given inside this location — "ALL" or comma-separated codes.
        public string? DepartmentCodes { get; set; }
    }
}
