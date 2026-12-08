using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class QuotationRepo : IQuotationRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public QuotationRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task CheckItemCodeExist(IEnumerable<string?>? ItemList)
        {
            if (ItemList == null || !ItemList.Any())
                throw new Exception("Item Code Cannot Empty!");

            var requiredItemCodes = ItemList
                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                    .Select(x => x!.Trim())
                                    .Distinct()
                                    .ToList();

            var existingItemCodes = await _dbContext.Items
                                            .Where(x => requiredItemCodes.Contains(x.ItemCode))
                                            .Select(x => x.ItemCode)
                                            .ToListAsync();

            var notFoundItems = requiredItemCodes
                                .Except(existingItemCodes)
                                .ToList();

            if (notFoundItems.Any())
            {
                throw new Exception($"Item Code {string.Join(", ", notFoundItems)} Not Found!");
            }
        }

        public async Task<string> GetTransactionNumber(Quotation_Header header)
        {
            var code = await _dbContext.Quotation_Header
                                       .Where(x => x.BranchCode == header.BranchCode)
                                       .MaxAsync(x => x.TransactionNumber);
            if (code != null)
            {
                var maxId = int.Parse(code);
                return (maxId + 1).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');
            }

            // In Case if there is not record available
            return Common.Constants.DEFAULT_TRANSACTION_NUMBER;
        }

        public async Task<Quotation_Header?> Insert(Quotation_Header Entity)
        {
            Entity.TransactionNumber = await GetTransactionNumber(Entity);

            //For Audit Log
            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            Entity.Status = (int)Status.Active;

            Dictionary<string, string> DetailItemList = new();
            foreach (var item in Entity.Details)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.BranchCode = Entity.BranchCode;
                item.TransactionDate = Entity.TransactionDate;

                item.CreationDate = DateTime.UtcNow;
                item.CreatedBy = Entity.CreatedBy;

                item.Status = Entity.Status;
                item.Branch = null;

                if (!string.IsNullOrEmpty(item.ItemCode) // We have added check because in this we're also saving Employee Salary Data.
                   && !DetailItemList.ContainsKey(item.ItemCode))
                    DetailItemList.Add(item.ItemCode, item.ItemCode);
            }

            if (DetailItemList.Count > 0)
                //Check All Item Exist Or Not
                await CheckItemCodeExist(DetailItemList.Keys);

            Entity.Branch = null;

            //Add Header to DB
            _dbContext.Quotation_Header.Add(Entity);
            var _isAdded = await _dbContext.SaveChangesAsync();

            if (_isAdded > 0)
            {
                var _updatedResult = await _dbContext.Quotation_Header
                        .Include(x => x.Details.OrderBy(x => x.Id))
                        .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                        .SingleOrDefaultAsync(q => q.Id == Entity.Id);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = _updatedResult.BranchCode,
                    Type = "QOT",
                    TransactionNumber = _updatedResult.TransactionNumber,
                    TransactionYear = _FinancialYear.GetCurrentFinancialYear(),
                    Username = Entity.CreatedBy,
                    Priority = Priority.Medium,
                    Description = $"ADDED NEW TRANSACTION OF QOT",
                });

                return (_updatedResult) == null ? new Quotation_Header() : _updatedResult;
            }

            return null;
        }

        public async Task<Quotation_Header?> Update(Quotation_Header Entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            var _existingEntity = await _dbContext.Quotation_Header
                                                  .Include(x => x.Details)
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);
            #region Header Updation
            if (_existingEntity == null)
                throw new Exception("The entity could not be found in the database.");

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            _existingEntity.CustomerName = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerName, _existingEntity.CustomerName, Entity.CustomerName, Entity.CustomerName, "CustomerName", ref headerChangeLog, "", "HEADER");
            _existingEntity.Address = _ValueComparison.IsUpdatedValue(_existingEntity.Address, _existingEntity.Address, Entity.Address, Entity.Address, "Address", ref headerChangeLog, "", "HEADER");
            _existingEntity.EmployeeCode = _ValueComparison.IsUpdatedValue(_existingEntity.EmployeeCode, _existingEntity.EmployeeCode, Entity.EmployeeCode, Entity.EmployeeCode, "EmployeeCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.MobileNumber = _ValueComparison.IsUpdatedValue(_existingEntity.MobileNumber, _existingEntity.MobileNumber, Entity.MobileNumber, Entity.MobileNumber, "MobileNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.NTN = _ValueComparison.IsUpdatedValue(_existingEntity.NTN, _existingEntity.NTN, Entity.NTN, Entity.NTN, "NTN", ref headerChangeLog, "", "HEADER");

            _existingEntity.GSTPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.GSTPercentage, _existingEntity.GSTPercentage, Entity.GSTPercentage, Entity.GSTPercentage, "GSTPercentage", ref headerChangeLog, "", "HEADER");
            _existingEntity.GSTAmount = _ValueComparison.IsUpdatedValue(_existingEntity.GSTAmount, _existingEntity.GSTAmount, Entity.GSTAmount, Entity.GSTAmount, "GSTAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.IncomeTaxPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.IncomeTaxPercentage, _existingEntity.IncomeTaxPercentage, Entity.IncomeTaxPercentage, Entity.IncomeTaxPercentage, "IncomeTaxPercentage", ref headerChangeLog, "", "HEADER");
            _existingEntity.IncomeTaxAmount = _ValueComparison.IsUpdatedValue(_existingEntity.IncomeTaxAmount, _existingEntity.IncomeTaxAmount, Entity.IncomeTaxAmount, Entity.IncomeTaxAmount, "IncomeTaxAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.Total = _ValueComparison.IsUpdatedValue(_existingEntity.Total, _existingEntity.Total, Entity.Total, Entity.Total, "Total", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.CUser();
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");
            #endregion

            foreach (var detail in Entity.Details)
            {
                detail.TransactionNumber = Entity.TransactionNumber;
                detail.BranchCode = Entity.BranchCode;
                detail.TransactionDate = Entity.TransactionDate;
                detail.Status = Entity.Status;
            }

            //////                                                       //////
            ///      Check if the detail collection has been changed        ///
            //////                                                       //////
            if (!_existingEntity.Details.SequenceEqual(Entity.Details, new Quotation_Comparer()))
            {
                //////                                    //////
                ///      Get all new or updated Details        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.Details.Except(_existingEntity.Details, new Quotation_Comparer());

                List<Quotation_Detail> _alreadyAddedDetail = new();
                _alreadyAddedDetail.AddRange(_existingEntity.Details);

                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var detail in newOrUpdatedDetail)
                {
                    //////                                                         //////
                    ///      Checking Status of detail - Its new or updated one      ///
                    //////                                                        //////

                    var _existingDetail = _alreadyAddedDetail.Where(x => x.Id == detail.Id).FirstOrDefault();

                    if (_existingDetail != null)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.TransactionDate = _ValueComparison.IsUpdatedValue(_existingDetail.TransactionDate, _existingDetail.TransactionDate, detail.TransactionDate, detail.TransactionDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;
                        _existingDetail.Description = _ValueComparison.IsUpdatedValue(_existingDetail.Description, _existingDetail.Description, detail.Description, detail.Description, "Description", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;
                        _existingDetail.Quantity = _ValueComparison.IsUpdatedValue(_existingDetail.Quantity, _existingDetail.Quantity, detail.Quantity, detail.Quantity, "Quantity", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;
                        _existingDetail.SaleRate = _ValueComparison.IsUpdatedValue(_existingDetail.SaleRate, _existingDetail.SaleRate, detail.SaleRate, detail.SaleRate, "SaleRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;
                        _existingDetail.TotalAmount = _ValueComparison.IsUpdatedValue(_existingDetail.TotalAmount, _existingDetail.TotalAmount, detail.TotalAmount, detail.TotalAmount, "TotalAmount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL"); ;

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.Quotation_Detail.Update(_existingDetail);
                    }
                    else
                    {
                        detail.CreationDate = DateTime.UtcNow;
                        detail.CreatedBy = _existingEntity.ModifiedBy;

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = _existingEntity.ModifiedBy;
                        detail.Status = Entity.Status;

                        //New Id will automatically assign to it.
                        detail.Id = 0;
                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = Common.ChangeLogType.ADD
                        });
                        _existingEntity.Details.Add(detail);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var detail in _existingEntity.Details.Except(Entity.Details, new Quotation_Comparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.Details.Where(x => x.Id == detail.Id).FirstOrDefault();

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {detail.ItemCode} is Removed.",
                        Type = Common.ChangeLogType.DELETE
                    });

                    _dbContext.Quotation_Detail.Update(_detail);
                }
            }

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.Quotation_Header.Update(_existingEntity);
            }

            // Save changes to the database
            var result = await _dbContext.SaveChangesAsync();

            if (result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = _existingEntity.BranchCode,
                    Type = "QOT",
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _FinancialYear.GetCurrentFinancialYear(),
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF QOT",
                    Priority = Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            var _updatedResult = await _dbContext.Quotation_Header
                     .Include(x => x.Details.OrderBy(x => x.Id))
                     .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                     .SingleOrDefaultAsync(q => q.Id == Entity.Id);

            return (_updatedResult) == null ? new Quotation_Header() : _updatedResult;
        }

        public async Task<List<Quotation_Header>?> Get(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<Quotation_Header> _allData = _dbContext.Quotation_Header
                                                    .Where(x => x.BranchCode == _queryParams[0])
                                                    .Include(x => x.Details.OrderBy(x => x.Id));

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
    }
}
