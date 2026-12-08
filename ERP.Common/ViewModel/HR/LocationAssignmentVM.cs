namespace ERP.Common
{
    /// <summary>
    /// One row of the "Assign Employees to Location" grid: a still-employed employee with the
    /// location they are tagged to now and the branches they are active in (for filtering).
    /// </summary>
    public class LocationAssignmentVM
    {
        public int MasterEmployeeId { get; set; }
        public int EmpNo { get; set; }
        public string? FullName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public List<string> BranchCodes { get; set; } = new();
        public List<string> BranchNames { get; set; } = new();
    }

    /// <summary>
    /// Bulk location tag. LocationId null removes the tag from the given employees.
    /// </summary>
    public class LocationAssignVM
    {
        public int? LocationId { get; set; }
        public List<int> MasterEmployeeIds { get; set; } = new();
        public string? UserName { get; set; }
    }
}
