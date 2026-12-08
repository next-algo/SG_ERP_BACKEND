namespace ERP.Common
{
    public class QueryParameters
    {
        public string FinancialYear { get; set; } = string.Empty;
        public int Skip { get; set; }
        public int PageCount { get; set; }
        public string? Search { get; set; }
        public string? SearchColumn { get; set; }
        public string? SearchMode { get; set; }
        public string? ReportType { get; set; } = string.Empty;
        public int Order { get; set; }
        public string OrderBy { get; set; }
        public string? FilterDescription { get; set; }
        public string? Security { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public QueryParameters()
        {
            this.FilterDescription = "";
        }

        public string? CategoryCode { get; set; }

        public string? CompanyCode { get; set; }
        public string? ControlCode { get; set; }
        public string? BranchCode { get; set; }
        public string? CapacityCode { get; set; }
        public string? TypeCode { get; set; }

        // Attendance Logs report: filter punches by the employee's department / designation.
        // "ALL" / blank = no filter. Comma-separated codes supported (single-select sends one).
        public string? DepartmentCode { get; set; }
        public string? DesignationCode { get; set; }

        // Attendance reports: comma-separated employment-status codes (MasterEmployee.ApplicationStatus)
        // to INCLUDE. "ALL" / blank = no filter. Defaults (client side) to every status except the
        // separated/suspended ones, so employees who have left drop off unless explicitly requested;
        // employees with no status recorded are always included.
        public string? EmployeeStatuses { get; set; }

        // Installment Sale Report customer-wise filters (multi-select = comma-joined codes;
        // "ALL" = no filter). Resolved against the sale's customer via ReferenceCode.
        public string? RegionalManagerCode { get; set; } = Constants.ALLDATA;
        public string? CollectorCode { get; set; } = Constants.ALLDATA;
        public string? VerificationCode { get; set; } = Constants.ALLDATA;

        // HR Attendance Logs: the caller's Location + Department Access — always overwritten by the controller (null = Super Admin).
        [System.Text.Json.Serialization.JsonIgnore]
        public HrAccessScope? AccessScope { get; set; }
    }
}
