namespace ERP.Common
{
    /// <summary>
    /// Body the attendance service (running on the PC/laptop next to a machine) POSTs to
    /// /api/Machine/Heartbeat every ~5 minutes, for the machine it manages.
    ///
    /// The call itself proves the PC/service is alive; <see cref="Connected"/> reports whether
    /// that PC can currently reach the biometric MACHINE. Together they let HR tell a machine
    /// problem (PC up, Connected=false) apart from a PC/service problem (no call arrives at all).
    ///
    /// The server stamps its own UTC time, so a PC clock skew can never affect the status.
    /// Punch-data ingestion stays on its own endpoint, unchanged.
    /// </summary>
    public class MachineHeartbeatVM
    {
        public string? MachineId { get; set; }

        // Is the biometric device currently reachable from the PC? Defaults to true so a minimal
        // ping (just machineId) still marks the machine Online; send false when the PC is up but
        // the device is unplugged/unreachable.
        public bool Connected { get; set; } = true;

        // Optional friendly name of the PC/laptop running the service (shown in the grid).
        public string? LaptopName { get; set; }
    }
}
