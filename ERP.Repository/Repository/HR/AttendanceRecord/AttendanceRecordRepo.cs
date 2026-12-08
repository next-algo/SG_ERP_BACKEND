using AutoMapper;
using BenchmarkDotNet.ConsoleArguments.ListBenchmarks;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.OldModel;
using ERP.Repository.QueryableExtension;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Security.Cryptography.X509Certificates;

namespace ERP.Repository
{
    public class AttendanceRecordRepo(DbContext dbContext, IMapper mapper, IAttendanceEODRepo attendanceEODRepo) : IAttendanceRecordRepo
    {
        private readonly DbContext _dbContext = dbContext;
        private readonly IMapper _mapper = mapper;

        // AttendanceState values carried on a punch: 0 = ClockIn, 1 = ClockOut
        private const int CLOCK_IN = 0;
        private const int CLOCK_OUT = 1;

        public async Task<IEnumerable<AttendanceLog>> Insert(IEnumerable<AttendanceLog> entities)
        {
            var _entities = entities?.ToList() ?? new List<AttendanceLog>();

            if (_entities.Count == 0)
                return Enumerable.Empty<AttendanceLog>();

            var _now = DateTime.UtcNow;

            foreach (var entity in _entities)
            {
                entity.CreationDate = _now;
                entity.AttendanceState = NormalizePunchState(entity.AttendanceState);

                // Software punches do not originate from a device, so they carry no MachineId.
                // Only Machine punches keep the MachineId they were polled from.
                if (entity.Type == AttandenceType.Software)
                    entity.MachineId = null;

                // Navigation properties are not inserted; only the FK values are persisted.
                entity.Machine = null;
                entity.MasterEmployees = null;
            }
            // The device sends the employee's EmpNo (the human/business number the biometric
            // devices are actually enrolled with) in UserId, which the mapper lands in
            // MasterEmployeeId. But that column is an FK to MasterEmployees.Id, NOT EmpNo — so
            // translate EmpNo -> Id here, before anything downstream (validation, dedup, the
            // daily-record sync) treats the value as an Id. EmpNo == Id only by coincidence for
            // the old seed employees; the real employee import makes them unrelated numbers, so
            // without this step every real punch would fail to match and no record would build.
            var _deviceEmpNos = _entities
                .Where(x => x.MasterEmployeeId.HasValue)
                .Select(x => x.MasterEmployeeId!.Value)
                .Distinct()
                .ToList();

            var _empNoToId = await dbContext.MasterEmployees
                .Where(x => _deviceEmpNos.Contains(x.EmpNo))
                .Select(x => new { x.EmpNo, x.Id })
                .ToDictionaryAsync(x => x.EmpNo, x => x.Id);

            foreach (var log in _entities)
            {
                if (!log.MasterEmployeeId.HasValue)
                    continue;

                if (_empNoToId.TryGetValue(log.MasterEmployeeId.Value, out var _resolvedId))
                {
                    // Matched: replace the device-sent EmpNo with the real MasterEmployees.Id.
                    log.MasterEmployeeId = _resolvedId;
                }
                else
                {
                    // Unknown EmpNo: keep the device-sent number in DeviceEmployeeId so the
                    // punch stays traceable for HR, but clear the FK so the row still saves.
                    log.DeviceEmployeeId = log.MasterEmployeeId;
                    log.MasterEmployeeId = null;
                    log.MasterEmployees = null;
                }
            }

            // Idempotent ingest: devices re-send overlapping punches on every poll, so drop
            // any punch whose (Timestamp, MasterEmployeeId, AttendanceState) key already exists
            // (same key as the unique index) — including repeats within this same payload.
            // One indexed range query on Timestamp keeps this cheap regardless of table size.
            var _minTimestamp = _entities.Min(x => x.Timestamp);
            var _maxTimestamp = _entities.Max(x => x.Timestamp);

            // Employee key falls back to DeviceEmployeeId so unmatched punches (null FK)
            // still de-dupe per original device id instead of colliding on null.
            var _existingKeys = (await dbContext.AttendanceLogs
                    .AsNoTracking()
                    .Where(x => x.Timestamp >= _minTimestamp && x.Timestamp <= _maxTimestamp)
                    .Select(x => new { x.Timestamp, EmployeeKey = x.MasterEmployeeId ?? x.DeviceEmployeeId, x.AttendanceState })
                    .ToListAsync())
                .Select(x => (x.Timestamp, x.EmployeeKey, x.AttendanceState))
                .ToHashSet();

            var _newEntities = new List<AttendanceLog>();

            foreach (var entity in _entities)
            {
                var _key = (entity.Timestamp, entity.MasterEmployeeId ?? entity.DeviceEmployeeId, entity.AttendanceState);

                if (!_existingKeys.Add(_key))
                    continue;

                _newEntities.Add(entity);
            }

            if (_newEntities.Count == 0)
                return Enumerable.Empty<AttendanceLog>();

            // All-or-nothing: punches, the daily-record rollup and LastSync commit together. If the
            // rollup failed after the punches were committed, the sender's retry would be dropped by
            // the dedup above as "already exists" and that day's record would never be built.
            using var _transaction = await _dbContext.Database.BeginTransactionAsync();

            await dbContext.AttendanceLogs.AddRangeAsync(_newEntities);

            await dbContext.SaveChangesAsync();

            // Roll the raw punches up into the one-row-per-employee-per-day attendance records.
            await SyncEmployeeAttendanceRecords(_newEntities);
            // Update the Machine LastSync Date and Time According to the Lastes Machine data sync
            await UpdateLastSyncDateTimeInMachine(_newEntities);

            await _transaction.CommitAsync();

            var _ids = _newEntities.Select(x => x.Id).ToList();

            return await dbContext.AttendanceLogs
                                   .Include(x => x.Machine)
                                   .Include(x => x.MasterEmployees)
                                   .AsNoTracking()
                                   .Where(x => _ids.Contains(x.Id))
                                   .ToListAsync();
        }

        /// <summary>
        /// ZKTeco devices send more punch states than In/Out: 2 = Break-Out, 3 = Break-In,
        /// 4 = OT-In, 5 = OT-Out. Everything downstream (daily record, worked hours, EOD) only
        /// knows ClockIn (0) / ClockOut (1), so an employee whose machine sends OT-Out every
        /// evening was never clocked out. Fold them onto In / Out here, once, at ingest.
        /// Other values (e.g. 255 = no state key on the device) are left as sent.
        /// </summary>
        public static int? NormalizePunchState(int? state) => state switch
        {
            0 or 3 or 4 => CLOCK_IN,
            1 or 2 or 5 => CLOCK_OUT,
            _ => state,
        };

        private async Task UpdateLastSyncDateTimeInMachine(List<AttendanceLog> logs)
        {
            if (logs == null || logs.Count == 0)
                return;

            var machineLogs = logs
                .Where(x => !string.IsNullOrEmpty(x.MachineId))
                .GroupBy(x => x.MachineId)
                .Select(g => new
                {
                    MachineId = g.Key,
                    LastTimestamp = g.Max(x => x.Timestamp)
                })
                .ToList();

            if (!machineLogs.Any())
                return;

            var machineIds = machineLogs
                .Select(x => x.MachineId)
                .ToList();

            var machines = await dbContext.Machines
                .Where(x => machineIds.Contains(x.MachineId))
                .ToListAsync();

            // A device with a wrong clock can send punches dated years ahead; one such punch used to
            // pin LastSync in the future for good ("-40414060 mins ago"). Ignore those, and let a
            // real punch replace a LastSync that is already in the future. Two days of slack
            // covers any time-zone difference between the device clock and the server.
            var _futureLimit = DateTime.UtcNow.AddDays(2);

            foreach (var machine in machines)
            {
                var log = machineLogs.FirstOrDefault(x => x.MachineId == machine.MachineId);

                if (log == null || log.LastTimestamp > _futureLimit)
                    continue;

                if (machine.LastSync == null || machine.LastSync > _futureLimit || log.LastTimestamp > machine.LastSync)
                {
                    machine.LastSync = log.LastTimestamp;
                }
            }

            await dbContext.SaveChangesAsync();
        }


        /// <summary>
        /// Projects the saved punches into <see cref="EmployeeAttendanceRecord"/> rows.
        /// There is at most one record per employee per day: the first ClockIn fills the
        /// ClockIn side and leaves the ClockOut side null; a later ClockOut updates that same
        /// row instead of creating a new one. Earliest ClockIn / latest ClockOut of the day win.
        /// </summary>
        private async Task SyncEmployeeAttendanceRecords(List<AttendanceLog> logs)
        {
            // Only punches that carry an employee and a timestamp can build a daily record.
            var _punches = logs
                .Where(x => x.MasterEmployeeId.HasValue && x.Timestamp.HasValue)
                .OrderBy(x => x.Timestamp)
                .ToList();

            if (_punches.Count == 0)
                return;

            var _employeeIds = _punches.Select(x => x.MasterEmployeeId!.Value).Distinct().ToList();

            // Policy-driven classification data for every employee/date in this batch, loaded
            // set-based up front (policies + seasonal windows + holidays). Starts a day early: a
            // next-morning punch of a night shift belongs to the previous date's record.
            var _calendarMin = _punches.Min(x => x.Timestamp!.Value).Date;
            var _calendarMax = _punches.Max(x => x.Timestamp!.Value).Date;
            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(dbContext, _employeeIds, _calendarMin.AddDays(-1), _calendarMax);

            // The record date each punch belongs to (its calendar date, except the morning half
            // of an overnight shift). Every grouping below keys on this, never on Timestamp.Date.
            DateTime ShiftDate(AttendanceLog p) => HRAttendanceClassifier.ShiftDateOf(p.MasterEmployeeId!.Value, p.Timestamp!.Value, _rules);
            var _shiftDates = _punches.ToDictionary(p => p, ShiftDate);

            var _minDate = _shiftDates.Values.Min();
            var _maxDate = _shiftDates.Values.Max();

            // Late-arriving data for a day whose leave was approved: the employee actually
            // attended, so that day's leave is reversed (not deducted) rather than the
            // punch silently overwriting it or being ignored. One check per distinct
            // (employee, date) touched by this batch, before any classification runs.
            var _reevaluationTargets = new HashSet<(int EmployeeId, int Year)>();   // Year = leave year
            var _leaveYearStart = await LeaveYear.GetStartMonth(dbContext);

            foreach (var key in _punches
                .Select(x => (EmployeeId: x.MasterEmployeeId!.Value, Date: _shiftDates[x]))
                .Distinct())
            {
                if (await attendanceEODRepo.ReverseLeaveIfAttended(key.EmployeeId, key.Date, "SYSTEM"))
                    _reevaluationTargets.Add((key.EmployeeId, LeaveYear.Of(key.Date, _leaveYearStart)));
            }

            // Load existing daily records for these employees in the affected date range.
            // Tracked (no AsNoTracking) so that edits below are persisted on SaveChanges.
            var _existing = await dbContext.EmployeeAttendanceRecords
                .Where(x => x.MasterEmployeeId.HasValue
                         && _employeeIds.Contains(x.MasterEmployeeId.Value)
                         && x.AttendanceDate >= _minDate
                         && x.AttendanceDate <= _maxDate)
                .ToListAsync();

            // Key: (employeeId, day) -> the single record for that employee/day.
            var _map = _existing.ToDictionary(x => (x.MasterEmployeeId!.Value, x.AttendanceDate.Date));

            var _now = DateTime.UtcNow;
            var _newRecords = new List<EmployeeAttendanceRecord>();

            // Real worked time needs the FULL day's punches, not just this batch's new ones —
            // a machine syncs incrementally throughout the day, so an earlier session (e.g. a
            // 9-10 pair) may already be committed from a previous poll by the time this one
            // lands. Loaded once per batch and grouped in memory rather than per-punch, since
            // many punches in a batch usually land on the same handful of (employee, day) keys.
            // The extra day covers a night shift's next-morning punches.
            var _netWorkedByDay = (await dbContext.AttendanceLogs
                    .AsNoTracking()
                    .Where(x => x.MasterEmployeeId.HasValue
                             && _employeeIds.Contains(x.MasterEmployeeId.Value)
                             && x.Timestamp >= _minDate
                             && x.Timestamp < _maxDate.AddDays(2))
                    .ToListAsync())
                .GroupBy(x => (EmployeeId: x.MasterEmployeeId!.Value, Date: ShiftDate(x)))
                .ToDictionary(g => g.Key, g => HRAttendanceClassifier.ComputeNetWorkedTime(g));

            foreach (var punch in _punches)
            {
                var _key = (punch.MasterEmployeeId!.Value, _shiftDates[punch]);

                if (!_map.TryGetValue(_key, out var record))
                {
                    record = new EmployeeAttendanceRecord
                    {
                        MasterEmployeeId = _key.Item1,
                        AttendanceDate = _key.Item2,
                        CreationDate = _now,
                        CreatedBy = punch.CreatedBy
                    };
                    _map[_key] = record;
                    _newRecords.Add(record);
                }
                else
                {
                    record.ModificationDate = _now;
                    record.ModifiedBy = punch.CreatedBy;
                    // An existing record modified by a late punch may reclassify (e.g. a
                    // prior EOD Absent flips to Present) — re-evaluate its year's deductions
                    // once the batch finishes.
                    _reevaluationTargets.Add((_key.Item1, LeaveYear.Of(_key.Item2, _leaveYearStart)));
                }

                record.Date = DateOnly.FromDateTime(_key.Item2);

                if (punch.AttendanceState == CLOCK_IN)
                {
                    // Keep the earliest ClockIn of the day.
                    if (!record.ClockInTime.HasValue || punch.Timestamp < record.ClockInTime)
                    {
                        record.ClockInTime = punch.Timestamp;
                        record.ClockInSource = punch.Source;
                        record.ClockInAttendanceType = punch.Type;
                        // Machine punches keep the originating device; software punches have none.
                        record.ClockInMachineId = punch.Type == AttandenceType.Machine ? punch.MachineId : null;
                    }
                }
                else if (punch.AttendanceState == CLOCK_OUT)
                {
                    // Keep the latest ClockOut of the day.
                    if (!record.ClockOutTime.HasValue || punch.Timestamp > record.ClockOutTime)
                    {
                        record.ClockOutTime = punch.Timestamp;
                        record.ClockOutSource = punch.Source;
                        record.ClockOutAttendanceType = punch.Type;
                        // Machine punches keep the originating device; software punches have none.
                        record.ClockOutMachineId = punch.Type == AttandenceType.Machine ? punch.MachineId : null;
                    }
                }

                // Stamp the policy's allowed times, recompute hours/late/overtime, and set
                // the live status (P/LT/HD per the policy's late bands) — re-run after every
                // punch so out-of-order punches (an earlier ClockIn arriving late) reclassify.
                var _netWorked = _netWorkedByDay.TryGetValue(_key, out var _w) ? _w : (TimeSpan?)null;
                HRAttendanceClassifier.ApplyPolicyClassification(record, _rules, _netWorked);
            }

            if (_newRecords.Count > 0)
                await dbContext.EmployeeAttendanceRecords.AddRangeAsync(_newRecords);

            await dbContext.SaveChangesAsync();

            foreach (var target in _reevaluationTargets)
                await attendanceEODRepo.ReevaluateDeductions(target.EmployeeId, target.Year, "SYSTEM");
        }

        // ═══════════════ Punch-time policy classification (Step 9) ═══════════════
        // A punched day's classification is FINAL at punch time (an arrival at 9:40
        // stays late), so it is stamped live — employees see their status immediately.
        // The EOD engine (Step 10) only fills the non-punched matrix (A/L/W/H/EX days)
        // and runs deduction rules; it does not re-derive what is decided here.
        // The rule-loading + classification logic itself lives in HRAttendanceClassifier
        // (shared with the EOD engine) — see that file for LoadDayClassificationRules /
        // ApplyPolicyClassification.

        /// <summary>
        /// Manually correct a rolled-up daily attendance record. Times / allowed times are
        /// editable; hours, late and overtime are recomputed from the edited values.
        /// Every field-level change is captured in the record's ChangeLogs stream.
        /// </summary>
        public async Task<EmployeeAttendanceRecord?> Update(EmployeeAttendanceRecord entity)
        {
            // Header change log for this update.
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await dbContext.EmployeeAttendanceRecords
                                                 .FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // Software punches carry no device; only Machine punches keep the device id.
            var _clockInMachineId = entity.ClockInAttendanceType == AttandenceType.Machine ? entity.ClockInMachineId : null;
            var _clockOutMachineId = entity.ClockOutAttendanceType == AttandenceType.Machine ? entity.ClockOutMachineId : null;

            // Employee + date identify the record and are NEVER taken from the request.
            // The VM carries EmployeeId = EmpNo (not the MasterEmployee Id) and no
            // MasterEmployeeId at all, so copying it here nulled the link on every edit —
            // the row lost its employee name and fell out of every employee/branch filter.

            // The edit popup sends times on the record's own date; on a night-shift record a
            // morning time is the NEXT morning — move it there before comparing / saving.
            entity.ClockInTime = HRAttendanceClassifier.AnchorToShiftDate(entity.ClockInTime, _existingEntity);
            entity.ClockOutTime = HRAttendanceClassifier.AnchorToShiftDate(entity.ClockOutTime, _existingEntity);

            // ---------- ClockIn ----------
            _existingEntity.ClockInTime = _ValueComparison.IsUpdatedValue(_existingEntity.ClockInTime, _existingEntity.ClockInTime, entity.ClockInTime, entity.ClockInTime, "ClockInTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockInAllowedTime = _ValueComparison.IsUpdatedValue(_existingEntity.ClockInAllowedTime, _existingEntity.ClockInAllowedTime, entity.ClockInAllowedTime, entity.ClockInAllowedTime, "AllowedClockInTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockInSource = _ValueComparison.IsUpdatedValue(_existingEntity.ClockInSource, _existingEntity.ClockInSource, entity.ClockInSource, entity.ClockInSource, "ClockInSource", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockInAttendanceType = _ValueComparison.IsUpdatedValue(_existingEntity.ClockInAttendanceType, _existingEntity.ClockInAttendanceType, entity.ClockInAttendanceType, entity.ClockInAttendanceType, "ClockInAttendanceType", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockInMachineLocation = _ValueComparison.IsUpdatedValue(_existingEntity.ClockInMachineLocation, _existingEntity.ClockInMachineLocation, entity.ClockInMachineLocation, entity.ClockInMachineLocation, "MachineLocationClockIn", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockInMachineId = _ValueComparison.IsUpdatedValue(_existingEntity.ClockInMachineId, _existingEntity.ClockInMachineId, _clockInMachineId, _clockInMachineId, "ClockInMachineId", ref headerChangeLog, "", "HEADER");

            // ---------- ClockOut ----------
            _existingEntity.ClockOutTime = _ValueComparison.IsUpdatedValue(_existingEntity.ClockOutTime, _existingEntity.ClockOutTime, entity.ClockOutTime, entity.ClockOutTime, "ClockOutTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockOutAllowedTime = _ValueComparison.IsUpdatedValue(_existingEntity.ClockOutAllowedTime, _existingEntity.ClockOutAllowedTime, entity.ClockOutAllowedTime, entity.ClockOutAllowedTime, "AllowedClockOutTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockOutSource = _ValueComparison.IsUpdatedValue(_existingEntity.ClockOutSource, _existingEntity.ClockOutSource, entity.ClockOutSource, entity.ClockOutSource, "ClockOutSource", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockOutAttendanceType = _ValueComparison.IsUpdatedValue(_existingEntity.ClockOutAttendanceType, _existingEntity.ClockOutAttendanceType, entity.ClockOutAttendanceType, entity.ClockOutAttendanceType, "ClockOutAttendanceType", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockOutMachineLocation = _ValueComparison.IsUpdatedValue(_existingEntity.ClockOutMachineLocation, _existingEntity.ClockOutMachineLocation, entity.ClockOutMachineLocation, entity.ClockOutMachineLocation, "MachineLocationClockOut", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClockOutMachineId = _ValueComparison.IsUpdatedValue(_existingEntity.ClockOutMachineId, _existingEntity.ClockOutMachineId, _clockOutMachineId, _clockOutMachineId, "ClockOutMachineId", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            // ---------- Official late ----------
            // Only a day with a clock-in can be an official late, and the reason is required.
            var _officialReason = entity.IsOfficialLate ? (entity.OfficialLateReason ?? "").Trim() : null;
            if (entity.IsOfficialLate)
            {
                if (!_existingEntity.ClockInTime.HasValue)
                    throw new Exception("Official Late needs a clock-in time on this day.");
                if (string.IsNullOrWhiteSpace(_officialReason))
                    throw new Exception("Enter the reason of late to mark it as Official Late.");
                if (_officialReason.Length > 250)
                    _officialReason = _officialReason.Substring(0, 250);
            }
            _existingEntity.IsOfficialLate = _ValueComparison.IsUpdatedValue(_existingEntity.IsOfficialLate, _existingEntity.IsOfficialLate, entity.IsOfficialLate, entity.IsOfficialLate, "OfficialLate", ref headerChangeLog, "", "HEADER");
            _existingEntity.OfficialLateReason = _ValueComparison.IsUpdatedValue(_existingEntity.OfficialLateReason, _existingEntity.OfficialLateReason, _officialReason, _officialReason, "OfficialLateReason", ref headerChangeLog, "", "HEADER");

            // Status is never taken from the request — it's always re-derived from the
            // (possibly just-edited) times + HR policy, the same engine a live punch and the
            // EOD gap-fill already use. This is what keeps ReevaluateDeductions' counters
            // trustworthy: status can never disagree with what the times actually say.
            var _oldStatus = _existingEntity.AttendanceStatus;
            await attendanceEODRepo.ClassifyRecord(_existingEntity);
            _ValueComparison.IsUpdatedValue(_oldStatus, _oldStatus, _existingEntity.AttendanceStatus, _existingEntity.AttendanceStatus, "AttendanceStatus", ref headerChangeLog, "", "HEADER");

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

            dbContext.EmployeeAttendanceRecords.Update(_existingEntity);
            await dbContext.SaveChangesAsync();

            // HR corrected this day's status/times manually — the deduction counters it
            // feeds into may now be wrong, so re-evaluate that employee's whole year.
            if (_existingEntity.MasterEmployeeId.HasValue)
            {
                var _sm = await LeaveYear.GetStartMonth(dbContext);
                await attendanceEODRepo.ReevaluateDeductions(
                    _existingEntity.MasterEmployeeId.Value, LeaveYear.Of(_existingEntity.AttendanceDate, _sm), entity.ModifiedBy);
            }

            return await dbContext.EmployeeAttendanceRecords
                                   .Include(x => x.MasterEmployees)
                                   .Include(x => x.Machine0)
                                   .Include(x => x.Machine1)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }
        public async Task<(IEnumerable<EmployeeAttendanceRecord> List, int TotalCount)> GetAllAttendanceRecords(QueryParameters queryParameters)
        {
            var _includeStatuses = ResolveEmployeeStatusFilter(queryParameters.EmployeeStatuses);

            IQueryable<EmployeeAttendanceRecord> _query = dbContext.EmployeeAttendanceRecords
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA, x => queryParameters.ReportType == x.MasterEmployeeId.ToString())
                .WhereIf(queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA, x => queryParameters.FilterDescription == x.ClockInMachineId)
                .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => x.MasterEmployees.Employees.Any(e => e.BranchCode == queryParameters.BranchCode))
                // Department / designation: the MASTER employee's own field (same source the Edit
                // Master Employee Form binds) — exact match, translatable + null-safe.
                .WhereIf(!string.IsNullOrEmpty(queryParameters.DepartmentCode) && queryParameters.DepartmentCode.ToUpper() != Constants.ALLDATA, x => x.MasterEmployees != null && x.MasterEmployees.DepartmentCode == queryParameters.DepartmentCode)
                .WhereIf(!string.IsNullOrEmpty(queryParameters.DesignationCode) && queryParameters.DesignationCode.ToUpper() != Constants.ALLDATA, x => x.MasterEmployees != null && x.MasterEmployees.DesignationCode == queryParameters.DesignationCode)
                // Employment status: separated/suspended employees drop off unless asked for; an
                // employee with no status recorded always shows.
                .WhereIf(_includeStatuses != null, x => x.MasterEmployees == null || x.MasterEmployees.ApplicationStatus == null || _includeStatuses!.Contains(x.MasterEmployees.ApplicationStatus))
                .WhereHrAccess(queryParameters.AccessScope)
                .Include(x => x.MasterEmployees)
                .Include(x => x.Machine0)
                .Include(x => x.Machine1);

            if (queryParameters.From != null && queryParameters.To != null)
            {
                // Same local-date handling as GetAllAttendanceLogs: AttendanceDate is a
                // timestamptz and legacy Npgsql converts the Kind=Unspecified boundaries from
                // local to UTC itself, so no manual offset (that double-shifted the window and
                // leaked the previous day's records into the range).
                var fromDate = queryParameters.From.Value.Date;
                var toDate = queryParameters.To.Value.Date.AddDays(1);

                _query = _query.Where(x =>
                    x.AttendanceDate >= fromDate &&
                    x.AttendanceDate < toDate);
            }

            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.MasterEmployees.FullName.ToUpper().Contains(search) ||
                    x.ClockInMachineId.ToUpper().Contains(search) ||
                    x.ClockOutMachineId.ToUpper().Contains(search) ||
                    x.AttendanceStatus.ToUpper().Contains(search));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            // Display only (these rows are not tracked, nothing is saved): a finished day with one
            // punch says so even when no counter wrote a note for it.
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            foreach (var r in list.Where(x => string.IsNullOrWhiteSpace(x.DeductionNote)))
                r.DeductionNote = HRAttendanceClassifier.MissingPunchRemark(r.AttendanceDate, r.AttendanceStatus, r.ClockInTime, r.ClockOutTime,
                    r.ShiftStartTime, r.ShiftEndTime, _liveFrom, r.EarlyLeaveBy);

            return (list, totalCount);
        }
        // Parse the CapacityCode employee filter (one MasterEmployeeId or a comma-separated
        // multi-select) into an EXACT-match id set. Returns null for "All" / blank / no valid ids
        // — meaning "no employee filter", NOT an empty set that matches nobody (an empty list
        // would silently zero out every row, e.g. making the count chips all read 0).
        private static List<int>? ParseEmployeeIds(string? capacityCode)
        {
            if (string.IsNullOrWhiteSpace(capacityCode) || capacityCode.ToUpper() == Constants.ALLDATA)
                return null;
            var ids = capacityCode
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(s => int.TryParse(s, out _))
                .Select(int.Parse)
                .ToList();
            return ids.Count == 0 ? null : ids;
        }

        // Parse a code filter (one code or a comma-separated multi-select — machine CategoryCode,
        // branch BranchCode, …) into an exact-match set for a translatable "col IN (...)". Returns
        // null for "All" / blank. Replaces the old param.Contains(column) form (constant.Contains
        // (column)) which EF could client-evaluate and then throw on a null column value.
        private static List<string>? ParseCsvCodes(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.ToUpper() == Constants.ALLDATA)
                return null;
            var codes = value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            return codes.Count == 0 ? null : codes;
        }

        /// <summary>
        /// The logs matching the Attendance Logs screen's filters (machine, employee, branch,
        /// department, designation, location, employment status, dates, search) — shared by the
        /// grid and the att2000 export so the two can never disagree.
        /// </summary>
        private IQueryable<AttendanceLog> FilteredAttendanceLogs(QueryParameters queryParameters)
        {
            // Employee filter (CapacityCode = one MasterEmployeeId, or a comma-separated
            // multi-select) parsed to an EXACT-match set. The old CapacityCode.Contains(id)
            // matched on SUBSTRINGS, so filtering employee 513 also returned employees
            // 5, 1, 3, 51, 13, … — the View-Punches popup then showed a mix of OTHER people's
            // punches instead of just this employee's.
            var _empIds = ParseEmployeeIds(queryParameters.CapacityCode);
            var _machineCodes = ParseCsvCodes(queryParameters.CategoryCode);
            var _branchCodes = ParseCsvCodes(queryParameters.BranchCode);
            var _deptCodes = ParseCsvCodes(queryParameters.DepartmentCode);
            var _desigCodes = ParseCsvCodes(queryParameters.DesignationCode);
            // Location (employee's HR work location code) travels in FilterDescription.
            var _locationCodes = ParseCsvCodes(queryParameters.FilterDescription);
            var _includeStatuses = ResolveEmployeeStatusFilter(queryParameters.EmployeeStatuses);

            IQueryable<AttendanceLog> _query = dbContext.AttendanceLogs
                .WhereIf(_machineCodes != null, x => x.MachineId != null && _machineCodes!.Contains(x.MachineId))
                .WhereIf(_empIds != null, x => x.MasterEmployeeId.HasValue && _empIds!.Contains(x.MasterEmployeeId.Value))
                // Branch: via the employee record. Department / designation: the MASTER employee's own
                // field (same source the Edit Master Employee Form uses), not the child Employee row.
                .WhereIf(_branchCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.Employees.Any(e => e.BranchCode != null && _branchCodes!.Contains(e.BranchCode)))
                .WhereIf(_deptCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.DepartmentCode != null && _deptCodes!.Contains(x.MasterEmployees.DepartmentCode))
                .WhereIf(_desigCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.DesignationCode != null && _desigCodes!.Contains(x.MasterEmployees.DesignationCode))
                .WhereIf(_locationCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.Location != null && x.MasterEmployees.Location.Code != null && _locationCodes!.Contains(x.MasterEmployees.Location.Code))
                // Employment status: separated/suspended drop off unless asked for; no status = always shown.
                .WhereIf(_includeStatuses != null, x => x.MasterEmployees == null || x.MasterEmployees.ApplicationStatus == null || _includeStatuses!.Contains(x.MasterEmployees.ApplicationStatus))
                .WhereHrAccess(queryParameters.AccessScope)
                .Include(x => x.MasterEmployees)
                    .ThenInclude(m => m!.Location)
                .Include(x => x.Machine);


            if (queryParameters.From != null && queryParameters.To != null)
            {
                var fromDate = queryParameters.From.Value.Date;
                var toDate = queryParameters.To.Value.Date.AddDays(1);

                _query = _query.Where(x =>
                    x.Timestamp >= fromDate &&
                    x.Timestamp < toDate);
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.MasterEmployees.FullName.ToUpper().Contains(search) ||
                    x.Type.ToUpper().Contains(search) ||
                    x.Source.ToUpper().Contains(search));
            }

            return _query;
        }

        public async Task<(IEnumerable<AttendanceLog> List, int TotalCount)> GetAllAttendanceLogs(QueryParameters queryParameters)
        {
            var _query = FilteredAttendanceLogs(queryParameters);

            if (queryParameters.OrderBy != "null")
            {
                // The p-table sends the FRONTEND column field (logDate, employeeName, machineName…)
                // which is not an AttendanceLog property, so the dynamic OrderBy threw
                // "No property or field '<field>' exists in type 'AttendanceLog'". Map each grid
                // column to the real entity property / navigation path before sorting.
                queryParameters.OrderBy = queryParameters.OrderBy switch
                {
                    "logDate" or "logTime" => "Timestamp",
                    "employeeName" => "MasterEmployees.FullName",
                    "machineName" => "Machine.MachineName",
                    "attendanceState" => "AttendanceState",
                    "verifyMode" => "VerifyMode",
                    "type" => "Type",
                    "source" => "Source",
                    _ => queryParameters.OrderBy
                };
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }
            else
            {
                // No column chosen → default newest-first.
                _query = _query.OrderByDescending(x => x.Timestamp);
            }

            var totalCount = await _query.CountAsync();

            // Order is applied above (chosen column, or default Timestamp desc); do NOT re-order
            // after Skip/Take — that would re-sort only the current page and hide the chosen sort.
            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount);
        }
        // Above this the export would run past the server's request timeout (about 2,600 punches a second).
        private const int ATT2000_MAX_PUNCHES = 150_000;

        /// <summary>Every log matching the screen's filters, oldest first, for the att2000.mdb export.</summary>
        public async Task<List<Att2000PunchVM>> GetAttendanceLogsForAtt2000(QueryParameters queryParameters)
        {
            var _query = FilteredAttendanceLogs(queryParameters);

            var _count = await _query.CountAsync();
            if (_count == 0)
                throw new Exception("No punches match these filters.");
            if (_count > ATT2000_MAX_PUNCHES)
                throw new Exception($"{_count:N0} punches match these filters. Narrow the dates or pick a machine: one file can hold up to {ATT2000_MAX_PUNCHES:N0}.");

            return await _query
                .OrderBy(x => x.Timestamp)
                .Select(x => new Att2000PunchVM
                {
                    EmpNo = x.MasterEmployees != null ? x.MasterEmployees.EmpNo : x.DeviceEmployeeId,
                    EmployeeName = x.MasterEmployees != null ? x.MasterEmployees.FullName : null,
                    Timestamp = x.Timestamp,
                    AttendanceState = x.AttendanceState,
                    VerifyMode = x.VerifyMode,
                    MachineId = x.MachineId,
                    MachineName = x.Machine != null ? x.Machine.MachineName : x.MachineId,
                    SerialNumber = x.Machine != null ? x.Machine.SerialNumber : null,
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Dictionary<string, int>>> GetCounts(QueryParameters queryParameters)
        {
            // Count over the SAME filtered set the grid shows (machine + employee + date + search),
            // not the whole table — otherwise the chips read the global total (e.g. 104,000) while
            // the grid shows the filtered 953. Mirrors GetAllAttendanceLogs' filter exactly.
            var _empIds = ParseEmployeeIds(queryParameters.CapacityCode);
            var _machineCodes = ParseCsvCodes(queryParameters.CategoryCode);
            var _branchCodes = ParseCsvCodes(queryParameters.BranchCode);
            var _deptCodes = ParseCsvCodes(queryParameters.DepartmentCode);
            var _desigCodes = ParseCsvCodes(queryParameters.DesignationCode);
            var _locationCodes = ParseCsvCodes(queryParameters.FilterDescription);
            var _includeStatuses = ResolveEmployeeStatusFilter(queryParameters.EmployeeStatuses);

            IQueryable<AttendanceLog> _query = dbContext.AttendanceLogs.AsNoTracking()
                .WhereIf(_machineCodes != null, x => x.MachineId != null && _machineCodes!.Contains(x.MachineId))
                .WhereIf(_empIds != null, x => x.MasterEmployeeId.HasValue && _empIds!.Contains(x.MasterEmployeeId.Value))
                .WhereIf(_branchCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.Employees.Any(e => e.BranchCode != null && _branchCodes!.Contains(e.BranchCode)))
                .WhereIf(_deptCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.DepartmentCode != null && _deptCodes!.Contains(x.MasterEmployees.DepartmentCode))
                .WhereIf(_desigCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.DesignationCode != null && _desigCodes!.Contains(x.MasterEmployees.DesignationCode))
                .WhereIf(_locationCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.Location != null && x.MasterEmployees.Location.Code != null && _locationCodes!.Contains(x.MasterEmployees.Location.Code))
                // Keep the chip counts on the same set the grid shows.
                .WhereIf(_includeStatuses != null, x => x.MasterEmployees == null || x.MasterEmployees.ApplicationStatus == null || _includeStatuses!.Contains(x.MasterEmployees.ApplicationStatus))
                .WhereHrAccess(queryParameters.AccessScope);

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var fromDate = queryParameters.From.Value.Date;
                var toDate = queryParameters.To.Value.Date.AddDays(1);
                _query = _query.Where(x => x.Timestamp >= fromDate && x.Timestamp < toDate);
            }

            var all = await _query.CountAsync();
            var software = await _query.CountAsync(x => x.Type == AttandenceType.Software);
            var machine = await _query.CountAsync(x => x.Type == AttandenceType.Machine);
            var clockIn = await _query.CountAsync(x => x.AttendanceState == (int)AttendanceState.ClockIn);
            var clockOut = await _query.CountAsync(x => x.AttendanceState == (int)AttendanceState.ClockOut);
            var faceTran = await _query.CountAsync(x => x.VerifyMode == AttandenceVerifyMode.Face);
            var fingerTran = await _query.CountAsync(x => x.VerifyMode == AttandenceVerifyMode.FingerPrint);
            var direct = await _query.CountAsync(x => x.Source == AttandenceSource.Direct);
            var poll = await _query.CountAsync(x => x.Source == AttandenceSource.Poll);
            var realTime = await _query.CountAsync(x => x.Source == AttandenceSource.RealTime);

            var result = new List<Dictionary<string, int>>
            {
                new Dictionary<string, int> { { "All", all } },
                new Dictionary<string, int> { { "Software", software } },
                new Dictionary<string, int> { { "Machine", machine } },
                new Dictionary<string, int> { { "ClockIn", clockIn } },
                new Dictionary<string, int> { { "ClockOut", clockOut } },
                new Dictionary<string, int> { { "FaceTransactions", faceTran } },
                new Dictionary<string, int> { { "FingerTransaction", fingerTran } },
                new Dictionary<string, int> { { "Direct", direct } },
                new Dictionary<string, int> { { "Poll", poll } },
                new Dictionary<string, int> { { "RealTimeTransaction", realTime } }
            };

            return result;
        }

        // ── Employment-status filter (shared by every attendance report) ───────────────────────────
        // The attendance reports hide employees who have left or been taken off duty (resigned /
        // terminated / retired / suspended) unless the caller asks for them. Everything is keyed on
        // MasterEmployee.ApplicationStatus.

        /// <summary>Statuses shown by default — every employment status except the separated /
        /// suspended ones. On-leave stays in (still employed, just away).</summary>
        private static readonly List<string> _defaultAttendanceStatuses = new()
        {
            EmployeeStatus.Permanent, EmployeeStatus.Contract, EmployeeStatus.Probation,
            EmployeeStatus.Temporary, EmployeeStatus.Intern, EmployeeStatus.PartTime,
            EmployeeStatus.Freelancer, EmployeeStatus.DailyWage, EmployeeStatus.Trainee,
            EmployeeStatus.Remote, EmployeeStatus.Outsourced, EmployeeStatus.OnLeave,
        };

        /// <summary>
        /// Turns the EmployeeStatuses request value into the set of ApplicationStatus codes to INCLUDE.
        /// Blank/null → the default set (separated + suspended hidden); "ALL" → null (no filter, show
        /// everyone); a comma list → exactly those codes.
        /// </summary>
        private static List<string>? ResolveEmployeeStatusFilter(string? employeeStatuses)
        {
            if (string.IsNullOrWhiteSpace(employeeStatuses))
                return _defaultAttendanceStatuses;
            if (employeeStatuses.Trim().ToUpper() == Constants.ALLDATA)
                return null;
            return employeeStatuses
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }

        public async Task<dynamic> GetAttendanceSummaryReport(AttendanceReportParameters attendanceReportParameters)
        {
            var branchCodes = attendanceReportParameters.BranchCode
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();


            var fromDate = attendanceReportParameters.From.Date;
            var toDate = attendanceReportParameters.To.Date;

            var totalDays = (toDate - fromDate).Days + 1;

            List<string> monthDaysKey = new();
            List<int> monthDateKey = new();

            for (int i = 0; i < totalDays; i++)
            {
                var date = fromDate.AddDays(i);

                monthDaysKey.Add(date.ToString("ddd"));  // M, T, W
                monthDateKey.Add(date.Day);                            // 1, 2, 3
            }


            // Selected EmpNo filter — a single value or a comma-separated multi-select —
            // parsed to an EXACT-match set. The old param.Contains(x.EmpNo) matched on
            // SUBSTRINGS, so filtering EmpNo 1611 also pulled in EmpNo 1, 16, 61, 11, … ;
            // the detail screen (which takes res[0], ordered by EmpNo) then showed the
            // wrong, numerically-smallest match (EmpNo 1) instead of the chosen employee.
            var _empNos = attendanceReportParameters.EmpNo.ToUpper() == Constants.ALLDATA
                ? null
                : attendanceReportParameters.EmpNo
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(s => int.TryParse(s, out _))
                    .Select(int.Parse)
                    .ToList();

            // Employment-status filter — resigned / suspended / etc. drop off unless asked for.
            // null = no filter ("ALL" or a caller that opts out); a list = include only those.
            // Visibility is decided ONLY by employment status: an employee with no (or an inactive)
            // branch still shows if their status is active — the branch column just comes through
            // blank when they have no active branch (see the branch pick below).
            var _includeStatuses = ResolveEmployeeStatusFilter(attendanceReportParameters.EmployeeStatuses);
            // Default (blank) = on staff at some point of the range — the Daily report's rule over a
            // range: a separated / suspended employee stays if their separation date falls after the
            // range starts (they were on staff for those earlier days).
            var _isDefaultScope = string.IsNullOrWhiteSpace(attendanceReportParameters.EmployeeStatuses);
            var _rangeStart = fromDate.Date;
            var _rangeEndExcl = toDate.Date.AddDays(1);

            // Location: one code or a comma-separated multi-select; null / blank / "ALL" = no filter.
            var _locationCodes = ParseCsvCodes(attendanceReportParameters.LocationCode);

            var _employeeRaw = await _dbContext.MasterEmployees.Where(x => x.Status == (int)Common.Status.Active)
                      // Not joined yet by the end of the range → not part of it (same as the Daily report).
                      .Where(x => x.JoinDate == null || x.JoinDate < _rangeEndExcl)
                      .WhereIf(_empNos != null, x => _empNos!.Contains(x.EmpNo))
                      .WhereIf(attendanceReportParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => x.Employees.Any(e => branchCodes.Contains(e.BranchCode!)))
                      // On staff on day d = separation on or after d + 1 (the Daily report's cut), so a
                      // separation ON the first day of the range means not on staff for any of it.
                      .WhereIf(_isDefaultScope, x =>
                          x.ApplicationStatus == null
                          || !EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus)
                          || (x.SeparationDate != null && x.SeparationDate >= _rangeStart.AddDays(1)))
                      // Employment status: employees with no status recorded always show.
                      .WhereIf(!_isDefaultScope && _includeStatuses != null, x => x.ApplicationStatus == null || _includeStatuses!.Contains(x.ApplicationStatus))
                      .WhereIf(attendanceReportParameters.DesignationCode.ToUpper() != Constants.ALLDATA, x => x.DesignationCode == attendanceReportParameters.DesignationCode)
                      .WhereIf(attendanceReportParameters.DepartmentCode.ToUpper() != Constants.ALLDATA, x => x.DepartmentCode == attendanceReportParameters.DepartmentCode)
                      .WhereIf(_locationCodes != null, x => x.Location != null && x.Location.Code != null && _locationCodes!.Contains(x.Location.Code))
                      .WhereHrAccess(attendanceReportParameters.AccessScope)
                      .OrderBy(x => x.EmpNo)
                      .ThenBy(x => x.FullName)
                      .Select(x => new
                      {
                          x.Id,
                          x.EmpNo,
                          x.FullName,
                          x.JoinDate,
                          // Separation only counts for a separated / suspended employee.
                          SeparationDate = x.ApplicationStatus != null && EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus) ? x.SeparationDate : null,
                          // Department / designation from the master's own record (same source the
                          // Edit Master Employee Form binds), resolved to their display names.
                          DepartmentName = x.Department != null ? x.Department.Description : null,
                          DesignationName = x.Designation != null ? x.Designation.Description : null,
                          LocationName = x.Location != null ? x.Location.Name : null,
                          x.Location.Code,
                          // Show the branch the employee is ACTIVE in only — take the latest active
                          // record. If none is active (they've left every branch) this is null, so
                          // the row's branch code / name come through blank rather than showing a
                          // branch the person no longer works at.
                          Employee = x.Employees
                              .Where(e => e.Status == (int)Common.Status.Active)
                              .OrderByDescending(e => e.Id)
                              .Select(e => new
                              {
                                  e.Code,
                                  e.BranchCode,
                                  BranchName = e.Branch!.Name
                              })
                              .FirstOrDefault()
                      })
                      .ToListAsync();

            // Build the view models in memory now that the data is materialized.
            var _employeeAttendanceData = _employeeRaw.Select(x => new
            {
                x.Id,
                x.EmpNo,
                x.JoinDate,
                x.SeparationDate,
                Report = new EmployeeAttendanceReport
                {
                    MasterEmployeeId = x.EmpNo,
                    EmployeeCode = x.Employee != null ? x.Employee.Code : null,
                    EmployeeName = x.FullName ?? "",
                    BranchCode = x.Employee?.BranchCode,
                    BranchName = x.Employee?.BranchName,
                    DepartmentName = x.DepartmentName,
                    DesignationName = x.DesignationName,
                    LocationName = x.LocationName,
                    LocationCode = x.Code,
                    AttendanceSheet = new List<string>(totalDays)
                }
            }).OrderBy(x => x.EmpNo).ToList();

            var _employeeIds = _employeeRaw.Select(x => x.Id).ToList();

            // Same classifier the EOD engine uses — keeps this report's holiday/weekly-off/exempt
            // gap-fill (below) in sync with whatever a real day-close would derive, instead of a
            // hardcoded Sunday-only guess that ignores each employee's actual policy.
            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(_dbContext, _employeeIds, fromDate, toDate);

            //Get All Employees Attendance Data — join by the real MasterEmployees.Id (the actual
            // FK EmployeeAttendanceRecord.MasterEmployeeId points to), not by EmpNo. EmpNo is a
            // human-facing code that is NOT guaranteed to equal Id (confirmed false for employees
            // imported from the centralized Excel, where EmpNo is the original branch code).
            var _attendanceData = await _dbContext.EmployeeAttendanceRecords
                      .Where(x => x.MasterEmployeeId.HasValue && _employeeIds.Contains(x.MasterEmployeeId.Value))
                      .Where(x => x.AttendanceDate >= fromDate && x.AttendanceDate < toDate.AddDays(1))
                      .Select(x => new
                      {
                          x.MasterEmployeeId,
                          x.AttendanceDate,
                          x.AttendanceStatus,
                          x.EarlyLeaveBy,
                          x.TotalWorkingHours,
                          x.LateBy,
                          x.ClockInTime,
                          x.ClockOutTime,
                          x.ShiftStartTime,
                          x.ShiftEndTime,
                      })
                      .ToListAsync();

            // "One Penalty Per Day" per employee's effective policy (see the early-out flags below).
            var _onePenaltyByEmp = _employeeIds.ToDictionary(
                id => id,
                id => HRAttendanceClassifier.ResolvePolicy(id, _rules)?.OnePenaltyPerDay ?? false);

            // Worked hours per employee: one record per day (the last, same pick as the status).
            var _workedHoursByEmp = _attendanceData
                      .GroupBy(x => x.MasterEmployeeId + "|" + DateOnly.FromDateTime(x.AttendanceDate))
                      .Select(g => g.Last())
                      .GroupBy(x => x.MasterEmployeeId!.Value)
                      .ToDictionary(g => g.Key, g => Math.Round((decimal)g.Sum(x => x.TotalWorkingHours?.TotalHours ?? 0), 1));

            // Multiple rows can exist for the same employee/day; keep the last one.
            var _employeeList = _attendanceData
                      .GroupBy(x => x.MasterEmployeeId + "|" + DateOnly.FromDateTime(x.AttendanceDate))
                      .ToDictionary(g => g.Key, g => g.Last().AttendanceStatus);

            // Early-out minutes per (employee|date) that COUNT — EarlyLeaveBy is already net of the
            // shift's early-out grace (the classifier absorbed it). Same rule as the EOD deduction
            // counters, so the report's Short / Early numbers match what is actually deducted:
            // not on leave / off / holiday / exempt days, and not on a day whose arrival is already
            // penalised when the policy's "One Penalty Per Day" is on.
            var _earlyByKey = _attendanceData
                      .GroupBy(x => x.MasterEmployeeId + "|" + DateOnly.FromDateTime(x.AttendanceDate))
                      .ToDictionary(g => g.Key, g =>
                      {
                          var _r = g.Last();
                          if (!HRAttendanceClassifier.IsCountedDay(_r.AttendanceStatus)) return 0;
                          if (_onePenaltyByEmp.TryGetValue(_r.MasterEmployeeId!.Value, out var _one) && _one
                              && HRAttendanceClassifier.ArrivalPenalised(_r.AttendanceStatus, _r.LateBy, _r.ClockInTime, _r.ClockOutTime))
                              return 0;
                          return _r.EarlyLeaveBy.HasValue ? (int)_r.EarlyLeaveBy.Value.TotalMinutes : 0;
                      });

            // Each employee's Short-Leave threshold (minutes) from their effective policy — the same
            // split the EOD counters use: early out up to this = Short Leave, beyond = Early Leave.
            var _shortLeaveByEmp = _employeeIds.ToDictionary(
                id => id,
                id => HRAttendanceClassifier.ResolvePolicy(id, _rules)?.ShortLeaveMinutes ?? 30);

            // A finished day with a clock-in but no clock-out, under a policy whose "Missing Clock-Out
            // Counts As" is Short / Early Leave: the EOD counters count it as that leave
            // (BuildCounterTallies), so the report flags it the same way — "S" / "E" — instead of
            // showing it as an ordinary day. Same conditions: a working day with a shift, the shift
            // has ended, on/after HR go-live, and not waived by One Penalty Per Day.
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            var _nowLocal = _DateTime.Now();
            var _missingOutMarkerByKey = _attendanceData
                      .GroupBy(x => x.MasterEmployeeId + "|" + DateOnly.FromDateTime(x.AttendanceDate))
                      .Select(g => (Key: g.Key, Rec: g.Last()))
                      .Where(x => x.Rec.ClockInTime.HasValue && !x.Rec.ClockOutTime.HasValue && x.Rec.ShiftEndTime.HasValue
                               && HRAttendanceClassifier.IsCountedDay(x.Rec.AttendanceStatus)
                               && !(_liveFrom.HasValue && x.Rec.AttendanceDate.Date < _liveFrom.Value.Date))
                      .Select(x =>
                      {
                          var _policy = HRAttendanceClassifier.ResolvePolicy(x.Rec.MasterEmployeeId, _rules);
                          var _marker = _policy?.MissingClockOutOutcome switch
                          {
                              AttendanceEventOutcome.CountAsEarlyLeave => "E",
                              AttendanceEventOutcome.CountAsShortLeave => "S",
                              _ => ""
                          };
                          if (_marker.Length == 0) return (x.Key, Marker: "");
                          if (_policy!.OnePenaltyPerDay
                              && HRAttendanceClassifier.ArrivalPenalised(x.Rec.AttendanceStatus, x.Rec.LateBy, x.Rec.ClockInTime, x.Rec.ClockOutTime))
                              return (x.Key, Marker: "");
                          var _endsAt = HRAttendanceClassifier.ShiftEndsAt(new EmployeeAttendanceRecord
                          {
                              AttendanceDate = x.Rec.AttendanceDate,
                              ShiftStartTime = x.Rec.ShiftStartTime,
                              ShiftEndTime = x.Rec.ShiftEndTime,
                          });
                          return (x.Key, Marker: _endsAt > _nowLocal ? "" : _marker);
                      })
                      .Where(x => x.Marker.Length > 0)
                      .ToDictionary(x => x.Key, x => x.Marker);

            var today = DateOnly.FromDateTime(_DateTime.Now());

            var fromDateOnly = DateOnly.FromDateTime(fromDate);
            var toDateOnly = DateOnly.FromDateTime(toDate);

            // Days that have actually elapsed within the range (up to and including today).
            // Future days in the range are excluded so they don't inflate the work-day total.
            var elapsedEnd = toDateOnly < today ? toDateOnly : today;
            var daysElapsed = elapsedEnd < fromDateOnly ? 0 : (elapsedEnd.DayNumber - fromDateOnly.DayNumber) + 1;

            // Employees not on staff on ANY day of the range (e.g. left on its first day, or an
            // explicit status pick that pulls in long-gone staff) are dropped — the Daily report
            // never lists them either.
            var _neverOnStaff = new HashSet<int>();

            foreach (var empItem in _employeeAttendanceData)
            {
                var emp = empItem.Report;
                var _anyDayOnStaff = false;

                emp.DaysElapsed = daysElapsed;
                emp.TotalWorkedHours = _workedHoursByEmp.TryGetValue(empItem.Id, out var _wh) ? _wh : 0;
                emp.EarlyMarkers = new List<string>(totalDays);
                var _shortLeaveLimit = _shortLeaveByEmp.TryGetValue(empItem.Id, out var _sl) ? _sl : 30;

                for (int i = 0; i < totalDays; i++)
                {
                    var date = DateOnly.FromDateTime(fromDate.AddDays(i));
                    var _dayStart = fromDate.Date.AddDays(i);

                    // Before joining, or on/after leaving: not on staff that day — same cut the Daily
                    // report makes — so the day is neither a working day nor an absence.
                    var _notOnStaff = (empItem.JoinDate.HasValue && empItem.JoinDate.Value >= _dayStart.AddDays(1))
                                   || (empItem.SeparationDate.HasValue && empItem.SeparationDate.Value < _dayStart.AddDays(1));
                    if (_notOnStaff && !_employeeList.ContainsKey(empItem.Id + "|" + date))
                    {
                        emp.AttendanceSheet!.Add("-");
                        emp.EarlyMarkers.Add("");
                        continue;
                    }
                    _anyDayOnStaff = true;

                    if (_employeeList.TryGetValue(empItem.Id + "|" + date, out var attendanceStatus))
                    {
                        emp.AttendanceSheet!.Add(attendanceStatus ?? AttendanceStatus.ABSENT);

                        // Flag an early departure on this day (net of grace). Short leave vs early
                        // leave is split at the employee's policy threshold — same as the counters.
                        var _early = _earlyByKey.TryGetValue(empItem.Id + "|" + date, out var _em) ? _em : 0;
                        if (_early >= 1)
                        {
                            if (_early <= _shortLeaveLimit) { emp.EarlyMarkers.Add("S"); emp.ShortLeaveDays++; }
                            else { emp.EarlyMarkers.Add("E"); emp.EarlyLeaveDays++; }
                        }
                        else if (_missingOutMarkerByKey.TryGetValue(empItem.Id + "|" + date, out var _mo))
                        {
                            // Missing clock-out counted as Short / Early Leave by the policy.
                            emp.EarlyMarkers.Add(_mo);
                            if (_mo == "S") emp.ShortLeaveDays++; else emp.EarlyLeaveDays++;
                        }
                        else { emp.EarlyMarkers.Add(""); }
                        continue;
                    }

                    // Future Date Handling — a date after today hasn't occurred yet,
                    // so it has no attendance regardless of which month the range starts in.
                    if (date > today)
                    {
                        emp.AttendanceSheet!.Add("-");
                        emp.EarlyMarkers.Add("");
                        continue;
                    }

                    // No EOD-created record yet for this elapsed day (e.g. EOD hasn't caught up
                    // to it): derive the same Exempt/Holiday/Weekly-off/Absent fallback the EOD
                    // engine itself would, instead of guessing "Sunday = off, everything else = absent".
                    emp.AttendanceSheet!.Add(ResolveGapStatus(empItem.Id, date, _rules));
                    emp.EarlyMarkers.Add("");
                }

                if (!_anyDayOnStaff) { _neverOnStaff.Add(empItem.Id); }
            }

            return new EmployeeAttendanceSummaryReport
            {
                MonthDateKey = monthDateKey,
                MonthDaysKey = monthDaysKey,
                AttendanceSheetEmployeeWise = _employeeAttendanceData.Where(x => !_neverOnStaff.Contains(x.Id)).Select(x => x.Report).ToList()
            };
        }

        private static List<string>? ParseCodeList(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().ToUpper() == Constants.ALLDATA)
                return null;
            var list = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            return list.Count == 0 ? null : list;
        }

        /// <summary>
        /// Daily Attendance Report — every employee on staff that day with their status, shift,
        /// punches, machines, late / early / overtime and plain-words remarks.
        ///
        /// Built on the same engine as the other attendance reports so the numbers agree:
        /// the stored EmployeeAttendanceRecord is the truth for a day that has one; a day without
        /// one yet (EOD not run, or today) falls back to approved leave, then the same
        /// Exempt / Holiday / Weekly-off / Absent gap rule the summary report uses.
        /// </summary>
        public async Task<List<DailyAttendanceRowVM>> GetDailyAttendanceReport(DailyAttendanceParameters p)
        {
            var day = p.Date.Date;
            var nextDay = day.AddDays(1);
            var today = _DateTime.Now().Date;

            // A future day has no attendance yet.
            if (day > today)
                return new List<DailyAttendanceRowVM>();

            var _branchCodes = ParseCodeList(p.BranchCode);
            var _deptCodes = ParseCodeList(p.DepartmentCode);
            var _desigCodes = ParseCodeList(p.DesignationCode);
            var _locationCodes = ParseCodeList(p.LocationCode);
            var _statusCodes = ParseCodeList(p.Statuses);
            var _empNos = ParseCodeList(p.EmpNo)?
                .Where(s => int.TryParse(s, out _)).Select(int.Parse).ToList();

            // Employment-status scope. Default (blank): still employed on THAT day — separated /
            // suspended employees are kept only if their separation date falls after it.
            var _isDefaultScope = string.IsNullOrWhiteSpace(p.EmployeeStatuses);
            var _includeStatuses = ResolveEmployeeStatusFilter(p.EmployeeStatuses);

            var _employees = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.Status == (int)Common.Status.Active)
                // Not joined yet on that day → not part of that day's attendance.
                .Where(x => x.JoinDate == null || x.JoinDate < nextDay)
                .WhereIf(_isDefaultScope, x =>
                    x.ApplicationStatus == null
                    || !EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus)
                    || (x.SeparationDate != null && x.SeparationDate >= nextDay))
                .WhereIf(!_isDefaultScope && _includeStatuses != null,
                    x => x.ApplicationStatus == null || _includeStatuses!.Contains(x.ApplicationStatus))
                // Even when separated staff are picked on purpose, a day after someone left is not
                // their absence — they only show for days they were still on staff (same as the
                // Employee Attendance Report).
                .WhereIf(!_isDefaultScope, x =>
                    x.ApplicationStatus == null
                    || !EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus)
                    || x.SeparationDate == null
                    || x.SeparationDate >= nextDay)
                .WhereIf(_empNos != null, x => _empNos!.Contains(x.EmpNo))
                .WhereIf(_branchCodes != null, x => x.Employees!.Any(e => e.BranchCode != null && _branchCodes!.Contains(e.BranchCode)))
                .WhereIf(_deptCodes != null, x => x.DepartmentCode != null && _deptCodes!.Contains(x.DepartmentCode))
                .WhereIf(_desigCodes != null, x => x.DesignationCode != null && _desigCodes!.Contains(x.DesignationCode))
                .WhereIf(_locationCodes != null, x => x.Location != null && x.Location.Code != null && _locationCodes!.Contains(x.Location.Code))
                .WhereHrAccess(p.AccessScope)
                .OrderBy(x => x.EmpNo)
                .Select(x => new
                {
                    x.Id,
                    x.EmpNo,
                    x.FullName,
                    x.DepartmentCode,
                    DepartmentName = x.Department != null ? x.Department.Description : null,
                    x.DesignationCode,
                    DesignationName = x.Designation != null ? x.Designation.Description : null,
                    LocationName = x.Location != null ? x.Location.Name : null,
                    x.Location.Code,
                    // The branch the employee is ACTIVE in (latest) — same pick as the summary report.
                    Branch = x.Employees!
                        .Where(e => e.Status == (int)Common.Status.Active)
                        .OrderByDescending(e => e.Id)
                        .Select(e => new { e.BranchCode, BranchName = e.Branch!.Name })
                        .FirstOrDefault(),
                })
                .ToListAsync();

            if (_employees.Count == 0)
                return new List<DailyAttendanceRowVM>();

            var _ids = _employees.Select(x => x.Id).ToList();
            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(_dbContext, _ids, day, day);

            var _records = (await _dbContext.EmployeeAttendanceRecords
                    .AsNoTracking()
                    .Where(x => x.MasterEmployeeId.HasValue && _ids.Contains(x.MasterEmployeeId.Value)
                             && x.AttendanceDate >= day && x.AttendanceDate < nextDay)
                    .Select(x => new
                    {
                        x.Id,
                        EmployeeId = x.MasterEmployeeId!.Value,
                        x.AttendanceStatus,
                        x.ClockInTime,
                        x.ClockOutTime,
                        x.ClockInAttendanceType,
                        x.ClockOutAttendanceType,
                        InMachine = x.Machine0 != null ? x.Machine0.MachineName : x.ClockInMachineId,
                        OutMachine = x.Machine1 != null ? x.Machine1.MachineName : x.ClockOutMachineId,
                        x.ShiftStartTime,
                        x.ShiftEndTime,
                        x.TotalWorkingHours,
                        x.LateBy,
                        x.EarlyLeaveBy,
                        x.IsOfficialLate,
                        x.Overtime,
                        x.MinimumHoursNote,
                        x.DeductionNote,
                    })
                    .ToListAsync())
                // Several rows for one employee/day can exist — keep the latest, as the other reports do.
                .GroupBy(x => x.EmployeeId)
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.Id).Last());

            // Approved full-day leave for the day — covers days EOD hasn't written a record for yet.
            var _onLeave = (await _dbContext.LeaveDays
                    .AsNoTracking()
                    .Where(x => x.DayStatus == LeaveDayStatus.Approved && x.DayFraction == 1.0m
                             && x.Date >= day && x.Date < nextDay
                             && x.Leave!.MasterEmployeeId.HasValue && _ids.Contains(x.Leave.MasterEmployeeId.Value))
                    .Select(x => x.Leave!.MasterEmployeeId!.Value)
                    .ToListAsync())
                .ToHashSet();

            var _isToday = day == today;
            var _rows = new List<DailyAttendanceRowVM>(_employees.Count);

            foreach (var e in _employees)
            {
                var row = new DailyAttendanceRowVM
                {
                    MasterEmployeeId = e.Id,
                    EmpNo = e.EmpNo.ToString(),
                    EmployeeName = e.FullName ?? "",
                    BranchCode = e.Branch?.BranchCode,
                    BranchName = e.Branch?.BranchName,
                    DepartmentCode = e.DepartmentCode,
                    DepartmentName = e.DepartmentName,
                    DesignationCode = e.DesignationCode,
                    DesignationName = e.DesignationName,
                    LocationName = e.LocationName,
                    LocationCode = e.Code,
                };

                var _policy = HRAttendanceClassifier.ResolvePolicy(e.Id, _rules);
                var _expected = _policy != null ? HRAttendanceClassifier.ResolveWorkingShift(_policy, _rules, day) : null;
                var _notes = new List<string>();

                if (_records.TryGetValue(e.Id, out var r))
                {
                    row.Status = r.AttendanceStatus ?? AttendanceStatus.ABSENT;
                    row.TimeIn = r.ClockInTime?.ToString("HH:mm");
                    row.TimeOut = r.ClockOutTime?.ToString("HH:mm");
                    row.InMachineName = r.ClockInTime == null ? null
                        : r.ClockInAttendanceType == AttandenceType.Software ? "Manual entry" : r.InMachine;
                    row.OutMachineName = r.ClockOutTime == null ? null
                        : r.ClockOutAttendanceType == AttandenceType.Software ? "Manual entry" : r.OutMachine;

                    // The shift stamped on the record is what the day was judged against; a record
                    // without one (an EOD absent/leave row) shows the policy's expected shift.
                    var _start = r.ShiftStartTime ?? _expected?.Start;
                    var _end = r.ShiftStartTime != null ? r.ShiftEndTime : _expected?.End;
                    row.ShiftStart = FormatClock(_start);
                    row.ShiftEnd = FormatClock(_end);

                    // Worked time only means something with both punches.
                    row.WorkedHours = r.ClockInTime != null && r.ClockOutTime != null && r.TotalWorkingHours.HasValue
                        ? Math.Round((decimal)r.TotalWorkingHours.Value.TotalHours, 1)
                        : 0;
                    row.LateMinutes = WholeMinutes(r.LateBy);
                    // Late measured from the real shift start (no grace) — only on a day the record
                    // was judged against a shift (off days / holidays carry none, so no lateness).
                    // A night shift's clock-in can fall after midnight (00:30 = 24:30 from the record's day).
                    var _overnight = HRAttendanceClassifier.IsOvernight(r.ShiftStartTime, r.ShiftEndTime);
                    // An Official Late day is on time everywhere — no late-from-shift either.
                    row.LateFromShiftMinutes = !r.IsOfficialLate && r.ClockInTime != null && r.ShiftStartTime != null
                        ? WholeMinutes((_overnight ? r.ClockInTime.Value - day : r.ClockInTime.Value.TimeOfDay) - r.ShiftStartTime.Value)
                        : 0;
                    row.EarlyMinutes = r.ClockOutTime != null ? WholeMinutes(r.EarlyLeaveBy) : 0;
                    row.OvertimeMinutes = WholeMinutes(r.Overtime);

                    // Still on duty: today's shift, or last night's shift that ends this morning.
                    var _shiftEnds = r.ShiftEndTime.HasValue
                        ? day + r.ShiftEndTime.Value + (_overnight ? TimeSpan.FromDays(1) : TimeSpan.Zero)
                        : (DateTime?)null;
                    var _stillOnDuty = _isToday || (_shiftEnds.HasValue && _shiftEnds.Value > _DateTime.Now());
                    if (r.ClockInTime != null && r.ClockOutTime == null)
                    {
                        row.OnDuty = _stillOnDuty;
                        // The day's own note usually says it already ("Missing clock-out, counted as ...").
                        if (_stillOnDuty)
                            _notes.Add("On duty — not clocked out yet.");
                        else if (r.DeductionNote == null || !r.DeductionNote.Contains("issing clock-out"))
                            _notes.Add("Missing clock-out.");
                    }
                    if (r.ClockInTime == null && r.ClockOutTime != null)
                        _notes.Add("Missing clock-in.");
                    // Same rule as the deduction counters: with "One Penalty Per Day", an early leave
                    // on a day the late arrival is already counted is shown but not counted.
                    row.EarlyNotCounted = row.EarlyMinutes > 0 && (_policy?.OnePenaltyPerDay ?? false)
                        && HRAttendanceClassifier.ArrivalPenalised(r.AttendanceStatus, r.LateBy, r.ClockInTime, r.ClockOutTime);
                    if (row.EarlyMinutes > 0)
                        _notes.Add("Left " + FormatMinutes(row.EarlyMinutes) + " early"
                            + (row.EarlyNotCounted ? " (not counted: the late arrival is already counted for this day)." : "."));
                    if (!string.IsNullOrWhiteSpace(r.MinimumHoursNote)) _notes.Add(r.MinimumHoursNote!);
                    if (!string.IsNullOrWhiteSpace(r.DeductionNote)) _notes.Add(r.DeductionNote!);
                }
                else
                {
                    // No record yet for the day — same fallback order as the EOD engine:
                    // approved leave, then Exempt / Holiday / Weekly-off / Absent from the policy.
                    row.Status = _onLeave.Contains(e.Id)
                        ? AttendanceStatus.LEAVE
                        : ResolveGapStatus(e.Id, DateOnly.FromDateTime(day), _rules);

                    if (row.Status == AttendanceStatus.ABSENT)
                    {
                        row.ShiftStart = FormatClock(_expected?.Start);
                        row.ShiftEnd = FormatClock(_expected?.End);
                        if (_isToday) _notes.Add("No punch yet today.");
                    }
                }

                row.Remarks = _notes.Count > 0 ? string.Join(" ", _notes) : null;
                _rows.Add(row);
            }

            return _statusCodes == null
                ? _rows
                : _rows.Where(x => _statusCodes.Contains(x.Status)).ToList();
        }

        private static string? FormatClock(TimeSpan? t)
            => t.HasValue ? new DateTime(1, 1, 1).Add(t.Value).ToString("HH:mm") : null;

        private static int WholeMinutes(TimeSpan? t)
            => t.HasValue && t.Value > TimeSpan.Zero ? (int)t.Value.TotalMinutes : 0;

        private static string FormatMinutes(int minutes)
            => minutes >= 60 ? (minutes / 60) + "h" + (minutes % 60 > 0 ? " " + (minutes % 60) + "m" : "") : minutes + "m";

        /// <summary>
        /// A day with no EmployeeAttendanceRecord yet (EOD hasn't reached it) still needs a sane
        /// display status — mirror the EOD engine's own priority (Exempt &gt; Holiday &gt; Weekly-off
        /// &gt; Absent) using the employee's real effective policy, rather than a hardcoded guess.
        /// Approved-leave isn't checked here (that's an extra query) — a genuinely elapsed gap day
        /// is a rare EOD-lag case, not the source of truth EOD itself provides once it has run.
        /// </summary>
        /// <summary>An employee in a month-based payroll report (Salary Days, Overtime).</summary>
        private sealed class MonthReportEmployee
        {
            public int Id { get; set; }
            public int EmpNo { get; set; }
            public string? FullName { get; set; }
            public DateTime? JoinDate { get; set; }
            public DateTime? SeparationDate { get; set; }
            public string? DepartmentName { get; set; }
            public string? DesignationName { get; set; }
            public string? LocationName { get; set; }
            public double? Salary { get; set; }
        }

        /// <summary>
        /// Employees for a month-based payroll report — the Employee Attendance Report's scope and
        /// filters (location, employee, department, designation, employment status), over the month.
        /// Salary lives on the branch accounts (it may be split across branches), so the monthly
        /// salary is the total of the active ones.
        /// </summary>
        private async Task<List<MonthReportEmployee>> LoadMonthReportEmployees(SalaryDaysReportParameters p, DateTime monthStart, DateTime monthEnd)
        {
            var _empNos = string.IsNullOrWhiteSpace(p.EmpNo) || p.EmpNo.ToUpper() == Constants.ALLDATA
                ? null
                : p.EmpNo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(s => int.TryParse(s, out _)).Select(int.Parse).ToList();
            var _includeStatuses = ResolveEmployeeStatusFilter(p.EmployeeStatuses);
            var _isDefaultScope = string.IsNullOrWhiteSpace(p.EmployeeStatuses);
            var _locationCodes = ParseCsvCodes(p.LocationCode);
            var _department = string.IsNullOrWhiteSpace(p.DepartmentCode) ? Constants.ALLDATA : p.DepartmentCode;
            var _designation = string.IsNullOrWhiteSpace(p.DesignationCode) ? Constants.ALLDATA : p.DesignationCode;

            return await _dbContext.MasterEmployees.Where(x => x.Status == (int)Common.Status.Active)
                .Where(x => x.JoinDate == null || x.JoinDate < monthEnd)
                .WhereIf(_empNos != null, x => _empNos!.Contains(x.EmpNo))
                .WhereIf(_isDefaultScope, x =>
                    x.ApplicationStatus == null
                    || !EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus)
                    || (x.SeparationDate != null && x.SeparationDate >= monthStart.AddDays(1)))
                .WhereIf(!_isDefaultScope && _includeStatuses != null, x => x.ApplicationStatus == null || _includeStatuses!.Contains(x.ApplicationStatus))
                .WhereIf(_designation.ToUpper() != Constants.ALLDATA, x => x.DesignationCode == _designation)
                .WhereIf(_department.ToUpper() != Constants.ALLDATA, x => x.DepartmentCode == _department)
                .WhereIf(_locationCodes != null, x => x.Location != null && x.Location.Code != null && _locationCodes!.Contains(x.Location.Code))
                .WhereHrAccess(p.AccessScope)
                .OrderBy(x => x.EmpNo)
                .Select(x => new MonthReportEmployee
                {
                    Id = x.Id,
                    EmpNo = x.EmpNo,
                    FullName = x.FullName,
                    JoinDate = x.JoinDate,
                    SeparationDate = x.ApplicationStatus != null && EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus) ? x.SeparationDate : null,
                    DepartmentName = x.Department != null ? x.Department.Description : null,
                    DesignationName = x.Designation != null ? x.Designation.Description : null,
                    LocationName = x.Location != null ? x.Location.Name : null,
                    Salary = x.Employees.Where(e => e.Status == (int)Common.Status.Active).Sum(e => e.Salary),
                })
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Salary Days Report — per employee, how many days of the month are paid:
        /// Salary Days = Base Days − Absent − Unpaid Leave − policy deductions taken from salary.
        /// The month is always 30 days: a full month on staff is 30 whatever its length; a part
        /// month (joined / left inside it) is the calendar days on staff, max 30. Half Days cost
        /// nothing by themselves — only the policy rule ("2 half days = 1 day") deducts, and rule
        /// deductions use the leave balance first. Same employee filters as the other attendance reports.
        /// </summary>
        public async Task<List<SalaryDaysReportRowVM>> GetSalaryDaysReport(SalaryDaysReportParameters p)
        {
            var _monthStart = new DateTime(p.Month.Year, p.Month.Month, 1);
            var _monthEnd = _monthStart.AddMonths(1);   // exclusive
            var _daysInMonth = DateTime.DaysInMonth(_monthStart.Year, _monthStart.Month);
            var _today = _DateTime.Now().Date;
            var _monthInProgress = _today < _monthEnd;

            var _employees = await LoadMonthReportEmployees(p, _monthStart, _monthEnd);
            var _ids = _employees.Select(x => x.Id).ToList();
            if (_ids.Count == 0)
                return new List<SalaryDaysReportRowVM>();

            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(_dbContext, _ids, _monthStart, _monthEnd.AddDays(-1));

            // One status per employee per day (the latest row, same pick as the other reports).
            var _statusByDay = (await _dbContext.EmployeeAttendanceRecords
                    .Where(x => x.MasterEmployeeId.HasValue && _ids.Contains(x.MasterEmployeeId.Value)
                             && x.AttendanceDate >= _monthStart && x.AttendanceDate < _monthEnd)
                    .Select(x => new { x.Id, EmployeeId = x.MasterEmployeeId!.Value, x.AttendanceDate, x.AttendanceStatus })
                    .AsNoTracking()
                    .ToListAsync())
                .GroupBy(x => (x.EmployeeId, Day: x.AttendanceDate.Date))
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.Id).Last().AttendanceStatus);

            // Approved leave days of the month (half-day leave = 0.5), split paid / unpaid.
            var _leaveDays = await _dbContext.LeaveDays
                .Where(x => x.DayStatus == LeaveDayStatus.Approved
                         && x.Date >= _monthStart && x.Date < _monthEnd
                         && x.Leave!.MasterEmployeeId.HasValue && _ids.Contains(x.Leave.MasterEmployeeId.Value))
                .Select(x => new { EmployeeId = x.Leave!.MasterEmployeeId!.Value, Day = x.Date, x.DayFraction, x.IsPaid })
                .AsNoTracking()
                .ToListAsync();
            var _leaveDaySet = _leaveDays.Select(x => (x.EmployeeId, x.Day.Date)).ToHashSet();

            // Before go-live the rules count nothing — unless HR previews them to compare with the old software.
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            DateTime? _goLiveDate = _liveFrom.HasValue && _liveFrom.Value > _monthStart ? _liveFrom.Value : null;
            var _preview = p.PreviewRules && _goLiveDate.HasValue;
            var _deductions = await attendanceEODRepo.GetMonthDeductions(_ids, _monthStart, _preview);

            // Detail popup only (one employee): each day's punches and the classification note. The rule
            // note comes from the deduction maths above (same words as ESS), so a preview month has it too.
            var _dayRecs = !p.IncludeDays ? null : (await _dbContext.EmployeeAttendanceRecords
                    .Where(x => x.MasterEmployeeId.HasValue && _ids.Contains(x.MasterEmployeeId.Value)
                             && x.AttendanceDate >= _monthStart && x.AttendanceDate < _monthEnd)
                    .Select(x => new
                    {
                        x.Id, EmployeeId = x.MasterEmployeeId!.Value, x.AttendanceDate, x.ClockInTime, x.ClockOutTime,
                        x.LateBy, x.EarlyLeaveBy, x.TotalWorkingHours, x.MinimumHoursNote, x.ShiftStartTime, x.ShiftEndTime,
                    })
                    .AsNoTracking()
                    .ToListAsync())
                .GroupBy(x => (x.EmployeeId, Day: x.AttendanceDate.Date))
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.Id).Last());

            var _rows = new List<SalaryDaysReportRowVM>(_employees.Count);
            foreach (var e in _employees)
            {
                bool OnStaff(DateTime d) => (e.JoinDate == null || e.JoinDate.Value.Date <= d)
                                         && (e.SeparationDate == null || d < e.SeparationDate.Value.Date);

                var row = new SalaryDaysReportRowVM
                {
                    MasterEmployeeId = e.Id,
                    EmpNo = e.EmpNo.ToString(),
                    EmployeeName = e.FullName ?? "",
                    LocationName = e.LocationName,
                    DepartmentName = e.DepartmentName,
                    DesignationName = e.DesignationName,
                    PolicyName = HRAttendanceClassifier.ResolvePolicy(e.Id, _rules)?.Name?.Trim(),
                    MonthInProgress = _monthInProgress,
                    GoLiveDate = _goLiveDate,
                    RulesPreview = _preview,
                };

                var _absentDates = new List<DateTime>();
                var _myLeave = _leaveDays.Where(x => x.EmployeeId == e.Id && OnStaff(x.Day.Date)).ToList();
                var _dedNotes = _deductions.TryGetValue(e.Id, out var _dd) ? _dd.DayNotes : null;

                for (var d = _monthStart; d < _monthEnd; d = d.AddDays(1))
                {
                    void Day(string status, string? note = null)
                    {
                        if (p.IncludeDays) row.Days.Add(new SalaryDaysDayVM { Date = d, Status = status, Note = note });
                    }

                    if (!OnStaff(d)) { Day("NE", "Not on staff"); continue; }
                    row.DaysOnStaff++;
                    if (d > _today) { Day("-"); continue; }        // not reached yet
                    if (_leaveDaySet.Contains((e.Id, d)))           // counted from the leave days below
                    {
                        var _l = _myLeave.Where(x => x.Day.Date == d).ToList();
                        Day(AttendanceStatus.LEAVE, string.Join(" ", _l.Select(x =>
                            (x.DayFraction < 1m ? "Half day " : "") + (x.IsPaid ? "paid leave." : "unpaid leave."))));
                        continue;
                    }

                    var _status = _statusByDay.TryGetValue((e.Id, d), out var s) && s != null
                        ? s
                        : ResolveGapStatus(e.Id, DateOnly.FromDateTime(d), _rules);
                    switch (_status)
                    {
                        case AttendanceStatus.PRESENT: row.Present++; break;
                        case AttendanceStatus.LATE: row.Late++; break;
                        case AttendanceStatus.HALF_DAY: row.HalfDay++; break;
                        case AttendanceStatus.ABSENT: row.Absent++; _absentDates.Add(d); break;
                        case AttendanceStatus.WEEK_END:
                        case AttendanceStatus.HOLIDAY: row.OffDays++; break;
                        case AttendanceStatus.EXEMPT: row.Exempt++; break;
                    }
                    if (_dayRecs == null) continue;
                    var _rec = _dayRecs.TryGetValue((e.Id, d), out var _r) ? _r : null;
                    var _ruleNote = _dedNotes != null && _dedNotes.TryGetValue(d, out var _rn) ? _rn : null;
                    _ruleNote ??= _rec == null ? null : HRAttendanceClassifier.MissingPunchRemark(d, _status, _rec.ClockInTime, _rec.ClockOutTime,
                        _rec.ShiftStartTime, _rec.ShiftEndTime, _liveFrom, _rec.EarlyLeaveBy);
                    var _note = string.Join(" ", new[] { _rec?.MinimumHoursNote, _ruleNote }.Where(n => !string.IsNullOrWhiteSpace(n)));
                    row.Days.Add(new SalaryDaysDayVM
                    {
                        Date = d,
                        Status = _status ?? "",
                        Note = _note.Length > 0 ? _note : null,
                        In = _rec?.ClockInTime?.ToString("HH:mm"),
                        Out = _rec?.ClockOutTime?.ToString("HH:mm"),
                        LateMinutes = WholeMinutes(_rec?.LateBy),
                        EarlyMinutes = WholeMinutes(_rec?.EarlyLeaveBy),
                        WorkedHours = _rec?.ClockInTime != null && _rec.ClockOutTime != null && _rec.TotalWorkingHours.HasValue
                            ? Math.Round((decimal)_rec.TotalWorkingHours.Value.TotalHours, 1) : 0,
                    });
                }

                foreach (var l in _myLeave)
                {
                    if (l.IsPaid) row.PaidLeave += l.DayFraction;
                    else row.UnpaidLeave += l.DayFraction;
                }

                // 30-day month: a full month on staff is 30 whatever its length.
                row.BaseDays = row.DaysOnStaff == _daysInMonth ? 30 : Math.Min(row.DaysOnStaff, 30);
                row.NotEmployedDays = 30 - row.BaseDays;

                if (_deductions.TryGetValue(e.Id, out var _ded))
                {
                    row.EarlyCount = _ded.EarlyCount;
                    row.MissingPunchCount = _ded.MissingPunchCount;
                    row.RuleDeductionDays = _ded.RuleDays;
                    row.FromLeaveBalance = _ded.FromLeaveBalance;
                    row.FromSalary = _ded.FromSalary;
                    row.Notes.AddRange(_ded.Reasons);
                    row.Deductions.AddRange(_ded.Items);
                }

                // Absent and unpaid leave cost a day each, straight from salary (no policy rule involved).
                if (row.Absent > 0)
                    row.Deductions.Add(new SalaryDaysDeductionItemVM
                    {
                        Counter = "Absent", Label = "Absent", Occurrences = row.Absent, RuleText = "Each = 1 day",
                        Source = "salary", Days = row.Absent, Dates = _absentDates,
                    });
                if (row.UnpaidLeave > 0)
                    row.Deductions.Add(new SalaryDaysDeductionItemVM
                    {
                        Counter = "UnpaidLeave", Label = "Unpaid Leave", Occurrences = row.UnpaidLeave,
                        RuleText = "Each day = 1 day (half day = 0.5)", Source = "salary", Days = row.UnpaidLeave,
                        Dates = _myLeave.Where(x => !x.IsPaid).Select(x => x.Day.Date).Distinct().OrderBy(x => x).ToList(),
                    });
                // The list only needs the day counts; the dates go to the detail popup.
                if (!p.IncludeDays)
                    row.Deductions = row.Deductions.Select(x => new SalaryDaysDeductionItemVM
                    {
                        Counter = x.Counter, Label = x.Label, Occurrences = x.Occurrences,
                        RuleText = x.RuleText, Source = x.Source, Days = x.Days,
                    }).ToList();

                row.SalaryDays = Math.Max(0m, row.BaseDays - row.Absent - row.UnpaidLeave - row.FromSalary);

                if (e.JoinDate.HasValue && e.JoinDate.Value >= _monthStart && e.JoinDate.Value < _monthEnd)
                    row.Notes.Insert(0, $"Joined on {e.JoinDate.Value:dd MMM yyyy}.");
                if (e.SeparationDate.HasValue && e.SeparationDate.Value >= _monthStart && e.SeparationDate.Value < _monthEnd)
                    row.Notes.Insert(0, $"Left on {e.SeparationDate.Value:dd MMM yyyy}.");

                if (e.Salary.HasValue && e.Salary.Value > 0)
                {
                    row.MonthlySalary = (decimal)e.Salary.Value;
                    row.PayableSalary = Math.Round(row.MonthlySalary.Value / 30m * row.SalaryDays, 0);
                }

                _rows.Add(row);
            }

            return _rows;
        }

        /// <summary>
        /// Overtime Report — per employee, the month's payable overtime and what it is worth.
        /// Working day: the overtime saved on the record (time after the real shift end; arriving
        /// early never counts) minus the policy's "Overtime Starts After" minutes. Weekly off /
        /// holiday: all time worked counts. The policy's daily cap applies to every day. Only employees
        /// ticked "Overtime Allowed" on Master Employee are listed (overtime is per employee; the policy
        /// supplies the rules). Same employee filters as the Salary Days Report.
        /// </summary>
        public async Task<List<OvertimeReportRowVM>> GetOvertimeReport(OvertimeReportParameters p)
        {
            var _monthStart = new DateTime(p.Month.Year, p.Month.Month, 1);
            var _monthEnd = _monthStart.AddMonths(1);   // exclusive
            var _monthInProgress = _DateTime.Now().Date < _monthEnd;

            var _employees = await LoadMonthReportEmployees(p, _monthStart, _monthEnd);
            var _ids = _employees.Select(x => x.Id).ToList();
            if (_ids.Count == 0)
                return new List<OvertimeReportRowVM>();

            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(_dbContext, _ids, _monthStart, _monthEnd.AddDays(-1));

            // One record per employee per day (the latest row, same pick as the other reports).
            var _records = (await _dbContext.EmployeeAttendanceRecords
                    .Where(x => x.MasterEmployeeId.HasValue && _ids.Contains(x.MasterEmployeeId.Value)
                             && x.AttendanceDate >= _monthStart && x.AttendanceDate < _monthEnd)
                    .Select(x => new
                    {
                        x.Id,
                        EmployeeId = x.MasterEmployeeId!.Value,
                        x.AttendanceDate,
                        x.AttendanceStatus,
                        x.ShiftEndTime,
                        x.ClockInTime,
                        x.ClockOutTime,
                        x.Overtime,
                        x.TotalWorkingHours,
                    })
                    .AsNoTracking()
                    .ToListAsync())
                .GroupBy(x => (x.EmployeeId, Day: x.AttendanceDate.Date))
                .Select(g => g.OrderBy(r => r.Id).Last())
                .GroupBy(x => x.EmployeeId)
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.AttendanceDate).ToList());

            static int Minutes(TimeSpan? t) => t.HasValue && t.Value > TimeSpan.Zero ? (int)t.Value.TotalMinutes : 0;

            var _rows = new List<OvertimeReportRowVM>(_employees.Count);
            foreach (var e in _employees)
            {
                var _policy = HRAttendanceClassifier.ResolvePolicy(e.Id, _rules);
                var row = new OvertimeReportRowVM
                {
                    MasterEmployeeId = e.Id,
                    EmpNo = e.EmpNo.ToString(),
                    EmployeeName = e.FullName ?? "",
                    LocationName = e.LocationName,
                    DepartmentName = e.DepartmentName,
                    DesignationName = e.DesignationName,
                    PolicyName = _policy?.Name?.Trim(),
                    OvertimeAllowed = HRAttendanceClassifier.IsOvertimeAllowed(e.Id, _policy, _rules),
                    StartsAfterMinutes = _policy?.MinOvertimeUnitMinutes ?? 0,
                    MaxPerDayMinutes = _policy?.MaxOvertimeMinutesPerDay ?? 0,
                    MonthInProgress = _monthInProgress,
                };

                // Not ticked for overtime on Master Employee => not on the overtime sheet at all.
                if (!row.OvertimeAllowed)
                    continue;

                // Hourly rate from the policy's own shift length (night shifts included).
                if (e.Salary.HasValue && e.Salary.Value > 0)
                {
                    row.MonthlySalary = (decimal)e.Salary.Value;
                    if (_policy?.ShiftStartTime is TimeSpan _s && _policy.ShiftEndTime is TimeSpan _en && _s != _en)
                    {
                        var _shiftHours = (decimal)(_en > _s ? _en - _s : _en + TimeSpan.FromDays(1) - _s).TotalHours;
                        row.HourlyRate = Math.Round(row.MonthlySalary.Value / 30m / _shiftHours, 2);
                    }
                }

                if (row.OvertimeAllowed && _records.TryGetValue(e.Id, out var _days))
                {
                    foreach (var r in _days)
                    {
                        if (r.AttendanceStatus == AttendanceStatus.LEAVE || r.AttendanceStatus == AttendanceStatus.EXEMPT)
                            continue;

                        var _day = r.AttendanceDate.Date;
                        // Working day or not is decided by the policy calendar, not by a blank shift on the row.
                        var _isWorkingDay = HRAttendanceClassifier.ResolveWorkingShift(_policy!, _rules, _day) != null;

                        int _raw, _payable;
                        string _type;
                        decimal _rate;
                        string? _note = null;
                        if (_isWorkingDay)
                        {
                            _raw = Minutes(r.Overtime);
                            _payable = Math.Max(0, _raw - row.StartsAfterMinutes);
                            _type = "Working day";
                            _rate = _policy!.OvertimeRateWorkingDay;
                            if (_raw > 0 && row.StartsAfterMinutes > 0)
                                _note = _payable == 0
                                    ? $"Stayed {_raw} min, overtime starts after {row.StartsAfterMinutes} min."
                                    : $"First {row.StartsAfterMinutes} min not paid.";
                        }
                        else
                        {
                            if (!r.ClockInTime.HasValue || !r.ClockOutTime.HasValue)
                                continue;
                            _raw = Minutes(r.TotalWorkingHours);
                            _payable = _raw;
                            var _holiday = HRPolicyCalendar.IsHoliday(_day, _rules.Holidays);
                            _type = _holiday ? "Holiday" : "Weekly off";
                            _rate = _holiday ? _policy!.OvertimeRateHoliday : _policy!.OvertimeRateOffDay;
                            _note = "Worked on a day off, all time worked counts.";
                        }

                        if (_raw <= 0)
                            continue;

                        if (row.MaxPerDayMinutes > 0 && _payable > row.MaxPerDayMinutes)
                        {
                            _payable = row.MaxPerDayMinutes;
                            _note = (_note == null ? "" : _note + " ") + $"Capped at {row.MaxPerDayMinutes} min a day.";
                        }

                        row.RawMinutes += _raw;
                        row.PayableMinutes += _payable;
                        row.WeightedMinutes += _payable * _rate;
                        if (_payable > 0) row.OvertimeDays++;
                        if (_type == "Working day") row.WorkingDayMinutes += _payable;
                        else if (_type == "Holiday") row.HolidayMinutes += _payable;
                        else row.OffDayMinutes += _payable;

                        row.Days.Add(new OvertimeDayVM
                        {
                            Date = _day,
                            DayType = _type,
                            ShiftEnd = _isWorkingDay ? r.ShiftEndTime : null,
                            ClockOut = r.ClockOutTime,
                            RawMinutes = _raw,
                            PayableMinutes = _payable,
                            Rate = _rate,
                            Note = _note,
                        });
                    }
                }

                if (row.HourlyRate.HasValue)
                    row.Amount = Math.Round(row.WeightedMinutes / 60m * row.HourlyRate.Value, 0);

                _rows.Add(row);
            }

            return _rows;
        }

        private static string ResolveGapStatus(int masterEmployeeId, DateOnly date, HRAttendanceClassifier.DayClassificationRules rules)
        {
            var policy = HRAttendanceClassifier.ResolvePolicy(masterEmployeeId, rules);
            if (policy == null)
                return AttendanceStatus.ABSENT;

            if (!policy.AttendanceRequired)
                return AttendanceStatus.EXEMPT;

            var dateTime = date.ToDateTime(TimeOnly.MinValue);

            if (HRPolicyCalendar.IsHoliday(dateTime, rules.Holidays))
                return AttendanceStatus.HOLIDAY;

            var window = HRPolicyCalendar.PickWindow(rules.Windows, policy.Id, dateTime);
            var offs = HRPolicyCalendar.EffectiveOffs(policy, window);
            return HRPolicyCalendar.IsFullWeeklyOff(dateTime, offs) ? AttendanceStatus.WEEK_END : AttendanceStatus.ABSENT;
        }

        /// <summary>
        /// Day-by-day attendance detail for a single employee over the requested range.
        /// Mirrors <see cref="GetAttendanceSummaryReport"/> (holiday/Sunday handling, future-date
        /// dashes, absences for elapsed days) but returns the richer per-day detail rows.
        /// </summary>
        public async Task<dynamic> GetEmployeeAttendanceReport(AttendanceReportParameters attendanceReportParameters)
        {
            var fromDate = attendanceReportParameters.From.Date;
            var toDate = attendanceReportParameters.To.Date;

            var totalDays = (toDate - fromDate).Days + 1;
            var _locationCodes = ParseCodeList(attendanceReportParameters.LocationCode);
            // Resolve the single employee (identified by EmpNo) to stamp code/branch on every row.
            // One correlated subquery pulls the related Employee's code/branch in a single pass.
            var _includeStatuses = ResolveEmployeeStatusFilter(attendanceReportParameters.EmployeeStatuses);

            var employee = await _dbContext.MasterEmployees
                      .Where(x => x.Status == (int)Common.Status.Active)
                      .Where(x => x.EmpNo.ToString() == attendanceReportParameters.EmpNo)
                      // Employment status: a separated employee opens empty unless explicitly included.
                      .WhereIf(_includeStatuses != null, x => x.ApplicationStatus == null || _includeStatuses!.Contains(x.ApplicationStatus))
                      .WhereIf(_locationCodes != null, x => x.Location != null && x.Location.Code != null && _locationCodes!.Contains(x.Location.Code))
                      .WhereHrAccess(attendanceReportParameters.AccessScope)
                      .Select(x => new
                      {
                          x.Id,
                          x.EmpNo,
                          x.PolicyId,
                          Employee = x.Employees
                              .OrderBy(e => e.Id)
                              .Select(e => new { e.Code, e.BranchCode })
                              .FirstOrDefault()
                      })
                      .FirstOrDefaultAsync();

            // Unknown / inactive employee -> empty report rather than a failure.
            if (employee == null)
                return new List<EmployeeAttendanceDetailReport>();

            var employeeCode = employee.Employee?.Code;
            var branchCode = employee.Employee?.BranchCode;

            // Same classifier the EOD engine uses — see ResolveGapStatus below.
            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(
                _dbContext, new List<int> { employee.Id }, fromDate, toDate);

            //Get this Employee's Attendance Data in the range — joined by the real
            // MasterEmployees.Id, not EmpNo (see GetAttendanceSummaryReport for why).
            var _attendanceRecords = await dbContext.EmployeeAttendanceRecords
                      .Where(x => x.MasterEmployeeId == employee.Id)
                      .Where(x => x.AttendanceDate >= fromDate && x.AttendanceDate < toDate.AddDays(1))
                      .Select(x => new
                      {
                          x.Id,
                          x.AttendanceDate,
                          x.AttendanceStatus,
                          x.ClockInAllowedTime,
                          x.ShiftStartTime,
                          x.ShiftEndTime,
                          x.ClockInTime,
                          x.ClockOutAllowedTime,
                          x.ClockOutTime,
                          x.LateBy,
                          x.EarlyLeaveBy,
                          x.Overtime,
                          x.TotalWorkingHours,
                          x.IsLate,
                          x.IsOvertime,
                          x.DeductionNote,
                          x.MinimumHoursNote,
                          x.ChangeLogs
                      })
                      .ToListAsync();

            // Multiple rows can exist for the same day; keep the last one.
            var _attendanceData = _attendanceRecords
                      .GroupBy(x => DateOnly.FromDateTime(x.AttendanceDate))
                      .ToDictionary(g => g.Key, g => g.Last());

            var today = DateOnly.FromDateTime(_DateTime.Now());
            var _liveFrom = await HRGoLive.GetDate(_dbContext);

            List<EmployeeAttendanceDetailReport> _employeeAttendanceData = new(totalDays);

            for (int i = 0; i < totalDays; i++)
            {
                var date = DateOnly.FromDateTime(fromDate.AddDays(i));

                if (_attendanceData.TryGetValue(date, out var attendanceRecord))
                {
                    _employeeAttendanceData.Add(new EmployeeAttendanceDetailReport
                    {
                        Id = attendanceRecord.Id,
                        EmployeeCode = employeeCode,
                        BranchCode = branchCode,
                        AttendanceDate = date,
                        AttendanceStatus = attendanceRecord.AttendanceStatus ?? AttendanceStatus.ABSENT,
                        AllowedClockInTime = attendanceRecord.ClockInAllowedTime,
                        ShiftStartTime = attendanceRecord.ShiftStartTime,
                        ShiftEndTime = attendanceRecord.ShiftEndTime,
                        ClockInTime = attendanceRecord.ClockInTime,
                        // Read the value HRAttendanceClassifier already computed at punch/EOD time
                        // instead of re-deriving it here against a second, possibly stale policy read.
                        Late = attendanceRecord.LateBy,
                        AllowedClockOutTime = attendanceRecord.ClockOutAllowedTime,
                        ClockOutTime = attendanceRecord.ClockOutTime,
                        EarlyLeaveBy = attendanceRecord.EarlyLeaveBy,
                        Overtime = attendanceRecord.Overtime,
                        TotalWorkingHours = attendanceRecord.TotalWorkingHours,
                        IsLate = attendanceRecord.IsLate,
                        IsOvertime = attendanceRecord.IsOvertime,
                        DeductionNote = !string.IsNullOrWhiteSpace(attendanceRecord.DeductionNote)
                            ? attendanceRecord.DeductionNote
                            : HRAttendanceClassifier.MissingPunchRemark(attendanceRecord.AttendanceDate, attendanceRecord.AttendanceStatus,
                                attendanceRecord.ClockInTime, attendanceRecord.ClockOutTime, attendanceRecord.ShiftStartTime, attendanceRecord.ShiftEndTime, _liveFrom, attendanceRecord.EarlyLeaveBy),
                        MinimumHoursNote = attendanceRecord.MinimumHoursNote,
                        ChangeLogs = attendanceRecord.ChangeLogs?.Select(x => new ChangeLogVM
                        {
                            UpdatedBy = x.UpdatedBy,
                            DateTime = x.DateTime,
                            Details = x.Details.Select(d => new ChangeLogDetailVM
                            {
                                VariableName = d.VariableName,
                                OldValue = d.OldValue,
                                NewValue = d.NewValue,
                                Type = d.Type,
                                Reference = d.Reference,
                                EntryType = d.EntryType,
                                Info = d.Info,
                            }).ToList()
                        }).ToList()
                    });
                    continue;
                }

                if (date > today)
                {
                    // Future dates haven't occurred yet.
                    _employeeAttendanceData.Add(new EmployeeAttendanceDetailReport
                    {
                        EmployeeCode = employeeCode,
                        BranchCode = branchCode,
                        AttendanceDate = date,
                        AttendanceStatus = "-"
                    });
                    continue;
                }

                // No EOD-created record yet for this elapsed day — see ResolveGapStatus.
                var gapStatus = ResolveGapStatus(employee.Id, date, _rules);
                _employeeAttendanceData.Add(new EmployeeAttendanceDetailReport
                {
                    EmployeeCode = employeeCode,
                    BranchCode = branchCode,
                    AttendanceDate = date,
                    AttendanceStatus = gapStatus,
                    HolidayName = gapStatus == AttendanceStatus.HOLIDAY ? "HOLIDAY"
                                : gapStatus == AttendanceStatus.WEEK_END ? "WEEK OFF"
                                : null
                });
            }

            return _employeeAttendanceData;
        }

        private static TimeSpan? CalculateLate(DateTime? clockInTime, TimeSpan? shiftStart, TimeSpan grace)
        {
            if (!clockInTime.HasValue || !shiftStart.HasValue)
                return null;

            var lateBy = clockInTime.Value.TimeOfDay - (shiftStart.Value + grace);

            return lateBy > TimeSpan.Zero ? lateBy : null;
        }

    }
}
