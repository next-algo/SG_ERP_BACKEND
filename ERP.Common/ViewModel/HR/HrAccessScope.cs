namespace ERP.Common
{
    /// <summary>
    /// What one user may see in HR (attendance reports, employee pickers, punch logs): their
    /// Location Access, and inside each location the departments they were given (STM-1390).
    /// Built server-side from UserLocations; never taken from the request. A null scope means
    /// Super Admin (no limit). An empty scope means nothing: nothing is visible until an admin
    /// gives the access.
    /// </summary>
    public class HrAccessScope
    {
        public const string ALL_DEPARTMENTS = "ALL";

        /// <summary>Location codes where every department is allowed.</summary>
        public List<string> FullLocationCodes { get; set; } = new();

        /// <summary>"LocationCode|DepartmentCode" pairs, for locations limited to some departments.</summary>
        public List<string> LocationDepartmentKeys { get; set; } = new();

        /// <summary>
        /// The user's own HR employee (User.MasterEmployeeId). Their own attendance stays visible
        /// (dashboard My Attendance, ESS) even when Location / Department Access leaves them out.
        /// </summary>
        public int? SelfMasterEmployeeId { get; set; }

        public static string Key(string? locationCode, string? departmentCode) => locationCode + "|" + departmentCode;

        /// <summary>
        /// Cleans a ticked location's department list: blank = nothing chosen (null),
        /// "ALL" anywhere = every department, otherwise the distinct codes sorted, comma separated.
        /// </summary>
        public static string? NormalizeDepartmentCodes(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var _codes = value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            if (_codes.Count == 0)
                return null;

            if (_codes.Any(x => string.Equals(x, ALL_DEPARTMENTS, StringComparison.OrdinalIgnoreCase)))
                return ALL_DEPARTMENTS;

            return string.Join(",", _codes);
        }
    }

    /// <summary>A department with still-employed staff at one location — a choice in Location Access → Departments.</summary>
    public class LocationDepartmentVM
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public int EmployeeCount { get; set; }
    }
}
