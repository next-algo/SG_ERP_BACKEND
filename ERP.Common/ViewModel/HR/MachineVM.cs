namespace ERP.Common
{
    public class MachineVM
    {
        public string? MachineId { get; set; }
        public string? MachineName { get; set; }
        public DateTime? LastSync { get; set; }

        // Heartbeat — two derived statuses so HR can pinpoint the fault (see GetAllMachines):
        //   LaptopStatus  : Online / Offline / Never   — the PC/service running next to the machine.
        //   MachineStatus : Online / Offline / Unknown  — the biometric device itself. "Unknown"
        //                   means the PC is down, so the device's state can't be known.
        public DateTime? LastHeartbeat { get; set; }
        public DateTime? LaptopLastHeartbeat { get; set; }
        public string? LaptopName { get; set; }
        public string? LaptopStatus { get; set; }
        public string? MachineStatus { get; set; }
        public string? Location { get; set; }
        public int? LocationId { get; set; }          // HR work location (BasicMaintenance LOC row)
        public string? LocationCode { get; set; }
        public string? LocationName { get; set; }
        // The only users who see this machine on their dashboard.
        public List<string>? DashboardUserIds { get; set; }

        // ADMS: device factory SN (matches ?SN= on /iclock pushes) and Relay / ADMS.
        public string? SerialNumber { get; set; }
        public string? ConnectionType { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();

        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }

    /// <summary>A user in the machine's "show on dashboard to" picker.</summary>
    public class MachineUserOptionVM
    {
        public string Id { get; set; } = "";
        public string? UserName { get; set; }
        public string? Name { get; set; }
    }
}
