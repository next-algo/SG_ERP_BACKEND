namespace ERP.Common
{
    // =====================================================================
    // EmployeeForm View Models
    // All section / list VMs live in this single file (one class per section)
    // and are reused inside the EmployeeForm table as JSON columns,
    // exactly the same way the JobApplication sections are stored.
    // =====================================================================

    /// <summary>
    /// Main EmployeeForm VM. PersonalInfo is flattened into the header fields
    /// (same as JobApplication's jobInfo header), every other section is a VM.
    /// </summary>
    public class MasterEmployeeVM
    {
        // ---------- Header Fields (personalInfo) ----------
        public int Id { get; set; }
        public int EmpNo { get; set; }
        public DateTime? TransactionDate { get; set; }

        public int? Duration { get; set; }
        public string? PostApplied { get; set; }
        public DateTime? ApplyDate { get; set; }
        public DateTime? JoinDate { get; set; }

        public string? DesignationCode { get; set; }
        public string? DesignationName { get; set; }

        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }

        // HR work location (BasicMaintenance Type "LOC").
        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public int? ReportTo { get; set; }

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

        // Date the employee separated (resigned / terminated / retired). Null while active.
        public DateTime? SeparationDate { get; set; }

        // Medical account head (Head-Office) — master-level, not per-branch. Name resolved for display.
        public string? MedicalCode { get; set; }
        public string? MedicalCodeName { get; set; }

        // Per-employee overtime eligibility (the policy only supplies the overtime rules).
        public bool OvertimeAllowed { get; set; }

        // Separate change log stream for ApplicationStatus
        public List<ChangeLogVM>? StatusChangeLogs { get; set; } = new List<ChangeLogVM>();

        // ---------- Single VM Sections ----------
        public EmployeeConveyanceVM? Conveyance { get; set; }
        public EmployeeLastEmpVM? LastEmployment { get; set; }
        public EmployeeSkillsVM? Skills { get; set; }
        public EmployeeFamilyVM? Family { get; set; }
        public EmployeeFinalInfoVM? FinalInfo { get; set; }
        public EmployeeDeclarationVM? Declaration { get; set; }
        public EmployeeOfficeUseVM? OfficeUse { get; set; }

        // ---------- List VM Sections ----------
        public List<EmployeeEducationVM>? Education { get; set; } = new List<EmployeeEducationVM>();
        public List<EmployeePrevEmploymentVM>? PrevEmployment { get; set; } = new List<EmployeePrevEmploymentVM>();
        public List<EmployeeChildVM>? Children { get; set; } = new List<EmployeeChildVM>();
        public List<EmployeeSiblingVM>? Siblings { get; set; } = new List<EmployeeSiblingVM>();
        public List<EmployeeReferenceVM>? References { get; set; } = new List<EmployeeReferenceVM>();

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
        public List<EmployeeVM>? Employees { get; set; }

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }

    /// <summary>conveyance section</summary>
    public class EmployeeConveyanceVM
    {
        public string? OwnVehicle { get; set; }
        public string? HasLicense { get; set; }
        public string? LicenseNo { get; set; }
    }

    /// <summary>education[] row</summary>
    public class EmployeeEducationVM
    {
        public string? Degree { get; set; }
        public string? Institution { get; set; }
        public string? Board { get; set; }
        public string? PassingYear { get; set; }
        public string? Grade { get; set; }
        public string? Percentage { get; set; }
    }

    /// <summary>prevEmployment[] row</summary>
    public class EmployeePrevEmploymentVM
    {
        public string? Company { get; set; }
        public string? Designation { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Salary { get; set; }
        public string? Reason { get; set; }
    }

    /// <summary>lastEmp section</summary>
    public class EmployeeLastEmpVM
    {
        public string? Grade { get; set; }
        public string? Org { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Salary { get; set; }
        public string? Designation { get; set; }
        public string? Duties { get; set; }
        public string? LeaveReason { get; set; }
        public string? EmpName { get; set; }
        public string? EmpContact { get; set; }
        public string? Objection { get; set; }
    }

    /// <summary>skills section</summary>
    public class EmployeeSkillsVM
    {
        public string? HasRelative { get; set; }
        public string? RelativeInfo { get; set; }
        public string? Arrested { get; set; }
        public string? KnowsComputer { get; set; }
        public string? CompDetails { get; set; }
        public int? TypingEn { get; set; }
        public int? TypingUr { get; set; }
        public string? OtherSkills { get; set; }
    }

    /// <summary>family section</summary>
    public class EmployeeFamilyVM
    {
        public string? FatherName { get; set; }
        public int? FatherAge { get; set; }
        public string? MotherName { get; set; }
        public string? MotherAge { get; set; }
        public string? FatherOcc { get; set; }
        public string? FatherEmp { get; set; }
        public string? MotherOcc { get; set; }
        public string? MotherEmp { get; set; }
        public string? SpouseName { get; set; }
        public int? SpouseAge { get; set; }
        public string? SpouseOcc { get; set; }
        public string? SpouseEmp { get; set; }
        public string? OtherIncome { get; set; }
    }

    /// <summary>children[] row</summary>
    public class EmployeeChildVM
    {
        public string? Name { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Occupation { get; set; }
        public string? Class { get; set; }

    }

    /// <summary>siblings[] row</summary>
    public class EmployeeSiblingVM
    {
        public string? Name { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? Occupation { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Company { get; set; }
        public int? Income { get; set; }
    }

    /// <summary>finalInfo section</summary>
    public class EmployeeFinalInfoVM
    {
        public string? WhyJoin { get; set; }
        public decimal? ExpSalary { get; set; }
        public string? Illness { get; set; }
        public string? Medicines { get; set; }
        public string? Smokes { get; set; }
        public string? NoticeDays { get; set; }
        public string? PrevInterview { get; set; }
    }

    /// <summary>references[] row</summary>
    public class EmployeeReferenceVM
    {
        public string? Name { get; set; }
        public string? Company { get; set; }
        public string? Designation { get; set; }
        public string? Address { get; set; }
        public string? Contact { get; set; }
        public string? Relationship { get; set; }
    }

    /// <summary>declaration section</summary>
    public class EmployeeDeclarationVM
    {
        public bool Agreed { get; set; }
        public bool PolicyRead { get; set; }
        public DateTime? SignDate { get; set; }
    }

    /// <summary>officeUse section</summary>
    public class EmployeeOfficeUseVM
    {
        public DateTime? CallForInterviewOn { get; set; }
        public DateTime? FinalSelectionOn { get; set; }
        public int? Age { get; set; }
        public string? CareerGap { get; set; }
        public string? LastPresentOrg { get; set; }
        public string? PresentLocation { get; set; }
        public string? TotalExperience { get; set; }
        public string? LastPostHeld { get; set; }
        public string? LastDrawnSalary { get; set; }
        public string? ResidentCity { get; set; }
        public string? Strengths { get; set; }
        public string? Weaknesses { get; set; }
        public string? Remarks { get; set; }
        public string? PostScaleOffered { get; set; }
        public string? ReferredByName { get; set; }
        public string? ReferredByDesignation { get; set; }
        public string? ReferredByContact { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? InterviewTime { get; set; }
        public DateTime? FinalSelectionTime { get; set; }
        public string? FinalSalary { get; set; }
        public string? ReportingManager { get; set; }
        public string? Comments { get; set; }
    }
}
