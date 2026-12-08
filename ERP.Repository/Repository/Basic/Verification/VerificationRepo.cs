using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class VerificationRepo : IVerificationRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public VerificationRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Verifications
                                   .IgnoreQueryFilters()
                                   .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }
        public async Task<IEnumerable<Verification>> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.Verifications
                                   .WhereIf(string.IsNullOrEmpty(queryParameters.FilterDescription) ||
                                                                 queryParameters.FilterDescription.ToUpper() == "NULL",
                                                                 x => x.Status == (int)Status.Active);
            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Name.Contains(queryParameters.Search)
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return (await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync())
                .OrderBy(x => int.Parse(x.Code));
        }
        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Verifications
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.VERIFICATION_LENGTH);
        }
        public async Task<Verification?> Insert(Verification entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;

            await _dbContext.Verifications.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Verifications
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }
        public async Task<Verification?> Update(Verification entity)
        {
            var _existingEntity = await _dbContext.Verifications.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = _DateTime.Now();
            _existingEntity.ModifiedBy = UserSession.UserID;

            _existingEntity.Name = entity.Name;
            _existingEntity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Verifications
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> InsertOrUpdate(Verification verification)
        {
            if (verification.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Verifications
                                        .Where(x => x.Code.ToLower() == verification.Code.ToLower())
                                        .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Name = verification.Name;
                _duplicateCheck.Status = verification.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                verification.CreationDate = DateTime.UtcNow;
                _dbContext.Verifications.Add(verification);
            }

            return await _dbContext.SaveChangesAsync();
        }
    }
}
