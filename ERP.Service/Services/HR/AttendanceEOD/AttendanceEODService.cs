using AutoMapper;
using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services.HR
{
    public class AttendanceEODService : IAttendanceEODService
    {
        private readonly IAttendanceEODRepo _attendanceEODRepo;
        private readonly IMapper _mapper;

        public AttendanceEODService(IAttendanceEODRepo attendanceEODRepo, IMapper mapper)
        {
            _attendanceEODRepo = attendanceEODRepo;
            _mapper = mapper;
        }

        public Task<AttendanceEODResultVM> RunDayClose(DateTime? date, string? actedBy)
            => _attendanceEODRepo.RunDayClose(date, actedBy);

        public Task<ReclassifyResultVM> ReclassifyRange(DateTime from, DateTime to, int? masterEmployeeId, string? actedBy,
            string? departmentCodes = null, string? designationCodes = null, string? locationCodes = null)
            => _attendanceEODRepo.ReclassifyRange(from, to, masterEmployeeId, actedBy, departmentCodes, designationCodes, locationCodes);

        public Task<List<DayCloseStatusVM>> GetDayCloseStatus(DateTime from, DateTime to)
            => _attendanceEODRepo.GetDayCloseStatus(from, to);

        public async Task<List<AttendanceSalaryDeductionVM>> GetPendingSalaryDeductions(int masterEmployeeId)
            => _mapper.Map<List<AttendanceSalaryDeductionVM>>(await _attendanceEODRepo.GetPendingSalaryDeductions(masterEmployeeId));

        public Task<List<AttendanceCounterStatusVM>> GetCounterStatus(int masterEmployeeId)
            => _attendanceEODRepo.GetCounterStatus(masterEmployeeId);
    }
}
