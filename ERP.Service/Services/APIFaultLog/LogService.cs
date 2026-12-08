using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service
{
    public class LogService : ILogService
    {
        private readonly ILogRepo _logRepo;
        private readonly IMapper _mapper;

        public LogService(ILogRepo aPIFaultLogRepo, IMapper mapper)
        {
            _logRepo = aPIFaultLogRepo;
            _mapper = mapper;
        }
        public async Task Insert_API_Faults(APIFaultLog log)
        {
            // Login, create/update user and password screens send passwords in the request
            // body that is logged here. Mask them before saving — and on the same object, so
            // the copy broadcast to the API log screen afterwards is masked too.
            log.Data = MaskPasswords(log.Data);
            await _logRepo.Insert_API_Faults(log);
        }

        private static readonly System.Text.RegularExpressions.Regex _passwordField = new(
            "(\"[^\"]*password[^\"]*\"\\s*:\\s*)\"(?:[^\"\\\\]|\\\\.)*\"",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>Every JSON string property whose name contains "password" (Password, OldPassword, NewPassword…) → "***".</summary>
        public static string? MaskPasswords(string? json)
        {
            if (string.IsNullOrEmpty(json) || json.IndexOf("password", StringComparison.OrdinalIgnoreCase) < 0)
                return json;

            return _passwordField.Replace(json, "$1\"***\"");
        }
        public async Task<dynamic> GetAPIFaultReport(DateTime From, DateTime To)
        {
            return await _logRepo.GetAPIFaultReport(From, To);
        }

        public async Task Insert_UserActivityLog(UserActivityLog log)
        {
            await _logRepo.Insert_UserActivityLog(log);
        }

        public async Task<dynamic> GetUserLogs(UserActivityLogQueryVM queryVM)
        {
            return _mapper.Map<List<UserActivityLogVM>>(await _logRepo.GetUserLogs(queryVM));
        }

        public async Task<dynamic> Fault_API_Log_Table_CleaningJob()
        {
            return await _logRepo.Fault_API_Log_Table_CleaningJob();
        }
    }
}
