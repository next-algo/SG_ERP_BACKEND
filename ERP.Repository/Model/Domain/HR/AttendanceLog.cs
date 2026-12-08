using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// One biometric device punch (one row per punch in the device payload).
    /// The incoming device JSON is a header (MachineId) + a list of punches;
    /// each punch is flattened into a single AttendanceLog row that also
    /// carries the MachineId it was polled from.
    /// </summary>
    public class AttendanceLog : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        // ---------- Header (from the device payload) ----------
        public string? MachineId { get; set; }
        [ForeignKey("MachineId")]
        public Machine? Machine { get; set; }
        public DateTime? Timestamp { get; set; } // on Which Time ClockIn and ClockOut

        // FK to MasterEmployees.Id. The device payload sends the employee's EmpNo (via the
        // VM's UserId field); AttendanceRecordRepo.Insert translates that EmpNo -> Id at
        // ingest before this FK is persisted, so a stored value here is always a real Id.
        public int? MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }

        // Populated ONLY when the device sent an employee reference that does not exist
        // in MasterEmployees: the unmatched id is preserved here (MasterEmployeeId is
        // nulled) so HR can see the punch arrived but was not processed further.
        // Null on every matched punch.
        public int? DeviceEmployeeId { get; set; }
        public int? AttendanceState { get; set; } // ClockIn = 0 , ClockOut = 1
        public int VerifyMode { get; set; } // IsFingerPrint, FaceClockIn or FaceClockOut
        public string? Source { get; set; } // Poll (is From Quque), Direct  
        public string? Type { get; set; } // Is Form Machine or Software
    }
}
