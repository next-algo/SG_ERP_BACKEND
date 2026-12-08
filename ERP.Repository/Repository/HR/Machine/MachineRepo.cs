using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    public class MachineRepo(DbContext _dbContext) : IMachineRepo
    {
        private readonly DbContext dbContext = _dbContext;

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Machines
                                        .IgnoreQueryFilters()
                                        .Select(x => x.MachineId)
                                        .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.MACHINE_LENGTH);
        }
        public async Task<Machine?> Insert(Machine entity)
        {
            entity.MachineId = await GetNextCode();
            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;
            entity.SerialNumber = NormalizeSerial(entity.SerialNumber);
            entity.ConnectionType = NormalizeConnectionType(entity.ConnectionType);
            entity.DashboardUserIds = CleanUserIds(entity.DashboardUserIds);
            await EnsureSerialAvailable(entity.SerialNumber, entity.MachineId);

            await dbContext.Machines.AddAsync(entity);

            var _result = await dbContext.SaveChangesAsync();

            return await dbContext.Machines
                                   .Include(x => x.WorkLocation)
                                   .FirstOrDefaultAsync(x => x.MachineId == entity.MachineId);
        }

        public async Task<Machine?> Update(Machine entity)
        {
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await dbContext.Machines.FirstOrDefaultAsync(x => x.MachineId == entity.MachineId);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.MachineName = _ValueComparison.IsUpdatedValue(_existingEntity.MachineName, _existingEntity.MachineName, entity.MachineName, entity.MachineName, "MachineName", ref headerChangeLog, "", "HEADER");
            //_existingEntity.LastSync = _ValueComparison.IsUpdatedValue(_existingEntity.LastSync, _existingEntity.LastSync, entity.LastSync, entity.LastSync, "LastSync", ref headerChangeLog, "", "HEADER");
            _existingEntity.Location = _ValueComparison.IsUpdatedValue(_existingEntity.Location, _existingEntity.Location, entity.Location, entity.Location, "Location", ref headerChangeLog, "", "HEADER");
            _existingEntity.LocationId = _ValueComparison.IsUpdatedValue(_existingEntity.LocationId, _existingEntity.LocationId, entity.LocationId, entity.LocationId, "LocationId", ref headerChangeLog, "", "HEADER");
            var _users = CleanUserIds(entity.DashboardUserIds);
            var _oldUsers = string.Join(",", _existingEntity.DashboardUserIds.OrderBy(x => x));
            var _newUsers = string.Join(",", _users);
            if (_oldUsers != _newUsers)
            {
                _ValueComparison.IsUpdatedValue(_oldUsers, _oldUsers, _newUsers, _newUsers, "DashboardUsers", ref headerChangeLog, "", "HEADER");
                _existingEntity.DashboardUserIds = _users;
            }
            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            var _serialNumber = NormalizeSerial(entity.SerialNumber);
            var _connectionType = NormalizeConnectionType(entity.ConnectionType);
            await EnsureSerialAvailable(_serialNumber, _existingEntity.MachineId);
            _existingEntity.SerialNumber = _ValueComparison.IsUpdatedValue(_existingEntity.SerialNumber, _existingEntity.SerialNumber, _serialNumber, _serialNumber, "SerialNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.ConnectionType = _ValueComparison.IsUpdatedValue(_existingEntity.ConnectionType, _existingEntity.ConnectionType, _connectionType, _connectionType, "ConnectionType", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            // Single Update call EF Core tracks entity automatically
            dbContext.Machines.Update(_existingEntity);
            var _result = await dbContext.SaveChangesAsync();

            return await dbContext.Machines
                                   .Include(x => x.WorkLocation)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.MachineId == entity.MachineId);
        }

        /// <summary>
        /// Record one heartbeat from the PC/service sitting with this machine. Returns false when
        /// the id is unknown. The call arriving proves the PC is alive → always bump
        /// LaptopLastHeartbeat; only bump LastHeartbeat (the DEVICE's "connected" clock) when the
        /// PC reports the machine reachable, so an unplugged device goes stale → Offline while the
        /// PC stays Online. Touches neither LastSync nor the change log — heartbeat stays separate
        /// from real punch-data arrival.
        /// </summary>
        public async Task<bool> RecordHeartbeat(string machineId, string? laptopName, bool connected)
        {
            var _machine = await dbContext.Machines.FirstOrDefaultAsync(x => x.MachineId == machineId);
            if (_machine == null)
                return false;

            var _now = DateTime.UtcNow;
            _machine.LaptopLastHeartbeat = _now;                 // PC/service is alive (call arrived)
            if (!string.IsNullOrWhiteSpace(laptopName))
                _machine.LaptopName = laptopName.Trim();
            if (connected)
                _machine.LastHeartbeat = _now;                   // device reported reachable

            await dbContext.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Live (non-deleted) machine registered with this ADMS serial number, or null.
        /// </summary>
        public async Task<Machine?> GetBySerialNumber(string serialNumber)
        {
            var _serial = NormalizeSerial(serialNumber);
            if (_serial == null)
                return null;

            return await dbContext.Machines
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.SerialNumber == _serial);
        }

        /// <summary>
        /// An ADMS device polled us: it is reachable right now. There is no laptop in between, so
        /// only the device clock (LastHeartbeat) moves. Server-stamped UTC, same as RecordHeartbeat.
        /// </summary>
        public async Task RecordAdmsHeartbeat(string machineId)
        {
            await dbContext.Machines
                           .Where(x => x.MachineId == machineId)
                           .ExecuteUpdateAsync(x => x.SetProperty(p => p.LastHeartbeat, DateTime.UtcNow));
        }

        /// <summary>
        /// The active machines this user may watch — the dashboard's machine tab and the Daily
        /// Attendance Report's panel both read this. Super Admin sees all. Anyone else sees the
        /// machines of the locations ticked on their User form (Location Access) and any machine
        /// they were picked on ("Also show to"). A machine with no location yet reaches nobody by
        /// location. No locations and no picks = no machines.
        /// </summary>
        public async Task<List<Machine>> GetMachinesForUser(string userId, string? userRole)
        {
            var _query = dbContext.Machines
                                  .Include(x => x.WorkLocation)
                                  .Where(x => x.Status == (int)Status.Active);

            if (userRole != Roles.SuperAdmin)
            {
                var _locationIds = await dbContext.UserLocations
                                                  .Where(x => x.UserId == userId && x.LocationId.HasValue)
                                                  .Select(x => x.LocationId!.Value)
                                                  .Distinct()
                                                  .ToListAsync();

                _query = _query.Where(x => x.DashboardUserIds.Contains(userId)
                                        || (x.LocationId.HasValue && _locationIds.Contains(x.LocationId.Value)));
            }

            return await _query
                .OrderBy(x => x.MachineName)
                .ThenBy(x => x.MachineId)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Active users for the machine's "show on dashboard to" picker — id, login and name only.
        /// </summary>
        public async Task<List<MachineUserOptionVM>> GetUserOptions()
        {
            return await dbContext.Users
                                  .Where(x => x.Status == (int)Status.Active)
                                  .OrderBy(x => x.FirstName).ThenBy(x => x.LastName)
                                  .Select(x => new MachineUserOptionVM
                                  {
                                      Id = x.Id,
                                      UserName = x.UserName,
                                      Name = ((x.FirstName ?? "") + " " + (x.LastName ?? "")).Trim(),
                                  })
                                  .AsNoTracking()
                                  .ToListAsync();
        }

        private static List<string> CleanUserIds(IEnumerable<string>? ids)
            => (ids ?? Enumerable.Empty<string>())
               .Where(x => !string.IsNullOrWhiteSpace(x))
               .Select(x => x.Trim())
               .Distinct()
               .OrderBy(x => x)
               .ToList();

        private static string? NormalizeSerial(string? serialNumber)
            => string.IsNullOrWhiteSpace(serialNumber) ? null : serialNumber.Trim().ToUpperInvariant();

        private static string NormalizeConnectionType(string? connectionType)
            => string.Equals(connectionType?.Trim(), MachineConnectionType.Adms, StringComparison.OrdinalIgnoreCase)
                ? MachineConnectionType.Adms
                : MachineConnectionType.Relay;

        private async Task EnsureSerialAvailable(string? serialNumber, string? machineId)
        {
            if (serialNumber == null)
                return;

            var _owner = await dbContext.Machines
                                         .AsNoTracking()
                                         .Where(x => x.SerialNumber == serialNumber && x.MachineId != machineId)
                                         .Select(x => x.MachineId)
                                         .FirstOrDefaultAsync();
            if (_owner != null)
                throw new Exception($"Serial number '{serialNumber}' is already assigned to machine {_owner}.");
        }

        public async Task<(IEnumerable<Machine> List, int TotalCount)> GetAllMachines(QueryParameters queryParameters)
        {
            IQueryable<Machine> _query = dbContext.Machines.Include(x => x.WorkLocation);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.MachineId.ToUpper().Contains(search) ||
                    x.MachineName.ToUpper().Contains(search) ||
                    x.Location.ToUpper().Contains(search) ||
                    (x.WorkLocation != null && x.WorkLocation.Name!.ToUpper().Contains(search)));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount);
        }
    }
}
