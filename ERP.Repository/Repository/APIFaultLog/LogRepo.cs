using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class LogRepo : ILogRepo
    {
        private DbContext _dbContext;

        public LogRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Insert_API_Faults(APIFaultLog log)
        {
            await _dbContext.SingleInsertAsync(log);
        }

        public async Task Insert_UserActivityLog(UserActivityLog log)
        {
            await _dbContext.SingleInsertAsync(log);
        }

        public async Task<List<UserActivityLog>> GetUserLogs(UserActivityLogQueryVM queryVM)
        {
            var _result = await _dbContext.UserActivityLogs
                                   .Include(x => x.Branch)
                                   .Where(x => x.CreationDate.Date >= queryVM.From.Date && x.CreationDate.Date <= queryVM.To.Date)
                                   .WhereIf(queryVM.Type.ToUpper() != Constants.ALLDATA, x => queryVM.Type.Contains(x.Type))
                                   .WhereIf(queryVM.Username.ToUpper() != Constants.ALLDATA, x => queryVM.Username.ToUpper() == x.Username.ToUpper())
                                   .WhereIf(queryVM.Search.ToUpper() != Constants.ALLDATA, x => x.Description.ToUpper().Contains(queryVM.Search.ToUpper()))
                                   .WhereIf(queryVM.Priority.ToUpper() != Constants.ALLDATA, x => queryVM.Priority.Contains(x.Priority.ToString() ?? "0"))
                                   .WhereIf(queryVM.Branch.ToUpper() != Constants.ALLDATA, x => queryVM.Branch.Contains(x.BranchCode))
                                   .OrderBy(x => x.CreationDate)
                                   .ToListAsync();
            return _result;
        }

        public async Task<dynamic> GetAPIFaultReport(DateTime From, DateTime To)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _data = await _dbContext.APIFaultLogs
                                         .Where(x => x.CreationDate.Date >= From.Date && x.CreationDate.Date <= To.Date)
                                         .OrderByDescending(x => x.CreationDate)
                                         .ToListAsync();
            return new
            {
                TotalCalls = _data.Count,
                SuccededCalls = _data.Where(x => x.Status == 'D').Count(),
                FailedCalls = _data.Where(x => x.Status == 'F').Count(),
                API_Calls_List = _data.Select(x => new
                {
                    x.CreationDate,
                    x.Username,
                    x.API_Url,
                    x.Data,
                    x.Status,
                    x.ErrorMessage
                }),
                Faulty_APIs = _data
                                .Where(x => x.Status == 'F')
                                .GroupBy(x => x.API_Url)
                                .Select(x => new
                                {
                                    API_Name = x.Key,
                                    API_Count = x.Count(),
                                })
                                .OrderByDescending(x => x.API_Count)
            };
        }

        public async Task<dynamic> Fault_API_Log_Table_CleaningJob()
        {
            var currentDate = _DateTime.Now();

            _dbContext.APIFaultLogs.RemoveRange(_dbContext.APIFaultLogs.Where(x => x.CreationDate <= currentDate.AddMonths(-2)));

            return await _dbContext.SaveChangesAsync();
        }
    }
}
