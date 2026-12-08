using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.Common.ViewModel.Installer;
using ERP.Repository.CustomComparer;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class InstallerRepo : IInstallerRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public InstallerRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<string> GetTransactionNumber(InstallerHeader header)
        {
            var code = await _dbContext.InstallerHeader
                                       .MaxAsync(x => x.TransactionNumber);
            if (code != null)
            {
                var maxId = int.Parse(code);
                return (maxId + 1).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');
            }

            // In Case if there is not record available
            return Common.Constants.DEFAULT_TRANSACTION_NUMBER;
        }

        public async Task<InstallerHeader?> Insert(InstallerHeader Entity)
        {
            Entity.TransactionNumber = await GetTransactionNumber(Entity);

            //For Audit Log
            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            Entity.Status = (int)Status.Active;

            foreach (var item in Entity.InstallerDetails)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.BranchCode = Entity.BranchCode;
                item.TransactionDate = Entity.TransactionDate;

                item.CreationDate = DateTime.UtcNow;
                item.CreatedBy = Entity.CreatedBy;

                item.Status = Entity.Status;

                item.Branch = null;
                item.Item = null;
            }

            Entity.Branch = null;
            Entity.Invoice = null;
            Entity.Installer = null;

            //Add Header to DB
            _dbContext.InstallerHeader.Add(Entity);
            var _isAdded = await _dbContext.SaveChangesAsync();

            if (_isAdded > 0)
            {
                var _updatedResult = await _dbContext.InstallerHeader
                        .Include(x => x.Invoice)
                        .Include(x => x.InstallerDetails.OrderBy(x => x.Id))
                        .ThenInclude(x => x.Item)
                        .Include(x => x.Installer)
                        .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                        .SingleOrDefaultAsync(q => q.Id == Entity.Id);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = _updatedResult.BranchCode,
                    Type = "INS",
                    TransactionNumber = _updatedResult.TransactionNumber,
                    TransactionYear = _FinancialYear.GetCurrentFinancialYear(),
                    Username = Entity.CreatedBy,
                    Priority = Priority.Medium,
                    Description = $"ADDED NEW TRANSACTION OF INS",
                });

                //return (_updatedResult) == null ? new InstallerHeader() : _updatedResult;
                return _updatedResult;
            }

            return null;
        }

        public async Task<InstallerHeader?> Update(InstallerHeader Entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();
            ChangeLog statusChangeLog = new ChangeLog();


            var _existingEntity = await _dbContext.InstallerHeader
                                                  .Include(x => x.InstallerDetails)
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);
            #region Header Updation
            if (_existingEntity == null)
                throw new Exception("The entity could not be found in the database.");

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();
            _existingEntity.TransactionDate = _ValueComparison.IsUpdatedValue(_existingEntity.TransactionDate, _existingEntity.TransactionDate, Entity.TransactionDate, Entity.TransactionDate, "TransactionDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.Remarks, _existingEntity.Remarks, Entity.Remarks, Entity.Remarks, "Remarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.CustomerName = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerName, _existingEntity.CustomerName, Entity.CustomerName, Entity.CustomerName, "CustomerName", ref headerChangeLog, "", "HEADER");
            _existingEntity.CustomerAddress = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerAddress, _existingEntity.CustomerAddress, Entity.CustomerAddress, Entity.CustomerAddress, "CustomerAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.CustomerRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerRemarks, _existingEntity.CustomerRemarks, Entity.CustomerRemarks, Entity.CustomerRemarks, "CustomerRemarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.MobileNumber = _ValueComparison.IsUpdatedValue(_existingEntity.MobileNumber, _existingEntity.MobileNumber, Entity.MobileNumber, Entity.MobileNumber, "MobileNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.SalesMan = _ValueComparison.IsUpdatedValue(_existingEntity.SalesMan, _existingEntity.SalesMan, Entity.SalesMan, Entity.SalesMan, "SalesMan", ref headerChangeLog, "", "HEADER");

            _existingEntity.BranchCode = _ValueComparison.IsUpdatedValue(_existingEntity.BranchCode, _existingEntity.BranchCode, Entity.BranchCode, Entity.BranchCode, "BranchCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvoiceId = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceId, _existingEntity.InvoiceId, Entity.InvoiceId, Entity.InvoiceId, "InvoiceId", ref headerChangeLog, "", "HEADER");
            //_existingEntity.InstallerId = _ValueComparison.IsUpdatedValue(_existingEntity.InstallerId, _existingEntity.InstallerId, Entity.InstallerId, Entity.InstallerId, "InstallerId", ref headerChangeLog, "", "HEADER");

            var oldInstallerName = await _dbContext.BasicMaintenances
              .Where(x => x.Id == _existingEntity.InstallerId)
              .Select(x => x.Name)
              .FirstOrDefaultAsync();

            var newInstallerName = await _dbContext.BasicMaintenances
                .Where(x => x.Id == Entity.InstallerId)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();

            var installerId = _ValueComparison.IsUpdatedValue(_existingEntity.InstallerId?.ToString(), oldInstallerName, Entity.InstallerId?.ToString(), newInstallerName, "Installer", ref headerChangeLog, "", "HEADER");

            _existingEntity.InstallerId = int.TryParse(installerId, out var parsedId) ? parsedId : null;


            _existingEntity.ForwardOn = _ValueComparison.IsUpdatedValue(_existingEntity.ForwardOn, _existingEntity.ForwardOn, Entity.ForwardOn, Entity.ForwardOn, "ForwardOn", ref headerChangeLog, "", "HEADER");
            _existingEntity.CompletedOn = _ValueComparison.IsUpdatedValue(_existingEntity.CompletedOn, _existingEntity.CompletedOn, Entity.CompletedOn, Entity.CompletedOn, "CompletedOn", ref headerChangeLog, "", "HEADER");
            _existingEntity.CancelOn = _ValueComparison.IsUpdatedValue(_existingEntity.CancelOn, _existingEntity.CancelOn, Entity.CancelOn, Entity.CancelOn, "CancelOn", ref headerChangeLog, "", "HEADER");
            _existingEntity.ClosedOn = _ValueComparison.IsUpdatedValue(_existingEntity.ClosedOn, _existingEntity.ClosedOn, Entity.ClosedOn, Entity.ClosedOn, "ClosedOn", ref headerChangeLog, "", "HEADER");


            _existingEntity.FollowUp1Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp1Date, _existingEntity.FollowUp1Date, Entity.FollowUp1Date, Entity.FollowUp1Date, "FollowUp1Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp1Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp1Remarks, _existingEntity.FollowUp1Remarks, Entity.FollowUp1Remarks, Entity.FollowUp1Remarks, "FollowUp1Remarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp2Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp2Date, _existingEntity.FollowUp2Date, Entity.FollowUp2Date, Entity.FollowUp2Date, "FollowUp2Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp2Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp2Remarks, _existingEntity.FollowUp2Remarks, Entity.FollowUp2Remarks, Entity.FollowUp2Remarks, "FollowUp2Remarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp3Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp3Date, _existingEntity.FollowUp3Date, Entity.FollowUp3Date, Entity.FollowUp3Date, "FollowUp3Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp3Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp3Remarks, _existingEntity.FollowUp3Remarks, Entity.FollowUp3Remarks, Entity.FollowUp3Remarks, "FollowUp3Remarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp4Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp4Date, _existingEntity.FollowUp4Date, Entity.FollowUp4Date, Entity.FollowUp4Date, "FollowUp4Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp4Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp4Remarks, _existingEntity.FollowUp4Remarks, Entity.FollowUp4Remarks, Entity.FollowUp4Remarks, "FollowUp4Remarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsCustomerSatisfied = _ValueComparison.IsUpdatedValue(_existingEntity.IsCustomerSatisfied, _existingEntity.IsCustomerSatisfied, Entity.IsCustomerSatisfied, Entity.IsCustomerSatisfied, "IsCustomerSatisfied", ref headerChangeLog, "", "HEADER");
            // Status Change Logs
            _existingEntity.InstallerStatus = _ValueComparison.IsUpdatedValue(_existingEntity.InstallerStatus, _existingEntity.InstallerStatus, Entity.InstallerStatus, Entity.InstallerStatus, "InstallerStatus", ref statusChangeLog, "", "STATUS");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.CUser();
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;


            #endregion

            foreach (var detail in Entity.InstallerDetails)
            {
                detail.TransactionNumber = Entity.TransactionNumber;
                detail.BranchCode = Entity.BranchCode;
                detail.TransactionDate = Entity.TransactionDate;
                detail.Status = Entity.Status;
            }

            //////                                                       //////
            ///      Check if the detail collection has been changed        ///
            //////                                                       //////
            if (!_existingEntity.InstallerDetails.SequenceEqual(Entity.InstallerDetails, new InstallerComparer()))
            {
                //////                                    //////
                ///      Get all new or updated Details        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.InstallerDetails.Except(_existingEntity.InstallerDetails, new InstallerComparer());

                List<InstallerDetails> _alreadyAddedDetail = new();
                _alreadyAddedDetail.AddRange(_existingEntity.InstallerDetails);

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

                        //_existingDetail.TransactionDate = _ValueComparison.IsUpdatedValue(_existingDetail.TransactionDate, _existingDetail.TransactionDate, detail.TransactionDate, detail.TransactionDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.BranchCode = _ValueComparison.IsUpdatedValue(_existingDetail.BranchCode, _existingDetail.BranchCode, detail.BranchCode, detail.BranchCode, "BranchCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Rate = _ValueComparison.IsUpdatedValue(_existingDetail.Rate, _existingDetail.Rate, detail.Rate, detail.Rate, "Rate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Quantity = _ValueComparison.IsUpdatedValue(_existingDetail.Quantity, _existingDetail.Quantity, detail.Quantity, detail.Quantity, "Quantity", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Amount = _ValueComparison.IsUpdatedValue(_existingDetail.Amount, _existingDetail.Amount, detail.Amount, detail.Amount, "Amount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.InstallerDetails.Update(_existingDetail);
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
                        detail.Branch = null;
                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = Common.ChangeLogType.ADD
                        });
                        _existingEntity.InstallerDetails.Add(detail);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var detail in _existingEntity.InstallerDetails.Except(Entity.InstallerDetails, new InstallerComparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.InstallerDetails.Where(x => x.Id == detail.Id).FirstOrDefault();

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {detail.ItemCode} is Removed.",
                        Type = Common.ChangeLogType.DELETE
                    });

                    _dbContext.InstallerDetails.Update(_detail);
                }
            }


            // Apeand Installer Status Change
            if (statusChangeLog.Details.Count > 0)
            {
                if (_existingEntity.StatusChangeLogs == null)
                    _existingEntity.StatusChangeLogs = new List<ChangeLog>();

                statusChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.StatusChangeLogs.Add(statusChangeLog);
            }

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
            }

            // Save changes to the database
            _dbContext.InstallerHeader.Update(_existingEntity);
            var result = await _dbContext.SaveChangesAsync();

            if (result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = _existingEntity.BranchCode,
                    Type = "INS",
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _FinancialYear.GetCurrentFinancialYear(),
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF INS",
                    Priority = Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            var _updatedResult = await _dbContext.InstallerHeader
                     .Include(x => x.InstallerDetails.OrderBy(x => x.Id))
                        .ThenInclude(x => x.Item)
                     .Include(x => x.Invoice)
                     .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                     .SingleOrDefaultAsync(q => q.Id == Entity.Id);

            //return (_updatedResult) == null ? new InstallerHeader() : _updatedResult;
            return _updatedResult;
        }

        public async Task<List<InstallerHeader>?> Get(QueryParameters queryParameters)
        {

            IQueryable<InstallerHeader> _allData = _dbContext.InstallerHeader
                                                    .WhereIf(queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA, x => queryParameters.FilterDescription.Contains(x.BranchCode))
                                                    .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA, x => queryParameters.ReportType.Contains(x.InstallerStatus))
                                                    .Include(x => x.InstallerDetails.OrderBy(x => x.Id))
                                                        .ThenInclude(x => x.Item)
                                                    .Include(x => x.Invoice)
                                                    .Include(x => x.Installer)
                                                    .Include(x => x.Branch)
                                                    .Include(x => x.Installer);

            // =========================
            // Date Filtering
            // =========================

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _allData = _allData.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                queryParameters.Search = queryParameters.Search.ToUpper();

                _allData = _allData.Where(x =>
                    x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                    x.CustomerName.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                    x.MobileNumber.ToUpper().Contains(queryParameters.Search.ToUpper()));
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetInstallerStatusCounts(QueryParameters queryParameters)
        {


            IQueryable<InstallerHeader> query = _dbContext.InstallerHeader
                                                          .WhereIf(queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA, x => queryParameters.FilterDescription.Contains(x.BranchCode))
                                                          .AsNoTracking();

            // =========================
            // Date Filtering
            // =========================

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                query = query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            // =========================
            // Group + Count
            // =========================

            var counts = await query
                .Where(x => x.InstallerStatus != null)
                .GroupBy(x => x.InstallerStatus)
                .Select(x => new
                {
                    Status = x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            // =========================
            // Final Dictionary
            // =========================

            Dictionary<string, int> result = new()
                    {
                        { "Pending", 0 },
                        { "Forwarded", 0 },
                        { "Installed", 0 },
                        { "Completed", 0 },
                        { "Closed", 0 },
                        { "Cancel", 0 }
                    };

            foreach (var item in counts)
            {
                switch (item.Status)
                {
                    case INSTALLER_STATUS.Pending:
                        result["Pending"] = item.Count;
                        break;

                    case INSTALLER_STATUS.Forwarded:
                        result["Forwarded"] = item.Count;
                        break;

                    case INSTALLER_STATUS.Installed:
                        result["Installed"] = item.Count;
                        break;

                    case INSTALLER_STATUS.Completed:
                        result["Completed"] = item.Count;
                        break;

                    case INSTALLER_STATUS.Closed:
                        result["Closed"] = item.Count;
                        break;

                    case INSTALLER_STATUS.Cancel:
                        result["Cancel"] = item.Count;
                        break;
                }
            }

            return result;
        }


        //public async Task<int[]> GetInstallerStatusCounts(QueryParameters queryParameters)
        //{
        //    IQueryable<InstallerHeader> query = _dbContext.InstallerHeader
        //                                                     .AsNoTracking();


        //    // =========================
        //    // Date Filtering
        //    // =========================

        //    if (queryParameters.From != null && queryParameters.To != null)
        //    {
        //        var offset = _DateTime.GetUTCOffset();

        //        var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
        //        var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

        //        query = query.Where(x =>
        //            x.TransactionDate >= fromDate &&
        //            x.TransactionDate < toDate);
        //    }


        //    // =========================
        //    // Group + Count
        //    // =========================

        //    var counts = await query
        //        .GroupBy(x => x.InstallerStatus)
        //        .Select(x => new
        //        {
        //            Status = x.Key,
        //            Count = x.Count()
        //        })
        //        .ToListAsync();

        //    // =========================
        //    // Final Fixed Array
        //    // =========================

        //    int[] result = new int[4];

        //    foreach (var item in counts)
        //    {
        //        switch (item.Status)
        //        {
        //            case INSTALLER_STATUS.Pending:
        //                result[0] = item.Count;
        //                break;

        //            case INSTALLER_STATUS.Forwarded:
        //                result[1] = item.Count;
        //                break;

        //            case INSTALLER_STATUS.Installed:
        //                result[2] = item.Count;
        //                break;

        //            case COMPLAINT_STATUS.Completed:
        //                result[3] = item.Count;
        //                break;
        //        }
        //    }

        //    return result;
        //}


        public async Task<List<InstallerDetails>> DailyInstallationReport(QueryParameters queryParameters)
        {
            if (string.IsNullOrWhiteSpace(queryParameters.FilterDescription))
                throw new ArgumentException("FilterDescription is required.");



            IQueryable<InstallerDetails> _allData = _dbContext.InstallerDetails
                                                    .WhereIf(queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA, x => queryParameters.FilterDescription.Contains(x.BranchCode))
                                                    .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA, x => x.InstallerHeader != null && x.InstallerHeader.InstallerStatus.ToUpper() == queryParameters.ReportType.ToUpper())
                                                    .WhereIf(queryParameters.CompanyCode.ToUpper() != Constants.ALLDATA, x => queryParameters.CompanyCode.Contains(x.Item.CompanyCode!))
                                                    .WhereIf(queryParameters.CategoryCode.ToUpper() != Constants.ALLDATA, x => queryParameters.CategoryCode.Contains(x.Item.CategoryCode!))
                                                    .WhereIf(queryParameters.CapacityCode.ToUpper() != Constants.ALLDATA, x => queryParameters.CapacityCode.Contains(x.Item.CapacityCode!))
                                                    .WhereIf(queryParameters.TypeCode.ToUpper() != Constants.ALLDATA, x => queryParameters.TypeCode.Contains(x.Item.TypeCode!))
                                                    .WhereIf(queryParameters.ControlCode.ToUpper() != Constants.ALLDATA, x => x.InstallerHeader != null && x.InstallerHeader.InstallerId != null && queryParameters.ControlCode.Contains(x.InstallerHeader.InstallerId.ToString()!))
                                                    .Include(x => x.InstallerHeader)
                                                       .ThenInclude(x => x.Installer)
                                                    .Include(x => x.Branch)
                                                    .Include(x => x.Item)
                                                    .Include(x => x.InstallerHeader.Invoice);



            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _allData = _allData.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                //queryParameters.Search = queryParameters.Search.ToUpper();

                _allData = _allData
                    .Where(x => x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                    x.InstallerHeader.CustomerName.ToUpper().Contains(queryParameters.Search) ||
                    x.InstallerHeader.Installer.Name.ToUpper().Contains(queryParameters.Search) ||
                    x.Item.ItemDescription.ToUpper().Contains(queryParameters.Search)
                );
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<InstallationComparisionVM>> InstallerAndBranchWiseInstallationComparisonReport(QueryParameters queryParameters) // Branch wise Comparision
        {
            if (string.IsNullOrWhiteSpace(queryParameters.FilterDescription))
                throw new ArgumentException("FilterDescription is required.");

            if (string.IsNullOrWhiteSpace(queryParameters.TypeCode))
                throw new ArgumentException("TypeCode is required.");

            IQueryable<InstallerHeader> query = _dbContext.InstallerHeader

                .WhereIf(queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA, x => queryParameters.FilterDescription.Contains(x.BranchCode))

                .Where(x => x.Installer != null && x.InstallerStatus == INSTALLER_STATUS.Completed);

            // =========================
            // =========================
            // Date Filter
            // =========================
            // =========================

            if (queryParameters.From != null &&
                queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date
                    .AddHours(-offset);

                var toDate = queryParameters.To.Value.Date
                    .AddDays(1)
                    .AddHours(-offset);

                query = query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                query = query
                    .Where(x => x.TransactionNumber.ToUpper().Contains(search) ||
                    x.Installer.Name.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                    x.Installer.Code.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                    x.Branch.Name.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                    x.BranchCode.ToUpper().Contains(search));
            }

            if (queryParameters.TypeCode.ToUpper() == Constants.INSTALLER_WISE)
            {

                IQueryable<InstallationComparisionVM> result = query
                    .GroupBy(x => new
                    {
                        x.Installer.Id,
                        x.Installer.Name,
                        x.Installer.Code
                    })

                    .Select(g => new InstallationComparisionVM
                    {

                        InstallerId = g.Key.Id,

                        InstallerCode = g.Key.Code,

                        InstallerName = g.Key.Name,

                        BranchName = g.FirstOrDefault().Branch.Name ?? "",

                        InstallationCount = g.SelectMany(x => x.InstallerDetails).Sum(d => d.Quantity),

                        TotalAmount = g.SelectMany(x => x.InstallerDetails.Where(d => d.Status == (int)Status.Active)).Sum(x => x.Amount ?? 0)
                    });

                if (!string.IsNullOrWhiteSpace(queryParameters.OrderBy) &&
                    queryParameters.OrderBy != "null")
                {
                    result = result.OrderBy(queryParameters.FindSortOrder());
                }

                return await result.ToListAsync();
            }
            else if (queryParameters.TypeCode.ToUpper() == Constants.BRANCH_WISE)
            {
                IQueryable<InstallationComparisionVM> result = query
                    .GroupBy(x => new
                    {
                        x.BranchCode
                    })

                    .Select(g => new InstallationComparisionVM
                    {


                        BranchCode = g.Key.BranchCode,

                        BranchName = g.FirstOrDefault().Branch.Name ?? "",

                        InstallationCount = g.SelectMany(x => x.InstallerDetails).Sum(d => d.Quantity),

                        TotalAmount = g.SelectMany(x => x.InstallerDetails.Where(d => d.Status == (int)Status.Active)).Sum(x => x.Amount ?? 0)
                    });

                if (!string.IsNullOrWhiteSpace(queryParameters.OrderBy) &&
                    queryParameters.OrderBy != "null")
                {
                    result = result.OrderBy(queryParameters.FindSortOrder());
                }

                return await result.ToListAsync();
            }

            return new();
        }

        public async Task<List<dynamic>> InstallerAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = FromDate.Date.AddHours(-_utcTimeOffset);
            var toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            List<dynamic> ageingReportList = new();

            List<dynamic> ageingReport = new();

            // =========================
            // Query Installations
            // =========================

            var installations = await _dbContext.InstallerDetails

                        .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode!))
                        .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => CompanyCode.Contains(x.Item.CompanyCode!))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode!))
                        .WhereIf(CapacityCode.ToUpper() != Constants.ALLDATA, x => CapacityCode.Contains(x.Item.CapacityCode!))
                        .WhereIf(TypeCode.ToUpper() != Constants.ALLDATA, x => TypeCode.Contains(x.Item.TypeCode!))
                        .Where(x => x.InstallerHeader.ForwardOn >= fromDate && x.InstallerHeader.ForwardOn < toDate)
                        .Where(x =>
                               x.InstallerHeader != null &&
                               x.InstallerHeader.Installer != null)

                .Include(x => x.InstallerHeader)
                    .ThenInclude(x => x.Installer)

                .ToListAsync();

            // =========================
            // Group Installer Wise
            // =========================

            var groupedInstallers = installations

                .GroupBy(x => new
                {
                    x.InstallerHeader.Installer.Code,
                    x.InstallerHeader.Installer.Name,
                });

            static bool IsCompleted(InstallerDetails x) =>
                x.InstallerHeader.InstallerStatus == INSTALLER_STATUS.Completed;

            foreach (var installer in groupedInstallers)
            {
                List<InstallerAgeingReport> ledgers = installer

                    .Select(x => new InstallerAgeingReport
                    {
                        InstallerCode = installer.Key.Code,

                        InstallerName = installer.Key.Name,

                        TransactionNumber = x.TransactionNumber,

                        CreationDate = x.TransactionDate.AddHours(_utcTimeOffset),

                        //ToDate = x.InstallerHeader.CompletedOn.HasValue
                        //    ? x.InstallerHeader.CompletedOn.Value.AddHours(_utcTimeOffset)
                        //    : ToDate,
                        ToDate = x.InstallerHeader.CompletedOn ?? ToDate,

                        Amount = x.Amount ?? 0,

                        Quantity = x.Quantity ?? 0,

                        IsCompleted = IsCompleted(x)
                    })
                    .ToList();

                ageingReport.Add(new
                {
                    InstallerCode = installer.Key.Code,

                    InstallerName = installer.Key.Name,

                    TotalAmount = installer.Where(IsCompleted).Sum(x => x.Amount),

                    TotalInstallations = installer.Where(IsCompleted).Sum(x => x.Quantity),

                    Ageing = _Converter.ConvertInstallerToAgeingIndex(ledgers, DaysGap)
                });
            }

            ageingReportList.Add(ageingReport);

            ageingReportList.Add(
                _Converter.GenerateRanges(DaysGap, 6));

            return ageingReportList;
        }

        public async Task<InstallerHeader?> GetDetails(GetDetailsParameters queryParameters)
        {
            string transactionNumber = "";
            string maxTransactionNumber = "";

            InstallerHeader? _complaint = null;

            IQueryable<InstallerHeader> _query = _dbContext.InstallerHeader

                                    .WhereIf(queryParameters.BranchCode != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
                                    .Include(x => x.InstallerDetails)
                                      .ThenInclude(x => x.Item)
                                    .Include(x => x.Invoice)
                                    .ThenInclude(x => x.Branch);
            //.Include(x => x.Item)
            //.Include(x => x.Technician);

            // =============================================
            // Get Max Transaction Number
            // =============================================

            maxTransactionNumber = await _query
                .MaxAsync(x => x.TransactionNumber);

            // =============================================
            // If No Transaction Number
            // =============================================

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _complaint = await _query
                    .FirstOrDefaultAsync(x =>
                        x.TransactionNumber ==
                        transactionNumber);

                return _complaint;
            }

            transactionNumber = queryParameters.TransactionNumber;

            var transactionNumberInInteger = int.Parse(transactionNumber);

            // =============================================
            // Lower Bound Check
            // =============================================

            if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
            {
                return new InstallerHeader
                {
                    TransactionNumber = transactionNumber
                };
            }

            // =============================================
            // Upper Bound Check
            // =============================================

            if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
            {
                return new InstallerHeader
                {
                    TransactionNumber = transactionNumber
                };
            }

            // =============================================
            // Greater Than Max
            // =============================================

            if (transactionNumberInInteger > int.Parse(maxTransactionNumber ?? "0"))
            {
                _complaint = await _query
                    .FirstOrDefaultAsync(x => x.TransactionNumber == maxTransactionNumber);

                return _complaint;
            }

            // =============================================
            // Less Than Default
            // =============================================

            if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
            {
                _complaint = await _query
                    .FirstOrDefaultAsync(x => x.TransactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER);

                return _complaint;
            }

            // =============================================
            // NEXT RECORD
            // =============================================

            if (queryParameters.UpOrDown > 0)
            {
                transactionNumber = await _query

                    .Where(x =>
                        x.TransactionNumber
                            .CompareTo(transactionNumber) > 0)

                    .MinAsync(x => x.TransactionNumber);
            }

            // =============================================
            // PREVIOUS RECORD
            // =============================================

            else if (queryParameters.UpOrDown < 0)
            {
                transactionNumber = await _query

                    .Where(x =>
                        x.TransactionNumber
                            .CompareTo(transactionNumber) < 0)

                    .MaxAsync(x => x.TransactionNumber);
            }

            // =============================================
            // Final Fetch
            // =============================================

            _complaint = await _query
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.TransactionNumber ==
                    transactionNumber);

            return _complaint;
        }

        public async Task<MonthlySaleComparisonResult> MonthlyInstallerComparisonReport(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var start = new DateTime(salesFilter.From.Year, salesFilter.From.Month, 1);
            var end = new DateTime(salesFilter.To.Year, salesFilter.To.Month, 1);

            var monthsKey = Enumerable.Range(0,
                             ((end.Year - start.Year) * 12) + end.Month - start.Month + 1)
                            .Select(offset => start.AddMonths(offset))
                            .Select(d => (d.Year, d.Month))
                            .OrderBy(x => x.Year)
                            .ThenBy(x => x.Month)
                            .ToList();

            var query = _dbContext.InstallerDetails
                        .Where(x =>
                            x.TransactionDate.AddHours(utcOffset).Date >= salesFilter.From.Date &&
                            x.TransactionDate.AddHours(utcOffset).Date <= salesFilter.To.Date &&
                            x.Status == (int)Status.Active && x.InstallerHeader.InstallerId != null)
            .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.BranchCode!))
            .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode!))
            .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode!))
            .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode!))
            .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode!))
            .WhereIf(salesFilter.StoreCode.ToUpper() != Constants.ALLDATA, x => salesFilter.StoreCode.Contains(x.InstallerHeader.Installer.Name!));
            // Use common grouping
            var groupedQuery = GetGroupedQuery(query, salesFilter.ViewType, utcOffset);

            var saleReport = await groupedQuery
                              .OrderBy(x => x.Count).ThenBy(x => x.Count3)
                              .ToDictionaryAsync(x => x.Count + "_" + x.Count3 + "_" + x.Code);

            // Build report
            return new MonthlySaleComparisonResult
            {
                MonthLabels = monthsKey
                             .Select(m => new DateTime(m.Year, m.Month, 1).ToString("MMM-yyyy"))
                             .ToList(),
                Reports = BuildMonthlyReport(saleReport, monthsKey)
            };
        }

        private IQueryable<SaleVM> GetGroupedQuery(IQueryable<InstallerDetails> query, string viewType, int utcOffset)
        {
            return viewType switch
            {
                "INSTALLER_WISE" => query.GroupBy(x => new
                {
                    Month = x.TransactionDate.AddHours(utcOffset).Month,
                    Year = x.TransactionDate.AddHours(utcOffset).Year,
                    InstallerCode = x.InstallerHeader.Installer.Code,
                    InstallerName = x.InstallerHeader.Installer.Name.Trim()
                })
                .Select(g => new SaleVM
                {
                    Total = (long)(g.Where(x => x.InstallerHeader.InstallerStatus == INSTALLER_STATUS.Completed).Sum(x => x.Amount) ?? 0),
                    Count2 = g.Where(x => x.InstallerHeader.InstallerStatus == INSTALLER_STATUS.Completed).Sum(x => x.Quantity) ?? 0,
                    Count = g.Key.Month,
                    Count3 = g.Key.Year,
                    Code = g.Key.InstallerCode,
                    Name = g.Key.InstallerName
                }),

                _ => throw new ArgumentException("Invalid ViewType")
            };
        }

        private List<MonthlySaleComparisonReportVM> BuildMonthlyReport(Dictionary<string, SaleVM> saleReport, List<(int Year, int Month)> monthsKey)
        {
            var reportList = new List<MonthlySaleComparisonReportVM>();
            var allCodes = saleReport.Values.GroupBy(x => x.Code).Select(x => x.Key).ToList();

            foreach (var code in allCodes)
            {
                var monthlyReport = new MonthlySaleComparisonReportVM
                {
                    SaleQuantity = Enumerable.Repeat(0L, monthsKey.Count).ToList(),
                    SaleAmount = Enumerable.Repeat(0L, monthsKey.Count).ToList()
                };

                for (int i = 0; i < monthsKey.Count; i++)
                {
                    var key = monthsKey[i].Month + "_" + monthsKey[i].Year + "_" + code;
                    if (saleReport.TryGetValue(key, out var sale))
                    {
                        if (string.IsNullOrEmpty(monthlyReport.ItemCode))
                        {
                            monthlyReport.ItemCode = sale.Code;
                            monthlyReport.ItemName = sale.Name;
                            monthlyReport.CompanyCode = sale.Field1;
                            monthlyReport.CompanyName = sale.Field2;
                            monthlyReport.CategoryCode = sale.Field3;
                            monthlyReport.CategoryName = sale.Field4;
                        }
                        monthlyReport.SaleQuantity[i] = sale.Count2;
                        monthlyReport.SaleAmount[i] = sale.Total;
                    }
                }
                reportList.Add(monthlyReport);
            }

            return reportList.OrderBy(x => x.ItemName).ToList();
        }

        public async Task<List<dynamic>> SalesVsInstallationReport(QueryParameters queryParameters)
        {
            if (queryParameters.From == null || queryParameters.To == null)
                throw new ArgumentException("From and To dates are required.");

            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = queryParameters.From.Value.Date.AddHours(-utcOffset);
            var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = queryParameters.FilterDescription?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = queryParameters.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = queryParameters.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var capacityCodes = queryParameters.CapacityCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = queryParameters.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterBranch = queryParameters.FilterDescription != null &&
                                !queryParameters.FilterDescription.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = queryParameters.CompanyCode != null &&
                                 !queryParameters.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = queryParameters.CategoryCode != null &&
                                  !queryParameters.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCapacity = queryParameters.CapacityCode != null &&
                                  !queryParameters.CapacityCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = queryParameters.TypeCode != null &&
                              !queryParameters.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);


            bool filterSearch = queryParameters.HasQuery() && !string.IsNullOrWhiteSpace(queryParameters.Search);

            var search = filterSearch ? queryParameters.Search!.Trim().ToUpper() : string.Empty;


            bool byInvoiceDate = queryParameters.ReportType != null &&
                                 queryParameters.ReportType.Equals(Common.TransactionType.INV, StringComparison.OrdinalIgnoreCase);

            // =========================
            // SALES QUERY
            // =========================
            var salesQuery = await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV ||
                     x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereIf(filterBranch, x => branchCodes!.Contains(x.CompanyCode!))
                .WhereIf(filterCompany, x => companyCodes!.Contains(x.Item!.CompanyCode!))
                .WhereIf(filterCategory, x => categoryCodes!.Contains(x.Item!.CategoryCode!))
                .WhereIf(filterCapacity, x => capacityCodes!.Contains(x.Item!.CapacityCode!))
                .WhereIf(filterType, x => typeCodes!.Contains(x.Item!.TypeCode!))
                .WhereIf(filterSearch, x => x.ItemCode != null && x.ItemCode.Trim().ToUpper().Contains(search))
                .GroupBy(x => new
                {
                    Code = x.CompanyCode,
                    Name = x.Company!.Name
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name,

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // INSTALLATION QUERY
            // =========================
            var installationQuery = await _dbContext.InstallerDetails
                .AsNoTracking()
                .WhereIf(byInvoiceDate, x => x.InstallerHeader!.Invoice.TransactionDate >= fromDate &&
                                             x.InstallerHeader!.Invoice.TransactionDate < toDate)
                .WhereIf(!byInvoiceDate, x => x.TransactionDate >= fromDate &&
                                              x.TransactionDate < toDate)
                .WhereIf(filterBranch, x => branchCodes!.Contains(x.BranchCode!))
                .WhereIf(filterCompany, x => companyCodes!.Contains(x.Item!.CompanyCode!))
                .WhereIf(filterCategory, x => categoryCodes!.Contains(x.Item!.CategoryCode!))
                .WhereIf(filterCapacity, x => capacityCodes!.Contains(x.Item!.CapacityCode!))
                .WhereIf(filterType, x => typeCodes!.Contains(x.Item!.TypeCode!))
                .WhereIf(filterSearch, x => x.ItemCode != null && x.ItemCode.Trim().ToUpper().Contains(search))
                .GroupBy(x => new
                {
                    Code = x.BranchCode,
                    Name = x.Branch!.Name
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name,

                    Count2 = 0,

                    Count3 = g.Sum(x => x.Quantity ?? 0)
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var reportList = salesQuery
                .Concat(installationQuery)
                .GroupBy(x => x.Code)
                .Select(g => new
                {
                    BranchName = (g.Select(x => x.Name).FirstOrDefault(name => !string.IsNullOrWhiteSpace(name)) ?? g.Key ?? string.Empty).Trim(),
                    SaleCount = g.Sum(x => x.Count2),
                    InstallationCount = g.Sum(x => x.Count3 ?? 0)
                })
                .OrderBy(x => x.BranchName)
                .ToList();

            GlobalVariables.TotalCount = reportList.Count;

            return reportList
                .Select(x => (dynamic)new
                {
                    x.BranchName,
                    x.SaleCount,
                    x.InstallationCount,

                    InstallationPercentage = x.SaleCount == 0
                        ? 0
                        : Math.Round(x.InstallationCount / x.SaleCount * 100, 0, MidpointRounding.AwayFromZero)
                })
                .ToList();
        }
    }
}
