using ERP.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// Master / configuration table for leave categories (Annual, Umrah, Hajj, Maternity ...).
    /// One row = one leave category with its quota and eligibility rules, per the Leaves
    /// Policy (section 10). HR maintains these rows from a config screen, so quotas and
    /// rules can change without a code deploy.
    ///
    /// The yearly allocation job reads only rows with <see cref="IsYearlyAllocation"/> = true
    /// (recurring types such as Annual). Event/once types (Hajj, Marriage, Maternity, Death)
    /// are NOT allocated yearly: once types and <see cref="IsLifetimeQuota"/> types draw on
    /// QuotaDays + lifetime ledger; the rest get a fresh QuotaDays per request.
    /// </summary>
    public class LeaveType : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string? Name { get; set; }
        public string? Description { get; set; }

        // ---------------- Quota ----------------
        // Total days of this type an employee is entitled to (per year for recurring types,
        // per occurrence for event/once types). Decimal so half-day quotas are possible.
        public decimal QuotaDays { get; set; }

        // true  => the yearly allocation job credits QuotaDays into the LeaveLedger each year.
        // false => event/once type; no yearly credit, balance = QuotaDays - lifetime used.
        public bool IsYearlyAllocation { get; set; } = true;

        // Event types only (ignored for yearly and once-per-employment types):
        // true  => QuotaDays is a TOTAL for the whole employment, usable in parts
        //          (e.g. Umrah 15: take 7 now, the other 8 later).
        // false => a FRESH QuotaDays for every request (e.g. Death 5 / Maternity 60 each time).
        public bool IsLifetimeQuota { get; set; } = false;

        // Fresh quota per request — no lifetime pool, past usage doesn't reduce it.
        [NotMapped]
        public bool IsPerRequestQuota => !IsYearlyAllocation && !OncePerEmployment && !IsLifetimeQuota;

        // Mid-year joiners: true => first-year quota is prorated by remaining months.
        public bool IsProRata { get; set; } = false;

        // ---------------- Pay ----------------
        // Default pay behaviour of this type. Days beyond the available balance are
        // individually marked unpaid on the LeaveDay regardless of this default.
        public bool IsPaid { get; set; } = true;

        // ---------------- Limits ----------------
        // Maximum days of this type in a single month (policy 10.1.3: Annual max 4). null = no cap.
        public int? MaxPerMonth { get; set; }

        // Minimum completed service months before this type can be availed
        // (policy 10.4 Hajj / 10.6 Marriage: 12 months). 0 = no requirement.
        public int MinServiceMonths { get; set; } = 0;

        // Minimum days before FromDate the application must be submitted. 0 = no notice needed.
        public int MinNoticeDays { get; set; } = 0;

        // null = no restriction, otherwise "Male" / "Female" (policy 10.5 Maternity: Female).
        [StringLength(10)]
        public string? GenderRestriction { get; set; }

        // Employees store "M" / "F" while this column says "Male" / "Female" — compare the
        // first letter only, so either spelling matches.
        public bool AllowsGender(string? gender)
            => string.IsNullOrWhiteSpace(GenderRestriction)
            || (!string.IsNullOrWhiteSpace(gender)
                && char.ToUpperInvariant(gender.Trim()[0]) == char.ToUpperInvariant(GenderRestriction.Trim()[0]));

        // Supporting document required (death certificate 10.2, medical 10.5.4, card 10.6.3).
        public bool RequiresAttachment { get; set; } = false;

        // Grantable only once during the entire employment (Hajj 10.4, Marriage 10.6).
        public bool OncePerEmployment { get; set; } = false;

        // ---------------- Carry forward ----------------
        public bool AllowCarryForward { get; set; } = false;

        // Maximum unused days carried into the next year (policy 10.1.5: Annual 10).
        // null => no cap: ALL remaining days carry forward.
        public int? MaxCarryForwardDays { get; set; }

        // ---------------- Status ----------------
        // Inactive types are hidden from the apply screen but keep their history.
        public bool IsActive { get; set; } = true;

        public List<ChangeLog> ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
