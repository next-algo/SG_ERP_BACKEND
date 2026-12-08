using ERP.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface IAttendanceRecordService
    {
        public Task<IEnumerable<AttendanceLogVM>> Insert(AttendanceLogBulkVM bulk);
        public Task<EmployeeAttendanceRecordVM> Update(EmployeeAttendanceRecordVM entity);
        public Task<(IEnumerable<EmployeeAttendanceRecordVM> List, int TotalCount)> GetAllAttendanceRecords(QueryParameters queryParameters);
        public Task<(IEnumerable<AttendanceLogVM> List, int TotalCount)> GetAllAttendanceLogs(QueryParameters queryParameters);
        public Task<dynamic> GetAttendanceSummaryReport(AttendanceReportParameters attendanceReportParameters);
        public Task<dynamic> GetEmployeeAttendanceReport(AttendanceReportParameters attendanceReportParameters);
        public Task<List<DailyAttendanceRowVM>> GetDailyAttendanceReport(DailyAttendanceParameters parameters);
        public Task<List<SalaryDaysReportRowVM>> GetSalaryDaysReport(SalaryDaysReportParameters parameters);
        public Task<List<OvertimeReportRowVM>> GetOvertimeReport(OvertimeReportParameters parameters);
        public Task<List<Dictionary<string, int>>> GetCounts(QueryParameters queryParameters);
        /// <summary>The filtered logs as an att2000.mdb file for the old ZKTeco software.</summary>
        public Task<byte[]> ExportAtt2000(QueryParameters queryParameters);
    }
}
