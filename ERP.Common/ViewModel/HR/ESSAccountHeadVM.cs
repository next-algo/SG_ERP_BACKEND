using System;

namespace ERP.Common
{
    /// <summary>
    /// One of an employee's ledger account heads, for the ESS "My Advance / My Loan / My Medical"
    /// tabs. Advance and loan are per-branch (from the Employee row's AdvanceCode / LoanCode);
    /// medical is master-level, held at Head Office. The ESS ledger view then pulls this account's
    /// General-Ledger movement (taken / recovered / balance) for the picked head.
    /// </summary>
    public class ESSAccountHeadVM
    {
        /// <summary>"advance" | "loan" | "medical".</summary>
        public string Kind { get; set; } = string.Empty;

        /// <summary>Chart-of-accounts code, e.g. "13-03-011".</summary>
        public string? AccountCode { get; set; }

        /// <summary>Account title as it reads in the chart of accounts.</summary>
        public string? AccountTitle { get; set; }

        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }

        /// <summary>Employee code within that branch (blank for the master-level medical head).</summary>
        public string? EmployeeCode { get; set; }

        /// <summary>Whether the employee is still active in this branch. False = the branch is
        /// inactive for this employee (left / transferred), so the salary tab flags it apart.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Designation in this branch, for the salary slip header.</summary>
        public string? DesignationName { get; set; }

        /// <summary>Department in this branch, for the salary slip header.</summary>
        public string? DepartmentName { get; set; }

        /// <summary>Date of joining in this branch, for the salary slip header.</summary>
        public DateTime? JoiningDate { get; set; }
    }
}
