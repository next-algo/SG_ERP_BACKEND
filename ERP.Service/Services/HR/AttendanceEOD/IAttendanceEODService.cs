using ERP.Common;

namespace ERP.Service.Services.HR
{
    public interface IAttendanceEODService
    {
        Task<AttendanceEODResultVM> RunDayClose(DateTime? date, string? actedBy);
        Task<ReclassifyResultVM> ReclassifyRange(DateTime from, DateTime to, int? masterEmployeeId, string? actedBy,
            string? departmentCodes = null, string? designationCodes = null, string? locationCodes = null);
        Task<List<DayCloseStatusVM>> GetDayCloseStatus(DateTime from, DateTime to);
        Task<List<AttendanceSalaryDeductionVM>> GetPendingSalaryDeductions(int masterEmployeeId);
        Task<List<AttendanceCounterStatusVM>> GetCounterStatus(int masterEmployeeId);
    }
}
