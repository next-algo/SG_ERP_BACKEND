namespace ERP.Common
{
    /// <summary>
    /// Advanced filters of Master Employee Maintenance (the filter popup). Every field is optional;
    /// an empty field means "no filter". Salary = sum of the employee's ACTIVE branch rows
    /// (Employees.Salary + IncentiveAmount), because one person can be paid from several branches.
    /// </summary>
    public class MasterEmployeeFilterVM
    {
        public int? FilterEmpNo { get; set; }
        public string? FilterDepartmentCode { get; set; }
        public string? FilterDesignationCode { get; set; }
        public string? FilterLocationCode { get; set; }
        public DateTime? FilterJoinFrom { get; set; }
        public DateTime? FilterJoinTo { get; set; }
        public string? FilterBloodGroup { get; set; }
        /// <summary>Religion code (I / C / H / S / O); legacy words like MUSLIM also match.</summary>
        public string? FilterReligion { get; set; }
        public double? FilterSalaryFrom { get; set; }
        public double? FilterSalaryTo { get; set; }
        /// <summary>Attendance policy in force: the assigned active one, else the default policy.</summary>
        public int? FilterPolicyId { get; set; }
        /// <summary>true = only employees ticked for overtime, false = only those not ticked.</summary>
        public bool? FilterOvertimeAllowed { get; set; }
    }

    /// <summary>One Excel row of Master Employee Maintenance: the employee's basic fields.</summary>
    public class MasterEmployeeExportVM
    {
        public int EmpNo { get; set; }
        public string? FullName { get; set; }
        public string? FatherName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationName { get; set; }
        public string? ApplicationStatus { get; set; }
        public string? Cnic { get; set; }
        public DateTime? CnicExpiry { get; set; }
        public DateTime? Dob { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Religion { get; set; }
        public string? BloodGroup { get; set; }
        public string? Mobile { get; set; }
        public string? Emergency { get; set; }
        public string? Email { get; set; }
        public DateTime? JoinDate { get; set; }
        public string? BankName { get; set; }
        public string? BankAccount { get; set; }
        /// <summary>Active branch rows as "BranchCode-EmployeeCode", comma separated (the salary codes).</summary>
        public string? SalaryCodes { get; set; }
        public double BasicSalary { get; set; }
        public double Incentive { get; set; }
        public double TotalSalary { get; set; }
        public string? CurrAddress { get; set; }
        public string? PermAddress { get; set; }
        public string? PolicyName { get; set; }
        public bool OvertimeAllowed { get; set; }
    }
}
