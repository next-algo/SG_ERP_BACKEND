using ERP.Common;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository
{
    public interface IAttendanceRecordRepo
    {
        public Task<IEnumerable<AttendanceLog>> Insert(IEnumerable<AttendanceLog> entities);
        public Task<EmployeeAttendanceRecord?> Update(EmployeeAttendanceRecord entity);
        public Task<(IEnumerable<EmployeeAttendanceRecord> List, int TotalCount)> GetAllAttendanceRecords(QueryParameters queryParameters);
        public Task<(IEnumerable<AttendanceLog> List, int TotalCount)> GetAllAttendanceLogs(QueryParameters queryParameters);
        public Task<dynamic> GetAttendanceSummaryReport(AttendanceReportParameters attendanceReportParameters);
        public Task<dynamic> GetEmployeeAttendanceReport(AttendanceReportParameters attendanceReportParameters);
        public Task<List<DailyAttendanceRowVM>> GetDailyAttendanceReport(DailyAttendanceParameters parameters);
        public Task<List<SalaryDaysReportRowVM>> GetSalaryDaysReport(SalaryDaysReportParameters parameters);
        public Task<List<OvertimeReportRowVM>> GetOvertimeReport(OvertimeReportParameters parameters);
        public Task<List<Dictionary<string, int>>> GetCounts(QueryParameters queryParameters);
        public Task<List<Att2000PunchVM>> GetAttendanceLogsForAtt2000(QueryParameters queryParameters);
    }
}
