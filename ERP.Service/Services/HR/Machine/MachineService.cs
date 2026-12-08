using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public class MachineService(IMapper _mapper, IMachineRepo _machineRepo) : IMachineService
    {
        private readonly IMapper mapper = _mapper;
        private readonly IMachineRepo machineRepo = _machineRepo;
        public async Task<string?> GetNextCode()
        {
            return await machineRepo.GetNextCode();
        }

        public async Task<MachineVM> Insert(MachineVM entity)
        {
            var _Entity = mapper.Map<Machine>(entity);

            _Entity.CreatedBy = entity.UserName;

            return mapper.Map<MachineVM>(await machineRepo.Insert(_Entity));
        }

        public async Task<MachineVM> Update(MachineVM entity)
        {
            var _Entity = mapper.Map<Machine>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return mapper.Map<MachineVM>(await machineRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<MachineVM> List, int TotalCount)> GetAllMachines(QueryParameters queryParameters)
        {
            var (items, totalCount) = await machineRepo.GetAllMachines(queryParameters);
            var _list = mapper.Map<List<MachineVM>>(items);
            ApplyLiveStatus(_list);
            return (_list, totalCount);
        }

        /// <summary>
        /// The machines this user may watch (dashboard tab + Daily Attendance Report panel), with
        /// the same live badges as the HR list. See MachineRepo.GetMachinesForUser for who sees what.
        /// </summary>
        public async Task<List<MachineVM>> GetMyMachines(string userId, string? userRole)
        {
            var _list = mapper.Map<List<MachineVM>>(await machineRepo.GetMachinesForUser(userId, userRole));
            foreach (var _m in _list)
                _m.ChangeLogs = null;   // not needed on the dashboard; keeps the payload small
            ApplyLiveStatus(_list);
            return _list;
        }

        public Task<List<MachineUserOptionVM>> GetUserOptions() => machineRepo.GetUserOptions();

        private static void ApplyLiveStatus(List<MachineVM> _list)
        {
            // Derive both badges live — never stored, so they can never go stale. One "now" for
            // the whole page keeps every row on the same clock.
            var _nowUtc = DateTime.UtcNow;
            foreach (var _m in _list)
            {
                // Stored UTC but read back Kind=Unspecified under legacy Npgsql, so without this
                // the JSON has no 'Z' and the browser renders the time as if local (hours off).
                // Mark Utc so the client converts to the viewer's local time correctly.
                _m.LaptopLastHeartbeat = AsUtc(_m.LaptopLastHeartbeat);
                _m.LastHeartbeat = AsUtc(_m.LastHeartbeat);

                // ADMS devices push straight to the server — no PC in between. The device polls
                // /iclock/getrequest every few seconds, so a short silence already means offline.
                if (_m.ConnectionType == MachineConnectionType.Adms)
                {
                    _m.LaptopStatus = "N/A";
                    _m.MachineStatus = _m.LastHeartbeat == null ? "Never"
                                     : _m.LastHeartbeat.Value >= _nowUtc.AddMinutes(-AdmsOfflineAfterMinutes) ? "Online"
                                     : "Offline";
                    continue;
                }

                var _laptopOnline = IsFresh(_m.LaptopLastHeartbeat, _nowUtc);

                _m.LaptopStatus = _m.LaptopLastHeartbeat == null ? "Never"
                                : _laptopOnline ? "Online" : "Offline";

                // The machine's state can only be trusted while its reporting PC is alive — if the
                // PC is down we genuinely can't tell, hence "Unknown" (not a false "Offline").
                // When the PC IS alive, the machine is Online only if the PC's LATEST ping confirmed
                // the device connected: a connected=true ping stamps LastHeartbeat to the SAME
                // instant as LaptopLastHeartbeat, while a connected=false ping bumps only
                // LaptopLastHeartbeat. So LastHeartbeat >= LaptopLastHeartbeat means "last report
                // said connected" → Online; otherwise Offline IMMEDIATELY (no 11-min lag waiting
                // for LastHeartbeat to age out).
                _m.MachineStatus = !_laptopOnline ? "Unknown"
                                 : (_m.LastHeartbeat.HasValue && _m.LaptopLastHeartbeat.HasValue
                                    && _m.LastHeartbeat.Value >= _m.LaptopLastHeartbeat.Value) ? "Online"
                                 : "Offline";
            }
        }

        public async Task<bool> RecordHeartbeat(string machineId, string? laptopName, bool connected)
        {
            return await machineRepo.RecordHeartbeat(machineId, laptopName, connected);
        }

        public async Task<MachineVM?> GetBySerialNumber(string serialNumber)
        {
            var _machine = await machineRepo.GetBySerialNumber(serialNumber);
            return _machine == null ? null : mapper.Map<MachineVM>(_machine);
        }

        public async Task RecordAdmsHeartbeat(string machineId)
        {
            await machineRepo.RecordAdmsHeartbeat(machineId);
        }

        // A PC pings every ~5 min; allow two missed beats plus a small buffer before it's counted
        // as silent, so one late/dropped ping doesn't flip a badge.
        private const int HeartbeatOfflineAfterMinutes = 11;

        // An ADMS device polls every few seconds and the server stamps at most once a minute
        // (IclockController throttle), so 3 minutes of silence is a real outage, not jitter.
        private const int AdmsOfflineAfterMinutes = 3;

        private static bool IsFresh(DateTime? lastUtc, DateTime nowUtc)
            => lastUtc.HasValue && lastUtc.Value >= nowUtc.AddMinutes(-HeartbeatOfflineAfterMinutes);

        // Tag a stored-UTC value as Kind=Utc so it serializes with a 'Z' and the client renders
        // it in the viewer's local time (legacy Npgsql reads timestamptz back as Unspecified).
        private static DateTime? AsUtc(DateTime? value)
            => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value;
    }
}
