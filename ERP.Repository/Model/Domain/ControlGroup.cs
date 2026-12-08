using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    /// <summary>
    /// A level above Control Code (STM-1431): several control codes shown together under one name in
    /// the Control Group ledgers. Only a grouping - no account, ledger or control code is changed.
    /// A control code belongs to at most one group (Controls.ControlGroupCode).
    /// </summary>
    public class ControlGroup : BaseEntity
    {
        [Key]
        [StringLength(4)]
        public required string Code { get; set; }

        [StringLength(40)]
        public required string Name { get; set; }
    }
}
