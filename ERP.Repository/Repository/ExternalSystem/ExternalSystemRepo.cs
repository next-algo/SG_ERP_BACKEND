using Microsoft.EntityFrameworkCore;

namespace ERP.Repository.Repository
{
    public class ExternalSystemRepo : IExternalSystemRepo
    {
        private DbContext _dbContext;

        public ExternalSystemRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ExternalSystem GetExternalSystem(string name)
        {
            return _dbContext.ExternalSystems.Where(x => x.Name == name).FirstOrDefault();
        }

        public async Task<string?> GetKeyValue(string key)
        {
            return await _dbContext.GlobalVariables.Where(x => x.Key == key)
                .Select(x => x.Value)
                .FirstOrDefaultAsync();
        }

        public async Task<string?> SetKeyValue(string key, string value)
        {
            // Leave year start month: valid month only, and locked once leaves are allocated.
            if (key == ERP.Common.Constants.LEAVE_YEAR_START_MONTH)
                await LeaveYear.EnsureCanSetStartMonth(_dbContext, value);

            // HR go-live date: valid date only, and locked once opening balances exist.
            if (key == ERP.Common.Constants.HR_LIVE_FROM)
                await HRGoLive.EnsureCanSet(_dbContext, value);

            if (key == ERP.Common.Constants.ALLOW_NEGATIVE_LEAVE_BALANCE
                && value != "true" && value != "false")
                throw new Exception("Allow Negative Leave Balance must be true or false.");

            var _value = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == key);

            if (_value == null)
                await _dbContext.GlobalVariables.AddAsync(new GlobalVariable { Key = key, Value = value });
            else
                _value.Value = value;

            await _dbContext.SaveChangesAsync();
            return value;
        }
    }
}
