namespace ERP.Common
{
    public class AttendanceReportParameters
    {
        public string? EmpNo { get; set; } = string.Empty;
        public string? BranchCode { get; set; } = string.Empty;
        public string? DesignationCode { get; set; } = string.Empty;
        public string? DepartmentCode { get; set; } = string.Empty;
        // Employee's HR work location code — "ALL" / blank = no filter; comma-separated codes supported.
        public string? LocationCode { get; set; } = Constants.ALLDATA;
        public DateTime From { get; set; }
        public DateTime To { get; set; }

        /// <summary>
        /// Comma-separated employment-status codes (MasterEmployee.ApplicationStatus, e.g. "PR,PB,RS")
        /// to INCLUDE. "ALL" / null / empty = no status filter. The report defaults this to every
        /// status except the separated/suspended ones (RS/TM/RT/SP), so people who have left drop
        /// off unless explicitly asked for. Employees with no status recorded are always included.
        /// </summary>
        public string? EmployeeStatuses { get; set; } = string.Empty;

        /// <summary>The caller's Location + Department Access — always overwritten by the controller (null = Super Admin).</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public HrAccessScope? AccessScope { get; set; }
    }
}