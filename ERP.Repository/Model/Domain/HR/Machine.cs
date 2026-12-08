using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository.Model.Domain.HR
{
    public class Machine : BaseEntity
    {
        [Key]
        public string MachineId { get; set; }
        public string? MachineName { get; set; }
        public DateTime? LastSync { get; set; }

        // ── Heartbeat (the PC/laptop that runs the attendance service sits WITH this machine) ──
        // One heartbeat call updates both, so HR can tell WHERE a problem is:
        //   • LaptopLastHeartbeat — last time the PC's service pinged at all (proves the PC/service
        //     is alive). If this goes stale the machine's own state is "Unknown" — the reporter is
        //     down, so we genuinely can't tell if the device is connected.
        //   • LastHeartbeat — last time that PC reported the biometric MACHINE as connected. If the
        //     PC is alive but this is stale, the machine is Offline (device unplugged/unreachable).
        // Both server-stamped (UTC); all statuses derived live in MachineService, never stored.
        // Kept SEPARATE from LastSync (which only moves when punch DATA actually arrives).
        public DateTime? LastHeartbeat { get; set; }
        public DateTime? LaptopLastHeartbeat { get; set; }
        public string? LaptopName { get; set; }
        // Free text: where exactly the machine sits inside the location, e.g. "HR OFFICE WIN 11".
        public string? Location { get; set; }

        // The HR work location this machine belongs to (BasicMaintenance row of Type "LOC", the same
        // list as MasterEmployee.LocationId). Users see the machines of their own locations.
        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public BasicMaintenance? WorkLocation { get; set; }

        // Extra users who also see this machine, outside its location.
        public List<string> DashboardUserIds { get; set; } = new();

        // ── ADMS (device pushes directly to /iclock, no laptop) ──
        // SerialNumber is the device's factory SN; every ADMS request carries it (?SN=...), so it
        // is how an incoming push is matched to this machine. Unique; null for relay machines.
        // ConnectionType: MachineConnectionType.Relay (default) or MachineConnectionType.Adms.
        // For ADMS machines LastHeartbeat is stamped by the device's own polls and
        // LaptopLastHeartbeat stays unused.
        public string? SerialNumber { get; set; }
        public string? ConnectionType { get; set; }
        public List<ChangeLog> ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
