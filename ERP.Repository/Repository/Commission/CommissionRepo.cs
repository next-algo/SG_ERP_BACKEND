using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class CommissionRepo : ICommissionRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;
        //private TestingDbContext _testingDbContext;

        public CommissionRepo(DbContext dbContext, IMapper mapper/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            //_testingDbContext = testingDbContext;
        }
        public async Task<int> UpdateCommissionListForLiveData(ICollection<CommissionDetail> commissionDetail, DateTime? TransactionDate)
        {
            var itemCodes = commissionDetail.Select(y => y.ItemCode).ToList();

            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));

            foreach (var item in itemList)
            {
                var requiredItem = commissionDetail.FirstOrDefault(x => x.ItemCode == item.ItemCode);

                if (requiredItem.Type.ToUpper() == CommissionType.CASH_COMMISSION && (item.CashDate == null || TransactionDate.Value.Date >= item.CashDate.Value.Date))
                {
                    item.CashCommision = requiredItem.Amount;
                    item.CashDate = TransactionDate;
                }
                else if (requiredItem.Type.ToUpper() == CommissionType.FIX_COMMISSION && (item.FixDate == null || TransactionDate.Value.Date >= item.FixDate.Value.Date))
                {
                    item.FixCommision = requiredItem.Amount;
                    item.FixDate = TransactionDate;
                }
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<string> GetTransactionNumber(CommissionHeader header)
        {
            var code = await _dbContext.CommissionHeaders
                                       .Where(x => x.Type == header.Type && x.TransactionYear == header.TransactionYear)
                                       .MaxAsync(x => x.TransactionNumber);
            if (code != null)
            {
                var maxId = int.Parse(code);
                return (maxId + 1).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');
            }

            // In Case if there is not record available
            return Common.Constants.DEFAULT_TRANSACTION_NUMBER;
        }

        public async Task<CommissionHeader> Insert(CommissionHeader Entity)
        {
            if (Entity.TransactionDate == null)
                throw new Exception("Transaction Date Cannot be Empty!");

            Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate((DateTime)Entity.TransactionDate);
            Entity.TransactionNumber = await GetTransactionNumber(Entity);

            #region Handling Financial Year Updation
            if (Entity.TransactionYear != _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now()))
            {
                if (UserSession.UserRole != Roles.Admin && UserSession.UserRole != Roles.SuperAdmin)
                    throw new Exception("Invalid Date !");
            }
            #endregion

            //For Audit Log
            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            Entity.Status = (int)Status.Active;

            foreach (var item in Entity.CommissionDetails)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.Type = Entity.Type;
                item.TransactionDate = Entity.TransactionDate;
                item.TransactionYear = Entity.TransactionYear;

                item.CreationDate = DateTime.UtcNow;
                item.CreatedBy = Entity.CreatedBy;
                item.Status = Entity.Status;

                item.Item = null;
            }
            _dbContext.CommissionHeaders.Add(Entity);

            var _isAdded = await _dbContext.SaveChangesAsync();

            if (_isAdded > 0)
            {
                //Update All Prices According to PriceChangeDetails
                await UpdateCommissionListForLiveData(Entity.CommissionDetails, Entity.TransactionDate);

                var _updatedResult = await _dbContext.CommissionHeaders
                        .Include(x => x.CommissionDetails)
                            .ThenInclude(x => x.Item)
                        .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                        .SingleOrDefaultAsync(q => q.Id == Entity.Id);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = "029",
                    Type = _updatedResult.Type,
                    TransactionNumber = _updatedResult.TransactionNumber,
                    TransactionYear = _FinancialYear.GetCurrentFinancialYear(),
                    Username = Entity.CreatedBy,
                    Priority = Priority.Medium,
                    Description = $"ADDED NEW TRANSACTION OF {_updatedResult.Type}",
                });

                return (_updatedResult) == null ? new CommissionHeader() : _updatedResult;
            }

            return null;
        }
        public async Task<CommissionHeader> Update(CommissionHeader Entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            if (Entity.TransactionDate == null)
                throw new Exception("Transaction Date Cannot be Empty!");

            //In VM Transaction Year is not added, so we need to fill it accordingly. 
            Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate((DateTime)Entity.TransactionDate);

            var _existingEntity = await _dbContext.CommissionHeaders
                                                  .Include(x => x.CommissionDetails)
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);

            if (_existingEntity == null)
                throw new Exception("The entity could not be found in the database.");

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            //Header Properties
            if (Entity.TransactionDate != _existingEntity.TransactionDate)
            {
                var _transactionYear = _FinancialYear.GetCurrentFinancialYearFromDate((DateTime)Entity.TransactionDate);

                if (_transactionYear != _existingEntity.TransactionYear)
                    throw new Exception("Changes Not Allowed! This Date will change Financial Year!");

                _existingEntity.TransactionDate = _ValueComparison.IsUpdatedValue(_existingEntity.TransactionDate, _existingEntity.TransactionDate, Entity.TransactionDate, Entity.TransactionDate, "TransactionDate", ref headerChangeLog, "", "HEADER");
            }

            #region Header Updation
            _existingEntity.Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.Remarks, _existingEntity.Remarks, Entity.Remarks, Entity.Remarks, "Remarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.CUser();
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            #endregion

            foreach (var item in Entity.CommissionDetails)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.Type = Entity.Type;
                item.TransactionDate = Entity.TransactionDate;
                item.TransactionYear = Entity.TransactionYear;
                item.Status = Entity.Status;
            }

            // Check if the collection has been changed
            if (!_existingEntity.CommissionDetails.SequenceEqual(Entity.CommissionDetails, new CommissionDetailComparer()))
            {
                //////                                    //////
                ///      Get all new or updated Details        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.CommissionDetails.Except(_existingEntity.CommissionDetails, new CommissionDetailComparer());

                List<CommissionDetail> _alreadyAddedDetail = new();
                _alreadyAddedDetail.AddRange(_existingEntity.CommissionDetails);

                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var detail in newOrUpdatedDetail)
                {
                    //////                                                         //////
                    ///      Checking Status of detail - Its new or updated one      ///
                    //////                                                        //////

                    var _existingDetail = _alreadyAddedDetail.Where(x => x.Id == detail.Id).FirstOrDefault();

                    //Update Existing Entity
                    if (_existingDetail != null)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.TransactionDate = _ValueComparison.IsUpdatedValue(_existingDetail.TransactionDate, _existingDetail.TransactionDate, detail.TransactionDate, detail.TransactionDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Amount = _ValueComparison.IsUpdatedValue(_existingDetail.Amount, _existingDetail.Amount, detail.Amount, detail.Amount, "Amount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.CommissionDetails.Update(_existingDetail);
                    }
                    else //Add new Entity
                    {
                        detail.CreationDate = DateTime.UtcNow;
                        detail.CreatedBy = _existingEntity.ModifiedBy;

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = _existingEntity.ModifiedBy;
                        detail.Status = Entity.Status;

                        //New Id will automatically assign to it.
                        detail.Id = 0;
                        detail.Item = null;

                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = Common.ChangeLogType.ADD
                        });

                        _existingEntity.CommissionDetails.Add(detail);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var item in _existingEntity.CommissionDetails.Except(Entity.CommissionDetails, new CommissionDetailComparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.CommissionDetails.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault();

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {item.ItemCode} is Removed.",
                        Type = Common.ChangeLogType.DELETE
                    });

                    _dbContext.CommissionDetails.Update(_detail);
                }

                // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
            }


            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.CommissionHeaders.Update(_existingEntity);
            }

            // Save changes to the database
            var result = await _dbContext.SaveChangesAsync();

            if (result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = "029",
                    Type = _existingEntity.Type,
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _existingEntity.TransactionYear,
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF {_existingEntity.Type}",
                    Priority = Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            //Update All Prices According to PriceChangeDetails
            await UpdateCommissionListForLiveData(Entity.CommissionDetails, Entity.TransactionDate);

            var _updatedResult = await _dbContext.CommissionHeaders
                     .Include(x => x.CommissionDetails)
                        .ThenInclude(x => x.Item)
                     .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                     .SingleOrDefaultAsync(q => q.Id == Entity.Id);

            return (_updatedResult) == null ? new CommissionHeader() : _updatedResult;
        }

        public async Task<List<CommissionHeader>> Get(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<CommissionHeader> _allData = _dbContext.CommissionHeaders
                                                    .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                                    .Where(x => x.Type == _queryParams[1])
                                                    .Include(x => x.CommissionDetails)
                                                        .ThenInclude(x => x.Item);

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                queryParameters.Search = queryParameters.Search.ToLower();

                _allData = _allData.Where(x =>
                    x.TransactionNumber.ToLower().Contains(queryParameters.Search.ToLower())
                );
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> InsertOrUpdate(CommissionHeader Entity)
        {
            var _result = 0;

            var _existingEntity = await _dbContext.CommissionHeaders
               .Include(x => x.CommissionDetails)
               .IgnoreQueryFilters()
               .FirstOrDefaultAsync(x => x.TransactionNumber == Entity.TransactionNumber &&
                                         x.Type == Entity.Type &&
                                         x.TransactionYear == Entity.TransactionYear);

            //Insert Case
            if (_existingEntity == null)
            {
                Entity.CreationDate = DateTime.UtcNow;

                foreach (var item in Entity.CommissionDetails)
                {
                    item.TransactionNumber = Entity.TransactionNumber;
                    item.Type = Entity.Type;
                    item.TransactionDate = Entity.TransactionDate;
                    item.TransactionYear = Entity.TransactionYear;

                    item.CreationDate = DateTime.UtcNow;
                    item.Status = (int)Status.Active;
                }
                _dbContext.CommissionHeaders.Add(Entity);
                _result = await _dbContext.SaveChangesAsync();
            }
            else // Update Case
            {
                #region Header Updation
                _existingEntity.TransactionDate = Entity.TransactionDate;
                _existingEntity.Remarks = Entity.Remarks;
                _existingEntity.Status = Entity.Status;

                _existingEntity.ModificationDate = DateTime.UtcNow;
                #endregion


                foreach (var item in Entity.CommissionDetails)
                {
                    item.TransactionNumber = Entity.TransactionNumber;
                    item.Type = Entity.Type;
                    item.TransactionDate = Entity.TransactionDate;
                    item.TransactionYear = Entity.TransactionYear;
                }

                // Check if the collection has been changed
                if (!_existingEntity.CommissionDetails.SequenceEqual(Entity.CommissionDetails, new CommissionDetailComparer()))
                {
                    // Add any new entities that were added to the collection
                    // Update any entity that is updated in collection
                    foreach (var item in Entity.CommissionDetails.Except(_existingEntity.CommissionDetails, new CommissionDetailComparer()))
                    {
                        //Maintain Logs
                        var _detail = _existingEntity.CommissionDetails.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault();

                        //Update Existing Entity
                        if (_detail != null)
                        {
                            _detail.TransactionDate = item.TransactionDate;

                            _detail.Amount = item.Amount;
                            _detail.Status = (int)Status.Active;
                            _detail.ModificationDate = DateTime.UtcNow;
                            _dbContext.CommissionDetails.Update(_detail);
                        }
                        else //Add new Entity
                        {
                            item.CreationDate = DateTime.UtcNow;
                            item.ModificationDate = DateTime.UtcNow;
                            item.Status = (int)Status.Active;
                            //New Id will automatically assign to it.
                            item.Id = 0;
                            _existingEntity.CommissionDetails.Add(item);
                        }
                    }

                    // Remove any entities that were removed from the collection
                    foreach (var item in _existingEntity.CommissionDetails.Except(Entity.CommissionDetails, new CommissionDetailComparer()).ToList())
                    {
                        //Update Row Status
                        var _detail = _existingEntity.CommissionDetails.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault();
                        _detail.Status = (int)Status.Deleted;
                        _dbContext.CommissionDetails.Update(_detail);
                    }

                    // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
                }

                _result = await _dbContext.SaveChangesAsync();
            }

            if (Entity.Status == (int)Status.Active)
            {
                //Update All Prices According to PriceChangeDetails
                await UpdateCommissionListForLiveData(Entity.CommissionDetails, Entity.TransactionDate);
            }

            return _result;
        }
    }
}