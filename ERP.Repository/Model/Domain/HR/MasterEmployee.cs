using ERP.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Management;

namespace ERP.Repository.Model.Domain.HR
{
    public class MasterEmployee : BaseEntity
    {
        // ---------- Header Fields (personalInfo) ----------
        public int Id { get; set; }
        public int EmpNo { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int? Duration { get; set; }
        public string? PostApplied { get; set; }
        public DateTime? ApplyDate { get; set; }
        public DateTime? JoinDate { get; set; }

        [StringLength(3)]
        public string? DesignationCode { get; set; }

        [ForeignKey("DesignationCode")]
        public Designation? Designation { get; set; }

        [StringLength(3)]
        public string? DepartmentCode { get; set; }

        [ForeignKey("DepartmentCode")]
        public Department? Department { get; set; }
        public int? ReportTo { get; set; }

        [ForeignKey("ReportTo")]
        public MasterEmployee? MasterEmployees { get; set; }

        // HR work location (BasicMaintenance row of Type "LOC"); null => not tagged yet.
        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public BasicMaintenance? Location { get; set; }

        // HR rule-set assigned to this employee; null => the IsDefault HRPolicy applies.
        public int? PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public HRPolicy? Policy { get; set; }

        public string? FullName { get; set; }
        public string? Cnic { get; set; }
        public string? FatherName { get; set; }
        public string? Occupation { get; set; }
        public string? BankName { get; set; }
        public string? BankAccount { get; set; }
        public string? PermAddress { get; set; }
        public string? CurrAddress { get; set; }
        public string? Mobile { get; set; }
        public string? Emergency { get; set; }
        public string? Email { get; set; }
        public DateTime? Dob { get; set; }
        public string? Religion { get; set; }
        public string? Nationality { get; set; }
        public string? BloodGroup { get; set; }
        public int? Dependents { get; set; }
        public int? Kids { get; set; }
        public DateTime? CnicExpiry { get; set; }
        public string? CovidVax { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Accommodation { get; set; }
        public int? IncomePersons { get; set; }

        public string? Attachment { get; set; }
        public List<DocumentVM>? Documents { get; set; }
        public string? ApplicationStatus { get; set; }

        // Date the employee separated (resigned / terminated / retired). Null while still active.
        // Captured on the master form when ApplicationStatus is set to a separated status.
        public DateTime? SeparationDate { get; set; }

        // Medical account head (Head-Office chart-of-accounts code, e.g. 22-08-xxx). Medical is
        // NOT branch-level — Head Office pays it for eligible staff — so it lives on the MASTER,
        // one per employee, not on the per-branch Employee rows. Null when the employee gets no
        // medical. Feeds the ESS "My Medical" ledger.
        [StringLength(9)]
        public string? MedicalCode { get; set; }

        // Overtime eligibility is per EMPLOYEE (one shift/policy holds people who do and don't get
        // overtime). Ticked => time after shift end counts and the employee is on the Overtime
        // Report; the policy only supplies the overtime rules (starts after, daily cap, rates).
        public bool OvertimeAllowed { get; set; }

        // Separate change log stream for ApplicationStatus
        public List<ChangeLog>? StatusChangeLogs { get; set; } = new List<ChangeLog>();

        // ---------- Single VM Sections (stored as JSON) ----------
        public EmployeeConveyanceVM? Conveyance { get; set; }
        public EmployeeLastEmpVM? LastEmployment { get; set; }
        public EmployeeSkillsVM? Skills { get; set; }
        public EmployeeFamilyVM? Family { get; set; }
        public EmployeeFinalInfoVM? FinalInfo { get; set; }
        public EmployeeDeclarationVM? Declaration { get; set; }
        public EmployeeOfficeUseVM? OfficeUse { get; set; }

        // ---------- List VM Sections (stored as JSON) ----------
        public List<EmployeeEducationVM>? Education { get; set; } = new List<EmployeeEducationVM>();
        public List<EmployeePrevEmploymentVM>? PrevEmployment { get; set; } = new List<EmployeePrevEmploymentVM>();
        public List<EmployeeChildVM>? Children { get; set; } = new List<EmployeeChildVM>();
        public List<EmployeeSiblingVM>? Siblings { get; set; } = new List<EmployeeSiblingVM>();
        public List<EmployeeReferenceVM>? References { get; set; } = new List<EmployeeReferenceVM>();

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();

        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}
