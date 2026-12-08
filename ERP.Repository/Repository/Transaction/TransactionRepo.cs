using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Common.ViewModel.Report;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class TransactionRepo : ITransactionRepo
    {

        private DbContext _dbContext;

        public TransactionRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #region FINANCIAL YEAR CLOSING
        public async Task<int> UPDATE_OPENING_STOCK_ENTRIES(string FinancialYear, List<Transaction> OpeningBalances, List<string> ExcludeBranchList)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            #region REMOVE_PREVIOUS_OPENING BALANCE
            _dbContext.Transactions.RemoveRange(_dbContext.Transactions.Where(x => x.TransactionDate == lastDate_FinancialYear && x.TransactionYear == newFinancialYear && !ExcludeBranchList.Contains(x.CompanyCode)));
            var _result = await _dbContext.SaveChangesAsync();
            #endregion

            await _dbContext.Transactions.AddRangeAsync(OpeningBalances);
            _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UPDATE_OPENING_STOCK_ENTRIES_FOR_SPECIFIC_BRANCH(string FinancialYear, List<Transaction> OpeningBalances, List<string> BranchList)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            #region REMOVE_PREVIOUS_OPENING BALANCE
            _dbContext.Transactions.RemoveRange(_dbContext.Transactions.Where(x => x.TransactionDate == lastDate_FinancialYear && x.TransactionYear == newFinancialYear && BranchList.Contains(x.CompanyCode)));
            var _result = await _dbContext.SaveChangesAsync();
            #endregion

            await _dbContext.Transactions.AddRangeAsync(OpeningBalances);
            _result = await _dbContext.SaveChangesAsync();

            return _result;
        }
        #endregion

        #region SERIAL NUMBER OPENING ENTRIES
        public async Task<int> ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(List<ItemSerialNumberHistory> OpeningBalances)
        {
            await _dbContext.ItemSerialNumberHistories.AddRangeAsync(OpeningBalances);
            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id, string SerialNumber)
        {
            var entity = await _dbContext.ItemSerialNumberHistories.FindAsync(Id);
            if (entity is null)
                return 0;

            entity.SerialNumber = SerialNumber;
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id)
        {
            var entity = await _dbContext.ItemSerialNumberHistories.FindAsync(Id);
            if (entity is null)
                return 0;

            entity.Status = (int)Status.Deleted;
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<List<ItemSerialNumberHistory>> GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(string ItemCode, string BranchCode, string? StoreCode)
        {
            //TO GET OPENING BALANCE
            return await _dbContext.ItemSerialNumberHistories
                                   .WhereIf(BranchCode == Constants.HEADOFFICE, x => x.ItemCode == ItemCode &&
                                                                                            x.BranchCode == BranchCode &&
                                                                                            x.StoreCode == StoreCode &&
                                                                                            x.TransactionId == null)
                                   .WhereIf(BranchCode != Constants.HEADOFFICE, x => x.ItemCode == ItemCode &&
                                                                                            x.BranchCode == BranchCode &&
                                                                                            x.TransactionId == null)

                                   .ToListAsync();
        }

        //FINANCIAL YEAR CLOSING - CARRY FORWARD IN-STOCK SERIAL NUMBERS AS NEXT YEAR OPENING BALANCE
        public async Task<int> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER_FOR_CLOSING(string FinancialYear, List<string> ExcludeBranchList)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            //Years ending before the serial implementation date have no serial history to carry forward;
            //their next-year opening rows are user-scanned seeds and must not be deleted/regenerated.
            var _implementationDateSetting = await _dbContext.GlobalVariables
                                                             .FirstOrDefaultAsync(x => x.Key == SERIAL_NUMBER.SERIAL_NO_IMPLEMENTATION_DATE);

            if (_implementationDateSetting != null && !string.IsNullOrWhiteSpace(_implementationDateSetting.Value))
            {
                var _implementationDate = DateTime.Parse(_implementationDateSetting.Value.Trim('"'),
                                                         null,
                                                         System.Globalization.DateTimeStyles.RoundtripKind);

                if (lastDate_FinancialYear.Date < _implementationDate.Date)
                    return 0;
            }

            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var toDate = lastDate_FinancialYear.Date.AddDays(1).AddHours(-_utcTimeOffset);

            //NET IN-STOCK PER BRANCH/STORE/ITEM/SERIAL AS OF CLOSING DATE
            //Null-safe on Transaction so previous years' opening entries (TransactionId == null) are counted too.
            var _serialStock = await _dbContext.ItemSerialNumberHistories
                                     .FromDate(FinancialYear)
                                     .Where(x => x.TransactionDate < toDate
                                              && x.Branch.Status != (int)Status.NotActive
                                              && (x.Transaction == null || x.Transaction.TransactionStatus != TransactionStatus.PENDING)
                                              && !ExcludeBranchList.Contains(x.BranchCode))
                                     //Head Office is Store-wise; Branches carry stock without StoreCode (whole branch)
                                     .GroupBy(x => new
                                     {
                                         x.BranchCode,
                                         StoreCode = x.BranchCode == Constants.HEADOFFICE ? x.StoreCode : null,
                                         x.ItemCode,
                                         x.SerialNumber
                                     })
                                     .Select(g => new
                                     {
                                         g.Key.BranchCode,
                                         g.Key.StoreCode,
                                         g.Key.ItemCode,
                                         g.Key.SerialNumber,
                                         Stock = g.Sum(t => (t.Type == TransactionType.INV ||
                                                             t.Type == TransactionType.PRN ||
                                                             t.Type == TransactionType.ISS)
                                                                 ? -t.Quantity
                                                                 : t.Quantity)
                                     })
                                     .Where(x => x.Stock != 0)
                                     .ToListAsync();

            var _openingBalances = _serialStock.Select(x => new ItemSerialNumberHistory
            {
                BranchCode = x.BranchCode,
                StoreCode = x.StoreCode,
                ItemCode = x.ItemCode,
                SerialNumber = x.SerialNumber,
                TransactionDate = lastDate_FinancialYear,
                CreationDate = DateTime.UtcNow,
                TransactionYear = newFinancialYear,
                Type = TransactionType.BIL,
                Quantity = x.Stock,
                TransactionId = null,
                CreatedBy = Constants.SYSTEM_FY_CLOSING,
                Status = (int)Status.Active
            }).ToList();

            #region REMOVE_PREVIOUS_OPENING BALANCE
            _dbContext.ItemSerialNumberHistories.RemoveRange(
                _dbContext.ItemSerialNumberHistories.Where(x => x.TransactionDate == lastDate_FinancialYear &&
                                                                x.TransactionYear == newFinancialYear &&
                                                                x.TransactionId == null &&
                                                                !ExcludeBranchList.Contains(x.BranchCode)));
            await _dbContext.SaveChangesAsync();
            #endregion

            await _dbContext.ItemSerialNumberHistories.AddRangeAsync(_openingBalances);
            return await _dbContext.SaveChangesAsync();
        }
        #endregion
        public async Task<IQueryable<Transaction>> GetAll()
        {
            return _dbContext.Transactions;
        }

        #region Average Rate Calculator
        public async Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates(DateTime ToDate, string FinancialYear, List<string> RequiredItems)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            //Include whole To-day (same window as ItemStock), otherwise opening rows dated on FY start day get excluded
            var _toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _requiredTransactionTypes = new string[] { "REC", "ISS", "BIL", "PRN", "INV", "SRN" };

            //var _itemDetails = await _dbContext.Transactions
            //    .FromDate(FinancialYear)
            //    .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= ToDate.Date && x.CompanyCode == Constants.HEADOFFICE)
            //    .Where(x => RequiredItems.Contains(x.ItemCode) && _requiredTransactionTypes.Contains(x.Type))
            //    .GroupBy(x => new { x.ItemCode })
            //    .Select(x => new ItemAverageRate
            //    {
            //        Transactions = x
            //        //.OrderBy(x => x.TransactionDate)
            //        .Select(x => new ItemTransaction
            //        {
            //            Id = x.Id,
            //            TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset),
            //            Type = x.Type,
            //            ActualRate = (x.Type == TransactionType.BIL) ? x.ActualRate : ((x.Type == TransactionType.PRN) ? x.PurchaseRate : 0),
            //            PurchaseRate = (x.Type == TransactionType.BIL) ? x.PurchaseRate : 0,
            //            SalemanRate = (x.Type != TransactionType.BIL) ? x.SalemanRate : 0,
            //            Quantity = x.Quantity,
            //            BalanceQuantity = (x.Type == TransactionType.BIL || x.Type == TransactionType.REC || x.Type == TransactionType.SRN) ? x.Quantity : -x.Quantity,
            //        })
            //        .ToList(),
            //        ItemCode = x.Key.ItemCode
            //    })
            //    .ToDictionaryAsync(x => x.ItemCode);

            var _transactions = await _dbContext.Transactions
                                                .AsNoTracking()
                                                .FromDate(FinancialYear)
                                                .Where(x =>
                                                    x.TransactionDate < _toDate &&
                                                    x.CompanyCode == Constants.HEADOFFICE &&
                                                    RequiredItems.Contains(x.ItemCode) &&
                                                    _requiredTransactionTypes.Contains(x.Type))
                                                .Select(x => new
                                                {
                                                    x.Id,
                                                    x.ItemCode,
                                                    x.TransactionDate,
                                                    x.Type,
                                                    x.ActualRate,
                                                    x.PurchaseRate,
                                                    x.SalemanRate,
                                                    x.Quantity
                                                })
                                                .ToListAsync();

            var _itemDetails = _transactions
                .GroupBy(x => x.ItemCode)
                .Select(x => new ItemAverageRate
                {
                    Transactions = x
                    .Select(x => new ItemTransaction
                    {
                        Id = x.Id,

                        TransactionDate =
                            x.TransactionDate.AddHours(_utcTimeOffset),

                        Type = x.Type,

                        ActualRate =
                            x.Type == TransactionType.BIL
                                ? x.ActualRate
                                : (x.Type == TransactionType.PRN
                                    ? x.PurchaseRate
                                    : 0),

                        PurchaseRate =
                            x.Type == TransactionType.BIL
                                ? x.PurchaseRate
                                : 0,

                        SalemanRate =
                            x.Type != TransactionType.BIL
                                ? x.SalemanRate
                                : 0,

                        Quantity = x.Quantity,

                        BalanceQuantity =
                            x.Type == TransactionType.BIL ||
                            x.Type == TransactionType.REC ||
                            x.Type == TransactionType.SRN
                                ? x.Quantity
                                : -x.Quantity
                    })
                    .ToList(),

                    ItemCode = x.Key
                })
                .ToDictionary(x => x.ItemCode);

            //Calculate Average of All Items
            foreach (var itemCode in _itemDetails.Keys)
            {
                //Use selected FinancialYear directly; deriving it from ToDate picks previous FY when ToDate is the FY-start (opening) day
                var _financialYearStartingDate = _FinancialYear.GetStartingDate(FinancialYear).Date;

                #region OPENING BALANCE 
                var _result = _itemDetails[itemCode].Transactions
                                                    .Where(x => x.TransactionDate.Value.Date == _financialYearStartingDate);

                var _openingBalance = new Transaction
                {
                    ItemCode = itemCode,
                    Quantity = (_result.Count() == 0) ? 0 : _result.Sum(x => x.Quantity),
                    ActualRate = (_result.Count() == 0) ? 0 : _result.FirstOrDefault().ActualRate,
                    PurchaseRate = (_result.Count() == 0) ? 0 : _result.FirstOrDefault().PurchaseRate ?? 0,
                };
                #endregion

                var _itemTransactionList = _itemDetails[itemCode].Transactions
                                                                 .Where(x => x.TransactionDate.Value.Date > _financialYearStartingDate)
                                                                 .OrderBy(x => x.TransactionDate)
                                                                 .ThenBy(x => x.Id)
                                                                 .ToList();

                // Calculate running balance based on transaction types and update ledger balances
                double _runningBalance = _openingBalance.Quantity;

                double _tempAveragePurchaseRate = _openingBalance.PurchaseRate;
                double _tempAverageActualRate = _openingBalance.ActualRate ?? 0;

                double _runningAveragePurchaseRateAmount = (_openingBalance.PurchaseRate) * (_openingBalance.Quantity);
                double _runningAverageActualRateAmount = (_openingBalance.ActualRate ?? 0) * (_openingBalance.Quantity);

                //Here I start from 0 Index because, in this list I'm not adding opening balance.
                for (int i = 0; i < _itemTransactionList.Count; i++)
                {
                    // Calculate balance based on various transaction types
                    _itemTransactionList[i].Balance = _runningBalance + _itemTransactionList[i].BalanceQuantity;
                    _runningBalance = _itemTransactionList[i].Balance ?? 0;

                    if (_itemTransactionList[i].Type == TransactionType.BIL && _runningBalance != 0)
                    {
                        //Average Purchase Rate
                        _itemTransactionList[i].AveragePurchaseRate = (_runningAveragePurchaseRateAmount + (_itemTransactionList[i].PurchaseRate * _itemTransactionList[i].Quantity)) / _runningBalance;
                        _tempAveragePurchaseRate = _itemTransactionList[i].AveragePurchaseRate ?? 0;

                        //Average Actual Rate
                        _itemTransactionList[i].AverageActualRate = (_runningAverageActualRateAmount + (_itemTransactionList[i].ActualRate * _itemTransactionList[i].Quantity)) / _runningBalance;
                        _tempAverageActualRate = _itemTransactionList[i].AverageActualRate ?? 0;
                    }
                    else
                    {
                        //Average Purchase Rate
                        _itemTransactionList[i].AveragePurchaseRate = _tempAveragePurchaseRate;

                        //Average Actual Rate
                        _itemTransactionList[i].AverageActualRate = _tempAverageActualRate;
                    }

                    //Average Purchase Rate
                    _runningAveragePurchaseRateAmount = _itemTransactionList[i].AveragePurchaseRate * _runningBalance ?? 0;

                    //Average Actual Rate
                    _runningAverageActualRateAmount = _itemTransactionList[i].AverageActualRate * _runningBalance ?? 0;
                }

                _itemDetails[itemCode].AveragePurchaseRate = _tempAveragePurchaseRate;
                _itemDetails[itemCode].AverageActualRate = _tempAverageActualRate;


                _itemDetails[itemCode].Transactions = _itemTransactionList;
            }


            return _itemDetails;
        }

        public async Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates_ForBranch(DateTime ToDate, string FinancialYear, List<string> RequiredItems, string BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            //Include whole To-day (same window as ItemStock), otherwise opening rows dated on FY start day get excluded
            var _toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (BranchCode == Constants.HEADOFFICE)
                throw new Exception("HeadOffice Code Not Allowed!");

            var _requiredTransactionTypes = new string[] { "REC", "ISS", "BIL", "PRN", "INV", "SRN" };

            var _itemDetails = await _dbContext.Transactions
                .FromDate(FinancialYear)
                .Where(x => x.TransactionDate < _toDate && x.CompanyCode == BranchCode)
                .Where(x => RequiredItems.Contains(x.ItemCode) && _requiredTransactionTypes.Contains(x.Type))
                .OrderBy(x => x.TransactionDate.AddHours(_utcTimeOffset))
                .ThenBy(x => x.Type)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemAverageRate
                {
                    Transactions = x
                    .OrderBy(x => x.TransactionDate)
                    .Select(x => new ItemTransaction
                    {
                        TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset),
                        Type = x.Type,
                        PurchaseRate = (x.Type == TransactionType.BIL || x.Type == TransactionType.PRN) ? x.PurchaseRate : 0,
                        SalemanRate = (x.Type == TransactionType.ISS || x.Type == TransactionType.REC) ? x.SalemanRate : 0,
                        Quantity = x.Quantity,
                        BalanceQuantity = (x.Type == TransactionType.BIL || x.Type == TransactionType.REC || x.Type == TransactionType.SRN) ? x.Quantity : -x.Quantity,
                    })
                    .ToList(),
                    ItemCode = x.Key.ItemCode
                })
                .ToDictionaryAsync(x => x.ItemCode);

            //Calculate Average of All Items
            foreach (var itemCode in _itemDetails.Keys)
            {
                //Use selected FinancialYear directly; deriving it from ToDate picks previous FY when ToDate is the FY-start (opening) day
                var _financialYearStartingDate = _FinancialYear.GetStartingDate(FinancialYear).Date;

                #region OPENING BALANCE 
                var _result = _itemDetails[itemCode].Transactions
                                                    .Where(x => x.TransactionDate.Value.Date == _financialYearStartingDate);

                var _openingBalance = new Transaction
                {
                    ItemCode = itemCode,
                    Quantity = (_result.Count() == 0) ? 0 : _result.Sum(x => x.Quantity),
                    PurchaseRate = (_result.Count() == 0) ? 0 : _result.FirstOrDefault().PurchaseRate ?? 0,
                };
                #endregion

                var _itemTransactionList = _itemDetails[itemCode].Transactions
                                                                 .Where(x => x.TransactionDate.Value.Date > _financialYearStartingDate)
                                                                 .ToList();

                // Calculate running balance based on transaction types and update ledger balances
                double _runningBalance = _openingBalance.Quantity;

                double _tempAveragePurchaseRate = _openingBalance.PurchaseRate;

                double _runningAveragePurchaseRateAmount = (_openingBalance.PurchaseRate) * (_openingBalance.Quantity);

                //Here I start from 0 Index because, in this list I'm not adding opening balance.
                for (int i = 0; i < _itemTransactionList.Count; i++)
                {
                    // Calculate balance based on various transaction types
                    _itemTransactionList[i].Balance = _runningBalance + _itemTransactionList[i].BalanceQuantity;
                    _runningBalance = _itemTransactionList[i].Balance ?? 0;

                    if ((_itemTransactionList[i].Type == TransactionType.BIL) && _runningBalance != 0)
                    {
                        //Average Purchase Rate
                        _itemTransactionList[i].AveragePurchaseRate = (_runningAveragePurchaseRateAmount + (_itemTransactionList[i].PurchaseRate * _itemTransactionList[i].Quantity)) / _runningBalance;
                        _tempAveragePurchaseRate = _itemTransactionList[i].AveragePurchaseRate ?? 0;

                    }
                    else if ((_itemTransactionList[i].Type == TransactionType.REC) && _runningBalance != 0)
                    {
                        //Average SM Rate
                        _itemTransactionList[i].AveragePurchaseRate = (_runningAveragePurchaseRateAmount + (_itemTransactionList[i].SalemanRate * _itemTransactionList[i].Quantity)) / _runningBalance;
                        _tempAveragePurchaseRate = _itemTransactionList[i].AveragePurchaseRate ?? 0;

                    }
                    else
                    {
                        //Average Purchase Rate
                        _itemTransactionList[i].AveragePurchaseRate = _tempAveragePurchaseRate;

                    }

                    //Average Purchase Rate
                    _runningAveragePurchaseRateAmount = _itemTransactionList[i].AveragePurchaseRate * _runningBalance ?? 0;
                }

                _itemDetails[itemCode].AveragePurchaseRate = _tempAveragePurchaseRate;


                _itemDetails[itemCode].Transactions = _itemTransactionList;
            }


            return _itemDetails;
        }

        public async Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates_ForBranch_WithSimpleAverage(DateTime ToDate, string FinancialYear, List<string> RequiredItems, string BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            //Include whole To-day (same window as ItemStock), otherwise opening rows dated on FY start day get excluded
            var _toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (BranchCode == Constants.HEADOFFICE)
                throw new Exception("HeadOffice Code Not Allowed!");

            var _requiredTransactionTypes = new string[] { "REC", "BIL" };

            var _purchaseDetails = await _dbContext.Transactions
                .FromDate(FinancialYear)
                .Where(x => x.TransactionDate < _toDate && x.CompanyCode == BranchCode)
                .Where(x => RequiredItems.Contains(x.ItemCode) && _requiredTransactionTypes.Contains(x.Type))
                .OrderBy(x => x.TransactionDate.AddHours(_utcTimeOffset))
                .ThenBy(x => x.Type)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemAverageRate
                {
                    Transactions = x
                    .OrderBy(x => x.TransactionDate)
                    .Select(x => new ItemTransaction
                    {
                        Amount = x.CreditAmount,
                        Quantity = x.Quantity,
                    })
                    .ToList(),
                    ItemCode = x.Key.ItemCode
                })
                .ToDictionaryAsync(x => x.ItemCode);

            //Calculate Average of All Items
            foreach (var itemCode in _purchaseDetails.Keys)
            {
                var _itemTransactionList = _purchaseDetails[itemCode].Transactions.ToList();

                _purchaseDetails[itemCode].AveragePurchaseRate = _itemTransactionList.Sum(x => x.Amount) / _itemTransactionList.Sum(x => x.Quantity);
            }

            return _purchaseDetails;
        }
        #endregion

        #region Sale Dashboard
        /// <summary>
        /// Get All Sale Cash+Credit+Installment with Quantity and Amount
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCCISaleWithAQ(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    return await _dbContext.Transactions
        //       .Where(x =>
        //       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //       x.Company.Status != (int)Common.Status.NotActive)

        //       .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //       //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //       .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //       .GroupBy(x => new
        //       {
        //           code = x.SaleDetails.ReferenceCode == null ? SaleCode.Cash : x.SaleDetails.ReferenceCode.Substring(0, 2)
        //       })

        //       .Select(x => new SaleVM
        //       {
        //           Name = x.Key.code,
        //           Count = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity), // Sum of Quantity
        //           Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount) //Sum of Amount
        //       })
        //       .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCCISaleWithAQ(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            // ✅ FIX 4: Group + projection
            return await query
                .GroupBy(x => new
                {
                    code = x.ReferenceCode == null
                        ? SaleCode.Cash
                        : x.ReferenceCode.Substring(0, 2)
                })
                .Select(g => new SaleVM
                {
                    Name = g.Key.code,

                    Count = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                })
                .Where(x => x.Total != 0)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Month Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetTotalSaleMonthWise(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //                .Where(x =>
        //                (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //                x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //                x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //                x.Company.Status != (int)Common.Status.NotActive)
        //                .WhereSaleType(salesFilter.SaleType);


        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //                //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //                .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => x.SaleDetails.TransactionDate.AddHours(_utcTimeOffset).Month)
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Count = x.Key
        //               })
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetTotalSaleMonthWise(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    Year = x.TransactionDate.AddHours(offset).Year,
                    Month = x.TransactionDate.AddHours(offset).Month
                })
                .Select(g => new SaleVM
                {
                    Count = g.Key.Month,
                    Count4 = g.Key.Year,

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .ToListAsync();
        }
        /// <summary>
        /// Get Sale Branch Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetBranchWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //                //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //                .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.SaleDetails.CompanyCode, x.SaleDetails.Company.Name, x.SaleDetails.Company.ZoneCode, ZoneDescription = x.SaleDetails.Company.Zone.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.CompanyCode,
        //                   Name = x.Key.Name.Trim(),
        //                   Field2 = x.Key.ZoneCode,
        //                   Field3 = x.Key.ZoneDescription.Trim()
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetBranchWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.CompanyCode,
                    Name = x.Company.Name,
                    x.Company.ZoneCode,
                    ZoneDescription = x.Company.Zone.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CompanyCode,
                    Name = g.Key.Name.Trim(),

                    Field2 = g.Key.ZoneCode,
                    Field3 = g.Key.ZoneDescription.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Zone Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetZoneWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //                 //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //                 .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.SaleDetails.Company.Zone.Code, x.SaleDetails.Company.Zone.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.Code,
        //                   Name = x.Key.Description.Trim(),
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetZoneWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Company.Zone.Code,
                    x.Company.Zone.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Description.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Type Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetTypeWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //                //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //                .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.TypeCode, comName = x.Items.Type.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.TypeCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetTypeWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Item.TypeCode,
                    Name = x.Item.Type.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.TypeCode,
                    Name = g.Key.Name.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Company Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCompanyWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //                //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //                .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.CompanyCode, comName = x.Items.Company.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.CompanyCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCompanyWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Item.CompanyCode,
                    Name = x.Item.Company.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CompanyCode,
                    Name = g.Key.Name.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Category Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCategoryWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.CategoryCode, comName = x.Items.Category.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.CategoryCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCategoryWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Item.CategoryCode,
                    Name = x.Item.Category.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CategoryCode,
                    Name = g.Key.Name.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Category Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCapacityWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.CapacityCode, comName = x.Items.Capacity.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.CapacityCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCapacityWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Item.CapacityCode,
                    Name = x.Item.Capacity.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CapacityCode,
                    Name = g.Key.Name.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }
        public async Task<List<SaleVM>> GetSeriesWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Item.SeriesCode,
                    Name = x.Item.Series.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.SeriesCode,
                    Name = g.Key.Name.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Item Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetItemWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.Items.ItemCode.ToUpper()))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.ItemCode, name = x.Items.ItemDescription })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity)),
        //                   Code = x.Key.ItemCode,
        //                   Name = x.Key.name.Trim(),
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}
        public async Task<List<SaleVM>> GetItemWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var query = _dbContext.Transactions
                .AsNoTracking()

                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            query = query
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.Item.ItemCode,
                    Name = x.Item.ItemDescription
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.ItemCode,
                    Name = g.Key.Name.Trim(),

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.DebitAmount
                                : -x.CreditAmount)
                            : g.Sum(x => x.Type == Common.TransactionType.INV
                                ? x.Quantity
                                : -x.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }


        /// <summary>
        /// Get Sale Employee Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetEmployeeWiseSale(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
        //               .Join(_dbContext.Employees, SaleDetails => new { ec = SaleDetails.SaleDetails.EmployeeCode, cc = SaleDetails.SaleDetails.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (SaleDetails, Employees) => new { SaleDetails, Employees })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.SaleDetails.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.SaleDetails.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.SaleDetails.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.SaleDetails.Items.TypeCode))
        //               //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode == x.SaleDetails.Items.ItemCode)
        //               //.WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ItemCode.ToUpper().Contains(x.SaleDetails.Items.ItemCode.ToUpper()))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.SaleDetails.Items.ItemCode))

        //               .GroupBy(x => new { x.SaleDetails.SaleDetails.EmployeeCode, x.SaleDetails.SaleDetails.CompanyCode, empName = x.Employees.Name, comAbbrev = x.SaleDetails.SaleDetails.Company.Abbreviation, comName = x.SaleDetails.SaleDetails.Company.Name })
        //               .Select(x => new SaleVM
        //               {
        //                   Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT
        //                        ? x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.DebitAmount : -x.SaleDetails.SaleDetails.CreditAmount)
        //                        : x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.Quantity)),
        //                   Code = x.Key.empName.Trim(),
        //                   Name = x.Key.comAbbrev.Trim(),
        //                   Field3 = x.Key.comName.Trim(),
        //                   Field1 = x.Key.EmployeeCode,
        //                   Field2 = x.Key.CompanyCode,
        //               })
        //               .OrderByDescending(x => x.Total)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetEmployeeWiseSale(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var transactions = _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType);

            var query =
                from t in transactions

                join e in _dbContext.Employees
                    on new { t.EmployeeCode, t.CompanyCode }
                    equals new { EmployeeCode = e.Code, CompanyCode = e.BranchCode }

                select new { t, e };

            query = query

                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA,
                    x => zoneCodes.Contains(x.t.Company.ZoneCode))

                .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA,
                    x => branchCodes.Contains(x.t.CompanyCode))

                .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => employeeCodes.Contains(x.t.EmployeeCode))

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA,
                    x => companyCodes.Contains(x.t.Item.CompanyCode))

                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => categoryCodes.Contains(x.t.Item.CategoryCode))

                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA,
                    x => subCategoryCodes.Contains(x.t.Item.CapacityCode))

                .WhereIf(!string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA,
                    x => seriesCodes.Contains(x.t.Item.SeriesCode))

                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA,
                    x => typeCodes.Contains(x.t.Item.TypeCode))

                .WhereIf(salesFilter.ItemCodeList?.Any() == true &&
                         salesFilter.ItemCodeList.First().ToUpper() != Constants.ALLDATA,
                    x => salesFilter.ItemCodeList.Contains(x.t.ItemCode));

            return await query
                .GroupBy(x => new
                {
                    x.t.EmployeeCode,
                    x.t.CompanyCode,
                    EmpName = x.e.Name,
                    ComAbbrev = x.t.Company.Abbreviation,
                    ComName = x.t.Company.Name
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.EmpName.Trim(),
                    Name = g.Key.ComAbbrev.Trim(),
                    Field3 = g.Key.ComName.Trim(),
                    Field1 = g.Key.EmployeeCode,
                    Field2 = g.Key.CompanyCode,

                    Total = (long)(
                        salesFilter.ViewType == Common.Constants.AMOUNT
                            ? g.Sum(x => x.t.Type == Common.TransactionType.INV
                                ? x.t.DebitAmount
                                : -x.t.CreditAmount)
                            : g.Sum(x => x.t.Type == Common.TransactionType.INV
                                ? x.t.Quantity
                                : -x.t.Quantity))
                })
                .Where(x => x.Total != 0)
                .OrderByDescending(x => x.Total)
                .ToListAsync();
        }

        #endregion

        #region Margin Dashboard

        /// <summary>
        /// Get All Sale Cash+Credit+Installment with Quantity and Amount, with Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCCISaleWithAQWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //              .Where(x =>
        //              (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //              x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //              x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //              x.Company.Status != (int)Common.Status.NotActive)
        //              .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //       .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
        //       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //       .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //       .GroupBy(x => new
        //       {
        //           code = x.SaleDetails.ReferenceCode == null ? SaleCode.Cash : x.SaleDetails.ReferenceCode.Substring(0, 2)
        //       })

        //       .Select(g => new SaleVM
        //       {
        //           Name = g.Key.code,
        //           // Sum of Quantity
        //           Count = g.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //           //Sum of Amount                                                                                                                         
        //           Total = (long)g.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //           //Total Margin
        //           Count3 = (g.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (g.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (g.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (g.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //       })
        //       .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCCISaleWithAQWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => x.ReferenceCode == null
                    ? SaleCode.Cash
                    : x.ReferenceCode.Substring(0, 2))
                .Select(g => new SaleVM
                {
                    Name = g.Key,

                    Count = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Month Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetTotalSaleMonthWiseWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //                .Where(x =>
        //                (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //                x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //                x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //                x.Company.Status != (int)Common.Status.NotActive)
        //                .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => x.SaleDetails.TransactionDate.AddHours(_utcTimeOffset).Month)
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Count = x.Key
        //               })
        //               .ToListAsync();
        //}
        public async Task<List<SaleVM>> GetTotalSaleMonthWiseWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new { x.TransactionDate.Year, x.TransactionDate.Month })
                .Select(g => new SaleVM
                {
                    Count = g.Key.Month,
                    Count4 = g.Key.Year,

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Branch Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetBranchWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.SaleDetails.CompanyCode, x.SaleDetails.Company.Name, x.SaleDetails.Company.ZoneCode, ZoneDescription = x.SaleDetails.Company.Zone.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Field2 = x.Key.ZoneCode,
        //                   Field3 = x.Key.ZoneDescription.Trim(),
        //                   Code = x.Key.CompanyCode,
        //                   Name = x.Key.Name.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetBranchWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.CompanyCode,
                    x.Company.Name,
                    x.Company.ZoneCode,
                    ZoneDescription = x.Company.Zone.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CompanyCode,
                    Name = g.Key.Name.Trim(),
                    Field2 = g.Key.ZoneCode,
                    Field3 = g.Key.ZoneDescription.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        public async Task<List<SaleVM>> GetBranchWiseSaleAndStockWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            var financialYear = _FinancialYear.GetCurrentFinancialYearFromDate(salesFilter.To);
            //var financialYear = string.IsNullOrEmpty(salesFilter.FinancialYear)
            //    ? _FinancialYear.GetCurrentFinancialYear()
            //    : salesFilter.FinancialYear;

            var result = await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.CompanyCode,
                    x.Company.Name,
                    x.Company.ZoneCode,
                    ZoneDescription = x.Company.Zone.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CompanyCode,
                    Name = g.Key.Name.Trim(),
                    Field2 = g.Key.ZoneCode,
                    Field3 = g.Key.ZoneDescription.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();


            var stockDetail = await _dbContext.Transactions
                .AsNoTracking()
                .FromDate(financialYear)
                .Where(x => x.TransactionDate < toDate && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.ItemCode,
                    branchCode = x.CompanyCode,
                    rate = (salesFilter.RateType == RatesCode.SMRate || salesFilter.RateType == RatesCode.AverageSMRate) ? x.Item.SalemanRate : x.Item.RetailRate
                })
                .Select(x => new ItemStockVM
                {
                    ItemCode = x.Key.ItemCode.Trim(),
                    BranchCode = x.Key.branchCode,
                    Rate = x.Key.rate,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .ToListAsync();

            if (salesFilter.To.Date != _DateTime.Now().Date && salesFilter.RateType != RatesCode.AverageSMRate)
            {
                var _requiredItems = stockDetail.Select(x => x.ItemCode);

                var _priceList = await _dbContext.PriceChangeDetails
                                           .Where(x => x.CreationDate.Date <= salesFilter.To.Date && _requiredItems.Contains(x.ItemCode))

                                           .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                                                      x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                                                      x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                                                      x.PriceChangeHeader.SheetType == null)

                                           .Where(x => x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY ||
                                                      x.PriceChangeHeader.CostSheetType == null)

                                           .GroupBy(x => x.ItemCode)
                                           .Select(x => x.OrderByDescending(x => x.CreationDate).FirstOrDefault())
                                           .ToDictionaryAsync(x => x.ItemCode + "");

                foreach (var item in stockDetail)
                {
                    if (!_priceList.ContainsKey(item.ItemCode))
                    {
                        continue;
                    }

                    item.Rate = salesFilter.RateType == RatesCode.SMRate
                              ? _priceList[item.ItemCode].SalemanRate
                              : _priceList[item.ItemCode].RetailRate;
                }
            }

            if (salesFilter.RateType == RatesCode.AverageSMRate)
            {
                var _stockBranches = stockDetail
                            .Select(x => x.BranchCode)
                            .Distinct()
                            .Where(x => !string.IsNullOrEmpty(x) && x != Common.Constants.HEADOFFICE);

                foreach (var stockBranch in _stockBranches)
                {
                    var _branchItems = stockDetail
                                .Where(x => x.BranchCode == stockBranch)
                                .Select(x => x.ItemCode)
                                .Distinct()
                                .ToList();

                    Dictionary<string, ItemAverageRate> _averageRates = new();

                    if (salesFilter.AverageType == AVERAGE_TYPE.PERPETUAL)
                        _averageRates = await CalculateItemsAverageRates_ForBranch(salesFilter.To, financialYear, _branchItems, stockBranch!);
                    else
                        _averageRates = await CalculateItemsAverageRates_ForBranch_WithSimpleAverage(salesFilter.To, financialYear, _branchItems, stockBranch!);

                    foreach (var item in stockDetail.Where(x => x.BranchCode == stockBranch))
                    {
                        if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AveragePurchaseRate != 0)
                            item.Rate = _averageRates[item.ItemCode].AveragePurchaseRate;
                    }
                }
            }

            var stockResult = stockDetail
                        .GroupBy(x => x.BranchCode)
                        .Select(x => new
                        {
                            BranchCode = x.Key,
                            Stock = x.Sum(y => y.Stock),
                            Amount = x.Sum(y => y.Amount)
                        })
                        .ToDictionary(x => x.BranchCode + "");

            foreach (var item in result)
            {
                if (stockResult.TryGetValue(item.Code + "", out var stock))
                {
                    //Stock Quantity
                    item.Count4 = stock.Stock;
                    //Stock Amount
                    item.Margin1 = stock.Amount;
                }
            }

            return result;
        }

        /// <summary>
        /// Get Sale Zone Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetZoneWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.SaleDetails.Company.Zone.Code, x.SaleDetails.Company.Zone.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Code = x.Key.Code,
        //                   Name = x.Key.Description.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetZoneWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Company.Zone.Code,
                    x.Company.Zone.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Description.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = (g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate))),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Type Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetTypeWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.TypeCode, comName = x.Items.Type.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Code = x.Key.TypeCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetTypeWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.TypeCode,
                    comName = x.Item.Type.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.TypeCode,
                    Name = g.Key.comName.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Category Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCategoryWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.CategoryCode, comName = x.Items.Category.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Code = x.Key.CategoryCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCategoryWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.CategoryCode,
                    comName = x.Item.Category.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CategoryCode,
                    Name = g.Key.comName.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Company Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCompanyWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.CompanyCode, comName = x.Items.Company.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Code = x.Key.CompanyCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetCompanyWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.CompanyCode,
                    comName = x.Item.Company.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CompanyCode,
                    Name = g.Key.comName.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Capacity Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetCapacityWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.CapacityCode, comName = x.Items.Capacity.Description })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Code = x.Key.CapacityCode,
        //                   Name = x.Key.comName.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetSeriesWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.SeriesCode,
                    comName = x.Item.Series.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.SeriesCode,
                    Name = g.Key.comName.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }
        public async Task<List<SaleVM>> GetCapacityWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.CapacityCode,
                    comName = x.Item.Capacity.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CapacityCode,
                    Name = g.Key.comName.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Item Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetItemWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Items.ItemCode))

        //               .GroupBy(x => new { x.Items.ItemCode, name = x.Items.ItemDescription })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity))
        //                   )),
        //                   Code = x.Key.ItemCode,
        //                   Name = x.Key.name.Trim(),
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetItemWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.ItemCode,
                    name = x.Item.ItemDescription
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.ItemCode,
                    Name = g.Key.name.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.DebitAmount
                            : -x.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.PurchaseRate :
                                                                                 x.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        /// <summary>
        /// Get Sale Employee Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        //public async Task<List<SaleVM>> GetEmployeeWiseSaleWithMargin(ItemFilterVM salesFilter)
        //{
        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _query = _dbContext.Transactions
        //               .Where(x =>
        //               (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
        //               x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
        //               x.Company.Status != (int)Common.Status.NotActive)
        //               .WhereSaleType(salesFilter.SaleType);

        //    return await _query
        //               .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
        //               .Join(_dbContext.Employees, SaleDetails => new { ec = SaleDetails.SaleDetails.EmployeeCode, cc = SaleDetails.SaleDetails.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (SaleDetails, Employees) => new { SaleDetails, Employees })

        //               .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.SaleDetails.Company.ZoneCode))
        //               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.SaleDetails.CompanyCode))
        //               .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.SaleDetails.EmployeeCode))

        //                // 🔥 NEW RANGE FILTERS
        //               .WhereIf(!string.IsNullOrWhiteSpace(salesFilter.EmpCodeFrom),
        //                    x => string.Compare(x.SaleDetails.SaleDetails.EmployeeCode, salesFilter.EmpCodeFrom) >= 0)

        //               .WhereIf(!string.IsNullOrWhiteSpace(salesFilter.EmpCodeTo),
        //                    x => string.Compare(x.SaleDetails.SaleDetails.EmployeeCode, salesFilter.EmpCodeTo) <= 0)

        //               .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.SaleDetails.Items.CompanyCode))
        //               .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.SaleDetails.Items.CategoryCode))
        //               .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.SaleDetails.Items.CapacityCode))
        //               .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.SaleDetails.Items.TypeCode))
        //               .WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.SaleDetails.Items.ItemCode))

        //               .GroupBy(x => new { x.SaleDetails.SaleDetails.EmployeeCode, x.SaleDetails.SaleDetails.CompanyCode, empName = x.Employees.Name, comAbbrev = x.SaleDetails.SaleDetails.Company.Abbreviation, comName = x.SaleDetails.SaleDetails.Company.Name })
        //               .Select(x => new SaleVM
        //               {
        //                   //Total Amount
        //                   Total = (long)x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.DebitAmount : -x.SaleDetails.SaleDetails.CreditAmount),
        //                   //Total Quantity
        //                   Count2 = x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.Quantity),
        //                   //Total Margin
        //                   Count3 = (x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.DebitAmount : -x.SaleDetails.SaleDetails.CreditAmount)
        //                   -
        //                   (
        //                    salesFilter.RateType == Common.RatesCode.ActualRate ?
        //                    (x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.ActualRate * x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.ActualRate * x.SaleDetails.SaleDetails.Quantity))
        //                    : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
        //                    (x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.PurchaseRate * x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.PurchaseRate * x.SaleDetails.SaleDetails.Quantity))
        //                    :
        //                    (x.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.SalemanRate * x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.SalemanRate * x.SaleDetails.SaleDetails.Quantity))
        //                   )),
        //                   //EmployeeName
        //                   Code = x.Key.empName.Trim(),
        //                   //Company Abbrevation
        //                   Name = x.Key.comAbbrev.Trim(),
        //                   //Branch Name
        //                   Field3 = x.Key.comName.Trim(),
        //                   //Emp Code
        //                   Field1 = x.Key.EmployeeCode,
        //                   //Branch Code
        //                   Field2 = x.Key.CompanyCode,
        //               })
        //               .OrderByDescending(x => x.Count3)
        //               .ToListAsync();
        //}

        public async Task<List<SaleVM>> GetEmployeeWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var zoneCodes = salesFilter.ZoneCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var employeeCodes = salesFilter.EmployeeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterZone = salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterBranch = salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterEmployee = salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCompany = salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterCategory = salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSubCategory = salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && salesFilter.SeriesCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterType = salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA;
            bool filterItems = salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA;

            //Anything other than Active/NotActive (empty -or- "0") means no employee status filter
            int.TryParse(salesFilter.EmployeeStatus, out int employeeStatus);
            bool filterActiveEmployee = employeeStatus == (int)Common.Status.Active;
            bool filterNotActiveEmployee = employeeStatus == (int)Common.Status.NotActive;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereSaleType(salesFilter.SaleType)
                .WhereIf(filterZone, x => zoneCodes.Contains(x.Company.ZoneCode))
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterEmployee, x => employeeCodes.Contains(x.EmployeeCode))
                .WhereIf(!string.IsNullOrWhiteSpace(salesFilter.EmpCodeFrom),
                    x => string.Compare(x.EmployeeCode, salesFilter.EmpCodeFrom) >= 0)
                .WhereIf(!string.IsNullOrWhiteSpace(salesFilter.EmpCodeTo),
                    x => string.Compare(x.EmployeeCode, salesFilter.EmpCodeTo) <= 0)
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .Join(_dbContext.Employees,
                    t => new { ec = t.EmployeeCode, cc = t.CompanyCode },
                    emp => new { ec = emp.Code, cc = emp.BranchCode },
                    (t, emp) => new { Transaction = t, Employee = emp })
                .WhereIf(filterActiveEmployee,
                    x => x.Employee.Status != (int)Common.Status.NotActive)
                .WhereIf(filterNotActiveEmployee,
                    x => x.Employee.Status == (int)Common.Status.NotActive)
                .GroupBy(x => new
                {
                    x.Transaction.EmployeeCode,
                    x.Transaction.CompanyCode,
                    empName = x.Employee.Name,
                    comAbbrev = x.Transaction.Company.Abbreviation,
                    comName = x.Transaction.Company.Name
                })
                .Select(g => new SaleVM
                {
                    Field1 = g.Key.EmployeeCode,
                    Field2 = g.Key.CompanyCode,
                    Code = g.Key.empName.Trim(),
                    Name = g.Key.comAbbrev.Trim(),
                    Field3 = g.Key.comName.Trim(),

                    Total = (long)g.Sum(x =>
                        x.Transaction.Type == Common.TransactionType.INV
                            ? x.Transaction.DebitAmount
                            : -x.Transaction.CreditAmount),

                    Count2 = g.Sum(x =>
                        x.Transaction.Type == Common.TransactionType.INV
                            ? x.Transaction.Quantity
                            : -x.Transaction.Quantity),

                    Count3 = g.Sum(x =>
                        x.Transaction.Type == Common.TransactionType.INV
                            ? x.Transaction.DebitAmount
                            : -x.Transaction.CreditAmount)
                      -
                      g.Sum(x =>
                        (x.Transaction.Type == Common.TransactionType.INV ? 1 : -1) *
                        x.Transaction.Quantity *
                        (salesFilter.RateType == Common.RatesCode.ActualRate ? x.Transaction.ActualRate :
                         salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.Transaction.PurchaseRate :
                                                                                 x.Transaction.SalemanRate)),
                })
                .OrderByDescending(x => x.Count3)
                .ToListAsync();
        }

        #endregion

        #region Sales Vs Complaint Dashboard
        public async Task<SaleVM> GetSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var complaintTypeIds =
           salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                            .Where(x => x.HasValue)
                            .Select(x => x!.Value)
                            .Distinct()
                            .ToList()
               : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);


            // =========================
            // SALES QUERY
            // =========================
            var salesQuery = await _dbContext.Transactions
                .AsNoTracking()
                .Where(x => x.Type == Common.TransactionType.INV ||
                 x.Type == Common.TransactionType.SRN)
                .Where(x =>
                    (x.Type == Common.TransactionType.INV ||
                     x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .SumAsync(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity);

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType != null,
                    x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                            ? (x.InvoiceDate)
                            : x.TransactionDate) >= fromDate &&
                         (salesFilter.DateType.ToUpper() == TransactionType.INV
                            ? (x.InvoiceDate)
                            : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .CountAsync();

            var sales = salesQuery;
            var complaints = complaintQuery;

            return new SaleVM
            {
                Count2 = sales,
                Count3 = complaints
            };
        }
        public async Task<List<SaleVM>> GetMonthWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            var complaintTypeIds =
                salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                 .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                                 .Where(x => x.HasValue)
                                 .Select(x => x!.Value)
                                 .Distinct()
                                 .ToList()
                    : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new { x.TransactionDate.Year, x.TransactionDate.Month })
                .Select(g => new SaleVM
                {
                    Count = g.Key.Month,
                    Count4 = g.Key.Year,

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new { x.TransactionDate.Year, x.TransactionDate.Month })
                .Select(g => new SaleVM
                {
                    Count = g.Key.Month,
                    Count4 = g.Key.Year,
                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Count, x.Count4 })
                        .Select(g => new SaleVM
                        {
                            Count = g.Key.Count,
                            Count4 = g.Key.Count4,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                .OrderByDescending(x => x.Count3)
                .ToList();
        }
        public async Task<List<SaleVM>> GetBranchWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            var complaintTypeIds =
                salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                 .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                                 .Where(x => x.HasValue)
                                 .Select(x => x!.Value)
                                 .Distinct()
                                 .ToList()
                    : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.CompanyCode,
                    Name = x.Company.Name
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.BranchCode,
                    Name = x.Branch.Name,
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),
                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================

            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                .OrderByDescending(x => x.Count3)
                .ToList();
        }
        public async Task<List<SaleVM>> GetTypeWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            var complaintTypeIds =
             salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                     .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                     .Where(x => x.HasValue)
                     .Select(x => x!.Value)
                     .Distinct()
                     .ToList()
             : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;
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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.Item.TypeCode,
                    Name = x.Item.Type.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.Item.TypeCode,
                    Name = x.Item.Type.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                .OrderByDescending(x => x.Count3)
                .ToList();
        }
        public async Task<List<SaleVM>> GetCategoryWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var complaintTypeIds =
                salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                 .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                                 .Where(x => x.HasValue)
                                 .Select(x => x!.Value)
                                 .Distinct()
                                 .ToList()
                    : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);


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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.CategoryCode,
                    categoryName = x.Item.Category.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CategoryCode,
                    Name = g.Key.categoryName.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    x.Item.CategoryCode,
                    categoryName = x.Item.Category.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.CategoryCode,
                    Name = g.Key.categoryName.Trim(),

                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                    .OrderByDescending(x => x.Count3)
                    .ToList();
        }
        public async Task<List<SaleVM>> GetCompanyWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var complaintTypeIds = salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                     .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                     .Where(x => x.HasValue)
                     .Select(x => x!.Value)
                     .Distinct()
                     .ToList()
            : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.Item.CompanyCode,
                    Name = x.Item.Company.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.Item.CompanyCode,
                    Name = x.Item.Company.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                    .OrderByDescending(x => x.Count3)
                    .ToList();
        }
        public async Task<List<SaleVM>> GetCapacityWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var complaintTypeIds = salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                     .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                     .Where(x => x.HasValue)
                     .Select(x => x!.Value)
                     .Distinct()
                     .ToList()
            : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                 .GroupBy(x => new
                 {
                     Code = x.Item.CapacityCode,
                     Name = x.Item.Capacity.Description
                 })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.Item.CapacityCode,
                    Name = x.Item.Capacity.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name,

                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                    .OrderByDescending(x => x.Count3)
                    .ToList();
        }
        public async Task<List<SaleVM>> GetSeriesWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var complaintTypeIds = salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                     .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                     .Where(x => x.HasValue)
                     .Select(x => x!.Value)
                     .Distinct()
                     .ToList()
            : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) &&
                                !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                 .GroupBy(x => new
                 {
                     Code = x.Item.SeriesCode,
                     Name = x.Item.Series.Description
                 })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.Item.SeriesCode,
                    Name = x.Item.Series.Description
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                    .OrderByDescending(x => x.Count3)
                    .ToList();
        }
        public async Task<List<SaleVM>> GetItemWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var complaintTypeIds = salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                     .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                     .Where(x => x.HasValue)
                     .Select(x => x!.Value)
                     .Distinct()
                     .ToList()
        : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;
            bool filterBranch = salesFilter.BranchCode != null &&
                                !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCompany = salesFilter.CompanyCode != null &&
                                 !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterCategory = salesFilter.CategoryCode != null &&
                                  !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterSubCategory = salesFilter.SubCategoryCode != null &&
                                     !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterType = salesFilter.TypeCode != null &&
                              !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                               !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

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
                .WhereIf(filterBranch, x => branchCodes.Contains(x.CompanyCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                .GroupBy(x => new
                {
                    Code = x.ItemCode,
                    Name = x.Item.ItemDescription
                })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count2 = g.Sum(x =>
                        x.Type == Common.TransactionType.INV
                            ? x.Quantity
                            : -x.Quantity),

                    Count3 = 0
                })
                .ToListAsync();

            // =========================
            // COMPLAINT QUERY
            // =========================
            var complaintQuery = await _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(salesFilter.DateType.ToUpper() == TransactionType.INV || salesFilter.DateType.ToUpper() == TransactionType.TRN,
                x => (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) >= fromDate && (salesFilter.DateType.ToUpper() == TransactionType.INV
                ? x.InvoiceDate
                : x.TransactionDate) < toDate)
                .WhereIf(filterBranch, x => branchCodes.Contains(x.BranchCode ?? x.Invoice.BranchCode))
                .WhereIf(filterCompany, x => companyCodes.Contains(x.Item.CompanyCode))
                .WhereIf(filterCategory, x => categoryCodes.Contains(x.Item.CategoryCode))
                .WhereIf(filterSubCategory, x => subCategoryCodes.Contains(x.Item.CapacityCode))
                .WhereIf(filterSeries, x => seriesCodes.Contains(x.Item.SeriesCode))
                .WhereIf(filterType, x => typeCodes.Contains(x.Item.TypeCode))
                .WhereIf(filterComplaintType, x => x.ComplaintTypes.Any(ct => complaintTypeIds.Contains(ct.Id)))
                .WhereIf(filterItems, x => salesFilter.ItemCodeList.Contains(x.ItemCode))
                 .GroupBy(x => new
                 {
                     Code = x.ItemCode,
                     Name = x.Item.ItemDescription
                 })
                .Select(g => new SaleVM
                {
                    Code = g.Key.Code,
                    Name = g.Key.Name.Trim(),

                    Count3 = g.Select(x => x.Id).Distinct().Count()
                })
                .ToListAsync();

            // =========================
            // MERGE DATA
            // =========================
            var result = salesQuery
                        .Concat(complaintQuery)
                        .GroupBy(x => new { x.Code, x.Name })
                        .Select(g => new SaleVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            Count2 = g.Sum(x => x.Count2),
                            Count3 = g.Sum(x => x.Count3)
                        })
                        .ToList();

            return result
                .OrderByDescending(x => x.Count3)
                .ToList();
        }
        public async Task<List<SaleVM>> GetComplaintTypeWiseData(ItemFilterVM salesFilter)
        {
            var utcOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-utcOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-utcOffset);

            var branchCodes = salesFilter.BranchCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var companyCodes = salesFilter.CompanyCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var categoryCodes = salesFilter.CategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var subCategoryCodes = salesFilter.SubCategoryCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var seriesCodes = salesFilter.SeriesCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var typeCodes = salesFilter.TypeCode?.Split(',', StringSplitOptions.RemoveEmptyEntries);

            bool filterBranch = salesFilter.BranchCode != null && !salesFilter.BranchCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterCompany = salesFilter.CompanyCode != null && !salesFilter.CompanyCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterCategory = salesFilter.CategoryCode != null && !salesFilter.CategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSubCategory = salesFilter.SubCategoryCode != null && !salesFilter.SubCategoryCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterSeries = !string.IsNullOrEmpty(salesFilter.SeriesCode) && !salesFilter.SeriesCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterType = salesFilter.TypeCode != null && !salesFilter.TypeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);
            bool filterItems = salesFilter.ItemCodeList?.Any() == true &&
                                     !salesFilter.ItemCodeList.First().Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase);

            var complaintTypeIds =
                salesFilter.EmployeeCode != null && !salesFilter.EmployeeCode.Equals(Constants.ALLDATA, StringComparison.OrdinalIgnoreCase) ? salesFilter.EmployeeCode
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                 .Select(x => int.TryParse(x, out var id) ? id : (int?)null)
                                 .Where(x => x.HasValue)
                                 .Select(x => x!.Value)
                                 .Distinct()
                                 .ToList()
                    : new List<int>();

            bool filterComplaintType = complaintTypeIds.Count > 0;

            var dateType = salesFilter.DateType?.ToUpper();
            bool filterDate = dateType == TransactionType.INV || dateType == TransactionType.TRN;
            bool byInvoice = dateType == TransactionType.INV;

            var linkQuery = _dbContext.ComplaintComplaintTypes
                .AsNoTracking()
                .Where(l => l.Complaint.Status != (int)Status.Deleted)
                .WhereIf(filterDate, l => (byInvoice ? l.Complaint.InvoiceDate : l.Complaint.TransactionDate) >= fromDate
                                       && (byInvoice ? l.Complaint.InvoiceDate : l.Complaint.TransactionDate) < toDate)
                .WhereIf(filterBranch, l => branchCodes.Contains(l.Complaint.BranchCode ?? l.Complaint.Invoice.BranchCode))
                .WhereIf(filterCompany, l => companyCodes.Contains(l.Complaint.Item.CompanyCode))
                .WhereIf(filterCategory, l => categoryCodes.Contains(l.Complaint.Item.CategoryCode))
                .WhereIf(filterSubCategory, l => subCategoryCodes.Contains(l.Complaint.Item.CapacityCode))
                .WhereIf(filterSeries, l => seriesCodes.Contains(l.Complaint.Item.SeriesCode))
                .WhereIf(filterType, l => typeCodes.Contains(l.Complaint.Item.TypeCode))
                .WhereIf(filterItems, l => salesFilter.ItemCodeList.Contains(l.Complaint.ItemCode))
                .WhereIf(filterComplaintType, l => complaintTypeIds.Contains(l.ComplaintTypeId));

            var complaintTypeList = await linkQuery
                .GroupBy(l => new { l.ComplaintType.Id, l.ComplaintType.Code, l.ComplaintType.Description })
                .Select(g => new SaleVM
                {
                    Count = g.Key.Id,
                    Code = g.Key.Code,
                    Name = g.Key.Description,
                    Count3 = g.Count()
                })
                .ToListAsync();

            return complaintTypeList
                .OrderByDescending(x => x.Count3)
                .ToList();
        }
        #endregion

        #region Profit Report
        /// <summary>
        /// Get Sale With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        public async Task<dynamic> GetSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       (x.TransactionDate >= fromDate &&
                       x.TransactionDate < toDate) &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            return await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { SaleDetails = Transactions, Items })

                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.SaleDetails.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .Select(x => new
                       {
                           //Total Amount
                           Amount = x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount,
                           //Total Quantity
                           Quantity = x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity,

                           Cost = salesFilter.RateType == Common.RatesCode.ActualRate ?
                            (x.SaleDetails.ActualRate)
                            : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                            (x.SaleDetails.PurchaseRate)
                            :
                            (x.SaleDetails.SalemanRate),
                           //Total Margin
                           Margin = (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount)
                           -
                           (
                            salesFilter.RateType == Common.RatesCode.ActualRate ? (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity) :
                            salesFilter.RateType == Common.RatesCode.PurchaseRate ? (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity) :
                            (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity)
                           ),
                           Code = x.SaleDetails.ItemCode.Trim(),
                           Name = x.Items.ItemDescription.Trim(),
                           TransactionNumber = x.SaleDetails.TransactionNumber.Trim(),
                           Date = x.SaleDetails.TransactionDate.AddHours(_utcTimeOffset)
                       })
                       .OrderBy(x => x.Date)
                       .ToDynamicListAsync();
        }

        public async Task<dynamic> GetMonthlyProfitReport(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       (x.TransactionDate >= fromDate &&
                       x.TransactionDate < toDate) &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            //For Sales
            var _sale = await _query
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .GroupBy(x => x.TransactionDate.AddHours(_utcTimeOffset).Date)
                       .Select(x => new MonthlyProfitReportVM
                       {
                           //Total Amount
                           Sale = x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                           //Total Quantity
                           Quantity = x.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                           Cost = x.Sum(x => ((salesFilter.RateType == Common.RatesCode.ActualRate) ? x.ActualRate : ((salesFilter.RateType == Common.RatesCode.PurchaseRate) ? x.PurchaseRate : x.SalemanRate)) * (x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity)),
                           Date = x.Key.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy"),
                           Day = x.Key.AddHours(_utcTimeOffset).ToString("dddd"),
                           DateTime = x.Key,
                       })
                       .ToListAsync();

            List<MonthlyProfitReportVM> _otherProfit = new();

            //To Calculate Other Profit
            _otherProfit = await _dbContext.Ledgers
                  .WhereProfitType(salesFilter.SaleType)
                  .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate) && x.CompanyCode == salesFilter.BranchCode /*&& x.AccountCode.StartsWith(Common.Constants.OTHER_INCOME)*/)
                  .GroupBy(x => x.TransactionDate.AddHours(_utcTimeOffset).Date)
                  .Select(g => new MonthlyProfitReportVM
                  {
                      OtherProfit = g.Sum(x => x.DebitAmount - x.CreditAmount),
                      Date = g.Key.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy"),
                      Day = g.Key.AddHours(_utcTimeOffset).ToString("dddd"),
                      DateTime = g.Key,
                  })
                  .Where(x => x.OtherProfit != 0)
                  .ToListAsync();

            //To Calculate Other Profit Adjustments
            var _adjustment = await _dbContext.Ledgers
                      .WhereProfitAdjustmentType(salesFilter.SaleType)
                      .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate) && x.CompanyCode == salesFilter.BranchCode)
                      .GroupBy(x => x.TransactionDate.AddHours(_utcTimeOffset).Date)
                      .Select(g => new MonthlyProfitReportVM
                      {
                          OtherProfitAdjustment = g.Sum(x => x.DebitAmount - x.CreditAmount),
                          Date = g.Key.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy"),
                          Day = g.Key.AddHours(_utcTimeOffset).ToString("dddd"),
                          DateTime = g.Key,
                      })
                      .Where(x => x.OtherProfitAdjustment != 0)
                      .ToListAsync();

            //To Calculate Expense
            var _expenseData = await _dbContext.Ledgers
                        .WhereExpenseType(salesFilter.SaleType)
                        .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate) && x.AccountCode.StartsWith("7"))
                        .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                        .GroupBy(x => x.TransactionDate.AddHours(_utcTimeOffset).Date)
                        .Select(g => new MonthlyProfitReportVM
                        {

                            Expense = g.Sum(g => g.DebitAmount - g.CreditAmount),
                            Date = g.Key.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy"),
                            Day = g.Key.AddHours(_utcTimeOffset).ToString("dddd"),
                            DateTime = g.Key,
                        })
                        .Where(x => x.Expense != 0)
                        .ToListAsync();


            for (int i = 0; i < _expenseData.Count; i++)
            {
                if (_sale.Where(x => x.Date == _expenseData[i].Date).Count() != 0)
                    _sale[_sale.IndexOf(_sale.FirstOrDefault(x => x.Date == _expenseData[i].Date))].Expense = _expenseData[i].Expense;
                else
                    _sale.Add(_expenseData[i]);
            }

            for (int i = 0; i < _otherProfit.Count; i++)
            {
                if (_sale.Where(x => x.Date == _otherProfit[i].Date).Count() != 0)
                    _sale[_sale.IndexOf(_sale.FirstOrDefault(x => x.Date == _otherProfit[i].Date))].OtherProfit = (-1) * _otherProfit[i].OtherProfit;
                else
                {
                    //Making it Positive
                    _otherProfit[i].OtherProfit = (-1) * _otherProfit[i].OtherProfit;
                    _sale.Add(_otherProfit[i]);
                }

            }

            for (int i = 0; i < _adjustment.Count; i++)
            {
                if (_sale.Where(x => x.Date == _adjustment[i].Date).Count() != 0)
                    _sale[_sale.IndexOf(_sale.FirstOrDefault(x => x.Date == _adjustment[i].Date))].OtherProfitAdjustment = (-1) * _adjustment[i].OtherProfitAdjustment;
                else
                {
                    //Making it Positive
                    _adjustment[i].OtherProfitAdjustment = (-1) * _adjustment[i].OtherProfitAdjustment;
                    _sale.Add(_adjustment[i]);
                }

            }

            return _sale.OrderBy(x => x.DateTime);
        }
        public async Task<dynamic> GetBranchProfitReportSummary(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       (x.TransactionDate >= fromDate && x.TransactionDate < toDate) &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            //For Sales
            var _sale = await _query
                       .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.Item.SeriesCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                       .Select(x => new MonthlyProfitSummaryReportVM
                       {
                           //Total Amount
                           Sale = x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                           //Total Quantity
                           Quantity = x.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                           //Cost = x.Sum(x => ((salesFilter.RateType == Common.RatesCode.ActualRate) ? x.ActualRate : ((salesFilter.RateType == Common.RatesCode.PurchaseRate) ? x.PurchaseRate : x.SalemanRate)) * (x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity)),
                           Cost =
                               salesFilter.RateType == Common.RatesCode.SMRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.CalculatedActualRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.NetCostRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                               : x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity),
                           BranchCode = x.Key.CompanyCode,
                           BranchName = x.Key.Name.Trim(),
                       })
                       .ToDictionaryAsync(x => x.BranchCode + "");

            //To Calculate Other Profit
            var _otherProfit = await _dbContext.Ledgers
                                               .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                                               .WhereProfitType(salesFilter.SaleType)
                                               .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate))
                                               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                                               .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                                               .Select(g => new MonthlyProfitSummaryReportVM
                                               {
                                                   OtherProfit = (-1) * g.Sum(x => x.DebitAmount - x.CreditAmount),
                                                   BranchCode = g.Key.CompanyCode,
                                                   BranchName = g.Key.Name.Trim(),
                                               })
                                               .Where(x => x.OtherProfit != 0)
                                               .ToDictionaryAsync(x => x.BranchCode + "");
            //To Calculate Expense
            var _expenseData = await _dbContext.Ledgers
                                               .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                                               .WhereExpenseType(salesFilter.SaleType)
                                               .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate) && x.AccountCode.StartsWith("7"))
                                               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                                               .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                                               .Select(g => new MonthlyProfitSummaryReportVM
                                               {
                                                   Expense = g.Sum(g => g.DebitAmount - g.CreditAmount),
                                                   BranchCode = g.Key.CompanyCode,
                                                   BranchName = g.Key.Name.Trim(),
                                               })
                                               .Where(x => x.Expense != 0)
                                               .ToDictionaryAsync(x => x.BranchCode + "");

            foreach (var item in _sale.Values)
            {
                item.OtherProfit = _otherProfit.ContainsKey(item.BranchCode) == true ? _otherProfit[item.BranchCode].OtherProfit : 0;
                item.Expense = _expenseData.ContainsKey(item.BranchCode) == true ? _expenseData[item.BranchCode].Expense : 0;
                item.ExpensePercentage = ((item.Expense / item.Sale) * 100);
                item.NetMarginPercentage = ((item.NetMargin / item.Sale) * 100);
            }


            return _sale.Values.OrderBy(x => x.BranchCode);
        }

        public async Task<dynamic> GetBranchProfitReportSummary_Yearly(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = salesFilter.PreviousFrom.Value.Date.AddHours(-_utcTimeOffset);
            var previousToDate = salesFilter.PreviousTo.Value.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            #region Previous
            var _query_Previous = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       (x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate) &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            //For Sales
            var _sale_Previous = await _query_Previous
                       .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.Item.SeriesCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                       .Select(x => new YearlyProfitSummaryReportVM
                       {
                           //Total Amount
                           PreviousSale = x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                           //Total Quantity
                           PreviousQuantity = x.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                           //PreviousCost = x.Sum(x => ((salesFilter.RateType == Common.RatesCode.ActualRate) ? x.ActualRate : ((salesFilter.RateType == Common.RatesCode.PurchaseRate) ? x.PurchaseRate : x.SalemanRate)) * (x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity)),
                           PreviousCost =
                               salesFilter.RateType == Common.RatesCode.SMRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.CalculatedActualRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.NetCostRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                               : x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity),
                           BranchCode = x.Key.CompanyCode,
                           BranchName = x.Key.Name.Trim(),
                       })
                       .ToDictionaryAsync(x => x.BranchCode + "");

            //To Calculate Other Profit
            var _otherProfit_Previous = await _dbContext.Ledgers
                                               .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                                               .WhereProfitType(salesFilter.SaleType)
                                               .Where(x => (x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate))
                                               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                                               .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                                               .Select(g => new YearlyProfitSummaryReportVM
                                               {
                                                   PreviousOtherProfit = (-1) * g.Sum(x => x.DebitAmount - x.CreditAmount),
                                                   BranchCode = g.Key.CompanyCode,
                                                   BranchName = g.Key.Name.Trim(),
                                               })
                                               .Where(x => x.PreviousOtherProfit != 0)
                                               .ToDictionaryAsync(x => x.BranchCode + "");
            //To Calculate Expense
            var _expenseData_Previous = await _dbContext.Ledgers
                                               .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                                               .WhereExpenseType(salesFilter.SaleType)
                                               .Where(x => (x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate) && x.AccountCode.StartsWith("7"))
                                               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                                               .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                                               .Select(g => new YearlyProfitSummaryReportVM
                                               {
                                                   PreviousExpense = g.Sum(g => g.DebitAmount - g.CreditAmount),
                                                   BranchCode = g.Key.CompanyCode,
                                                   BranchName = g.Key.Name.Trim(),
                                               })
                                               .Where(x => x.PreviousExpense != 0)
                                               .ToDictionaryAsync(x => x.BranchCode + "");

            foreach (var item in _sale_Previous.Values)
            {
                item.PreviousOtherProfit = _otherProfit_Previous.ContainsKey(item.BranchCode) == true ? _otherProfit_Previous[item.BranchCode].PreviousOtherProfit : 0;
                item.PreviousExpense = _expenseData_Previous.ContainsKey(item.BranchCode) == true ? _expenseData_Previous[item.BranchCode].PreviousExpense : 0;
                item.PreviousExpensePercentage = ((item.PreviousExpense / item.PreviousSale) * 100);
                item.PreviousNetMarginPercentage = ((item.PreviousNetMargin / item.PreviousSale) * 100);
            }
            #endregion

            #region Current 
            var _query_Current = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       (x.TransactionDate >= fromDate && x.TransactionDate < toDate) &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            //For Sales
            var _sale_Current = await _query_Current
                       .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.Item.SeriesCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                       .Select(x => new YearlyProfitSummaryReportVM
                       {
                           //Total Amount
                           CurrentSale = x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                           //Total Quantity
                           CurrentQuantity = x.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                           //CurrentCost = x.Sum(x => ((salesFilter.RateType == Common.RatesCode.ActualRate) ? x.ActualRate : ((salesFilter.RateType == Common.RatesCode.PurchaseRate) ? x.PurchaseRate : x.SalemanRate)) * (x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity)),
                           CurrentCost =
                               salesFilter.RateType == Common.RatesCode.SMRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.CalculatedActualRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                               : salesFilter.RateType == Common.RatesCode.NetCostRate ?
                                   x.Sum(x => (x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                               : x.Sum(x => (x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity),
                           BranchCode = x.Key.CompanyCode,
                           BranchName = x.Key.Name.Trim(),
                       })
                       .ToDictionaryAsync(x => x.BranchCode + "");

            //To Calculate Other Profit
            var _otherProfit_Current = await _dbContext.Ledgers
                                               .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                                               .WhereProfitType(salesFilter.SaleType)
                                               .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate))
                                               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                                               .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                                               .Select(g => new YearlyProfitSummaryReportVM
                                               {
                                                   CurrentOtherProfit = (-1) * g.Sum(x => x.DebitAmount - x.CreditAmount),
                                                   BranchCode = g.Key.CompanyCode,
                                                   BranchName = g.Key.Name.Trim(),
                                               })
                                               .Where(x => x.CurrentOtherProfit != 0)
                                               .ToDictionaryAsync(x => x.BranchCode + "");
            //To Calculate Expense
            var _expenseData_Current = await _dbContext.Ledgers
                                               .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                                               .WhereExpenseType(salesFilter.SaleType)
                                               .Where(x => (x.TransactionDate >= fromDate && x.TransactionDate < toDate) && x.AccountCode.StartsWith("7"))
                                               .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                                               .GroupBy(x => new { x.CompanyCode, x.Company.Name })
                                               .Select(g => new YearlyProfitSummaryReportVM
                                               {
                                                   CurrentExpense = g.Sum(g => g.DebitAmount - g.CreditAmount),
                                                   BranchCode = g.Key.CompanyCode,
                                                   BranchName = g.Key.Name.Trim(),
                                               })
                                               .Where(x => x.CurrentExpense != 0)
                                               .ToDictionaryAsync(x => x.BranchCode + "");

            foreach (var item in _sale_Current.Values)
            {
                item.CurrentOtherProfit = _otherProfit_Current.ContainsKey(item.BranchCode) == true ? _otherProfit_Current[item.BranchCode].CurrentOtherProfit : 0;
                item.CurrentExpense = _expenseData_Current.ContainsKey(item.BranchCode) == true ? _expenseData_Current[item.BranchCode].CurrentExpense : 0;
                item.CurrentExpensePercentage = ((item.CurrentExpense / item.CurrentSale) * 100);
                item.CurrentNetMarginPercentage = ((item.CurrentNetMargin / item.CurrentSale) * 100);
            }
            #endregion

            //Merging Results
            foreach (var item in _sale_Current.Values)
            {
                if (_sale_Previous.ContainsKey(item.BranchCode))
                {
                    var _previous = _sale_Previous[item.BranchCode];

                    item.PreviousSale = _previous.PreviousSale;
                    item.PreviousQuantity = _previous.PreviousQuantity;
                    item.PreviousCost = _previous.PreviousCost;
                    item.PreviousOtherProfit = _previous.PreviousOtherProfit;
                    item.PreviousExpense = _previous.PreviousExpense;
                    item.PreviousExpensePercentage = _previous.PreviousExpensePercentage;
                    item.PreviousNetMarginPercentage = _previous.PreviousNetMarginPercentage;
                    continue;
                }

                if (_otherProfit_Previous.ContainsKey(item.BranchCode))
                {
                    item.PreviousOtherProfit = _otherProfit_Previous[item.BranchCode].PreviousOtherProfit;
                }

                if (_expenseData_Previous.ContainsKey(item.BranchCode))
                {
                    item.PreviousExpense = _expenseData_Previous[item.BranchCode].PreviousExpense;
                    item.PreviousExpensePercentage = ((item.PreviousExpense / item.PreviousSale) * 100);
                    item.PreviousNetMarginPercentage = ((item.PreviousNetMargin / item.PreviousSale) * 100);
                }
            }

            //Branches having Previous Sale but no Current Sale (Current values remain 0)
            foreach (var item in _sale_Previous.Values)
            {
                if (!_sale_Current.ContainsKey(item.BranchCode))
                    _sale_Current.Add(item.BranchCode, item);
            }

            return _sale_Current.Values.OrderBy(x => x.BranchCode);
        }

        /// <summary>
        /// Yearly Purchase Comparison (Current vs Previous) grouped by Category / Company / Item.
        /// Single method following the GetBranchProfitReportSummary_Yearly pattern.
        /// Purchase = BIL (Purchase Bill), Purchase Return = PRN.
        /// </summary>
        public async Task<List<YearlyItemSaleComparisonReportVM>> YearlyPurchaseComparison(YearlyPurchaseComparisonQueryVM comparisonQueryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date ranges in UTC (IMPORTANT)
            var currentFromDate = comparisonQueryVM.CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = comparisonQueryVM.CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var previousFromDate = comparisonQueryVM.PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = comparisonQueryVM.PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _currentResult = await GetPurchaseComparisonGrouped(currentFromDate, currentToDate, comparisonQueryVM);
            var _previousResult = await GetPurchaseComparisonGrouped(previousFromDate, previousToDate, comparisonQueryVM);

            List<YearlyItemSaleComparisonReportVM> report = new List<YearlyItemSaleComparisonReportVM>();

            foreach (var item in _currentResult.Values)
            {
                YearlyItemSaleComparisonReportVM row = new();

                row.Code = item.Code;
                row.Name = item.Name;

                row.CurrentQuantity = item.CurrentQuantity;
                row.CurrentAmount = item.CurrentAmount;

                if (item.Code != null && _previousResult.ContainsKey(item.Code))
                {
                    row.PreviousQuantity = _previousResult[item.Code].CurrentQuantity;
                    row.PreviousAmount = _previousResult[item.Code].CurrentAmount;
                }
                else
                {
                    row.PreviousQuantity = 0;
                    row.PreviousAmount = 0;
                }

                report.Add(row);
            }

            return report;
        }

        /// <summary>
        /// Groups purchase transactions (BIL / PRN) for the given date range by the requested Level
        /// (Category / Company / Item) and returns a dictionary keyed by the group Code.
        /// CurrentQuantity / CurrentAmount hold this range's totals (used for both current and previous ranges).
        /// </summary>
        private async Task<Dictionary<string, YearlyItemSaleComparisonReportVM>> GetPurchaseComparisonGrouped(DateTime fromDate, DateTime toDate, YearlyPurchaseComparisonQueryVM comparisonQueryVM)
        {
            var _query = _dbContext.Transactions
                        .WhereIf(comparisonQueryVM.Search.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(comparisonQueryVM.Search), x => x.Item.ItemCode.ToUpper().Contains(comparisonQueryVM.Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(comparisonQueryVM.Search.ToUpper()))
                        .WhereIf(comparisonQueryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => comparisonQueryVM.CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(comparisonQueryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => comparisonQueryVM.CompanyCode.Contains(x.Item.CompanyCode))
                        .WhereIf(comparisonQueryVM.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(comparisonQueryVM.SeriesCode), x => comparisonQueryVM.SeriesCode.Contains(x.Item.SeriesCode))
                        .WhereIf(comparisonQueryVM.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => comparisonQueryVM.BranchCode.Contains(x.CompanyCode))
                        .Where(x =>
                               (x.Type == Common.TransactionType.BIL || x.Type == Common.TransactionType.PRN) &&
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Common.Status.Active &&
                               x.HeaderId != null); //To Exclude Opening Entries

            IQueryable<YearlyItemSaleComparisonReportVM> _grouped;

            switch (comparisonQueryVM.Level?.ToUpper())
            {
                case Common.PurchaseComparisonLevel.COMPANY:
                    _grouped = _query
                        .GroupBy(x => new { Code = x.Item.CompanyCode, Name = x.Item.Company.Description })
                        .Select(g => new YearlyItemSaleComparisonReportVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            CurrentQuantity = g.Sum(x => x.Type == Common.TransactionType.BIL ? x.Quantity : -x.Quantity),
                            CurrentAmount = g.Sum(x => x.Type == Common.TransactionType.BIL ? (x.Quantity * x.PurchaseRate) : -(x.Quantity * x.PurchaseRate)),
                        });
                    break;

                case Common.PurchaseComparisonLevel.ITEM:
                    _grouped = _query
                        .GroupBy(x => new { Code = x.ItemCode, Name = x.Item.ItemDescription })
                        .Select(g => new YearlyItemSaleComparisonReportVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            CurrentQuantity = g.Sum(x => x.Type == Common.TransactionType.BIL ? x.Quantity : -x.Quantity),
                            CurrentAmount = g.Sum(x => x.Type == Common.TransactionType.BIL ? (x.Quantity * x.PurchaseRate) : -(x.Quantity * x.PurchaseRate)),
                        });
                    break;

                default: // CATEGORY (default level)
                    _grouped = _query
                        .GroupBy(x => new { Code = x.Item.CategoryCode, Name = x.Item.Category.Description })
                        .Select(g => new YearlyItemSaleComparisonReportVM
                        {
                            Code = g.Key.Code,
                            Name = g.Key.Name,
                            CurrentQuantity = g.Sum(x => x.Type == Common.TransactionType.BIL ? x.Quantity : -x.Quantity),
                            CurrentAmount = g.Sum(x => x.Type == Common.TransactionType.BIL ? (x.Quantity * x.PurchaseRate) : -(x.Quantity * x.PurchaseRate)),
                        });
                    break;
            }

            var _list = await _grouped.ToListAsync();

            // Remove rows having Zero Quantity and Amount (e.g. fully returned purchases)
            return _list
                .Where(x => !(x.CurrentQuantity == 0 && x.CurrentAmount == 0))
                .ToDictionary(x => x.Code + "");
        }
        #endregion

        #region Sale Report
        /// <summary>
        /// Get Item Sale
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        public async Task<dynamic> SaleReport(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            return await _query
                       .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })

                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.SaleDetails.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.SaleDetails.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .Select(x => new
                       {
                           // Total Amount
                           Cash = (
                                    (x.SaleDetails.ReferenceCode != null && (x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Cash_Only) || x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Cash_CreditCard))
                                        ? ((x.SaleDetails.Type == Common.TransactionType.INV
                                                                                            ? x.SaleDetails.DebitAmount
                                                                                            : -x.SaleDetails.CreditAmount))
                                        : ((x.SaleDetails.ReferenceCode == null)
                                            ? x.SaleDetails.DebitAmount : 0)
                                    )
                                  ),
                           //CreditCard = (
                           //                 (x.SaleDetails.ReferenceCode != null && x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Cash_CreditCard))
                           //                     ? (x.SaleDetails.Type == Common.TransactionType.INV
                           //                         ? x.SaleDetails.DebitAmount
                           //                         : -x.SaleDetails.CreditAmount)
                           //                     : ((x.SaleDetails.ReferenceCode == null && x.SaleDetails.Header.CreditCardPaymentDetail != null)
                           //                         ? x.SaleDetails.Header.CreditCardPaymentDetail.Amount
                           //                         : 0)
                           //             ),
                           //Credit = x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.CreditCode) ? (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount) : 0,
                           Credit = x.SaleDetails.ReferenceCode != null &&
                                    !x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Cash_Only) &&
                                    !x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Cash_CreditCard) &&
                                    !x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Installment) ? (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount) : 0,

                           Installment = x.SaleDetails.ReferenceCode.StartsWith(Common.SaleCode.Installment) ? (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount) : 0,
                           TotalAmount = 0, //For 
                           //Total Quantity
                           Quantity = x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity,
                           Rate = (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount) / (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.Quantity : -x.SaleDetails.Quantity),
                           Cost = salesFilter.RateType == Common.RatesCode.ActualRate ? x.SaleDetails.ActualRate : salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.SaleDetails.PurchaseRate : x.SaleDetails.SalemanRate,
                           Margin = (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.DebitAmount : -x.SaleDetails.CreditAmount) -
                           (
                            salesFilter.RateType == Common.RatesCode.ActualRate ?
                            (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.ActualRate * x.SaleDetails.Quantity : -x.SaleDetails.ActualRate * x.SaleDetails.Quantity)
                            : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                            (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity : -x.SaleDetails.PurchaseRate * x.SaleDetails.Quantity)
                            :
                            (x.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SalemanRate * x.SaleDetails.Quantity : -x.SaleDetails.SalemanRate * x.SaleDetails.Quantity)
                           ),
                           Code = x.SaleDetails.ItemCode.Trim(),
                           Name = x.Items.ItemDescription.Trim(),
                           TransactionNumber = x.SaleDetails.TransactionNumber.Trim(),
                           Type = x.SaleDetails.Type,
                           Date = x.SaleDetails.TransactionDate.AddHours(_utcTimeOffset),
                           Store = x.SaleDetails.StoreCode
                       })
                       .WhereIf(!string.IsNullOrEmpty(salesFilter.AverageType) && salesFilter.AverageType == "P", x => x.Margin >= 0)
                       .WhereIf(!string.IsNullOrEmpty(salesFilter.AverageType) && salesFilter.AverageType == "N", x => x.Margin < 0 && x.Quantity > 0)
                       .OrderBy(x => x.Date)
                       .ToDynamicListAsync();
        }

        public async Task<dynamic> SaleReturnReport(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            return await _query
                       .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
                       .Join(_dbContext.Masters, outer => new { ac = outer.SaleDetails.ReferenceCode, cc = outer.SaleDetails.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.outer.SaleDetails.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.outer.SaleDetails.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.outer.SaleDetails.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.outer.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.outer.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.outer.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.outer.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.outer.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.outer.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .Select(x => new
                       {
                           //Total Amount
                           Amount = x.outer.SaleDetails.CreditAmount,
                           //Total Quantity
                           Quantity = x.outer.SaleDetails.Quantity,
                           Rate = (x.outer.SaleDetails.CreditAmount) / (x.outer.SaleDetails.Quantity),
                           Code = x.outer.SaleDetails.ItemCode.Trim(),
                           Name = x.outer.Items.ItemDescription.Trim(),
                           TransactionNumber = x.outer.SaleDetails.TransactionNumber.Trim(),
                           Type = x.outer.SaleDetails.Type,
                           Date = x.outer.SaleDetails.TransactionDate.AddHours(_utcTimeOffset),
                           AccountDescription = x.inner.AccountDescription.Trim()
                       })
                       .OrderBy(x => x.Date)
                       .ToDynamicListAsync();
        }

        public async Task<dynamic> SaleDetailReport_HO(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                        (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN ||
                        x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC) &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                        x.CompanyCode == Constants.HEADOFFICE)
                       .WhereSaleType(salesFilter.SaleType);

            var _result = await _query
                                .Join(_dbContext.Masters.Where(x => x.BranchCode == Constants.HEADOFFICE), Transactions => new { rc = Transactions.ReferenceCode }, Masters => new { rc = Masters.AccountCode }, (Transactions, Masters) => new { Transactions, Masters })

                                .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.Contains(x.Transactions.StoreCode))
                                .WhereIf(salesFilter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.AccountCode.Contains(x.Transactions.ReferenceCode))
                                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Item.CompanyCode))
                                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Item.CategoryCode))
                                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Item.CapacityCode))
                                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Item.TypeCode))
                                .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                                .Select(x => new ItemSaleHOVM
                                {
                                    TransactionDate = x.Transactions.TransactionDate.AddHours(_utcTimeOffset),
                                    TransactionNumber = x.Transactions.TransactionNumber,
                                    Type = x.Transactions.Type,
                                    ReferenceCode = x.Masters.AccountCode + "-" + x.Masters.AccountDescription,
                                    ItemCode = x.Transactions.ItemCode,
                                    ItemDescription = x.Transactions.Item.ItemDescription.Trim(),
                                    CategoryName = x.Transactions.Item.Category.Description,

                                    SaleStore = (x.Transactions.Type == TransactionType.ISS || x.Transactions.Type == TransactionType.INV) ? x.Transactions.Store.Abbrivation.Trim() : null,
                                    SaleQuantity = (x.Transactions.Type == TransactionType.ISS || x.Transactions.Type == TransactionType.INV) ? x.Transactions.Quantity : null,
                                    SaleAmount = (x.Transactions.Type == TransactionType.ISS || x.Transactions.Type == TransactionType.INV) ? x.Transactions.DebitAmount : null,

                                    SaleReturnStore = (x.Transactions.Type == TransactionType.REC || x.Transactions.Type == TransactionType.SRN) ? x.Transactions.Store.Abbrivation.Trim() : null,
                                    SaleReturnQuantity = (x.Transactions.Type == TransactionType.REC || x.Transactions.Type == TransactionType.SRN) ? x.Transactions.Quantity : null,
                                    SaleReturnAmount = (x.Transactions.Type == TransactionType.REC || x.Transactions.Type == TransactionType.SRN) ? x.Transactions.CreditAmount : null,
                                })
                                .OrderBy(x => x.ReferenceCode)
                                .ThenBy(x => x.ItemDescription)
                                .ToListAsync();

            List<ItemSaleHOVM> itemSalesReport = new List<ItemSaleHOVM>();

            var _accountCodeList = _result
                                    .Select(x => x.ReferenceCode)
                                    .Distinct()
                                    .ToList();

            var _referenceCode = "";

            foreach (var accountCode in _accountCodeList)
            {
                itemSalesReport.Add(new ItemSaleHOVM
                {
                    ItemDescription = "============================================",
                });
                itemSalesReport.Add(new ItemSaleHOVM
                {
                    ItemDescription = accountCode,
                });
                itemSalesReport.Add(new ItemSaleHOVM
                {
                    ItemDescription = "============================================",
                });

                var _allRecords = _result.FindAll(x => x.ReferenceCode == accountCode);

                itemSalesReport.AddRange(_allRecords);

                itemSalesReport.Add(new ItemSaleHOVM
                {
                    ItemDescription = "TOTAL",
                    SaleQuantity = _allRecords.Sum(x => x.SaleQuantity),
                    SaleAmount = _allRecords.Sum(x => x.SaleAmount),

                    SaleReturnQuantity = _allRecords.Sum(x => x.SaleReturnQuantity),
                    SaleReturnAmount = _allRecords.Sum(x => x.SaleReturnAmount),
                });
            }

            itemSalesReport.Add(new ItemSaleHOVM
            {
                ItemDescription = "CATEGORIES SUMMARY",
            });

            var _categorySummary = _result
                                    .OrderBy(x => x.CategoryName)
                                    .GroupBy(x => x.CategoryName)
                                    .Select(x => new ItemSaleHOVM
                                    {
                                        ItemDescription = x.Key,
                                        SaleQuantity = x.Sum(x => (x.Type == TransactionType.ISS || x.Type == TransactionType.INV) ? x.SaleQuantity : -x.SaleReturnQuantity)
                                    });

            itemSalesReport.AddRange(_categorySummary);

            itemSalesReport.Add(new ItemSaleHOVM
            {
                ItemDescription = "TOTAL",
                SaleQuantity = (int?)_categorySummary.Sum(x => x.SaleQuantity)
            });

            return itemSalesReport;
        }

        public async Task<dynamic> ItemMovementReport_HO(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                        (x.Type == Common.TransactionType.MOV && x.TransactionStatus != TransactionStatus.PENDING) &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                        x.CompanyCode == Constants.HEADOFFICE);

            var _result = await _query

                                .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.Contains(x.StoreCode))
                                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                                .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                                .Select(x => new ItemMovementHOVM
                                {
                                    TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset),
                                    TransactionNumber = x.TransactionNumber,
                                    Type = x.Type,
                                    ItemCode = x.ItemCode,
                                    ItemDescription = x.Item.ItemDescription.Trim(),

                                    StoreCode = x.StoreCode,
                                    StoreName = x.Store.Description.Trim(),

                                    IssueQuantity = (x.Quantity < 0) ? -x.Quantity : null,
                                    ReceiveQuantity = (x.Quantity > 0) ? x.Quantity : null,
                                })
                                .OrderBy(x => x.StoreCode)
                                .ThenBy(x => x.TransactionDate)
                                .ToListAsync();

            List<ItemMovementHOVM> itemMovementReport = new List<ItemMovementHOVM>();

            var _storeList = _result
                                    .Select(x => x.StoreCode + " " + x.StoreName)
                                    .Distinct()
                                    .ToList();

            foreach (var storeName in _storeList)
            {
                itemMovementReport.Add(new ItemMovementHOVM
                {
                    ItemDescription = "============================================",
                });
                itemMovementReport.Add(new ItemMovementHOVM
                {
                    ItemDescription = storeName,
                });
                itemMovementReport.Add(new ItemMovementHOVM
                {
                    ItemDescription = "============================================",
                });

                var _allRecords = _result.FindAll(x => x.StoreCode + " " + x.StoreName == storeName);

                itemMovementReport.AddRange(_allRecords.OrderBy(x => x.TransactionNumber));

                itemMovementReport.Add(new ItemMovementHOVM
                {
                    ItemDescription = "TOTAL",
                    IssueQuantity = _allRecords.Sum(x => x.IssueQuantity),
                    ReceiveQuantity = _allRecords.Sum(x => x.ReceiveQuantity),
                });
            }

            return itemMovementReport;
        }

        public async Task<dynamic> CustomerSaleMarginDetailReport_HO(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                        (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN ||
                        x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC) &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                        x.CompanyCode == Constants.HEADOFFICE)
                       .WhereSaleType(salesFilter.SaleType);

            return await _query

                        .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.Contains(x.StoreCode))
                        .WhereIf(salesFilter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.AccountCode.Contains(x.ReferenceCode))
                        .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                        .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                        .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                        .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))

                        .GroupBy(x => new { Code = x.ItemCode, Name = x.Item.ItemDescription })

                        .Select(x => new CustomerSaleHOVM
                        {
                            Code = x.Key.Code,
                            Name = x.Key.Name,
                            //Total Quantity
                            Quantity = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.ISS) ? x.Quantity : -x.Quantity),
                            Amount = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.ISS) ? x.DebitAmount : -x.CreditAmount),
                            //Total Margin
                            Margin = (x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.ISS) ? x.DebitAmount : -x.CreditAmount)
                                        -
                                        (salesFilter.RateType == RatesCode.ActualRate ?
                                        (x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.ISS) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity))
                                        : salesFilter.RateType == RatesCode.PurchaseRate ?
                                        (x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.ISS) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity))
                                        : salesFilter.RateType == Common.RatesCode.CalculatedActualRate ?
                                        (x.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity))
                                        :
                                        (x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.ISS) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity))
                                        )
                                     ),
                        })
                        .OrderBy(x => x.Code)
                        .Where(x => x.Quantity != 0)
                        .ToListAsync();
        }

        public async Task<dynamic> CustomerSaleMarginSummaryReport_HO(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Precompute the UTC day boundaries and compare the BARE TransactionDate column
            // (same sargable pattern as the other sale reports, e.g. GetCCISaleWithAQ) so the
            // TransactionDate index is used. The old form wrapped the column in
            // AddHours(...).Date, which is non-sargable and forced a full table scan.
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                       .Where(x =>
                        (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN ||
                        x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC) &&
                        x.TransactionDate >= fromDate &&
                        x.TransactionDate < toDate &&
                        x.CompanyCode == Constants.HEADOFFICE)
                       .WhereSaleType(salesFilter.SaleType);

            var _result = await _query
                        .Join(_dbContext.Masters.Where(x => x.BranchCode == Constants.HEADOFFICE), Transactions => new { rc = Transactions.ReferenceCode }, Masters => new { rc = Masters.AccountCode }, (Transactions, Masters) => new { Transactions, Masters })

                        .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.Contains(x.Transactions.StoreCode))
                        .WhereIf(salesFilter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.ReferenceCode.StartsWith(salesFilter.AccountCode))
                        .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Item.CompanyCode))
                        .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Item.CategoryCode))
                        .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Item.CapacityCode))
                        .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Item.TypeCode))
                        .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Transactions.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))

                        .GroupBy(x => new { Code = x.Masters.AccountCode, Name = x.Masters.AccountDescription })

                        .Select(x => new CustomerSaleHOVM
                        {
                            Code = x.Key.Code,
                            Name = x.Key.Name,
                            //Total Quantity
                            Quantity = x.Sum(x => (x.Transactions.Type == TransactionType.INV || x.Transactions.Type == TransactionType.ISS) ? x.Transactions.Quantity : -x.Transactions.Quantity),
                            Amount = x.Sum(x => (x.Transactions.Type == TransactionType.INV || x.Transactions.Type == TransactionType.ISS) ? x.Transactions.DebitAmount : -x.Transactions.CreditAmount),
                            //Total Margin
                            Margin = (x.Sum(x => (x.Transactions.Type == TransactionType.INV || x.Transactions.Type == TransactionType.ISS) ? x.Transactions.DebitAmount : -x.Transactions.CreditAmount)
                                        -
                                        (salesFilter.RateType == RatesCode.ActualRate ?
                                        (x.Sum(x => (x.Transactions.Type == TransactionType.INV || x.Transactions.Type == TransactionType.ISS) ? x.Transactions.ActualRate * x.Transactions.Quantity : -x.Transactions.ActualRate * x.Transactions.Quantity))
                                        : salesFilter.RateType == RatesCode.PurchaseRate ?
                                        (x.Sum(x => (x.Transactions.Type == TransactionType.INV || x.Transactions.Type == TransactionType.ISS) ? x.Transactions.PurchaseRate * x.Transactions.Quantity : -x.Transactions.PurchaseRate * x.Transactions.Quantity))
                                        : salesFilter.RateType == Common.RatesCode.CalculatedActualRate ?
                                        (x.Sum(x => (x.Transactions.Type == Common.TransactionType.ISS || x.Transactions.Type == Common.TransactionType.INV) ? x.Transactions.CalculatedActualRate * x.Transactions.Quantity : -x.Transactions.CalculatedActualRate * x.Transactions.Quantity))
                                        :
                                        (x.Sum(x => (x.Transactions.Type == TransactionType.INV || x.Transactions.Type == TransactionType.ISS) ? x.Transactions.SalemanRate * x.Transactions.Quantity : -x.Transactions.SalemanRate * x.Transactions.Quantity))
                                        )
                                     ),
                        })
                        .OrderBy(x => x.Code)
                        .ToListAsync();

            //// Previous Discount source (91-03-007..008, credit-wise) — replaced by the
            //// Salesmen Fix Commission (71-29-8XX) per the client's requirement.
            //var discountAccount = new string[] { "91-03-007", "91-03-008" };
            //var _discountBranchWise = await _dbContext.Ledgers
            //                            .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
            //                                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date)
            //                            .Where(x => discountAccount[0].CompareTo(x.AccountCode) <= 0 && discountAccount[1].CompareTo(x.AccountCode) >= 0)
            //                            .GroupBy(x => new { x.Company.BranchAccount })
            //                            .Select(x => new
            //                            {
            //                                BranchAccount = x.Key.BranchAccount,
            //                                DiscountAmount = x.Sum(x => x.CreditAmount),
            //                            })
            //                            .ToDictionaryAsync(x => x.BranchAccount + "");
            //foreach (var branch in _result)
            //{
            //    if (_discountBranchWise.ContainsKey(branch.Code))
            //        branch.Discount = _discountBranchWise[branch.Code].DiscountAmount;
            //}

            // The Discount column now carries each branch's Salesmen Fix Commission (HO account
            // 71-29-8XX). A row's fix-commission account is derived from its customer/turnover
            // account by adding 300 to the last segment (e.g. 13-50-500 -> 71-29-800,
            // 13-50-501 -> 71-29-801), per the client's mapping. Amount = net (Debit - Credit).
            var _fixCommissionByAccount = await _dbContext.Ledgers
                                        // Bare TransactionDate column against the precomputed UTC
                                        // boundaries (reused from above) so the index is used —
                                        // same sargable form as the sale query.
                                        .Where(x => x.TransactionDate >= fromDate &&
                                                    x.TransactionDate < toDate)
                                        .Where(x => x.AccountCode.StartsWith("71-29-"))
                                        .GroupBy(x => x.AccountCode)
                                        .Select(x => new
                                        {
                                            AccountCode = x.Key,
                                            Amount = x.Sum(l => l.DebitAmount - l.CreditAmount),
                                        })
                                        .ToDictionaryAsync(x => x.AccountCode ?? "", x => x.Amount);

            foreach (var branch in _result)
            {
                var _fixAccount = BuildFixCommissionAccount(branch.Code);
                if (_fixAccount != null && _fixCommissionByAccount.TryGetValue(_fixAccount, out var _fixAmount))
                    branch.Discount = _fixAmount;
            }

            return _result;

        }

        /// <summary>
        /// Maps a customer/turnover account code to its Salesmen Fix Commission account by
        /// adding 300 to the last segment: "13-50-500" -> "71-29-800", "13-50-501" -> "71-29-801".
        /// Returns null if the code is missing or its last segment is not numeric.
        /// </summary>
        private static string? BuildFixCommissionAccount(string? customerAccountCode)
        {
            if (string.IsNullOrWhiteSpace(customerAccountCode))
                return null;

            var _parts = customerAccountCode.Split('-');
            if (!int.TryParse(_parts[_parts.Length - 1], out var _branchNumber))
                return null;

            return "71-29-" + (_branchNumber + 300).ToString("000");
        }

        /// <summary>
        /// Get Monthly Sale Comparison Report
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        public async Task<MonthlySaleComparisonResult> MonthlySaleComparisonReport(ItemFilterVM salesFilter)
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

            var query = _dbContext.Transactions
                        .WhereIf(salesFilter.BranchCode.ToUpper() == Constants.HEADOFFICE, x => (x.Type == TransactionType.INV || x.Type == TransactionType.SRN || x.Type == TransactionType.ISS || x.Type == TransactionType.REC))
                        .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.HEADOFFICE, x => (x.Type == TransactionType.INV || x.Type == TransactionType.SRN))
                        .Where(x =>
                            x.TransactionDate.AddHours(utcOffset).Date >= salesFilter.From.Date &&
                            x.TransactionDate.AddHours(utcOffset).Date <= salesFilter.To.Date &&
                            x.Company.Status != (int)Status.NotActive)
                        .WhereSaleType(salesFilter.SaleType)
                        .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                        .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                        .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                        .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.Item.SeriesCode))
                        .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                        .WhereIf(salesFilter.ItemCode.ToUpper() != Constants.ALLDATA, x => x.Item.ItemCode.Contains(salesFilter.ItemCode) || x.Item.ItemDescription.Contains(salesFilter.ItemCode));
            //.WhereIf(salesFilter.ItemCodeList?.FirstOrDefault()?.ToUpper() != Constants.ALLDATA, x => salesFilter.ItemCodeList.Contains(x.Item.ItemCode));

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
        private IQueryable<SaleVM> GetGroupedQuery(IQueryable<Transaction> query, string viewType, int utcOffset)
        {
            return viewType switch
            {
                "ITEM_WISE" => query.GroupBy(x => new
                {
                    Month = x.TransactionDate.AddHours(utcOffset).Month,
                    Year = x.TransactionDate.AddHours(utcOffset).Year,
                    ItemCode = x.ItemCode,
                    ItemDescription = x.Item.ItemDescription,
                    CompanyCode = x.Item.CompanyCode,
                    CompanyName = x.Item.Company.Description,
                    CategoryCode = x.Item.CategoryCode,
                    CategoryName = x.Item.Category.Description
                })
                .Select(g => new SaleVM
                {
                    Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.DebitAmount : -x.CreditAmount),
                    Count2 = g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.Quantity : -x.Quantity),
                    Count = g.Key.Month,
                    Count3 = g.Key.Year,
                    Code = g.Key.ItemCode,
                    Name = g.Key.ItemDescription,
                    Field1 = g.Key.CompanyCode,
                    Field2 = g.Key.CompanyName,
                    Field3 = g.Key.CategoryCode,
                    Field4 = g.Key.CategoryName
                }),

                "CATEGORY_WISE" => query.GroupBy(x => new
                {
                    Month = x.TransactionDate.AddHours(utcOffset).Month,
                    Year = x.TransactionDate.AddHours(utcOffset).Year,
                    CategoryCode = x.Item.CategoryCode,
                    CategoryName = x.Item.Category.Description,
                })
                .Select(g => new SaleVM
                {
                    Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.DebitAmount : -x.CreditAmount),
                    Count2 = g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.Quantity : -x.Quantity),
                    Count = g.Key.Month,
                    Count3 = g.Key.Year,
                    Code = g.Key.CategoryCode,
                    Name = g.Key.CategoryName,
                }),

                "COMPANY_WISE" => query.GroupBy(x => new
                {
                    Month = x.TransactionDate.AddHours(utcOffset).Month,
                    Year = x.TransactionDate.AddHours(utcOffset).Year,
                    CompanyCode = x.Item.CompanyCode,
                    CompanyName = x.Item.Company.Description
                })
                .Select(g => new SaleVM
                {
                    Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.DebitAmount : -x.CreditAmount),
                    Count2 = g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.Quantity : -x.Quantity),
                    Count = g.Key.Month,
                    Count3 = g.Key.Year,
                    Code = g.Key.CompanyCode,
                    Name = g.Key.CompanyName
                }),

                "BRANCH_WISE" => query.GroupBy(x => new
                {
                    Month = x.TransactionDate.AddHours(utcOffset).Month,
                    Year = x.TransactionDate.AddHours(utcOffset).Year,
                    BranchCode = x.CompanyCode,
                    BranchName = x.Company.Name.Trim()
                })
                .Select(g => new SaleVM
                {
                    Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.DebitAmount : -x.CreditAmount),
                    Count2 = g.Sum(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.ISS ? x.Quantity : -x.Quantity),
                    Count = g.Key.Month,
                    Count3 = g.Key.Year,
                    Code = g.Key.BranchCode,
                    Name = g.Key.BranchName
                }),

                _ => throw new ArgumentException("Invalid ViewType")
            };
        }
        private List<MonthlySaleComparisonReportVM> BuildMonthlyReport(
        Dictionary<string, SaleVM> saleReport,
        List<(int Year, int Month)> monthsKey)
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

        #endregion

        #region Purchase Report
        public async Task<dynamic> PurchaseReport(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = salesFilter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.REC || x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.BIL || x.Type == Common.TransactionType.PRN) &&
                        x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                       x.Company.Status != (int)Common.Status.NotActive);

            var _result = await _query
                       .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
                       .Join(_dbContext.Masters, SaleDetails => new { rc = SaleDetails.SaleDetails.ReferenceCode, cc = SaleDetails.SaleDetails.CompanyCode }, Masters => new { rc = Masters.AccountCode, cc = Masters.BranchCode }, (SaleDetails, Masters) => new { SaleDetails, Masters })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.SaleDetails.CompanyCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.SaleDetails.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.SaleDetails.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.SaleDetails.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.SaleDetails.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.SaleDetails.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.SaleDetails.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .WhereIf(salesFilter.ViewType.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ViewType.ToUpper().Contains(x.SaleDetails.SaleDetails.Type.ToUpper()))
                       .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.ToUpper().Contains(x.SaleDetails.SaleDetails.StoreCode))
                       .Select(x => new ItemPurchaseReportVM
                       {
                           //Total Amount
                           Cash = !x.SaleDetails.SaleDetails.ReferenceCode.StartsWith(Common.PurchaseCode.CreditCode) ? ((x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL) ? x.SaleDetails.SaleDetails.CreditAmount : -x.SaleDetails.SaleDetails.DebitAmount) : 0,
                           Credit = x.SaleDetails.SaleDetails.ReferenceCode.StartsWith(Common.PurchaseCode.CreditCode) ? ((x.SaleDetails.SaleDetails.Type == Common.TransactionType.REC || x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL) ? x.SaleDetails.SaleDetails.CreditAmount : -x.SaleDetails.SaleDetails.DebitAmount) : 0,
                           Amount = (x.SaleDetails.SaleDetails.Type == Common.TransactionType.REC || x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL) ? x.SaleDetails.SaleDetails.CreditAmount : -x.SaleDetails.SaleDetails.DebitAmount,
                           //Total Quantity
                           Quantity = (x.SaleDetails.SaleDetails.Type == Common.TransactionType.REC || x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL) ? x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.Quantity,
                           Rate =
                                (
                                    (x.SaleDetails.SaleDetails.Type == Common.TransactionType.REC ||
                                     x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL)
                                        ? x.SaleDetails.SaleDetails.CreditAmount
                                        : -x.SaleDetails.SaleDetails.DebitAmount
                                )
                                /
                                (
                                    (x.SaleDetails.SaleDetails.Quantity == 0)
                                        ? 1
                                        : x.SaleDetails.SaleDetails.Quantity
                                ),
                           Code = x.SaleDetails.SaleDetails.ItemCode.Trim(),
                           Name = x.SaleDetails.Items.ItemDescription.Trim(),
                           TransactionNumber = x.SaleDetails.SaleDetails.TransactionNumber.Trim(),
                           GRNNumber = x.SaleDetails.SaleDetails.Header.GRNNumber.Trim(),
                           Type = x.SaleDetails.SaleDetails.Type ?? "",
                           Date = x.SaleDetails.SaleDetails.TransactionDate.AddHours(_utcTimeOffset),
                           CompanyName = x.Masters.AccountDescription ?? "",

                           StoreCode = x.SaleDetails.SaleDetails.StoreCode ?? "",
                           StoreName = x.SaleDetails.SaleDetails.Store.Description ?? "",
                       })
                       .OrderBy(x => x.Date)
                       .WhereIf(salesFilter.Status.ToUpper() == SaleCode.Cash.ToUpper(), x => x.Cash != 0)
                       .WhereIf(salesFilter.Status.ToUpper() == SaleCode.Credit.ToUpper(), x => x.Credit != 0)
                       .ToListAsync();

            if (salesFilter.BranchCode == Constants.HEADOFFICE)
            {
                List<ItemPurchaseReportVM> itemPurchaseReport = new List<ItemPurchaseReportVM>();

                var _storeList = _result
                                .Select(x => x.StoreCode + " " + x.StoreName)
                                .Distinct()
                                .OrderBy(x => x)
                                .ToList();

                foreach (var storeName in _storeList)
                {
                    itemPurchaseReport.Add(new ItemPurchaseReportVM
                    {
                        Name = "============================================",
                        Date = null,
                        Rate = null,
                        Quantity = null,
                        Amount = null,
                    });
                    itemPurchaseReport.Add(new ItemPurchaseReportVM
                    {
                        Name = storeName,
                        Date = null,
                        Rate = null,
                        Quantity = null,
                        Amount = null,
                    });
                    itemPurchaseReport.Add(new ItemPurchaseReportVM
                    {
                        Name = "============================================",
                        Date = null,
                        Rate = null,
                        Quantity = null,
                        Amount = null,
                    });

                    var _allRecords = _result.FindAll(x => x.StoreCode + " " + x.StoreName == storeName);

                    itemPurchaseReport.AddRange(_allRecords);

                    itemPurchaseReport.Add(new ItemPurchaseReportVM
                    {
                        Name = "TOTAL",
                        Quantity = _allRecords.Sum(x => x.Quantity),
                        Amount = _allRecords.Sum(x => x.Amount),
                        Date = null,
                        Rate = null,
                    });

                    itemPurchaseReport.Add(new ItemPurchaseReportVM
                    {
                        Name = "",
                        Date = null,
                        Rate = null,
                        Quantity = null,
                        Amount = null,
                    });
                }

                return itemPurchaseReport;

            }

            return _result;
        }

        public async Task<dynamic> PurchaseReportSummary(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.REC || x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.BIL || x.Type == Common.TransactionType.PRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive);

            return await _query
                       .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
                       .Join(_dbContext.Masters, SaleDetails => new { rc = SaleDetails.SaleDetails.ReferenceCode, cc = SaleDetails.SaleDetails.CompanyCode }, Masters => new { rc = Masters.AccountCode, cc = Masters.BranchCode }, (SaleDetails, Masters) => new { SaleDetails, Masters })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.SaleDetails.SaleDetails.CompanyCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.SaleDetails.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.SaleDetails.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.SaleDetails.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.SaleDetails.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.SaleDetails.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.SaleDetails.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .WhereIf(salesFilter.ViewType.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ViewType.ToUpper().Contains(x.SaleDetails.SaleDetails.Type.ToUpper()))
                       .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.ToUpper().Contains(x.SaleDetails.SaleDetails.StoreCode))
                       .GroupBy(v => new { v.SaleDetails.Items.ItemCode, comName = v.SaleDetails.Items.ItemDescription })
                       .Select(g => new ItemSaleReportVM
                       {
                           Amount = g.Sum(x => (x.SaleDetails.SaleDetails.Type == Common.TransactionType.REC || x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL) ? x.SaleDetails.SaleDetails.CreditAmount : -x.SaleDetails.SaleDetails.DebitAmount),
                           Quantity = g.Sum(x => (x.SaleDetails.SaleDetails.Type == Common.TransactionType.REC || x.SaleDetails.SaleDetails.Type == Common.TransactionType.BIL) ? x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.Quantity),
                           Name = g.Key.comName.Trim(),
                           Code = g.Key.ItemCode.Trim(),
                       })
                       .OrderBy(x => x.Code)
                       .ToDynamicListAsync();
        }

        public async Task<dynamic> PurchaseOrderReport(ItemFilterVM filter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _purchaseOrderQuery = _dbContext.Details
                       .Where(x =>
                       (x.Type == Common.TransactionType.ORD) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= filter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= filter.To.Date &&
                       x.BranchCode == Constants.HEADOFFICE);

            var _purchaseQuery = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.BIL || x.Type == Common.TransactionType.PRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= filter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= filter.To.Date &&
                       x.CompanyCode == Constants.HEADOFFICE && x.Header.OrderNumber != null);

            var _purchaseOrderResult = await _purchaseOrderQuery
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Header.ReferenceCode.StartsWith(filter.AccountCode.Substring(0, 6)))
                       .GroupBy(x => new { x.TransactionDate, x.TransactionNumber, x.ItemCode, x.Item.ItemDescription })
                       .Select(x => new PurchaseOrderReportVM
                       {
                           DateTime = x.Key.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.Key.TransactionNumber,
                           ItemCode = x.Key.ItemCode,
                           ItemDescription = x.Key.ItemDescription,
                           //Rate = (double)x.PurchaseRate,
                           Rate = 0,
                           OrderQuantity = x.Sum(x => x.Quantity)
                       })
                       .OrderBy(x => x.DateTime)
                       .ToListAsync();

            var _purchaseResult = await _purchaseQuery
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Header.ReferenceCode.StartsWith(filter.AccountCode.Substring(0, 6)))
                       .GroupBy(v => new { v.ItemCode, v.Header.OrderNumber })
                       .Select(x => new
                       {
                           Item = x.Key.ItemCode,
                           OrderNumber = x.Key.OrderNumber,
                           Quantity = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : -x.Quantity),
                       })
                       .ToDictionaryAsync(x => x.Item + x.OrderNumber);

            foreach (var item in _purchaseOrderResult)
            {
                if (_purchaseResult.ContainsKey(item.ItemCode + item.TransactionNumber))
                    item.PurchaseQuantity = _purchaseResult[item.ItemCode + item.TransactionNumber].Quantity;
            }

            return _purchaseOrderResult
                .WhereIf(filter.ViewType.ToUpper() != Common.Constants.ALLDATA, x => x.Balance != 0);

        }
        public async Task<dynamic> PurchaseOrderToGRNReport(ItemFilterVM filter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = filter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = filter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _purchaseOrderQuery = _dbContext.Details
                       .Where(x =>
                       (x.Type == Common.TransactionType.ORD) &&
                       x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                       x.BranchCode == Constants.HEADOFFICE);

            var _purchaseOrderResult = await _purchaseOrderQuery
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Header.ReferenceCode.StartsWith(filter.AccountCode.Substring(0, 6)))
                       .GroupBy(x => new { x.TransactionDate, x.TransactionNumber, x.TransactionYear, x.ItemCode, x.Item.ItemDescription })
                       .Select(x => new PurchaseOrderReportVM
                       {
                           DateTime = x.Key.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.Key.TransactionNumber,
                           TransactionYear = x.Key.TransactionYear,
                           ItemCode = x.Key.ItemCode,
                           ItemDescription = x.Key.ItemDescription,
                           Rate = 0,
                           OrderQuantity = x.Sum(x => x.Quantity)
                       })
                       .OrderBy(x => x.DateTime)
                       .ToListAsync();

            var requiredPOList = _purchaseOrderResult.Select(x => x.TransactionNumber + x.TransactionYear).ToList();

            var _grnQuery = _dbContext.Details
                      .Where(x =>
                      (x.Type == Common.TransactionType.GRN) &&
                      x.BranchCode == Constants.HEADOFFICE && x.Header.OrderNumber != null &&
                      requiredPOList.Contains(x.Header.OrderNumber + x.Header.Subject));

            var _grnResult = await _grnQuery
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Header.ReferenceCode.StartsWith(filter.AccountCode.Substring(0, 6)))
                       .GroupBy(v => new { v.ItemCode, v.Header.OrderNumber, TransactionYear = v.Header.Subject })
                       .Select(x => new
                       {
                           Item = x.Key.ItemCode,
                           OrderNumber = x.Key.OrderNumber,
                           TransactionYear = x.Key.TransactionYear,
                           Quantity = x.Sum(x => x.Quantity),
                       })
                       .ToDictionaryAsync(x => x.Item + x.OrderNumber + x.TransactionYear);

            foreach (var item in _purchaseOrderResult)
            {
                if (_grnResult.ContainsKey(item.ItemCode + item.TransactionNumber + item.TransactionYear))
                    item.PurchaseQuantity += _grnResult[item.ItemCode + item.TransactionNumber + item.TransactionYear].Quantity;
            }

            return _purchaseOrderResult
                .WhereIf(filter.ViewType.ToUpper() != Common.Constants.ALLDATA, x => x.Balance != 0);

        }
        public async Task<dynamic> GRNToPurchaseReport(ItemFilterVM filter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = filter.From.Date.AddHours(-_utcTimeOffset);
            var toDate = filter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _grnQuery = _dbContext.Details
                       .Where(x =>
                       (x.Type == Common.TransactionType.GRN) &&
                       x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                       x.BranchCode == Constants.HEADOFFICE);

            var _grnResult = await _grnQuery
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Header.ReferenceCode.StartsWith(filter.AccountCode.Substring(0, 6)))
                       .GroupBy(x => new { x.TransactionDate, x.TransactionNumber, x.TransactionYear, x.ItemCode, x.Item.ItemDescription })
                       .Select(x => new PurchaseOrderReportVM
                       {
                           DateTime = x.Key.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.Key.TransactionNumber,
                           TransactionYear = x.Key.TransactionYear,
                           ItemCode = x.Key.ItemCode,
                           ItemDescription = x.Key.ItemDescription,
                           OrderQuantity = x.Sum(x => x.Quantity)
                       })
                       .OrderBy(x => x.DateTime)
                       .ToListAsync();

            var requiredGRNList = _grnResult.Select(x => x.TransactionNumber + x.TransactionYear).ToList();

            var _purchaseQuery = _dbContext.Transactions
                     .Where(x =>
                     (x.Type == Common.TransactionType.BIL) &&
                     x.CompanyCode == Constants.HEADOFFICE && x.Header.GRNNumber != null &&
                     requiredGRNList.Contains(x.Header.GRNNumber + x.Header.Subject));

            var _purchaseResult = await _purchaseQuery
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => x.Header.ReferenceCode.StartsWith(filter.AccountCode.Substring(0, 6)))
                       .GroupBy(v => new { v.ItemCode, v.Header.GRNNumber, TransactionYear = v.Header.Subject })
                       .Select(x => new
                       {
                           Item = x.Key.ItemCode,
                           GRNNumber = x.Key.GRNNumber,
                           TransactionYear = x.Key.TransactionYear,
                           Quantity = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : -x.Quantity),
                       })
                       .ToDictionaryAsync(x => x.Item + x.GRNNumber + x.TransactionYear);

            foreach (var item in _grnResult)
            {
                if (_purchaseResult.ContainsKey(item.ItemCode + item.TransactionNumber + item.TransactionYear))
                    item.PurchaseQuantity += _purchaseResult[item.ItemCode + item.TransactionNumber + item.TransactionYear].Quantity;
            }

            return _grnResult
                .WhereIf(filter.ViewType.ToUpper() != Common.Constants.ALLDATA, x => x.Balance != 0);

        }

        public async Task<dynamic> PurchaseTaxRegister(ItemFilterVM filter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       x.Header.InvDate.Value.AddHours(_utcTimeOffset).Date >= filter.From.Date &&
                       x.Header.InvDate.Value.AddHours(_utcTimeOffset).Date <= filter.To.Date &&
                       x.CompanyCode == Constants.HEADOFFICE);

            return await _query
                       .WhereIf(filter.SaleType == TransactionType.BIL, x => x.Type == TransactionType.BIL)
                       .WhereIf(filter.SaleType == TransactionType.PRN, x => x.Type == TransactionType.PRN)
                       .WhereIf(filter.SaleType.ToUpper() == Common.Constants.ALLDATA, x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN)
                       .WhereIf(filter.CompanyCode.ToUpper() != Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       .WhereIf(filter.AccountCode.ToUpper() != Common.Constants.ALLDATA, x => filter.AccountCode.Contains(x.Header.ReferenceCode))
                       .Select(x => new PurchaseTaxRegisterVM
                       {
                           TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.TransactionNumber,
                           Type = x.Type,
                           InvoiceNumber = x.Header.GSTInv,
                           InvoiceDate = x.Header.InvDate.Value.AddHours(_utcTimeOffset),
                           AccountCode = x.Header.ReferenceCode,
                           Reference = x.Header.ReferenceDescription,
                           CompanyCode = x.Item.CompanyCode,
                           CompanyName = x.Item.Company.Description.Trim(),
                           CategoryCode = x.Item.CategoryCode,
                           CategoryName = x.Item.Category.Description.Trim(),
                           ItemCode = x.ItemCode,
                           ItemDescription = x.Item.ItemDescription.Trim(),
                           Quantity = x.Quantity,
                           RetailRatePerUnit = x.RetailRate,
                           PurchaseRatePerUnit = x.PurchaseRate,
                           SalesTaxAmount = x.TaxAmount,
                           DiscountAmount = x.DiscountAmount,
                           IncomeTaxAmount = x.IncomeTax,
                           DigitalInvoiceNumber = x.DigitalInvoiceNumber,
                       })
                       .OrderBy(x => x.TransactionDate)
                       .ToDynamicListAsync();
        }
        #endregion

        #region SALE TAX REPORTS
        public async Task<dynamic> SaleTaxRegister(ItemFilterVM filter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _saleQuery = _dbContext.Transactions
                       .Where(x =>
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= filter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= filter.To.Date)
                       .WhereIf(filter.BranchCode.ToUpper() != Constants.ALLDATA, x => filter.BranchCode.Contains(x.CompanyCode))
                       .WhereSaleType(filter.RateType);

            return await _saleQuery
                       .WhereIf(filter.SaleType == TransactionType.INV, x => x.Type == TransactionType.INV)
                       .WhereIf(filter.SaleType == TransactionType.SRN, x => x.Type == TransactionType.SRN)
                       .WhereIf(filter.SaleType.ToUpper() == Common.Constants.ALLDATA, x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN)
                       .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()))
                       //FBR Invoices
                       .WhereIf(filter.ViewType.ToUpper() != Common.Constants.ALLDATA
                             && filter.ViewType == "1", x => x.Header.UniqueCode != "" && x.Header.UniqueCode != null && !x.Header.UniqueCode.StartsWith("E_") && x.Header.UniqueCode != ERROR.ERR_NOT_SEND)
                       //Without FBR Invoices
                       .WhereIf(filter.ViewType.ToUpper() != Common.Constants.ALLDATA
                             && filter.ViewType == "2", x => x.Header.UniqueCode == "" || x.Header.UniqueCode == null || x.Header.UniqueCode.StartsWith("E_") || x.Header.UniqueCode == ERROR.ERR_NOT_SEND)
                       .Select(x => new SaleTaxRegisterVM
                       {
                           BranchCode = x.CompanyCode,
                           BranchName = x.Company.Abbreviation.Trim(),
                           DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.TransactionNumber,
                           Type = x.Type,
                           CNIC = x.Header.CNIC,
                           NTN = x.Header.NTN,
                           CustomerName = x.Header.CustomerName,
                           Address = x.Header.Address,
                           Quantity = x.Type == TransactionType.INV ? x.Quantity : -x.Quantity,
                           POSNumber = x.Header.UniqueCode,
                           ItemCode = x.ItemCode,
                           ItemDescription = x.Description,
                           CompanyCode = x.Item.CompanyCode,
                           CompanyName = x.Item.Company.Description,
                           CategoryCode = x.Item.CategoryCode,
                           CategoryName = x.Item.Category.Description,
                           HS_Code = x.Item.PCTCode,
                           SendToFBR = x.Header.SendToFBR,
                           SalesTax = x.Type == TransactionType.INV ? x.TaxAmount : -x.TaxAmount,
                           MRPInclusiveTax = x.Quantity * (x.Type == TransactionType.INV ? x.RetailRate : -x.RetailRate),
                           SalesAmount = x.Quantity * (x.Type == TransactionType.INV ? x.SaleRate : -x.SaleRate),
                       })
                       .ToListAsync();
        }
        #endregion

        #region Employee Commission Reports
        public async Task<dynamic> GetEmployeeWiseSaleWithMarginNCommission(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            return await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       //For Commission Type
                       .WhereIf(salesFilter.ZoneCode.ToUpper() == Common.CommissionCode.CASH_COMMISSION, x => x.Transactions.Transactions.CashCommission != 0 && x.Transactions.Transactions.CashCommission != null)
                       .WhereIf(salesFilter.ZoneCode.ToUpper() == Common.CommissionCode.FIX_COMMISSION, x => x.Transactions.Transactions.FixCommission != 0 && x.Transactions.Transactions.FixCommission != null)

                       .Select(x => new
                       {
                           //Commmission
                           Commission = (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ? (double)x.Employees.CashCommission / 100 : (x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.CreditCode) ? (double)x.Employees.CreditCommission / 100 : (double)x.Employees.InstallmentCommission / 100),
                           TotalCommission = 0,
                           //Total Quantity
                           Quantity = x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity,
                           Rate = (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount) / (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = salesFilter.RateType == Common.RatesCode.ActualRate ? x.Transactions.Transactions.ActualRate : salesFilter.RateType == Common.RatesCode.PurchaseRate ? x.Transactions.Transactions.PurchaseRate : x.Transactions.Transactions.SalemanRate,
                           Margin = (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount) -
                           (
                            salesFilter.RateType == Common.RatesCode.ActualRate ?
                            (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.ActualRate * x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.ActualRate * x.Transactions.Transactions.Quantity)
                            : salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                            (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.PurchaseRate * x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.PurchaseRate * x.Transactions.Transactions.Quantity)
                            :
                            (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.SalemanRate * x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.SalemanRate * x.Transactions.Transactions.Quantity)
                           ),
                           Code = x.Transactions.Transactions.ItemCode.Trim(),
                           Name = x.Transactions.Items.ItemDescription.Trim(),
                           TransactionNumber = x.Transactions.Transactions.TransactionNumber.Trim(),
                           Type = x.Transactions.Transactions.Type,
                           Date = x.Transactions.Transactions.TransactionDate.AddHours(_utcTimeOffset),
                           Store = x.Transactions.Transactions.StoreCode,
                           FixCommissionAmt = x.Transactions.Transactions.Type == Common.TransactionType.INV ? (x.Transactions.Transactions.Quantity * x.Transactions.Transactions.FixCommission) : -(x.Transactions.Transactions.Quantity * x.Transactions.Transactions.FixCommission),
                           CashCommissionHOAmt = x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity * x.Transactions.Transactions.CashCommission : -(x.Transactions.Transactions.Quantity * x.Transactions.Transactions.CashCommission),
                           SMTurnoverPercentage = x.Transactions.Transactions.SMTurnoverPercentage,
                           TurnOverCommission = 0
                       })
                       .OrderBy(x => x.Date)
                       .ToDynamicListAsync();
        }

        public async Task<dynamic> GetEmployeeWisePerformance(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            var _requiredAccounts = _dbContext.Ledgers.Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date && x.CompanyCode == salesFilter.BranchCode && (x.AccountCode.StartsWith("7") || x.AccountCode.StartsWith("9")))
                         .GroupBy(x => x.AccountCode)
                         .Select(x => new
                         {
                             AccountCode = x.Key,
                             Amount = x.Sum(x => x.DebitAmount - x.CreditAmount)
                         })
                         .ToHashSet();

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Transactions.Transactions.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, x.Employees.CashCommission, x.Employees.CreditCommission, x.Employees.InstallmentCommission, branchCode = x.Employees.BranchCode, creditCardCode = x.Employees.CreditCardCode, discountCode = x.Employees.DiscountCode, otherExpenseCode = x.Employees.OtherCode, expenseCode = x.Employees.ExpenseCode, otherProfitCode = x.Employees.ProfitCode })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,
                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),


                           CashCommissionAmt =
                           //Total Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCommissionAmt =
                           //Total Amount
                           x.Sum(x =>
                           x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x =>
                           x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           InstallmentCommissionAmt =
                           //Total Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCardCode = x.Key.creditCardCode,
                           DiscountCode = x.Key.discountCode,
                           OtherExpenseCode = x.Key.otherExpenseCode,
                           OtherProfitCode = x.Key.otherProfitCode,
                           ExpenseCode = x.Key.expenseCode,
                           CashCommission = x.Key.CashCommission,
                           CreditCommission = x.Key.CreditCommission,
                           InstallmentCommission = x.Key.InstallmentCommission
                       })
                       .ToListAsync();

            foreach (var item in _result)
            {
                var _otherExpense = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherExpenseCode);
                var _creditCardCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.CreditCardCode);
                var _discountCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.DiscountCode);
                var _otherProfitCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherProfitCode);
                var _entertainmentCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.ExpenseCode);

                //For Only Cash
                if (salesFilter.SaleType == Common.SaleCode.Cash)
                {
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;

                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;

                    item.TotalCommission = item.CashCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }

                //For Credit Only
                else if (salesFilter.SaleType == Common.SaleCode.Credit)
                {
                    item.Margin = item.Amount - item.Cost;

                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);

                    item.TotalCommission = item.CreditCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }


                //For Installment Only
                else if (salesFilter.SaleType == Common.SaleCode.Installment)
                {
                    item.Margin = item.Amount - item.Cost;

                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense + (_discountCode != null ? _discountCode.Amount : 0));
                }


                //For Cash & Credit Sale
                else if (salesFilter.SaleType.Contains(SaleCode.Cash) && salesFilter.SaleType.Contains(SaleCode.Credit))
                {
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;

                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);

                    item.TotalCommission = item.CashCommissionAmt + item.CreditCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }


                //For Credit & Instalmment
                else if (salesFilter.SaleType.Contains(SaleCode.Credit) && salesFilter.SaleType.Contains(SaleCode.Installment))
                {
                    item.Margin = item.Amount - item.Cost;

                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);
                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.CreditCommissionAmt + item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }


                //For Cash & Instalmment
                else if (salesFilter.SaleType.Contains(SaleCode.Cash) && salesFilter.SaleType.Contains(SaleCode.Installment))
                {
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;

                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.CashCommissionAmt + item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }

                else if (salesFilter.SaleType.ToUpper() == Common.Constants.ALLDATA)
                {
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;


                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);
                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.CashCommissionAmt + item.CreditCommissionAmt + item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }

                //item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);

            }

            return await _result
                .OrderBy(x => x.EmpCode)
                .ToDynamicListAsync();
        }

        public async Task<dynamic> GetShopWiseEmployeePerformanceComparison(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _branchList = await _dbContext.Branches
                                        .Where(x => x.Status == (int)Common.Status.Active)
                                        .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.ZoneCode))
                                        .Select(x => new EmployeeCommissionVM
                                        {
                                            BranchCode = x.Code,
                                            BranchName = x.Name.Trim(),
                                        })
                                        .OrderBy(x => x.BranchCode)
                                        .ToListAsync();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            var _requiredAccounts = _dbContext.Ledgers.Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date && salesFilter.BranchCode.Contains(x.CompanyCode) && (x.AccountCode.StartsWith("7") || x.AccountCode.StartsWith("9")))
                         .GroupBy(x => new { x.AccountCode, x.CompanyCode })
                         .Select(x => new
                         {
                             AccountCode = x.Key.AccountCode,
                             BranchCode = x.Key.CompanyCode,
                             Amount = x.Sum(x => x.DebitAmount - x.CreditAmount)
                         })
                         .ToHashSet();

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Transactions.Transactions.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.Transactions.Items.SeriesCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .GroupBy(x => new
                       {
                           //BranchAccountCode
                           branchAccountCode = x.Employees.Branch.BranchAccount,

                           branchCode = x.Employees.BranchCode,
                           branchName = x.Employees.Branch.Name,
                           empCode = x.Employees.Code,
                           empName = x.Employees.Name,
                           x.Employees.CashCommission,
                           x.Employees.CreditCommission,
                           x.Employees.InstallmentCommission,
                           creditCardCode = x.Employees.CreditCardCode,
                           discountCode = x.Employees.DiscountCode,
                           otherExpenseCode = x.Employees.OtherCode,
                           expenseCode = x.Employees.ExpenseCode,
                           otherProfitCode = x.Employees.ProfitCode,
                           deliveryCode = x.Employees.DeliveryCode
                       })
                       .Select(x => new EmployeeCommissionVM
                       {
                           BranchAccountCode = x.Key.branchAccountCode,
                           BranchCode = x.Key.branchCode,
                           BranchName = x.Key.branchName.Trim(),
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,
                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),


                           CashCommissionAmt =
                           //Total Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCommissionAmt =
                           //Total Amount
                           x.Sum(x =>
                            x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x =>
                           x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           InstallmentCommissionAmt =
                           //Total Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCardCode = x.Key.creditCardCode,
                           DiscountCode = x.Key.discountCode,
                           OtherExpenseCode = x.Key.otherExpenseCode,
                           OtherProfitCode = x.Key.otherProfitCode,
                           ExpenseCode = x.Key.expenseCode,
                           DeliveryCode = x.Key.deliveryCode,
                           CashCommission = x.Key.CashCommission,
                           CreditCommission = x.Key.CreditCommission,
                           InstallmentCommission = x.Key.InstallmentCommission
                       })
                       .ToListAsync();

            foreach (var item in _result)
            {
                var _deliveryCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.DeliveryCode && x.BranchCode == item.BranchCode);
                var _otherExpense = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherExpenseCode && x.BranchCode == item.BranchCode);
                var _creditCardCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.CreditCardCode && x.BranchCode == item.BranchCode);
                var _discountCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.DiscountCode && x.BranchCode == item.BranchCode);
                var _otherProfitCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherProfitCode && x.BranchCode == item.BranchCode);
                var _entertainmentCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.ExpenseCode && x.BranchCode == item.BranchCode);

                //For Only Cash
                if (salesFilter.SaleType == Common.SaleCode.Cash)
                {
                    item.Delivery = (_deliveryCode != null ? _deliveryCode.Amount : 0);
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;

                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;

                    item.TotalCommission = item.CashCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense + item.Delivery);
                }

                //For Credit Only
                else if (salesFilter.SaleType == Common.SaleCode.Credit)
                {
                    item.Margin = item.Amount - item.Cost;

                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);

                    item.TotalCommission = item.CreditCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }


                //For Installment Only
                else if (salesFilter.SaleType == Common.SaleCode.Installment)
                {
                    item.Margin = item.Amount - item.Cost;

                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense + (_discountCode != null ? _discountCode.Amount : 0));
                }


                //For Cash & Credit Sale
                else if (salesFilter.SaleType.Contains(SaleCode.Cash) && salesFilter.SaleType.Contains(SaleCode.Credit))
                {
                    item.Delivery = (_deliveryCode != null ? _deliveryCode.Amount : 0);
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;

                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);

                    item.TotalCommission = item.CashCommissionAmt + item.CreditCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense + item.Delivery);
                }


                //For Credit & Instalmment
                else if (salesFilter.SaleType.Contains(SaleCode.Credit) && salesFilter.SaleType.Contains(SaleCode.Installment))
                {
                    item.Margin = item.Amount - item.Cost;

                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);
                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.CreditCommissionAmt + item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);
                }


                //For Cash & Installment
                else if (salesFilter.SaleType.Contains(SaleCode.Cash) && salesFilter.SaleType.Contains(SaleCode.Installment))
                {
                    item.Delivery = (_deliveryCode != null ? _deliveryCode.Amount : 0);
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;

                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.CashCommissionAmt + item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense + item.Delivery);
                }

                else if (salesFilter.SaleType.ToUpper() == Common.Constants.ALLDATA)
                {
                    item.Delivery = (_deliveryCode != null ? _deliveryCode.Amount : 0);
                    item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                    item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                    item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                    item.Margin = item.Amount - item.Cost;


                    item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                    item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);
                    item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                    item.TotalCommission = item.CashCommissionAmt + item.CreditCommissionAmt + item.InstallmentCommissionAmt;
                    item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense + item.Delivery);
                }

                //item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);

            }

            var _finalResult = _result
                                .GroupBy(x => new { x.BranchCode, x.BranchName, x.BranchAccountCode })
                                .Select(x => new EmployeeCommissionVM
                                {
                                    BranchAccountCode = x.Key.BranchAccountCode,
                                    BranchCode = x.Key.BranchCode,
                                    BranchName = x.Key.BranchName,
                                    Quantity = x.Sum(x => x.Quantity),
                                    Cost = x.Sum(x => x.Cost),
                                    Amount = x.Sum(x => x.Amount),
                                    Margin = x.Sum(x => x.Margin),
                                    Delivery = x.Sum(x => x.Delivery),
                                    OtherExpense = x.Sum(x => x.OtherExpense),
                                    EntertainmentExpense = x.Sum(x => x.EntertainmentExpense),
                                    OtherProfit = x.Sum(x => x.OtherProfit),
                                    CashCommissionAmt = x.Sum(x => x.CashCommissionAmt),
                                    CreditCommissionAmt = x.Sum(x => x.CreditCommissionAmt),
                                    InstallmentCommissionAmt = x.Sum(x => x.InstallmentCommissionAmt),
                                    TotalCommission = x.Sum(x => x.TotalCommission),
                                    NetProfit = x.Sum(x => x.NetProfit)
                                })
                                .OrderBy(x => x.BranchCode)
                                .ToDictionary(x => x.BranchCode);

            for (int i = 0; i < _branchList.Count; i++)
            {
                var _requiredData = _finalResult.ContainsKey(_branchList[i].BranchCode) ? _finalResult[_branchList[i].BranchCode] : null;

                if (_requiredData != null)
                    _branchList[i] = _requiredData;
            }

            return _branchList;

        }

        public async Task<dynamic> GetShopCommissionComparison(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            return await _query
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.Item.SeriesCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       //For Employee Code Range
                       .WhereIf(salesFilter.EmpCodeTo != null && salesFilter.EmpCodeFrom != null, x => salesFilter.EmpCodeFrom.CompareTo(x.EmployeeCode) <= 0 && salesFilter.EmpCodeTo.CompareTo(x.EmployeeCode) >= 0)
                       //For Commission Type
                       .WhereIf(salesFilter.ZoneCode.ToUpper() == Common.CommissionCode.CASH_COMMISSION, x => x.CashCommission != 0 && x.CashCommission != null)
                       .WhereIf(salesFilter.ZoneCode.ToUpper() == Common.CommissionCode.FIX_COMMISSION, x => x.FixCommission != 0 && x.FixCommission != null)
                       .GroupBy(x => new
                       {
                           branchCode = x.CompanyCode,
                           branchName = x.Company.Name.Trim(),
                       })
                       .Select(x => new ShopCommissionComparisonVM
                       {
                           BranchCode = x.Key.branchCode,
                           BranchName = x.Key.branchName,
                           Quantity = x.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),
                           Amount = x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                           FixCommissionAmt = x.Sum(x => (x.Type == Common.TransactionType.INV) ? (x.Quantity * x.FixCommission) : -(x.Quantity * x.FixCommission)),
                           CashCommissionAmt = x.Sum(x => (x.Type == Common.TransactionType.INV) ? (x.Quantity * x.CashCommission) : -(x.Quantity * x.CashCommission))
                       })
                       .ToListAsync();
        }
        public async Task<dynamic> GetEmployeeCommissionSummary(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            var _requiredAccounts = _dbContext.Ledgers.Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date && x.CompanyCode == salesFilter.BranchCode && (x.AccountCode.StartsWith("7") || x.AccountCode.StartsWith("9")))
                         .GroupBy(x => x.AccountCode)
                         .Select(x => new
                         {
                             AccountCode = x.Key,
                             Amount = x.Sum(x => x.DebitAmount - x.CreditAmount)
                         })
                         .ToHashSet();

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })

                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       //For Employee Code Range
                       .WhereIf(salesFilter.EmpCodeTo != null && salesFilter.EmpCodeFrom != null, x => salesFilter.EmpCodeFrom.CompareTo(x.Transactions.Transactions.EmployeeCode) <= 0 && salesFilter.EmpCodeTo.CompareTo(x.Transactions.Transactions.EmployeeCode) >= 0)
                       //For Commission Type
                       .WhereIf(salesFilter.ZoneCode.ToUpper() == Common.CommissionCode.CASH_COMMISSION, x => x.Transactions.Transactions.CashCommission != 0 && x.Transactions.Transactions.CashCommission != null)
                       .WhereIf(salesFilter.ZoneCode.ToUpper() == Common.CommissionCode.FIX_COMMISSION, x => x.Transactions.Transactions.FixCommission != 0 && x.Transactions.Transactions.FixCommission != null)
                       .GroupBy(x => new
                       {
                           empCode = x.Employees.Code,
                           empName = x.Employees.Name,
                           x.Employees.CashCommission,
                           x.Employees.CreditCommission,
                           x.Employees.InstallmentCommission,
                           branchCode = x.Employees.BranchCode,
                           creditCardCode = x.Employees.CreditCardCode,
                           discountCode = x.Employees.DiscountCode,
                           otherExpenseCode = x.Employees.OtherCode,
                           expenseCode = x.Employees.ExpenseCode,
                           otherProfitCode = x.Employees.ProfitCode
                       })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,
                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           CashCommissionAmt =
                           //Total Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCommissionAmt =
                           //Total Amount
                           x.Sum(x =>
                            x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x =>
                            x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           InstallmentCommissionAmt =
                           //Total Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCardCode = x.Key.creditCardCode,
                           DiscountCode = x.Key.discountCode,
                           OtherExpenseCode = x.Key.otherExpenseCode,
                           OtherProfitCode = x.Key.otherProfitCode,
                           ExpenseCode = x.Key.expenseCode,
                           CashCommission = x.Key.CashCommission,
                           CreditCommission = x.Key.CreditCommission,
                           InstallmentCommission = x.Key.InstallmentCommission,
                           FixCommissionAmt = x.Sum(x => (x.Transactions.Transactions.Type == Common.TransactionType.INV) ? (x.Transactions.Transactions.Quantity * x.Transactions.Transactions.FixCommission) : -(x.Transactions.Transactions.Quantity * x.Transactions.Transactions.FixCommission)),
                           CashCommissionHOAmt = x.Sum(x => (x.Transactions.Transactions.Type == Common.TransactionType.INV) ? (x.Transactions.Transactions.Quantity * x.Transactions.Transactions.CashCommission) : -(x.Transactions.Transactions.Quantity * x.Transactions.Transactions.CashCommission)),
                           TurnOverCommissionAmt = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           (salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) * (x.Transactions.Transactions.SMTurnoverPercentage / 100)),
                       })
                       .ToListAsync();

            #region Calculate Commission Of Greater Than Fix
            var _query_greaterThanFix = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType)
                       .WhereRate(salesFilter.ViewType); //ViewType is used to determine Fix Rate Type

            var _result_greaterThanFix = await _query_greaterThanFix
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, branchCode = x.Employees.BranchCode, branchName = x.Employees.Branch.Name })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,

                           BranchCode = x.Key.branchCode.Trim(),
                           BranchName = x.Key.branchName.Trim(),

                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Fix Rate
                           (x.Transactions.Transactions.FixRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),
                       })
                       .ToDictionaryAsync(x => x.EmpCode + x.BranchCode);

            foreach (var item in _result_greaterThanFix.Values)
            {
                item.Margin = item.Amount - item.Cost;
                item.TotalCommission = (item.Margin * (salesFilter.Value / 100));
            }
            #endregion

            foreach (var item in _result)
            {
                var _otherExpense = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherExpenseCode);
                var _creditCardCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.CreditCardCode);
                var _discountCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.DiscountCode);
                var _otherProfitCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherProfitCode);
                var _entertainmentCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.ExpenseCode);

                item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                //item.Margin = item.Amount - item.Cost;
                //item.TotalCommission = ((item.Margin + item.OtherProfit) * (item.CashCommission / 100)) - ((item.OtherExpense + item.EntertainmentExpense) * (item.CashCommission / 100));

                item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);
                item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);

                if (_result_greaterThanFix.ContainsKey(item.EmpCode + salesFilter.BranchCode))
                    item.GreaterThanFixCommissionAmt = _result_greaterThanFix[item.EmpCode + salesFilter.BranchCode].TotalCommission;

                //item.NetProfit = (item.Margin + item.OtherProfit) - (item.OtherExpense + item.TotalCommission + item.EntertainmentExpense);

                item.Margin = item.Amount - item.Cost;
            }

            return await _result.ToDynamicListAsync();
        }

        /// <summary>
        /// In this report, I'm calculate Commission on the basis of Filter Which is set in Employee Maintenance
        /// By Default, The Sale Type is All But In Turn Over & Greater Than Fix Commission, the default sale type is Cash + Credit
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        public async Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(Constants.ALLDATA);

            var _requiredAccounts = _dbContext.Ledgers.Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date && x.CompanyCode == salesFilter.BranchCode && (x.AccountCode.StartsWith("7") || x.AccountCode.StartsWith("9")))
                         .GroupBy(x => x.AccountCode)
                         .Select(x => new
                         {
                             AccountCode = x.Key,
                             Amount = x.Sum(x => x.DebitAmount - x.CreditAmount)
                         })
                         .ToHashSet();

            var commissionAllowedEmployeeList = await _dbContext.Employees
               .Where(x => x.BranchCode == salesFilter.BranchCode && x.Status == (int)Status.Active)
               .Where(x => x.SalesCommissionStatus == "Y" || x.InstallmentCommissionStatus == "Y" || x.FixCommissionStatus == "Y" ||
               x.GreaterThanFixStatus == "Y" || x.TurnOverCommissionStatus == "Y")
               .Select(x => new
               {
                   Code = x.Code,
                   Name = x.Name,
                   SalesCommissionStatus = x.SalesCommissionStatus,
                   InstallmentCommissionStatus = x.InstallmentCommissionStatus,
                   FixCommissionStatus = x.FixCommissionStatus,
                   GreaterThanFixStatus = x.GreaterThanFixStatus,
                   TurnOverCommissionStatus = x.TurnOverCommissionStatus,
               })
               .OrderBy(x => x.Code)
               .ToDictionaryAsync(x => x.Code);

            var _commissionData = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .Where(x => commissionAllowedEmployeeList.Keys.Contains(x.Employees.Code))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .GroupBy(x => new
                       {
                           empCode = x.Employees.Code,
                           empName = x.Employees.Name,
                           x.Employees.CashCommission,
                           x.Employees.CreditCommission,
                           x.Employees.InstallmentCommission,
                           branchCode = x.Employees.BranchCode,
                           creditCardCode = x.Employees.CreditCardCode,
                           discountCode = x.Employees.DiscountCode,
                           otherExpenseCode = x.Employees.OtherCode,
                           expenseCode = x.Employees.ExpenseCode,
                           otherProfitCode = x.Employees.ProfitCode
                       })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,
                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           CashCommissionAmt =
                           //Total Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => (x.Transactions.Transactions.ReferenceCode == null || x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash)) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCommissionAmt =
                           //Total Amount
                           x.Sum(x =>
                            x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x =>
                            x.Transactions.Transactions.ReferenceCode != null &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                           !x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           InstallmentCommissionAmt =
                           //Total Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                        x.Transactions.Transactions.DebitAmount :
                                                                                                        -x.Transactions.Transactions.CreditAmount)
                                                                                                                :
                                                                                                                0) -
                           //Total Cost Amount
                           x.Sum(x => x.Transactions.Transactions.ReferenceCode.StartsWith(Common.SaleCode.Installment) ?
                                                                                   (
                                                                                   // Total Quantity Multiply By Its Actual Rate
                                                                                   salesFilter.RateType == Common.RatesCode.ActualRate ?
                                                                                   (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Purchase Rate
                                                                                   salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                                                                                   (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)) :
                                                                                   // Total Quantity Multiply By Its Saleman Rate
                                                                                   (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                                                                              x.Transactions.Transactions.Quantity :
                                                                                                                              -x.Transactions.Transactions.Quantity)
                                                                                   ) : 0),

                           CreditCardCode = x.Key.creditCardCode,
                           DiscountCode = x.Key.discountCode,
                           OtherExpenseCode = x.Key.otherExpenseCode,
                           OtherProfitCode = x.Key.otherProfitCode,
                           ExpenseCode = x.Key.expenseCode,
                           CashCommission = x.Key.CashCommission,
                           CreditCommission = x.Key.CreditCommission,
                           InstallmentCommission = x.Key.InstallmentCommission,
                           FixCommissionAmt = x.Sum(x => (x.Transactions.Transactions.Type == Common.TransactionType.INV) ? (x.Transactions.Transactions.Quantity * x.Transactions.Transactions.FixCommission) : -(x.Transactions.Transactions.Quantity * x.Transactions.Transactions.FixCommission)),
                           CashCommissionHOAmt = x.Sum(x => (x.Transactions.Transactions.Type == Common.TransactionType.INV) ? (x.Transactions.Transactions.Quantity * x.Transactions.Transactions.CashCommission) : -(x.Transactions.Transactions.Quantity * x.Transactions.Transactions.CashCommission))
                       })
                       .ToDictionaryAsync(x => x.EmpCode);

            #region Calculate Commission Of Greater Than Fix
            var _query_greaterThanFix = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType("12,Credit")
                       .WhereRate("FIX,GREATER"); //ViewType is used to determine Fix Rate Type

            var _result_greaterThanFix = await _query_greaterThanFix
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .Where(x => commissionAllowedEmployeeList.Keys.Contains(x.Employees.Code))
                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, branchCode = x.Employees.BranchCode, branchName = x.Employees.Branch.Name })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,

                           BranchCode = x.Key.branchCode.Trim(),
                           BranchName = x.Key.branchName.Trim(),

                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Fix Rate
                           (x.Transactions.Transactions.FixRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),
                       })
                       .ToDictionaryAsync(x => x.EmpCode);

            foreach (var item in _result_greaterThanFix.Values)
            {
                item.Margin = item.Amount - item.Cost;
                item.GreaterThanFixCommissionAmt = (item.Margin * (salesFilter.Value / 100));
            }
            #endregion

            #region Calculate TurnOver Commission
            var _query_turnOverCommission = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType("12,Credit");

            var _result_turnOverCommission = await _query_turnOverCommission
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .Where(x => commissionAllowedEmployeeList.Keys.Contains(x.Employees.Code))
                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, branchCode = x.Employees.BranchCode, branchName = x.Employees.Branch.Name })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,

                           BranchCode = x.Key.branchCode.Trim(),
                           BranchName = x.Key.branchName.Trim(),

                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its SalemanRate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),

                           TurnOverCommissionAmt = x.Sum(x =>
                           // Total Quantity Multiply By Its SalemanRate
                           ((x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) * (x.Transactions.Transactions.SMTurnoverPercentage / 100)),
                       })
                       .ToDictionaryAsync(x => x.EmpCode);

            //No need to calculate manual now it will auto calculate in query
            //foreach (var item in _result_turnOverCommission.Values)
            //{
            //    item.TurnOverCommissionAmt = ((item.Cost / 100) * salesFilter.TurnOverPercentageValue);
            //}
            #endregion

            foreach (var item in _commissionData.Values)
            {
                var _otherExpense = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherExpenseCode);
                var _creditCardCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.CreditCardCode);
                var _discountCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.DiscountCode);
                var _otherProfitCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherProfitCode);
                var _entertainmentCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.ExpenseCode);

                item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0); //+ (_discountCode != null ? _discountCode.Amount : 0);
                item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);

                item.CashCommissionAmt = (((item.CashCommissionAmt + item.OtherProfit) - item.OtherExpense) * (item.CashCommission / 100)) - item.EntertainmentExpense;
                item.CreditCommissionAmt = (item.CreditCommissionAmt) * (item.CreditCommission / 100);
                item.InstallmentCommissionAmt = (item.InstallmentCommissionAmt - (_discountCode != null ? _discountCode.Amount : 0)) * (item.InstallmentCommission / 100);
            }

            List<EmployeeCommissionAutoJVVM> employeeCommissions = new();

            foreach (var allowedEmployee in commissionAllowedEmployeeList.Values)
            {
                EmployeeCommissionAutoJVVM _employee = new EmployeeCommissionAutoJVVM();
                _employee.EmpCode = allowedEmployee.Code;
                _employee.EmpName = allowedEmployee.Name;
                _employee.BranchCode = salesFilter.BranchCode;

                if (_commissionData.ContainsKey(_employee.EmpCode) && allowedEmployee.SalesCommissionStatus == "Y")
                    _employee.CashCommissionAmt = _commissionData[_employee.EmpCode].CashCommissionAmt ?? 0;
                else
                    _employee.CashCommissionAmt = 0;

                if (_commissionData.ContainsKey(_employee.EmpCode) && allowedEmployee.SalesCommissionStatus == "Y")
                    _employee.CreditCommissionAmt = _commissionData[_employee.EmpCode].CreditCommissionAmt ?? 0;
                else
                    _employee.CreditCommissionAmt = 0;

                if (_commissionData.ContainsKey(_employee.EmpCode) && allowedEmployee.InstallmentCommissionStatus == "Y")
                    _employee.InstallmentCommissionAmt = _commissionData[_employee.EmpCode].InstallmentCommissionAmt ?? 0;
                else
                    _employee.InstallmentCommissionAmt = 0;

                if (_commissionData.ContainsKey(_employee.EmpCode) && allowedEmployee.FixCommissionStatus == "Y")
                    _employee.FixCommissionAmt = _commissionData[_employee.EmpCode].FixCommissionAmt ?? 0;
                else
                    _employee.FixCommissionAmt = 0;

                if (_result_greaterThanFix.ContainsKey(_employee.EmpCode) && allowedEmployee.GreaterThanFixStatus == "Y")
                    _employee.GreaterThanFixCommissionAmt = _result_greaterThanFix[_employee.EmpCode].GreaterThanFixCommissionAmt ?? 0;
                else
                    _employee.GreaterThanFixCommissionAmt = 0;

                if (_result_turnOverCommission.ContainsKey(_employee.EmpCode) && allowedEmployee.TurnOverCommissionStatus == "Y")
                    _employee.TurnOverCommissionAmt = _result_turnOverCommission[_employee.EmpCode].TurnOverCommissionAmt ?? 0;
                else
                    _employee.TurnOverCommissionAmt = 0;

                employeeCommissions.Add(_employee);
            }

            return await employeeCommissions.Where(x => x.Total != 0 && x.Total != null).ToDynamicListAsync();
        }

        public async Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV_BranchWise(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(Constants.ALLDATA);

            var _commissionData = await _query
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.EmployeeCode, cc = Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .Where(x => salesFilter.BranchCode.Contains(x.Employees.BranchCode))
                       .GroupBy(x => new
                       {
                           empCode = x.Employees.Code,
                           empName = x.Employees.Name,
                           branchCode = x.Employees.BranchCode,
                           branchAccountCode = x.Employees.Branch.BranchAccount,
                           branchName = x.Employees.Branch.Name.Trim()
                       })
                       .Select(x => new EmployeeCommissionVM
                       {
                           BranchCode = x.Key.branchCode,
                           BranchAccountCode = x.Key.branchAccountCode,
                           BranchName = x.Key.branchName,
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,
                           FixCommissionAmt = x.Sum(x => (x.Transactions.Type == Common.TransactionType.INV) ? (x.Transactions.Quantity * x.Transactions.FixCommission) : -(x.Transactions.Quantity * x.Transactions.FixCommission)),
                           CashCommissionHOAmt = x.Sum(x => (x.Transactions.Type == Common.TransactionType.INV) ? (x.Transactions.Quantity * x.Transactions.CashCommission) : -(x.Transactions.Quantity * x.Transactions.CashCommission))
                       })
                       .ToDictionaryAsync(x => x.BranchCode + x.EmpCode);

            var commissionAllowedEmployeeList = await _dbContext.Employees
              .Where(x => salesFilter.BranchCode.Contains(x.BranchCode) && x.Status == (int)Status.Active)
              .Where(x => x.CashHOCommissionStatus == "Y" || x.FixCommissionStatus == "Y" || x.TurnOverCommissionStatus == "Y")
              .Select(x => new
              {
                  BranchCode = x.BranchCode,
                  Code = x.Code,
                  Name = x.Name,
                  SalesCommissionStatus = x.SalesCommissionStatus,
                  InstallmentCommissionStatus = x.InstallmentCommissionStatus,
                  FixCommissionStatus = x.FixCommissionStatus,
                  CashHOCommissionStatus = x.CashHOCommissionStatus,
                  GreaterThanFixStatus = x.GreaterThanFixStatus,
                  TurnOverCommissionStatus = x.TurnOverCommissionStatus,
              })
              .OrderBy(x => x.BranchCode)
              .ThenBy(x => x.Code)
              .ToDictionaryAsync(x => x.BranchCode + x.Code);


            #region Calculate TurnOver Commission
            var _query_turnOverCommission = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType("12,Credit");

            var _result_turnOverCommission = await _query_turnOverCommission
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.EmployeeCode, cc = Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .Where(x => commissionAllowedEmployeeList.Keys.Contains(x.Employees.BranchCode + x.Employees.Code))
                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, branchCode = x.Employees.BranchCode, branchName = x.Employees.Branch.Name })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,

                           BranchCode = x.Key.branchCode.Trim(),
                           BranchName = x.Key.branchName.Trim(),

                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its SalemanRate
                           (x.Transactions.SalemanRate) * (x.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Quantity :
                                                                      -x.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Type == Common.TransactionType.INV ? x.Transactions.DebitAmount : -x.Transactions.CreditAmount),

                           TurnOverCommissionAmt = x.Sum(x =>
                          // Total Quantity Multiply By Its SalemanRate
                          ((x.Transactions.SalemanRate) * (x.Transactions.Type == Common.TransactionType.INV ?
                                                                     x.Transactions.Quantity :
                                                                     -x.Transactions.Quantity)) * (x.Transactions.SMTurnoverPercentage / 100)),

                           BMTurnOverCommissionAmt = x.Sum(x =>
                         // Total Quantity Multiply By Its SalemanRate
                         ((x.Transactions.SalemanRate) * (x.Transactions.Type == Common.TransactionType.INV ?
                                                                    x.Transactions.Quantity :
                                                                    -x.Transactions.Quantity)) * ((x.Transactions.BMTurnoverPercentage_Part1 * x.Transactions.BMTurnoverPercentage_Part2) / 100)),
                       })
                       .ToDictionaryAsync(x => x.BranchCode + x.EmpCode);

            //No need to calculate manual now it will auto calculate in query
            //foreach (var item in _result_turnOverCommission.Values)
            //{
            //    item.TurnOverCommissionAmt = ((item.Cost / 100) * salesFilter.TurnOverPercentageValue);
            //}
            #endregion

            List<EmployeeCommissionAutoJVBranchWiseVM> employeeCommissions = new();

            foreach (var allowedEmployee in commissionAllowedEmployeeList.Values)
            {
                EmployeeCommissionAutoJVBranchWiseVM _employee = new EmployeeCommissionAutoJVBranchWiseVM();
                _employee.EmpCode = allowedEmployee.Code;
                _employee.EmpName = allowedEmployee.Name;
                _employee.BranchCode = allowedEmployee.BranchCode;

                if (_commissionData.ContainsKey(_employee.BranchCode + _employee.EmpCode) && allowedEmployee.FixCommissionStatus == "Y")
                    _employee.FixCommissionAmt = _commissionData[_employee.BranchCode + _employee.EmpCode].FixCommissionAmt ?? 0;
                else
                    _employee.FixCommissionAmt = 0;

                if (_commissionData.ContainsKey(_employee.BranchCode + _employee.EmpCode) && allowedEmployee.CashHOCommissionStatus == "Y")
                    _employee.CashCommissionHoAmt = _commissionData[_employee.BranchCode + _employee.EmpCode].CashCommissionHOAmt ?? 0;
                else
                    _employee.CashCommissionHoAmt = 0;

                if (_result_turnOverCommission.ContainsKey(_employee.BranchCode + _employee.EmpCode) && allowedEmployee.TurnOverCommissionStatus == "Y")
                    _employee.TurnOverCommissionAmt = _result_turnOverCommission[_employee.BranchCode + _employee.EmpCode].TurnOverCommissionAmt ?? 0;
                else
                    _employee.TurnOverCommissionAmt = 0;

                if (_result_turnOverCommission.ContainsKey(_employee.BranchCode + _employee.EmpCode))
                    _employee.BMTurnOverCommissionAmt = _result_turnOverCommission[_employee.BranchCode + _employee.EmpCode].BMTurnOverCommissionAmt ?? 0;
                else
                    _employee.BMTurnOverCommissionAmt = 0;

                employeeCommissions.Add(_employee);
            }

            List<EmployeeCommissionAutoJVBranchWiseVM> employeeCommissions_branchWise = new();

            var branchList = _commissionData
                .GroupBy(x => new { x.Value.BranchCode, x.Value.BranchName, x.Value.BranchAccountCode })
                .Select(x => new { x.Key.BranchCode, x.Key.BranchName, x.Key.BranchAccountCode })
                .ToList();

            foreach (var branch in branchList)
            {
                EmployeeCommissionAutoJVBranchWiseVM _branchCommission = new EmployeeCommissionAutoJVBranchWiseVM();
                _branchCommission.BranchCode = branch.BranchCode;
                _branchCommission.BranchAccountCode = branch.BranchAccountCode;
                _branchCommission.BranchName = branch.BranchName;

                _branchCommission.CashCommissionHoAmt = employeeCommissions.Where(x => x.BranchCode == branch.BranchCode).Sum(x => x.CashCommissionHoAmt);
                _branchCommission.FixCommissionAmt = employeeCommissions.Where(x => x.BranchCode == branch.BranchCode).Sum(x => x.FixCommissionAmt);
                _branchCommission.TurnOverCommissionAmt = employeeCommissions.Where(x => x.BranchCode == branch.BranchCode).Sum(x => x.TurnOverCommissionAmt);
                _branchCommission.BMTurnOverCommissionAmt = employeeCommissions.Where(x => x.BranchCode == branch.BranchCode).Sum(x => x.BMTurnOverCommissionAmt);

                employeeCommissions_branchWise.Add(_branchCommission);
            }

            return await employeeCommissions_branchWise.Where(x => x.Total != 0 && x.Total != null).ToDynamicListAsync();
        }

        public async Task<dynamic> GetEmployeeWiseTurnOverComission(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            var _requiredAccounts = _dbContext.Ledgers.Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date && x.CompanyCode == salesFilter.BranchCode && (x.AccountCode.StartsWith("7") || x.AccountCode.StartsWith("9")))
                         .GroupBy(x => x.AccountCode)
                         .Select(x => new
                         {
                             AccountCode = x.Key,
                             Amount = x.Sum(x => x.DebitAmount - x.CreditAmount)
                         })
                         .ToHashSet();

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Transactions.Transactions.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))

                       //For Employee Code Range
                       .WhereIf(salesFilter.EmpCodeTo != null && salesFilter.EmpCodeFrom != null, x =>
                       salesFilter.EmpCodeFrom.CompareTo(x.Transactions.Transactions.EmployeeCode) <= 0 &&
                       salesFilter.EmpCodeTo.CompareTo(x.Transactions.Transactions.EmployeeCode) >= 0)

                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, x.Employees.CashCommission, x.Employees.CreditCommission, x.Employees.InstallmentCommission, branchCode = x.Employees.BranchCode, creditCardCode = x.Employees.CreditCardCode, discountCode = x.Employees.DiscountCode, otherExpenseCode = x.Employees.OtherCode, expenseCode = x.Employees.ExpenseCode, otherProfitCode = x.Employees.ProfitCode })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,
                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),

                           CreditCardCode = x.Key.creditCardCode,
                           DiscountCode = x.Key.discountCode,
                           OtherExpenseCode = x.Key.otherExpenseCode,
                           OtherProfitCode = x.Key.otherProfitCode,
                           ExpenseCode = x.Key.expenseCode,
                           CashCommission = x.Key.CashCommission,
                           CreditCommission = x.Key.CreditCommission,
                           InstallmentCommission = x.Key.InstallmentCommission,

                           TurnOverCommissionAmt = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           (salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) * (x.Transactions.Transactions.SMTurnoverPercentage / 100)),
                       })
                       .ToListAsync();

            foreach (var item in _result)
            {
                var _otherExpense = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherExpenseCode);
                var _creditCardCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.CreditCardCode);
                var _discountCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.DiscountCode);
                var _otherProfitCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.OtherProfitCode);
                var _entertainmentCode = _requiredAccounts.FirstOrDefault(x => x.AccountCode == item.ExpenseCode);

                item.OtherExpense = (_otherExpense != null ? _otherExpense.Amount : 0) + (_creditCardCode != null ? _creditCardCode.Amount : 0);
                item.EntertainmentExpense = (_entertainmentCode != null ? _entertainmentCode.Amount : 0);
                item.OtherProfit = (_otherProfitCode != null ? -_otherProfitCode.Amount : 0);
                item.Margin = item.Amount - item.Cost;
                item.SM_StandardTurnover = item.Cost * (salesFilter.Value ?? 0) / 100;
            }

            return await _result
                .OrderBy(x => x.EmpCode)
                .ToDynamicListAsync();
        }

        public async Task<dynamic> GetBranchWiseEmployeeRows(ItemFilterVM salesFilter)
        {
            var employeeRows = await GetBranchWiseEmployeeTurnoverRows(salesFilter);

            var result = employeeRows
                .GroupBy(x => new { branchCode = x.BranchCode, branchName = x.BranchName })
                .Select(x => new EmployeeCommissionVM
                {
                    BranchCode = x.Key.branchCode,
                    BranchName = x.Key.branchName,
                    Quantity = x.Sum(x => x.Quantity),
                    Cost = x.Sum(x => x.Cost),
                    Amount = x.Sum(x => x.Amount),
                    Margin = x.Sum(x => x.Margin),
                    OtherExpense = x.Sum(x => x.OtherExpense),
                    EntertainmentExpense = x.Sum(x => x.EntertainmentExpense),
                    OtherProfit = x.Sum(x => x.OtherProfit),
                    CashCommissionAmt = x.Sum(x => x.CashCommissionAmt),
                    CreditCommissionAmt = x.Sum(x => x.CreditCommissionAmt),
                    InstallmentCommissionAmt = x.Sum(x => x.InstallmentCommissionAmt),
                    FixCommissionAmt = x.Sum(x => x.FixCommissionAmt),
                    GreaterThanFixCommissionAmt = x.Sum(x => x.GreaterThanFixCommissionAmt),
                    TurnOverCommissionAmt = x.Sum(x => x.TurnOverCommissionAmt),
                    SM_StandardTurnover = x.Sum(x => x.SM_StandardTurnover)
                })
                .ToList();

            return await result.OrderBy(x => x.BranchCode).ToDynamicListAsync();
        }

        public async Task<List<EmployeeCommissionVM>> GetBranchWiseEmployeeTurnoverRows(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType);

            // Ledger Balances per Branch + Account, so every Employee picks its own Branch's Expense / Profit Heads
            var _requiredAccounts = (await _dbContext.Ledgers
                         .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date && (x.AccountCode.StartsWith("7") || x.AccountCode.StartsWith("9")))
                         .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                         .GroupBy(x => new { x.CompanyCode, x.AccountCode })
                         .Select(x => new
                         {
                             BranchCode = x.Key.CompanyCode,
                             AccountCode = x.Key.AccountCode,
                             Amount = x.Sum(x => x.DebitAmount - x.CreditAmount)
                         })
                         .ToListAsync())
                         .GroupBy(x => (BranchCode: x.BranchCode?.Trim(), AccountCode: x.AccountCode?.Trim()))
                         .ToDictionary(x => x.Key, x => x.Sum(x => x.Amount));

            double LedgerAmount(string branchCode, string accountCode) =>
                _requiredAccounts.TryGetValue((branchCode?.Trim(), accountCode?.Trim()), out var _amount) ? _amount : 0;

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Transactions.Transactions.Company.ZoneCode))
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))

                       //For Employee Code Range
                       .WhereIf(salesFilter.EmpCodeTo != null && salesFilter.EmpCodeFrom != null, x =>
                       salesFilter.EmpCodeFrom.CompareTo(x.Transactions.Transactions.EmployeeCode) <= 0 &&
                       salesFilter.EmpCodeTo.CompareTo(x.Transactions.Transactions.EmployeeCode) >= 0)

                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, x.Employees.CashCommission, x.Employees.CreditCommission, x.Employees.InstallmentCommission, branchCode = x.Employees.BranchCode, branchName = x.Employees.Branch.Name, creditCardCode = x.Employees.CreditCardCode, discountCode = x.Employees.DiscountCode, otherExpenseCode = x.Employees.OtherCode, expenseCode = x.Employees.ExpenseCode, otherProfitCode = x.Employees.ProfitCode })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,

                           BranchCode = x.Key.branchCode.Trim(),
                           BranchName = x.Key.branchName.Trim(),

                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),

                           CreditCardCode = x.Key.creditCardCode,
                           DiscountCode = x.Key.discountCode,
                           OtherExpenseCode = x.Key.otherExpenseCode,
                           OtherProfitCode = x.Key.otherProfitCode,
                           ExpenseCode = x.Key.expenseCode,
                           CashCommission = x.Key.CashCommission,
                           CreditCommission = x.Key.CreditCommission,
                           InstallmentCommission = x.Key.InstallmentCommission,

                           TurnOverCommissionAmt = x.Sum(x =>
                           // Total Quantity Multiply By Its Actual Rate
                           (salesFilter.RateType == Common.RatesCode.ActualRate ?
                           (x.Transactions.Transactions.ActualRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Purchase Rate
                           salesFilter.RateType == Common.RatesCode.PurchaseRate ?
                           (x.Transactions.Transactions.PurchaseRate * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) :
                           // Total Quantity Multiply By Its Saleman Rate
                           (x.Transactions.Transactions.SalemanRate) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                                                      x.Transactions.Transactions.Quantity :
                                                                      -x.Transactions.Transactions.Quantity)) * (x.Transactions.Transactions.SMTurnoverPercentage / 100)),
                       })
                       .ToListAsync();

            foreach (var item in _result)
            {
                item.OtherExpense = LedgerAmount(item.BranchCode, item.OtherExpenseCode) + LedgerAmount(item.BranchCode, item.CreditCardCode);
                item.EntertainmentExpense = LedgerAmount(item.BranchCode, item.ExpenseCode);
                item.OtherProfit = -LedgerAmount(item.BranchCode, item.OtherProfitCode);
                item.Margin = item.Amount - item.Cost;

                item.SM_StandardTurnover = item.Cost * (salesFilter.Value ?? 0) / 100;
            }

            return _result
                .OrderBy(x => x.BranchCode)
                .ThenBy(x => x.EmpCode)
                .ToList();
        }

        public async Task<dynamic> GetEmployeeWiseFixCommissionSummary(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType)
                       .WhereRate(salesFilter.ZoneCode); //Zone Code is used to determine Fix Rate Type

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Transactions.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .GroupBy(x => new { empCode = x.Employees.Code, empName = x.Employees.Name, branchCode = x.Employees.BranchCode, branchName = x.Employees.Branch.Name })
                       .Select(x => new EmployeeCommissionVM
                       {
                           EmpCode = x.Key.empCode,
                           EmpName = x.Key.empName,

                           BranchCode = x.Key.branchCode.Trim(),
                           BranchName = x.Key.branchName.Trim(),

                           Quantity = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity),
                           Cost = x.Sum(x =>
                            (
                                (salesFilter.ZoneCode.Contains(RateType.FIX)) ? x.Transactions.Transactions.FixRate :
                                (salesFilter.ZoneCode.Contains(RateType.HALAF)) ? x.Transactions.Transactions.HalafRate :
                                (salesFilter.ZoneCode.Contains(RateType.LOCK)) ? x.Transactions.Transactions.LockRate :
                                (salesFilter.ZoneCode.Contains(RateType.SM)) ? x.Transactions.Transactions.SalemanRate :
                                0
                            )
                            *
                            (
                                x.Transactions.Transactions.Type == Common.TransactionType.INV ?
                                x.Transactions.Transactions.Quantity :
                                -x.Transactions.Transactions.Quantity
                            )),
                           Amount = x.Sum(x => x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount),
                       })
                       .ToListAsync();

            foreach (var item in _result)
            {
                item.Margin = item.Amount - item.Cost;
                item.TotalCommission = (item.Margin * (salesFilter.Value / 100));
            }

            return await _result
                .OrderBy(x => x.EmpCode)
                .ToDynamicListAsync();
        }

        public async Task<dynamic> GetItemWiseFixCommission(ItemFilterVM salesFilter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredData = salesFilter.ZoneCode.Split(",");

            var _query = _dbContext.Transactions
                       .Where(x =>
                       (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date >= salesFilter.From.Date &&
                       x.TransactionDate.AddHours(_utcTimeOffset).Date <= salesFilter.To.Date &&
                       x.Company.Status != (int)Common.Status.NotActive)
                       .WhereSaleType(salesFilter.SaleType)
                       .WhereRate(salesFilter.ZoneCode); //Zone Code is used to determine Fix Rate Type

            var _result = await _query
                       .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                       .Join(_dbContext.Employees, Transactions => new { ec = Transactions.Transactions.EmployeeCode, cc = Transactions.Transactions.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (Transactions, Employees) => new { Transactions, Employees })
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.Transactions.Transactions.CompanyCode))
                       .WhereIf(salesFilter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.EmployeeCode.Contains(x.Transactions.Transactions.EmployeeCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Transactions.Items.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Transactions.Items.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Transactions.Items.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Transactions.Items.TypeCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Transactions.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Transactions.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .Select(x => new
                       {
                           Date = x.Transactions.Transactions.TransactionDate.AddHours(_utcTimeOffset),
                           Type = x.Transactions.Transactions.Type,
                           TransactionNumber = x.Transactions.Transactions.TransactionNumber,
                           Description = x.Transactions.Transactions.Description,
                           FixRate = (salesFilter.ZoneCode.Contains(RateType.FIX)) ?
                                        x.Transactions.Transactions.FixRate : ((salesFilter.ZoneCode.Contains(RateType.HALAF)) ?
                                                                                                                        x.Transactions.Transactions.HalafRate :
                                                                                                                          ((salesFilter.ZoneCode.Contains(RateType.LOCK)) ?
                                                                                                                                                                     x.Transactions.Transactions.LockRate :
                                                                                                                                                                                                            ((salesFilter.ZoneCode.Contains(RateType.SM)) ? x.Transactions.Transactions.SalemanRate : 0))),
                           SaleRate = (x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : x.Transactions.Transactions.CreditAmount) / x.Transactions.Transactions.Quantity,
                           Amount = x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : -x.Transactions.Transactions.CreditAmount,
                           Quantity = x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.Quantity : -x.Transactions.Transactions.Quantity,
                           Difference = ((x.Transactions.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Transactions.DebitAmount : x.Transactions.Transactions.CreditAmount) - (((salesFilter.ZoneCode == RateType.FIX) ? x.Transactions.Transactions.FixRate : x.Transactions.Transactions.SalemanRate) * x.Transactions.Transactions.Quantity)) * (x.Transactions.Transactions.Type == Common.TransactionType.INV ? 1 : -1),
                           EmpCode = x.Transactions.Transactions.EmployeeCode,
                       })
                       .ToListAsync();

            return await _result
                .OrderBy(x => x.Date)
                .ToDynamicListAsync();
        }

        #endregion

        #region HEAD OFFICE INCENTIVE REPORTS
        public async Task<dynamic> GetIncentiveOfCompany_CategoryWise(IncentiveQueryParameters queryParameters)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = queryParameters.From.Date.AddHours(-_utcTimeOffset);
            var toDate = queryParameters.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _purchaseQuery = _dbContext.Transactions
                       .WhereIf(queryParameters.PurchaseDate == ApplicableDateField.INVOICE_DATE, x =>
                       x.Header.InvDate.Value >= fromDate &&
                       x.Header.InvDate.Value < toDate)
                       .WhereIf(queryParameters.PurchaseDate == ApplicableDateField.TRANSACTION_DATE, x =>
                       x.TransactionDate >= fromDate &&
                       x.TransactionDate < toDate)
                       .Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN)
                       .Where(x => x.Header.ReferenceCode.StartsWith(Constants.REGISTERED_SUPPLIERS_ACCOUNT_RANGE) ||
                                   x.Header.ReferenceCode.StartsWith(Constants.ASSOCIATES_SUPPLIERS_ACCOUNT_RANGE));

            var _Incentive_Other = await _purchaseQuery
                      .Where(x => x.Item.CompanyCode == queryParameters.CompanyCode)
                      .GroupBy(x => new
                      {
                          CategoryCode = x.Item.CategoryCode,
                          CategoryName = x.Item.Category.Description,
                      })
                      .Select(x => new IncentiveReport
                      {
                          CategoryCode = x.Key.CategoryCode,
                          CategoryName = x.Key.CategoryName,

                          PurchaseQuantity = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : -x.Quantity),
                          PurchaseAmount = x.Sum(x => x.Type == TransactionType.BIL ? (x.Quantity * x.PurchaseRate) : (-x.Quantity * x.PurchaseRate)),

                          EarlyPaymentDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.EarlyPaymentDiscount) : -(x.Quantity * x.EarlyPaymentDiscount)),
                          RebateDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.RebateDiscount) : -(x.Quantity * x.RebateDiscount)),
                          SpecialDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.SpecialDiscount) : -(x.Quantity * x.SpecialDiscount)),
                          SlabDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.SlabDiscount) : -(x.Quantity * x.SlabDiscount)),
                          SellInIncentive = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.SellInIncentive) : -(x.Quantity * x.SellInIncentive)),
                          QuarterDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.QuarterDiscount) : -(x.Quantity * x.QuarterDiscount)),
                          TourDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.TourDiscount) : -(x.Quantity * x.TourDiscount)),
                          Other1 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other1) : -(x.Quantity * x.Other1)),
                          Other2 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other2) : -(x.Quantity * x.Other2)),
                          Other3 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other3) : -(x.Quantity * x.Other3)),
                          Other4 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other4) : -(x.Quantity * x.Other4)),
                          Other5 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other5) : -(x.Quantity * x.Other5)),
                          AnnualIncentive = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.AnnualIncentive) : -(x.Quantity * x.AnnualIncentive)),
                      })
                      .ToListAsync();

            var _salesQuery = _dbContext.Transactions
                   .Where(x =>
                   x.TransactionDate >= fromDate &&
                   x.TransactionDate < toDate &&
                   (x.Type == TransactionType.INV || x.Type == TransactionType.SRN));


            var _Incentive_SellOut = await _salesQuery
                       .Where(x => x.Item.CompanyCode == queryParameters.CompanyCode)
                       .GroupBy(x => new
                       {
                           CategoryCode = x.Item.CategoryCode,
                           CategoryName = x.Item.Category.Description,
                       })
                       .Select(x => new IncentiveReport
                       {
                           CategoryCode = x.Key.CategoryCode,
                           CategoryName = x.Key.CategoryName,
                           SaleQuantity = x.Sum(x => x.Type == TransactionType.INV ? x.Quantity : -x.Quantity),
                           SaleAmount = x.Sum(x => x.Type == TransactionType.INV ? (x.Quantity * x.SaleRate) : (-x.Quantity * x.SaleRate)) ?? 0,
                           SellOutIncentive = x.Sum(x => (x.Type == TransactionType.INV) ? (x.Quantity * x.SellOutIncentive) : -(x.Quantity * x.SellOutIncentive)),
                           SalesmanCommission = x.Sum(x => (x.Type == TransactionType.INV) ? (x.Quantity * x.SalesmanCommission) : -(x.Quantity * x.SalesmanCommission)),
                       })
                       .ToDictionaryAsync(x => x.CategoryCode);

            foreach (var category in _Incentive_SellOut.Values)
            {
                var _temp = _Incentive_Other.Where(x => x.CategoryCode == category.CategoryCode).FirstOrDefault();

                if (_temp != null)
                {
                    _temp.CategoryName = category.CategoryName;
                    _temp.SellOutIncentive = category.SellOutIncentive;
                    _temp.SalesmanCommission = category.SalesmanCommission;
                    _temp.SaleQuantity = category.SaleQuantity;
                }
                else
                {
                    _Incentive_Other.Add(category);
                }
            }

            return _Incentive_Other
                .OrderBy(x => x.CategoryCode);
        }
        public async Task<dynamic> GetIncentiveOfCompany_ItemWise(IncentiveQueryParameters queryParameters)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = queryParameters.From.Date.AddHours(-_utcTimeOffset);
            var toDate = queryParameters.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _purchaseQuery = _dbContext.Transactions
                       .WhereIf(queryParameters.PurchaseDate == ApplicableDateField.INVOICE_DATE, x =>
                       x.Header.InvDate.Value >= fromDate &&
                       x.Header.InvDate.Value < toDate)
                       .WhereIf(queryParameters.PurchaseDate == ApplicableDateField.TRANSACTION_DATE, x =>
                       x.TransactionDate >= fromDate &&
                       x.TransactionDate < toDate)
                       .Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN)
                       .Where(x => x.Header.ReferenceCode.StartsWith(Constants.REGISTERED_SUPPLIERS_ACCOUNT_RANGE) ||
                                   x.Header.ReferenceCode.StartsWith(Constants.ASSOCIATES_SUPPLIERS_ACCOUNT_RANGE));

            var _Incentive_Other = await _purchaseQuery
                      .Where(x => x.Item.CompanyCode == queryParameters.CompanyCode)
                      .GroupBy(x => new
                      {
                          ItemCode = x.ItemCode,
                          ItemName = x.Item.ItemDescription,
                          CategoryCode = x.Item.CategoryCode,
                          CategoryName = x.Item.Category.Description,
                      })
                      .Select(x => new IncentiveReport
                      {
                          ItemCode = x.Key.ItemCode,
                          ItemName = x.Key.ItemName,
                          CategoryCode = x.Key.CategoryCode,
                          CategoryName = x.Key.CategoryName,
                          PurchaseQuantity = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : -x.Quantity),
                          EarlyPaymentDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.EarlyPaymentDiscount) : -(x.Quantity * x.EarlyPaymentDiscount)),
                          RebateDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.RebateDiscount) : -(x.Quantity * x.RebateDiscount)),
                          SpecialDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.SpecialDiscount) : -(x.Quantity * x.SpecialDiscount)),
                          SlabDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.SlabDiscount) : -(x.Quantity * x.SlabDiscount)),
                          SellInIncentive = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.SellInIncentive) : -(x.Quantity * x.SellInIncentive)),
                          QuarterDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.QuarterDiscount) : -(x.Quantity * x.QuarterDiscount)),
                          TourDiscount = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.TourDiscount) : -(x.Quantity * x.TourDiscount)),
                          Other1 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other1) : -(x.Quantity * x.Other1)),
                          Other2 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other2) : -(x.Quantity * x.Other2)),
                          Other3 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other3) : -(x.Quantity * x.Other3)),
                          Other4 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other4) : -(x.Quantity * x.Other4)),
                          Other5 = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.Other5) : -(x.Quantity * x.Other5)),
                          AnnualIncentive = x.Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.AnnualIncentive) : -(x.Quantity * x.AnnualIncentive)),
                      })
                      .ToListAsync();

            var _salesQuery = _dbContext.Transactions
                   .Where(x =>
                   x.TransactionDate >= fromDate &&
                   x.TransactionDate < toDate &&
                   (x.Type == TransactionType.INV || x.Type == TransactionType.SRN));


            var _Incentive_SellOut = await _salesQuery
                       .Where(x => x.Item.CompanyCode == queryParameters.CompanyCode)
                       .GroupBy(x => new
                       {
                           ItemCode = x.ItemCode,
                           ItemName = x.Item.ItemDescription,
                           CategoryCode = x.Item.CategoryCode,
                           CategoryName = x.Item.Category.Description,
                       })
                       .Select(x => new IncentiveReport
                       {
                           ItemCode = x.Key.ItemCode,
                           ItemName = x.Key.ItemName,
                           CategoryCode = x.Key.CategoryCode,
                           CategoryName = x.Key.CategoryName,
                           SaleQuantity = x.Sum(x => x.Type == TransactionType.INV ? x.Quantity : -x.Quantity),
                           SellOutIncentive = x.Sum(x => (x.Type == TransactionType.INV) ? (x.Quantity * x.SellOutIncentive) : -(x.Quantity * x.SellOutIncentive)),
                           SalesmanCommission = x.Sum(x => (x.Type == TransactionType.INV) ? (x.Quantity * x.SalesmanCommission) : -(x.Quantity * x.SalesmanCommission)),
                       })
                       .ToDictionaryAsync(x => x.ItemCode);

            foreach (var item in _Incentive_SellOut.Values)
            {
                var _temp = _Incentive_Other.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault();

                if (_temp != null)
                {
                    _temp.ItemName = item.ItemName;
                    _temp.CategoryName = item.CategoryName;
                    _temp.SellOutIncentive = item.SellOutIncentive;
                    _temp.SalesmanCommission = item.SalesmanCommission;
                    _temp.SaleQuantity = item.SaleQuantity;
                }
                else
                {
                    _Incentive_Other.Add(item);
                }
            }

            return _Incentive_Other
                .OrderBy(x => x.ItemCode);
        }

        public async Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_PurchaseWise(IncentiveQueryParameters queryParameters)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = queryParameters.From.Date.AddHours(-_utcTimeOffset);
            var toDate = queryParameters.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _purchaseQuery = _dbContext.Transactions
                       .WhereIf(queryParameters.PurchaseDate == ApplicableDateField.INVOICE_DATE, x =>
                       x.Header.InvDate.Value >= fromDate &&
                       x.Header.InvDate.Value < toDate)
                       .WhereIf(queryParameters.PurchaseDate == ApplicableDateField.TRANSACTION_DATE, x =>
                       x.TransactionDate >= fromDate &&
                       x.TransactionDate < toDate)
                       .Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN)
                       .Where(x => x.Header.ReferenceCode.StartsWith(Constants.REGISTERED_SUPPLIERS_ACCOUNT_RANGE) ||
                                   x.Header.ReferenceCode.StartsWith(Constants.ASSOCIATES_SUPPLIERS_ACCOUNT_RANGE));

            var _Incentive_Other = await _purchaseQuery
                      .Where(x => x.Item.CompanyCode == queryParameters.CompanyCode)
                      .Select(x => new IncentiveOfCompanyDetailVM
                      {
                          Id = x.Id,

                          TransactionNumber = x.TransactionNumber,
                          TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset).Date,
                          Type = x.Type,

                          AccountCode = x.ReferenceCode,
                          RefOrDO = x.Header.ReferenceDescription,

                          InvoiceNumber = x.Header.GSTInv,
                          InvoiceDate = x.Header.InvDate,

                          CompanyCode = x.Item.CompanyCode,
                          CompanyName = x.Item.Company.Description,

                          CategoryCode = x.Item.CategoryCode,
                          CategoryName = x.Item.Category.Description,
                          CategoryIncentiveAbbreviation = x.Item.Category.IncentiveAbbreviation,

                          ItemCode = x.ItemCode,
                          ItemDescription = x.Item.ItemDescription,

                          Quantity = x.Quantity,

                          RetailRatePerUnit = x.RetailRate,
                          PurchaseRatePerUnit = x.PurchaseRate,
                          SalesTaxAmount = x.TaxAmount,
                          DiscountAmount = x.DiscountAmount,
                          IncomeTaxAmount = x.IncomeTax,

                          EarlyPaymentDiscount = x.EarlyPaymentDiscount,
                          RebateDiscount = x.RebateDiscount,
                          SpecialDiscount = x.SpecialDiscount,
                          SlabDiscount = x.SlabDiscount,
                          SellInIncentive = x.SellInIncentive,
                          QuarterDiscount = x.QuarterDiscount,
                          TourDiscount = x.TourDiscount,
                          Other1 = x.Other1,
                          Other2 = x.Other2,
                          Other3 = x.Other3,
                          Other4 = x.Other4,
                          Other5 = x.Other5,
                          AnnualIncentive = x.AnnualIncentive,
                      })
                      .OrderBy(x => x.Type)
                      .ThenBy(x => x.TransactionNumber)
                      .ToListAsync();

            return _Incentive_Other;
        }
        public async Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_SaleWise(IncentiveQueryParameters queryParameters)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = queryParameters.From.Date.AddHours(-_utcTimeOffset);
            var toDate = queryParameters.To.Date.AddDays(1).AddHours(-_utcTimeOffset);


            var _salesQuery = _dbContext.Transactions
                   .Where(x =>
                   x.TransactionDate >= fromDate &&
                   x.TransactionDate < toDate &&
                   (x.Type == TransactionType.INV || x.Type == TransactionType.SRN));

            var _Incentive_Other = await _salesQuery
                      .Where(x => x.Item.CompanyCode == queryParameters.CompanyCode)
                      .Select(x => new IncentiveOfCompanyDetailVM
                      {
                          Id = x.Id,

                          Type = x.Type,
                          TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset).Date,
                          TransactionNumber = x.TransactionNumber,
                          RefOrDO = x.Company.Name.Trim(),
                          InvoiceNumber = x.Header.UniqueCode,

                          CompanyCode = x.Item.CompanyCode,
                          CompanyName = x.Item.Company.Description,

                          CategoryCode = x.Item.CategoryCode,
                          CategoryName = x.Item.Category.Description,
                          CategoryIncentiveAbbreviation = x.Item.Category.IncentiveAbbreviation,

                          ItemCode = x.ItemCode,
                          ItemDescription = x.Item.ItemDescription,

                          Quantity = x.Quantity,

                          RetailRatePerUnit = x.RetailRate,
                          SaleRatePerUnit = x.SaleRate,
                          SalesTaxAmount = x.TaxAmount,
                          DiscountAmount = x.DiscountAmount,
                          IncomeTaxAmount = 0,

                          SellOutIncentive = x.SellOutIncentive,
                          SalesmanCommission = x.SalesmanCommission ?? 0,
                      })
                      .OrderBy(x => x.Type)
                      .ThenBy(x => x.TransactionNumber)
                      .ToListAsync();

            return _Incentive_Other;
        }
        #endregion

        public async Task<List<SaleVM>> TopCompanies(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                        .Where(x =>
                        (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date);

            if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(SaleType));

            else if (SaleType == Common.SaleCode.Credit)
                _query = _query
                        .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));
            var _finalQuery = _query
                    .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                    .GroupBy(v => new { v.i.CompanyCode, comName = v.i.Company.Description })
                    .Select(g => new SaleVM
                    {
                        Total = (long)(SortType == Common.SortType.Amount
                                ? g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.DebitAmount : -x.o.CreditAmount)
                                : g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Quantity : -x.o.Quantity)),
                        Name = g.Key.comName.Trim(),
                    });

            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Total)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Total);

            return await _finalQuery.ToListAsync();
        }

        public async Task<List<SaleVM>> CategoriesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string RateType, string CompanyCode, string CustomerCode, string? Search, string? CategoryCode, string? CapacityCode, string? SeriesCode)
        { 
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                          .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                          .WhereIf(CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => CompanyCode.Contains(x.Item.CompanyCode))
                          .WhereIf(CategoryCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CategoryCode), x => CategoryCode.Contains(x.Item.CategoryCode))
                          .WhereIf(CapacityCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CapacityCode), x => CapacityCode.Contains(x.Item.CapacityCode))
                          .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                          .Where(x =>
                                x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                                x.Company.Status == (int)Common.Status.Active)
                          .WhereSaleType(SaleType);

            //There will be two scenarios
            //1- Primary Sale (In Branch Code "PS" will be received)
            //2- Secondary Sale (For all branches All otherwise branch code)

            if (BranchCode.ToUpper() == Common.Constants.PRIMARY_SALE)
            {
                _query = _query
                           .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE &&
                                  (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC ||
                                   x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN))
                           .WhereIf(CustomerCode != null && CustomerCode != Constants.ALLDATA, x => CustomerCode.Contains(x.ReferenceCode));

                //Calculating Final Results
                var _finalQuery = _query
                        .GroupBy(v => new { v.Item.CategoryCode, comName = v.Item.Category.Description })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                     -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.comName.Trim(),
                            Code = g.Key.CategoryCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();
            }
            else
            {
                _query = _query
                          .Where(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN);

                //If Branch is not selected
                if (BranchCode.ToUpper() != Common.Constants.ALLDATA)
                    _query = _query
                            .Where(x => BranchCode.Contains(x.CompanyCode));

                //Calculating Final Results
                var _finalQuery = _query
                        .GroupBy(v => new { v.Item.CategoryCode, comName = v.Item.Category.Description })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => x.Type == Common.TransactionType.INV ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => x.Type == Common.TransactionType.INV ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => x.Type == Common.TransactionType.INV ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => x.Type == Common.TransactionType.INV ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.comName.Trim(),
                            Code = g.Key.CategoryCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();
            }
        }

        public async Task<List<SaleVM>> CompaniesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                        .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .WhereIf(CapacityCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CapacityCode), x => CapacityCode.Contains(x.Item.CapacityCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Common.Status.Active)
                        .WhereSaleType(SaleType);

            //There will be two scenarios
            //1- Primary Sale (In Branch Code "PS" will be received)
            //2- Secondary Sale (For all branches All otherwise branch code)

            if (BranchCode.ToUpper() == Common.Constants.PRIMARY_SALE)
            {
                _query = _query
                           .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE &&
                                  (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC ||
                                  x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN))
                           .WhereIf(CustomerCode != null && CustomerCode != Constants.ALLDATA, x => CustomerCode.Contains(x.ReferenceCode));

                //Calculating Final Results
                var _finalQuery = _query
                        .GroupBy(v => new { v.Item.CompanyCode, comName = v.Item.Company.Description })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.comName.Trim(),
                            Code = g.Key.CompanyCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();
            }
            else
            {
                _query = _query
                          .Where(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN);

                //If Branch is not selected
                if (BranchCode.ToUpper() != Common.Constants.ALLDATA)
                    _query = _query
                            .Where(x => BranchCode.Contains(x.CompanyCode));

                //Calculating Final Results
                var _finalQuery = _query
                        .GroupBy(v => new { v.Item.CompanyCode, comName = v.Item.Company.Description })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.comName.Trim(),
                            Code = g.Key.CompanyCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();


            }

        }
        public async Task<List<SaleVM>> BranchesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                        .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .WhereIf(CapacityCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CapacityCode), x => CapacityCode.Contains(x.Item.CapacityCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate /*&&
                               x.Company.Status == (int)Common.Status.Active*/)
                        .WhereSaleType(SaleType);

            //There will be two scenarios
            //1- Primary Sale (In Branch Code "PS" will be received)
            //2- Secondary Sale (For all branches All otherwise branch code)

            if (BranchCode.ToUpper() == Common.Constants.PRIMARY_SALE)
            {
                _query = _query
                        .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE &&
                               (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC ||
                               x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN))
                        .WhereIf(CustomerCode != null && CustomerCode != Constants.ALLDATA, x => CustomerCode.Contains(x.ReferenceCode));

                //Calculating Final Results
                var _finalQuery = _query
                        .GroupBy(v => new { branchCode = v.CompanyCode, branchName = v.Company.Name, /*bmTurnoverPart2 = v.Company.BMTurnoverPercentage_Part2*/ })
                        .Select(g => new SaleVM
                        {

                            Total = (long)g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.Quantity : -x.Quantity),

                            //Cost Amount
                            Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                          -
                                      g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity),

                            //Margin2 = g.Key.bmTurnoverPart2,

                            //Count4 = g.Sum(x =>
                            // // Total Quantity Multiply By Its SalemanRate
                            // ((x.SalemanRate) * (x.Type == Common.TransactionType.INV ?
                            //                                            x.Quantity :
                            //                                            -x.Quantity)) * ((x.BMTurnoverPercentage_Part1 * x.BMTurnoverPercentage_Part2) / 100)),

                            Name = g.Key.branchName.Trim(),
                            Code = g.Key.branchCode.Trim(),
                        });

                return await _finalQuery.ToListAsync();
            }
            else
            {
                _query = _query
                          .Where(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN);

                //If Branch is not selected
                if (BranchCode.ToUpper() != Common.Constants.ALLDATA)
                    _query = _query
                            .Where(x => BranchCode.Contains(x.CompanyCode));

                //Calculating Final Results
                var _finalQuery = _query
                        .GroupBy(v => new { branchCode = v.CompanyCode, branchName = v.Company.Name })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.branchName.Trim(),
                            Code = g.Key.branchCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();


            }

        }

        public async Task<List<SaleVM>> ItemSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? CapacityCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                      .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                      .WhereIf(CapacityCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(CapacityCode), x => CapacityCode.Contains(x.Item.CapacityCode))
                      .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                      .Where(x =>
                              x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                              x.Company.Status == (int)Common.Status.Active)
                      .WhereSaleType(SaleType);

            //There will be two scenarios
            //1- Primary Sale (In Branch Code "PS" will be received)
            //2- Secondary Sale (For all branches All otherwise branch code)

            if (BranchCode.ToUpper() == Common.Constants.PRIMARY_SALE)
            {
                _query = _query
                           .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC || x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN));

                //Calculating Final Results
                var _finalQuery = _query
                        //.Where(x => x.Item.CategoryCode == CategoryCode && x.Item.CompanyCode == CompanyCode)
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => x.Item.CategoryCode == CategoryCode)
                        .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                        .GroupBy(v => new { v.Item.ItemCode, comName = v.Item.ItemDescription })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.comName.Trim(),
                            Code = g.Key.ItemCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();
            }
            else
            {
                _query = _query
                          .Where(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN);

                //If Branch is not selected
                if (BranchCode.ToUpper() != Common.Constants.ALLDATA)
                    _query = _query
                            .Where(x => BranchCode.Contains(x.CompanyCode));

                //Calculating Final Results
                var _finalQuery = _query
                        //.Where(x => x.Item.CategoryCode == CategoryCode && x.Item.CompanyCode == CompanyCode)
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => x.Item.CategoryCode == CategoryCode)
                        .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                        .GroupBy(v => new { v.Item.ItemCode, comName = v.Item.ItemDescription })
                        .Select(g => new SaleVM
                        {
                            Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                            Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                            // In SaleAmount Already Quantity is Multiplied
                            // Margin Calculation (SaleAmount - ({SelectMargin}Rate*Quantity))
                            Count3 = g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         RateType == Common.RatesCode.SMRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity)
                                         : RateType == Common.RatesCode.PurchaseRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.PurchaseRate * x.Quantity : -x.PurchaseRate * x.Quantity)
                                         : RateType == Common.RatesCode.CalculatedActualRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : RateType == Common.RatesCode.NetCostRate ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? (x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity : -(x.CalculatedActualRate - x.HeadOfficeOverhead) * x.Quantity)
                                         : g.Sum(x => (x.Type == Common.TransactionType.INV) ? x.ActualRate * x.Quantity : -x.ActualRate * x.Quantity)
                                     ),

                            Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                     (
                                         (RateType == Common.RatesCode.ActualRate || RateType == Common.RatesCode.CalculatedActualRate) ?
                                             g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity)
                                         : 0
                                     ),

                            Name = g.Key.comName.Trim(),
                            Code = g.Key.ItemCode.Trim(),
                        });


                if (Count > 0)
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count)
                                    .Take(Count);
                else
                    _finalQuery = _finalQuery
                                    .OrderByDescending(x => x.Count);

                return await _finalQuery.ToListAsync();


            }
        }

        public async Task<List<SaleVM>> BranchWiseSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string RateType, string CompanyCode, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                        .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Status.Active)
                        .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    .GroupBy(v => new { branchCode = v.CompanyCode, branchName = v.Company.Name })
                    .Select(g => new SaleVM
                    {
                        Total = g.Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),
                        Count = g.Where(x => x.FixRate != 0 || x.LockRate != 0).Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count2 excludes cases where FixRate == LockRate
                        Count2 = g
                        .Where(x => (x.FixRate != 0 && x.SaleRate >= x.FixRate && x.FixRate != x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count3 includes LockRate cases, also when FixRate == LockRate
                        Count3 = g
                        .Where(x => (x.LockRate != 0 && x.SaleRate >= x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        Name = g.Key.branchName.Trim(),
                        Code = g.Key.branchCode.Trim(),
                    });


            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<SaleVM>> CategoriesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string RateType, string CompanyCode, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                          .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                          .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => CompanyCode.Contains(x.Item.CompanyCode))
                          .WhereIf(CategoryCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CategoryCode), x => CategoryCode.Contains(x.Item.CategoryCode))
                          .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                          .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                                x.Company.Status == (int)Status.Active)
                          .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Total Lock/Final Items
            var _finalQuery = _query
                    .GroupBy(v => new { v.Item.CategoryCode, comName = v.Item.Category.Description })
                    .Select(g => new SaleVM
                    {
                        Total = g.Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),
                        Count = g.Where(x => x.FixRate != 0 || x.LockRate != 0).Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count2 excludes cases where FixRate == LockRate
                        Count2 = g
                        .Where(x => (x.FixRate != 0 && x.SaleRate >= x.FixRate && x.FixRate != x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count3 includes LockRate cases, also when FixRate == LockRate
                        Count3 = g
                        .Where(x => (x.LockRate != 0 && x.SaleRate >= x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        Name = g.Key.comName.Trim(),
                        Code = g.Key.CategoryCode.Trim(),
                    });


            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<SaleVM>> CompaniesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                        .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Status.Active)
                        .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    .GroupBy(v => new { v.Item.CompanyCode, comName = v.Item.Company.Description })
                    .Select(g => new SaleVM
                    {
                        Total = g.Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),
                        Count = g.Where(x => x.FixRate != 0 || x.LockRate != 0).Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count2 excludes cases where FixRate == LockRate
                        Count2 = g
                        .Where(x => (x.FixRate != 0 && x.SaleRate >= x.FixRate && x.FixRate != x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count3 includes LockRate cases, also when FixRate == LockRate
                        Count3 = g
                        .Where(x => (x.LockRate != 0 && x.SaleRate >= x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        Name = g.Key.comName.Trim(),
                        Code = g.Key.CompanyCode.Trim(),
                    });


            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<SaleVM>> ItemSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                      .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                      .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                      .Where(x =>
                              x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                              x.Company.Status == (int)Status.Active)
                      .WhereSaleType(SaleType);


            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    //.Where(x => x.Item.CategoryCode == CategoryCode && x.Item.CompanyCode == CompanyCode)
                    .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => x.Item.CategoryCode == CategoryCode)
                    .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                    .GroupBy(v => new { v.Item.ItemCode, comName = v.Item.ItemDescription })
                    .Select(g => new SaleVM
                    {
                        Total = g.Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),
                        Count = g.Where(x => x.FixRate != 0 || x.LockRate != 0).Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count2 excludes cases where FixRate == LockRate
                        Count2 = g
                        .Where(x => (x.FixRate != 0 && x.SaleRate >= x.FixRate && x.FixRate != x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        // Count3 includes LockRate cases, also when FixRate == LockRate
                        Count3 = g
                        .Where(x => (x.LockRate != 0 && x.SaleRate >= x.LockRate))
                        .Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),

                        Name = g.Key.comName.Trim(),
                        Code = g.Key.ItemCode.Trim(),
                    });

            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Count);

            return await _finalQuery.ToListAsync();
        }


        public async Task<List<SaleVM>> BranchWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Status.Active)
                        .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    .GroupBy(v => new { branchCode = v.CompanyCode, branchName = v.Company.Name, bmTurnoverPart2 = v.Company.BMTurnoverPercentage_Part2 })
                    .Select(g => new SaleVM
                    {
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                        Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                        //Cost Amount
                        Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity),

                        Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                  g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity),

                        Margin2 = g.Key.bmTurnoverPart2,

                        Count4 = g.Sum(x =>
                         // Total Quantity Multiply By Its SalemanRate
                         ((x.SalemanRate) * (x.Type == Common.TransactionType.INV ?
                                                                    x.Quantity :
                                                                    -x.Quantity)) * ((x.BMTurnoverPercentage_Part1 * x.BMTurnoverPercentage_Part2) / 100)),

                        Name = g.Key.branchName.Trim(),
                        Code = g.Key.branchCode.Trim(),
                    });

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<SaleVM>> CategoryWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Status.Active)
                        .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    .GroupBy(v => new { Code = v.Item.CategoryCode, Name = v.Item.Category.Description })
                    .Select(g => new SaleVM
                    {
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                        Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                        //Cost Amount
                        Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity),

                        Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                  g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity),

                        Count4 = g.Sum(x =>
                         // Total Quantity Multiply By Its SalemanRate
                         ((x.SalemanRate) * (x.Type == Common.TransactionType.INV ?
                                                                    x.Quantity :
                                                                    -x.Quantity)) * ((x.BMTurnoverPercentage_Part1 * x.BMTurnoverPercentage_Part2) / 100)),

                        Name = g.Key.Name.Trim(),
                        Code = g.Key.Code.Trim(),
                    });

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<SaleVM>> CompanyWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Status.Active)
                        .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    .GroupBy(v => new { Code = v.Item.CompanyCode, Name = v.Item.Company.Description })
                    .Select(g => new SaleVM
                    {
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount),
                        Count = g.Sum(x => x.Type == Common.TransactionType.INV ? x.Quantity : -x.Quantity),

                        //Cost Amount
                        Count3 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.SalemanRate * x.Quantity : -x.SalemanRate * x.Quantity),

                        Margin1 = g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.DebitAmount : -x.CreditAmount)
                                      -
                                  g.Sum(x => (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.CalculatedActualRate * x.Quantity : -x.CalculatedActualRate * x.Quantity),

                        Count4 = g.Sum(x =>
                         // Total Quantity Multiply By Its SalemanRate
                         ((x.SalemanRate) * (x.Type == Common.TransactionType.INV ?
                                                                    x.Quantity :
                                                                    -x.Quantity)) * ((x.BMTurnoverPercentage_Part1 * x.BMTurnoverPercentage_Part2) / 100)),

                        Name = g.Key.Name.Trim(),
                        Code = g.Key.Code.Trim(),
                    });

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<dynamic>> SaleWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Transactions
                        .WhereIf(Search.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(Search), x => x.Item.ItemCode.ToUpper().Contains(Search.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(Search.ToUpper()))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                        .WhereIf(CompanyCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(CompanyCode), x => CompanyCode.Contains(x.Item.CompanyCode))
                        .Where(x =>
                               x.TransactionDate >= fromDate && x.TransactionDate < toDate &&
                               x.Company.Status == (int)Status.Active)
                        .WhereSaleType(SaleType);

            _query = _query
                      .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN);

            //If Branch is not selected
            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                        .Where(x => BranchCode.Contains(x.CompanyCode));

            //Calculating Final Results
            var _finalQuery = _query
                    .Select(g => new
                    {
                        TransactionDate = g.TransactionDate.AddHours(_utcTimeOffset),
                        Type = g.Type,
                        TransactionNumber = g.TransactionNumber,
                        Description = g.Description,
                        Quantity = g.Type == Common.TransactionType.INV ? g.Quantity : -g.Quantity,
                        //Cost Amount
                        CostAmount = g.Type == Common.TransactionType.INV ? g.SalemanRate * g.Quantity : -g.SalemanRate * g.Quantity,
                        SaleAmount = g.Type == Common.TransactionType.INV ? g.DebitAmount : -g.CreditAmount,

                        Margin = ((g.Type == Common.TransactionType.INV) ? g.DebitAmount : -g.CreditAmount)
                                      -
                                 ((g.Type == Common.TransactionType.INV) ? g.CalculatedActualRate * g.Quantity : -g.CalculatedActualRate * g.Quantity),

                        BMTurnoverPercentage_Part1 = g.BMTurnoverPercentage_Part1,
                        BMTurnoverPercentage_Part2 = g.BMTurnoverPercentage_Part2,
                        BMTurnoverPercentage = (g.BMTurnoverPercentage_Part1 * g.BMTurnoverPercentage_Part2),
                        BMTurnoverAmount =
                         // Total Quantity Multiply By Its SalemanRate
                         ((g.SalemanRate) * (g.Type == Common.TransactionType.INV ?
                                                                    g.Quantity :
                                                                    -g.Quantity)) * ((g.BMTurnoverPercentage_Part1 * g.BMTurnoverPercentage_Part2) / 100)

                    });

            return await _finalQuery.ToDynamicListAsync();
        }


        public async Task<List<SaleVM>> TopCategory(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                        .Where(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date);

            if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(SaleType));

            else if (SaleType == Common.SaleCode.Credit)
                _query = _query
                        .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));
            var _finalQuery = _query
                    .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                    .GroupBy(v => new { v.i.CategoryCode, comName = v.i.Category.Description })
                    .Select(g => new SaleVM
                    {
                        Total = (long)(SortType == Common.SortType.Amount
                                ? g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.DebitAmount : -x.o.CreditAmount)
                                : g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Quantity : -x.o.Quantity)),
                        Name = g.Key.comName.Trim(),
                    });

            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Total)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Total);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<SaleVM>> TopEmployeeByCount(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                         .Where(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.Company.Status != (int)Common.Status.NotActive);

            if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(SaleType));
            else if (SaleType == Common.SaleCode.Credit)
                _query = _query
                        .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            var _finalQuery = _query
                    .Join(_dbContext.Employees.Where(x => x.Branch.Status != (int)Common.Status.NotActive), o => new { ec = o.EmployeeCode, cc = o.CompanyCode }, i => new { ec = i.Code, cc = i.BranchCode }, (o, i) => new { i, o })
                    .GroupBy(v => new { v.o.EmployeeCode, v.o.CompanyCode, empName = v.i.Name, comName = v.o.Company.Abbreviation })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.empName.Trim(),
                        Total = (long)(SortType == Common.SortType.Amount
                                ? g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.DebitAmount : -x.o.CreditAmount)
                                : g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Quantity : -x.o.Quantity)),
                        Name = g.Key.comName.Trim(),
                        Field1 = g.Key.EmployeeCode,
                        Field2 = g.Key.CompanyCode,
                    });

            if (Count > 0)
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Total)
                                .Take(Count);
            else
                _finalQuery = _finalQuery
                                .OrderByDescending(x => x.Total);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<ItemSaleReportVM>> ItemSaleReport(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _filter = ItemFilter.Split(',');
            if (_filter.Length < 5)
                throw new Exception("Wrong Data in Item Filter");

            var _typeCode = _filter[0];
            var _companyCode = _filter[1];
            var _categoryCode = _filter[2];
            var _capacityCode = _filter[3];
            var _storeCode = _filter[4];

            var _query = _dbContext.Transactions
                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.Company.Status == (int)Common.Status.Active)
                        .WhereSaleType(SaleType);

            //There will be two scenarios
            //1- Primary Sale (In Branch Code "PS" will be received)
            //2- Secondary Sale (For all branches All otherwise branch code)

            if (BranchCode.ToUpper() == Common.Constants.PRIMARY_SALE)
            {
                _query = _query
                          .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC || x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN));

                var _finalQuery = _query
                    .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                    .WhereIf(_typeCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.TypeCode == _typeCode)
                    .WhereIf(_companyCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CompanyCode == _companyCode)
                    .WhereIf(_categoryCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CategoryCode == _categoryCode)
                    .WhereIf(_capacityCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CapacityCode == _capacityCode)
                    .WhereIf(_storeCode.ToUpper() != Common.Constants.ALLDATA, x => x.o.StoreCode == _storeCode)
                    .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA, x => x.i.ItemDescription.ToUpper().Contains(Search.ToUpper()) || x.i.ItemCode.ToUpper().Contains(Search.ToUpper()))
                    .GroupBy(v => new { v.i.ItemCode, comName = v.i.ItemDescription })
                    .Select(g => new ItemSaleReportVM
                    {
                        Amount = g.Sum(x => (x.o.Type == Common.TransactionType.ISS || x.o.Type == Common.TransactionType.INV) ? x.o.DebitAmount : -x.o.CreditAmount),
                        Quantity = g.Sum(x => (x.o.Type == Common.TransactionType.ISS || x.o.Type == Common.TransactionType.INV) ? x.o.Quantity : -x.o.Quantity),
                        Name = g.Key.comName.Trim(),
                        Code = g.Key.ItemCode.Trim(),
                    });

                _finalQuery = _finalQuery
                         .Where(x => x.Quantity != 0 || x.Amount != 0)
                         .OrderBy(x => x.Code);

                return await _finalQuery.ToListAsync();
            }
            else
            {
                _query = _query
                          .Where(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN);

                var _finalQuery = _query
                    .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                    .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.o.CompanyCode))
                    .WhereIf(_typeCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.TypeCode == _typeCode)
                    .WhereIf(_companyCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CompanyCode == _companyCode)
                    .WhereIf(_categoryCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CategoryCode == _categoryCode)
                    .WhereIf(_capacityCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CapacityCode == _capacityCode)
                    .WhereIf(_storeCode.ToUpper() != Common.Constants.ALLDATA, x => x.o.StoreCode == _storeCode)
                    .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA, x => x.i.ItemDescription.ToUpper().Contains(Search.ToUpper()) || x.i.ItemCode.ToUpper().Contains(Search.ToUpper()))
                    .GroupBy(v => new { v.i.ItemCode, comName = v.i.ItemDescription })
                    .Select(g => new ItemSaleReportVM
                    {
                        Amount = g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.DebitAmount : -x.o.CreditAmount),
                        Quantity = g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Quantity : -x.o.Quantity),
                        Name = g.Key.comName.Trim(),
                        Code = g.Key.ItemCode.Trim(),
                    });

                _finalQuery = _finalQuery
                             .Where(x => x.Quantity != 0 || x.Amount != 0)
                             .OrderBy(x => x.Code);

                return await _finalQuery.ToListAsync();
            }
        }
        public async Task<List<ItemSaleReportVM>> ItemSaleReportGroupByBranch(DateTime From, DateTime To, string SaleType, string ItemFilter, string Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _filter = ItemFilter.Split(',');
            if (_filter.Length < 4)
                throw new Exception("Wrong Data in Item Filter");

            var _typeCode = _filter[0];
            var _companyCode = _filter[1];
            var _categoryCode = _filter[2];
            var _capacityCode = _filter[3];

            var _query = _dbContext.Transactions
                        .Where(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.Company.Status == (int)Common.Status.Active)
                        .WhereSaleType(SaleType);


            //if (SaleType.Contains(Common.SaleCode.Cash) && SaleType.Contains(Common.SaleCode.Credit))
            //    _query = _query
            //            .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            //else if (SaleType.Contains(Common.SaleCode.Cash) && SaleType.Contains(Common.SaleCode.Installment))
            //    _query = _query
            //            .Where(x => x.ReferenceCode.StartsWith(Common.SaleCode.Cash) ||
            //                   x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            //else if (SaleType.Contains(Common.SaleCode.Credit) && SaleType.Contains(Common.SaleCode.Installment))
            //    _query = _query
            //            .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash));

            //else if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
            //    _query = _query
            //            .Where(x => x.ReferenceCode.StartsWith(SaleType));
            //else if (SaleType == Common.SaleCode.Credit)
            //    _query = _query
            //            .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
            //                   !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            var _finalQuery = _query
                    .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                    .WhereIf(_typeCode.ToUpper() != Constants.ALLDATA, x => x.i.TypeCode == _typeCode)
                    .WhereIf(_companyCode.ToUpper() != Constants.ALLDATA, x => x.i.CompanyCode == _companyCode)
                    .WhereIf(_categoryCode.ToUpper() != Constants.ALLDATA, x => x.i.CategoryCode == _categoryCode)
                    .WhereIf(_capacityCode.ToUpper() != Constants.ALLDATA, x => x.i.CapacityCode == _capacityCode)
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.i.ItemDescription.ToUpper().Contains(Search.ToUpper()) || x.i.ItemCode.ToUpper().Contains(Search.ToUpper()))
                    .GroupBy(v => new { v.o.CompanyCode, comName = v.o.Company.Name })
                    .Select(g => new ItemSaleReportVM
                    {
                        Quantity = g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Quantity : -x.o.Quantity),
                        Amount = g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.DebitAmount : -x.o.CreditAmount),
                        Name = g.Key.comName.Trim(),
                        Code = g.Key.CompanyCode.Trim(),
                    });

            _finalQuery = _finalQuery
                         .Where(x => x.Quantity != 0)
                         .OrderByDescending(x => x.Quantity);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<ItemSaleReportVM>> ItemSaleReportGroupBySaleMan(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _filter = ItemFilter.Split(',');
            if (_filter.Length < 4)
                throw new Exception("Wrong Data in Item Filter");

            var _typeCode = _filter[0];
            var _companyCode = _filter[1];
            var _categoryCode = _filter[2];
            var _capacityCode = _filter[3];

            var _query = _dbContext.Transactions
                        .Where(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.Company.Status == (int)Common.Status.Active)
                        .WhereSaleType(SaleType);

            if (BranchCode.ToUpper() != Constants.ALLDATA)
                _query = _query
                       .Where(x => x.CompanyCode == BranchCode);


            //if (SaleType.Contains(Common.SaleCode.Cash) && SaleType.Contains(Common.SaleCode.Credit))
            //    _query = _query
            //            .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            //else if (SaleType.Contains(Common.SaleCode.Cash) && SaleType.Contains(Common.SaleCode.Installment))
            //    _query = _query
            //            .Where(x => x.ReferenceCode.StartsWith(Common.SaleCode.Cash) ||
            //                   x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            //else if (SaleType.Contains(Common.SaleCode.Credit) && SaleType.Contains(Common.SaleCode.Installment))
            //    _query = _query
            //            .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash));

            //else if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
            //    _query = _query
            //            .Where(x => x.ReferenceCode.StartsWith(SaleType));
            //else if (SaleType == Common.SaleCode.Credit)
            //    _query = _query
            //            .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
            //                   !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            var _finalQuery = _query
                    .Join(_dbContext.Items, SaleDetails => new { ec = SaleDetails.ItemCode }, Items => new { ec = Items.ItemCode }, (SaleDetails, Items) => new { SaleDetails, Items })
                    .Join(_dbContext.Employees, SaleDetails => new { ec = SaleDetails.SaleDetails.EmployeeCode, cc = SaleDetails.SaleDetails.CompanyCode }, Employees => new { ec = Employees.Code, cc = Employees.BranchCode }, (SaleDetails, Employees) => new { SaleDetails, Employees })
                    .WhereIf(_typeCode.ToUpper() != Constants.ALLDATA, x => x.SaleDetails.Items.TypeCode == _typeCode)
                    .WhereIf(_companyCode.ToUpper() != Constants.ALLDATA, x => x.SaleDetails.Items.CompanyCode == _companyCode)
                    .WhereIf(_categoryCode.ToUpper() != Constants.ALLDATA, x => x.SaleDetails.Items.CategoryCode == _categoryCode)
                    .WhereIf(_capacityCode.ToUpper() != Constants.ALLDATA, x => x.SaleDetails.Items.CapacityCode == _capacityCode)
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.SaleDetails.Items.ItemDescription.ToUpper().Contains(Search.ToUpper()) || x.SaleDetails.SaleDetails.ItemCode.ToUpper().Contains(Search.ToUpper()))
                    .GroupBy(v => new { v.Employees.Code, Name = v.Employees.Name })
                    .Select(g => new ItemSaleReportVM
                    {
                        Quantity = g.Sum(x => x.SaleDetails.SaleDetails.Type == Common.TransactionType.INV ? x.SaleDetails.SaleDetails.Quantity : -x.SaleDetails.SaleDetails.Quantity),
                        Name = g.Key.Name.Trim(),
                        Code = g.Key.Code.Trim(),
                    });

            _finalQuery = _finalQuery
                         .Where(x => x.Quantity != 0)
                         .OrderByDescending(x => x.Quantity);

            return await _finalQuery.ToListAsync();
        }
        public async Task<List<ItemSaleReportGraphVM>> ItemSaleQuantityAmountGraph(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _filter = ItemFilter.Split(',');
            if (_filter.Length < 5)
                throw new Exception("Wrong Data in Item Filter");

            var _typeCode = _filter[0];
            var _companyCode = _filter[1];
            var _categoryCode = _filter[2];
            var _capacityCode = _filter[3];
            var _storeCode = _filter[4];

            var _query = _dbContext.Transactions
                         .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
                         .WhereSaleType(SaleType);

            if (BranchCode.ToUpper() == Common.Constants.PRIMARY_SALE)
            {
                _query = _query
                          .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && (x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC || x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN));

                var _finalQuery = _query
                    .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                    .WhereIf(_typeCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.TypeCode == _typeCode)
                    .WhereIf(_companyCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CompanyCode == _companyCode)
                    .WhereIf(_categoryCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CategoryCode == _categoryCode)
                    .WhereIf(_capacityCode.ToUpper() != Common.Constants.ALLDATA, x => x.i.CapacityCode == _capacityCode)
                    .WhereIf(_storeCode.ToUpper() != Common.Constants.ALLDATA, x => x.o.StoreCode == _storeCode)
                    .WhereIf(Search.ToUpper() != Common.Constants.ALLDATA, x => x.i.ItemDescription.ToUpper().Contains(Search.ToUpper()) || x.i.ItemCode.ToUpper().Contains(Search.ToUpper()))
                    .GroupBy(v => new { month = v.o.TransactionDate.AddHours(_utcTimeOffset).Date.Month })
                    .Select(g => new ItemSaleReportGraphVM
                    {
                        Amount = g.Sum(x => (x.o.Type == Common.TransactionType.ISS || x.o.Type == Common.TransactionType.INV) ? x.o.DebitAmount : -x.o.CreditAmount),
                        Quantity = g.Sum(x => (x.o.Type == Common.TransactionType.ISS || x.o.Type == Common.TransactionType.INV) ? x.o.Quantity : -x.o.Quantity),
                        MonthId = g.Key.month,
                    });

                _finalQuery = _finalQuery
                         .Where(x => x.Quantity != 0 || x.Amount != 0);

                return await _finalQuery.ToListAsync();
            }
            else
            {
                _query = _query
                         .Where(x => x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN);

                var _finalQuery = _query
                   .Join(_dbContext.Items, o => new { ec = o.ItemCode }, i => new { ec = i.ItemCode }, (o, i) => new { i, o })
                   .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.o.CompanyCode))
                   .Where(x => _typeCode.ToUpper() == Common.Constants.ALLDATA || x.i.TypeCode == _typeCode)
                   .Where(x => _companyCode.ToUpper() == Common.Constants.ALLDATA || x.i.CompanyCode == _companyCode)
                   .Where(x => _categoryCode.ToUpper() == Common.Constants.ALLDATA || x.i.CategoryCode == _categoryCode)
                   .Where(x => _capacityCode.ToUpper() == Common.Constants.ALLDATA || x.i.CapacityCode == _capacityCode)
                   .Where(x => _storeCode.ToUpper() == Common.Constants.ALLDATA || x.o.StoreCode == _storeCode)
                   .Where(x => Search.ToUpper() == Common.Constants.ALLDATA || x.i.ItemDescription.ToUpper().Contains(Search.ToUpper()) || x.i.ItemCode.ToUpper().Contains(Search.ToUpper()))
                   .GroupBy(v => new { month = v.o.TransactionDate.AddHours(_utcTimeOffset).Date.Month })
                   .Select(g => new ItemSaleReportGraphVM
                   {
                       Amount = g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.DebitAmount : -x.o.CreditAmount),
                       Quantity = g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Quantity : -x.o.Quantity),
                       MonthId = g.Key.month,
                   });

                _finalQuery = _finalQuery
                             .Where(x => x.Quantity != 0 || x.Amount != 0);

                return await _finalQuery.ToListAsync();
            }
        }
        public async Task<dynamic> SerialNumberLedger(DateTime From, DateTime To, string SerialNumber, string CompanyCode, string CategoryCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Transactions
                       .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode))
                       .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                                   x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date &&
                                   x.ItemSerial != null &&
                                   x.ItemSerial.ToUpper().Contains(SerialNumber.ToUpper()) &&
                                   x.CompanyCode == Constants.HEADOFFICE);

            return await _query
                         .GroupJoin(
                                        _dbContext.Masters,
                                        transaction => new { ac = transaction.ReferenceCode, cc = transaction.CompanyCode },
                                        master => new { ac = master.AccountCode, cc = master.BranchCode },
                                        (transaction, masters) => new { transaction, masters }
                                    )
                         .SelectMany(
                                        x => x.masters.DefaultIfEmpty(),
                                        (x, master) => new
                                        {
                                            TransactionDate = x.transaction.TransactionDate.AddHours(_utcTimeOffset),
                                            TransactionNumber = x.transaction.TransactionNumber,
                                            Type = x.transaction.Type,
                                            ItemSerial = x.transaction.ItemSerial,
                                            Description = x.transaction.Description,
                                            Reference = x.transaction.Type == TransactionType.MOV ? x.transaction.Header.Remarks : master.AccountDescription
                                        })
                       .OrderBy(x => x.TransactionDate)
                       .ToDynamicListAsync();
        }

        public async Task<dynamic> ItemIssueReceiveComparison(DateTime From, DateTime To, string Type, string BranchCode, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // HEAD OFFICE ITEM ISSUE DATA
            var _headOfficeIssue = await _dbContext.Transactions
                                                   .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                                                               x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date &&
                                                              (x.Type == TransactionType.ISS) &&
                                                               x.CompanyCode == Constants.HEADOFFICE)
                                                   .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                                                   .Join(_dbContext.Branches, Transactions => new { ac = Transactions.ReferenceCode }, Branches => new { ac = Branches.BranchAccount }, (Transactions, Branches) => new { Transactions, Branches })
                                                   .Where(x => BranchCode.Contains(x.Branches.Code))
                                                   .GroupBy(x => new { x.Transactions.ItemCode, x.Transactions.Item.ItemDescription })
                                                   .Select(x => new
                                                   {
                                                       ItemCode = x.Key.ItemCode,
                                                       ItemDescription = x.Key.ItemDescription,
                                                       Quantity = x.Sum(x => x.Transactions.Quantity),
                                                       Amount = x.Sum(x => x.Transactions.SalemanRate * x.Transactions.Quantity)
                                                   })
                                                   .ToDictionaryAsync(x => x.ItemCode + "");

            // BRANCHES ITEM RECEIVE DATA AUTO
            var _branchReceive = await _dbContext.Transactions
              .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
              .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
              .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                          x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
              .Where(x => (x.Type == TransactionType.REC) && x.Header.Total != 0 && x.Header.ReferenceCode == Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES)
              .GroupBy(x => new { x.ItemCode, x.Item.ItemDescription })
              .Select(x => new
              {
                  ItemCode = x.Key.ItemCode,
                  ItemDescription = x.Key.ItemDescription,
                  Quantity = x.Sum(x => x.Quantity),
                  Amount = x.Sum(x => x.SalemanRate * x.Quantity)
              })
              .ToDictionaryAsync(x => x.ItemCode + "");

            // BRANCHES ITEM ISSUE DATA
            var _branchIssue = await _dbContext.Transactions
              .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
              .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
              .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                          x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
              .Where(x => (x.Type == TransactionType.ISS) && x.Header.Total != 0 && x.Header.ReferenceCode == Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES)
              .GroupBy(x => new { x.ItemCode, x.Item.ItemDescription })
              .Select(x => new
              {
                  ItemCode = x.Key.ItemCode,
                  ItemDescription = x.Key.ItemDescription,
                  Quantity = x.Sum(x => x.Quantity) * (-1),
                  Amount = x.Sum(x => (x.Quantity * (-1)) * x.SalemanRate)
              })
              .ToDictionaryAsync(x => x.ItemCode + "");

            // HEADOFFICE ITEM RECEIVE DATA AUTO
            var _headOfficeReceive = await _dbContext.Transactions
                                                     .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                                                                 x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date &&
                                                                (x.Type == TransactionType.REC) &&
                                                                 x.CompanyCode == Constants.HEADOFFICE)
                                                     .WhereIf(SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                                                     .Join(_dbContext.Branches, Transactions => new { ac = Transactions.ReferenceCode }, Branches => new { ac = Branches.BranchAccount }, (Transactions, Branches) => new { Transactions, Branches })
                                                     .Where(x => BranchCode.Contains(x.Branches.Code))
                                                     .GroupBy(x => new { x.Transactions.ItemCode, x.Transactions.Item.ItemDescription })
                                                     .Select(x => new
                                                     {
                                                         ItemCode = x.Key.ItemCode,
                                                         ItemDescription = x.Key.ItemDescription,
                                                         Quantity = x.Sum(x => x.Transactions.Quantity) * (-1),
                                                         Amount = x.Sum(x => (x.Transactions.Quantity * (-1)) * x.Transactions.SalemanRate)
                                                     })
                                                    .ToDictionaryAsync(x => x.ItemCode + "");

            List<SalePurchaseComparisonReportVM> comparison = [];

            foreach (var item in _headOfficeIssue.Values)
            {
                SalePurchaseComparisonReportVM salePurchase = new();

                salePurchase.ItemCode = item.ItemCode;
                salePurchase.ItemDescription = item.ItemDescription;
                salePurchase.HO_Quantity = item.Quantity;
                salePurchase.HO_Amount = item.Amount ?? 0;

                if (_branchReceive.ContainsKey(item.ItemCode))
                {
                    salePurchase.BR_Quantity = _branchReceive[item.ItemCode].Quantity;
                    salePurchase.BR_Amount = _branchReceive[item.ItemCode].Amount ?? 0;
                }

                comparison.Add(salePurchase);
            }

            foreach (var item in _branchIssue.Values)
            {
                SalePurchaseComparisonReportVM salePurchase = new();

                salePurchase.ItemCode = item.ItemCode;
                salePurchase.ItemDescription = item.ItemDescription;
                salePurchase.BR_Quantity = item.Quantity;
                salePurchase.BR_Amount = item.Amount ?? 0;

                if (_headOfficeReceive.ContainsKey(item.ItemCode))
                {
                    salePurchase.HO_Quantity = _headOfficeReceive[item.ItemCode].Quantity;
                    salePurchase.HO_Amount = _headOfficeReceive[item.ItemCode].Amount ?? 0;
                }

                comparison.Add(salePurchase);
            }

            return comparison
                .WhereIf(Type.ToUpper() == "BOTH", x => x.QuantityDifference != 0 || x.AmountDifference != 0)
                .WhereIf(Type.ToUpper() == "QUANTITY", x => x.QuantityDifference != 0)
                .WhereIf(Type.ToUpper() == "AMOUNT", x => x.QuantityDifference == 0 && x.AmountDifference != 0)
                .OrderBy(x => x.ItemCode);
        }

        public async Task<dynamic> ItemIssueReceiveComparisonByItemCode(DateTime From, DateTime To, string BranchCode, string ItemCode, string Type, double Rate)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (Type.ToUpper() == TransactionType.ISS)
            {
                // HEAD OFFICE ITEM ISSUE DATA
                var _headOfficeIssue = await _dbContext.Transactions
                                                       .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                                                                   x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date &&
                                                                  (x.Type == TransactionType.ISS) &&
                                                                   x.CompanyCode == Constants.HEADOFFICE)
                                                       .Join(_dbContext.Branches, Transactions => new { ac = Transactions.ReferenceCode }, Branches => new { ac = Branches.BranchAccount }, (Transactions, Branches) => new { Transactions, Branches })
                                                       .Where(x => BranchCode.Contains(x.Branches.Code) && x.Transactions.ItemCode == ItemCode)
                                                       .Select(x => new SalePurchaseItemWiseReportVM
                                                       {
                                                           TransactionYear = x.Transactions.TransactionYear,
                                                           TransactionNumber = x.Transactions.TransactionNumber,
                                                           RefNumber = x.Branches.Abbreviation.Trim(),
                                                           INV_DMD_Number = x.Transactions.Header.OrderNumber,
                                                           TransactionDate = x.Transactions.TransactionDate.AddHours(_utcTimeOffset),
                                                           BranchName = x.Transactions.Company.Abbreviation.Trim(),
                                                           BranchCode = x.Transactions.CompanyCode.Trim(),
                                                           Type = x.Transactions.Type,
                                                           Rate = x.Transactions.SalemanRate,
                                                           Quantity = x.Transactions.Quantity,
                                                           Amount = x.Transactions.SalemanRate * x.Transactions.Quantity,
                                                       })
                                                       .OrderBy(x => x.TransactionNumber)
                                                       .ToListAsync();

                // BRANCHES ITEM RECEIVE DATA AUTO
                var _branchReceive = await _dbContext.Transactions
                  .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
                  .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                              x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
                  .Where(x => (x.Type == TransactionType.REC) && x.Header.Total != 0 && x.Header.ReferenceCode == Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES && x.ItemCode == ItemCode)
                  .Select(x => new SalePurchaseItemWiseReportVM
                  {
                      TransactionYear = x.TransactionYear,
                      TransactionNumber = x.TransactionNumber,
                      RefNumber = x.Header.IssueNumber,
                      TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset),
                      BranchName = x.Company.Abbreviation.Trim(),
                      BranchCode = x.CompanyCode.Trim(),
                      Type = x.Type,
                      Rate = x.SalemanRate,
                      Quantity = x.Quantity,
                      Amount = x.SalemanRate * x.Quantity,
                  })
                  .OrderBy(x => x.RefNumber)
                  .ToListAsync();

                foreach (var issue in _headOfficeIssue)
                {
                    var _receive = _branchReceive.FirstOrDefault(x => x.RefNumber == issue.TransactionNumber && x.Difference == true);
                    if (_receive != null)
                    {
                        issue.Difference = false;
                        _receive.Difference = false;
                    }
                }

                return new
                {
                    HeadOffice = _headOfficeIssue,
                    Branch = _branchReceive
                };
            }
            else
            {
                // BRANCHES ITEM ISSUE DATA
                var _branchIssue = await _dbContext.Transactions
                  .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
                  .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                              x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
                  .Where(x => (x.Type == TransactionType.ISS) && x.Header.Total != 0 && x.Header.ReferenceCode == Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES && x.ItemCode == ItemCode)
                  .Select(x => new SalePurchaseItemWiseReportVM
                  {
                      TransactionYear = x.TransactionYear,
                      TransactionNumber = x.TransactionNumber,
                      RefNumber = "",
                      TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset),
                      BranchName = x.Company.Abbreviation.Trim(),
                      BranchCode = x.CompanyCode.Trim(),
                      Type = x.Type,
                      Rate = x.SalemanRate,
                      Quantity = x.Quantity * (-1),
                      Amount = x.SalemanRate * (x.Quantity * (-1)),
                  })
                  .OrderBy(x => x.BranchCode)
                  .ThenBy(x => x.TransactionNumber)
                  .ToListAsync();

                // HEADOFFICE ITEM RECEIVE DATA AUTO
                var _headOfficeReceive = await _dbContext.Transactions
                                                         .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                                                                     x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date &&
                                                                    (x.Type == TransactionType.REC) &&
                                                                     x.CompanyCode == Constants.HEADOFFICE)
                                                         .Join(_dbContext.Branches, Transactions => new { ac = Transactions.ReferenceCode }, Branches => new { ac = Branches.BranchAccount }, (Transactions, Branches) => new { Transactions, Branches })
                                                         .Where(x => BranchCode.Contains(x.Branches.Code) && x.Transactions.ItemCode == ItemCode)
                                                         .Select(x => new SalePurchaseItemWiseReportVM
                                                         {
                                                             TransactionYear = x.Transactions.TransactionYear,
                                                             TransactionNumber = x.Transactions.TransactionNumber,
                                                             RefNumber = x.Transactions.Header.BranchCode1 + " - " + x.Transactions.Header.IssueNumber,
                                                             TransactionDate = x.Transactions.TransactionDate.AddHours(_utcTimeOffset),
                                                             BranchName = x.Transactions.Company.Abbreviation.Trim(),
                                                             BranchCode = x.Transactions.CompanyCode.Trim(),
                                                             Type = x.Transactions.Type,
                                                             Rate = x.Transactions.SalemanRate,
                                                             Quantity = x.Transactions.Quantity * (-1),
                                                             Amount = x.Transactions.SalemanRate * (x.Transactions.Quantity * (-1)),
                                                         })
                                                        .OrderBy(x => x.RefNumber)
                                                        .ToListAsync();

                foreach (var issue in _branchIssue)
                {
                    var _receive = _headOfficeReceive.FirstOrDefault(x => x.RefNumber == issue.BranchCode + " - " + issue.TransactionNumber && x.Difference == true);
                    if (_receive != null)
                    {
                        issue.Difference = false;
                        _receive.Difference = false;
                    }
                }

                return new
                {
                    HeadOffice = _headOfficeReceive,
                    Branch = _branchIssue,
                };
            }
        }
    }
}
