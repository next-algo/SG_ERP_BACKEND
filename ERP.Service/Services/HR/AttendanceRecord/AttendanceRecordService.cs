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
    public class AttendanceRecordService(IMapper _mapper, IAttendanceRecordRepo _attendanceLogRepo) : IAttendanceRecordService
    {
        private readonly IMapper mapper = _mapper;
        private readonly IAttendanceRecordRepo attendanceLogRepo = _attendanceLogRepo;

        public async Task<IEnumerable<AttendanceLogVM>> Insert(AttendanceLogBulkVM bulk)
        {
            // Flatten the device payload: apply the header (MachineId / Source)
            // to every punch and stamp the audit user.
            var _entities = bulk.Punches.Select(punch =>
            {
                var _Entity = mapper.Map<AttendanceLog>(punch);
                _Entity.MachineId = bulk.MachineId;
                _Entity.CreatedBy = bulk.UserName;

                // The device payload carries no Type; anything posted with a MachineId is a machine punch.
                if (string.IsNullOrEmpty(_Entity.Type))
                    _Entity.Type = string.IsNullOrEmpty(bulk.MachineId) ? AttandenceType.Software : AttandenceType.Machine;

                return _Entity;
            }).ToList();

            var _result = await attendanceLogRepo.Insert(_entities);

            return mapper.Map<IEnumerable<AttendanceLogVM>>(_result);
        }

        public async Task<EmployeeAttendanceRecordVM> Update(EmployeeAttendanceRecordVM entity)
        {
            var _Entity = mapper.Map<EmployeeAttendanceRecord>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return mapper.Map<EmployeeAttendanceRecordVM>(await attendanceLogRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<EmployeeAttendanceRecordVM> List, int TotalCount)> GetAllAttendanceRecords(QueryParameters queryParameters)
        {
            var (items, totalCount) = await attendanceLogRepo.GetAllAttendanceRecords(queryParameters);
            return (mapper.Map<IEnumerable<EmployeeAttendanceRecordVM>>(items), totalCount);
        }
        public async Task<(IEnumerable<AttendanceLogVM> List, int TotalCount)> GetAllAttendanceLogs(QueryParameters queryParameters)
        {
            var (items, totalCount) = await attendanceLogRepo.GetAllAttendanceLogs(queryParameters);
            return (mapper.Map<IEnumerable<AttendanceLogVM>>(items), totalCount);
        }
        public async Task<dynamic> GetAttendanceSummaryReport(AttendanceReportParameters attendanceReportParameters)
        {
            return await attendanceLogRepo.GetAttendanceSummaryReport(attendanceReportParameters);
        }
        public async Task<dynamic> GetEmployeeAttendanceReport(AttendanceReportParameters attendanceReportParameters)
        {
            return await attendanceLogRepo.GetEmployeeAttendanceReport(attendanceReportParameters);
        }

        public Task<List<DailyAttendanceRowVM>> GetDailyAttendanceReport(DailyAttendanceParameters parameters)
            => attendanceLogRepo.GetDailyAttendanceReport(parameters);

        public Task<List<SalaryDaysReportRowVM>> GetSalaryDaysReport(SalaryDaysReportParameters parameters)
            => attendanceLogRepo.GetSalaryDaysReport(parameters);

        public Task<List<OvertimeReportRowVM>> GetOvertimeReport(OvertimeReportParameters parameters)
            => attendanceLogRepo.GetOvertimeReport(parameters);
        public async Task<List<Dictionary<string, int>>> GetCounts(QueryParameters queryParameters)
        {
            return await attendanceLogRepo.GetCounts(queryParameters);
        }

        public async Task<byte[]> ExportAtt2000(QueryParameters queryParameters)
            => await Att2000Export.Build(await attendanceLogRepo.GetAttendanceLogsForAtt2000(queryParameters));
    }
}
