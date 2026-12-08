using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository;
using ERP.Repository.Repository;
using ERP.Repository.Repository.CashVoucher;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Service.Services
{
    public class ItemReportService : IItemReportService
    {
        private readonly IItemRepo _itemRepository;
        private readonly IBranchRepo _branchRepo;
        private readonly ITransactionRepo _transactionRepo;
        private readonly ILedgerRepo _ledgerRepo;
        private readonly IHeaderRepo _headerRepo;

        public ItemReportService(IItemRepo itemRepository, ITransactionRepo transactionRepo, IBranchRepo branchRepo, ILedgerRepo ledgerRepo, IHeaderRepo headerRepo)
        {
            _itemRepository = itemRepository;
            _transactionRepo = transactionRepo;
            _branchRepo = branchRepo;
            _ledgerRepo = ledgerRepo;
            _headerRepo = headerRepo;
        }

        #region Financial Year Closing Stock
        public async Task<int> FINANCIAL_YEAR_CLOSING(string FinancialYear, List<string> ExcludeBranchList)
        {
            List<Transaction> OpeningStockEntries = new();

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            var _branchList = await _branchRepo.GetAll(new QueryParameters
            {
                Search = "null",
                Order = 1,
                OrderBy = "Code",
                Skip = 0,
                ReportType = "All,1",
                PageCount = 10000
            });

            List<AccountVM> BranchWiseStockValue = new();

            //For Branches
            foreach (var _branch in _branchList)
            {
                if (_branch.Code != Constants.HEADOFFICE && !ExcludeBranchList.Contains(_branch.Code))
                {
                    var _branchStockList = (await _itemRepository.ItemStock(new ItemFilterVM
                    {
                        To = lastDate_FinancialYear,
                        FinancialYear = FinancialYear,
                        ViewType = Constants.ALLDATA,
                        SaleType = Constants.ALLDATA,
                        RateType = RatesCode.SMRate,
                        ZoneCode = "fc921c55",
                        BranchCode = _branch.Code,
                        EmployeeCode = Constants.ALLDATA,
                        TypeCode = Constants.ALLDATA,
                        CompanyCode = Constants.ALLDATA,
                        CategoryCode = Constants.ALLDATA,
                        ItemCode = Constants.ALLDATA,
                        Status = Constants.ALLDATA,
                        StoreCode = Constants.ALLDATA,
                        SubCategoryCode = Constants.ALLDATA,
                        AverageType = "WA"
                    })).Select(x => new Transaction
                    {
                        CreationDate = DateTime.UtcNow,
                        TransactionDate = lastDate_FinancialYear,
                        TransactionYear = newFinancialYear,
                        Type = TransactionType.BIL,
                        CompanyCode = _branch.Code,
                        ItemCode = x.ItemCode,
                        Quantity = x.Stock ?? 0,
                        PurchaseRate = x.Rate ?? 0,
                        Description = Constants.OPENING_STOCK,
                        CreatedBy = Constants.SYSTEM_FY_CLOSING,
                    }).ToList();

                    if (_branchStockList != null && _branchStockList.Count > 0)
                    {
                        //var _averageRates = await _transactionRepo.CalculateItemsAverageRates_ForBranch_WithSimpleAverage(lastDate_FinancialYear, FinancialYear, _branchStockList.Select(x => x.ItemCode).ToList(), _branch.Code);

                        //foreach (var item in _branchStockList)
                        //{
                        //    if (_averageRates.ContainsKey(item.ItemCode))
                        //    {
                        //        item.PurchaseRate = _averageRates[item.ItemCode].AveragePurchaseRate ?? 0;
                        //        item.CreditAmount = (item.PurchaseRate ?? 0) * item.Quantity;
                        //    }
                        //}

                        OpeningStockEntries.AddRange(_branchStockList);

                        BranchWiseStockValue.Add(new AccountVM
                        {
                            BranchCode = _branch.Code,
                            OpeningAmount = _branchStockList.Sum(x => (x.Quantity * x.PurchaseRate)),
                            TotalBalance = _branchStockList.Sum(x => x.Quantity)
                        });

                    }
                }
            }

            //For Head Office Stock Value
            var _HOStockList = (await _itemRepository.ItemStock(new ItemFilterVM
            {
                To = lastDate_FinancialYear,
                FinancialYear = FinancialYear,
                ViewType = Constants.ALLDATA,
                SaleType = Constants.ALLDATA,
                RateType = RatesCode.AveragePurchaseRate,
                ZoneCode = "fc921c55",
                BranchCode = Constants.HEADOFFICE,
                EmployeeCode = Constants.ALLDATA,
                TypeCode = Constants.ALLDATA,
                CompanyCode = Constants.ALLDATA,
                CategoryCode = Constants.ALLDATA,
                ItemCode = Constants.ALLDATA,
                Status = Constants.ALLDATA,
                StoreCode = Constants.ALLDATA,
                SubCategoryCode = Constants.ALLDATA,
                AverageType = "WA"
            })).Select(x => new Transaction
            {
                CreationDate = DateTime.UtcNow,
                TransactionDate = lastDate_FinancialYear,
                TransactionYear = newFinancialYear,
                Type = TransactionType.BIL,
                CompanyCode = Constants.HEADOFFICE,
                ItemCode = x.ItemCode,
                Quantity = x.Stock ?? 0,
                PurchaseRate = x.Rate ?? 0,
                Description = Constants.OPENING_STOCK,
            }).ToList();

            if (_HOStockList != null && _HOStockList.Count > 0)
            {
                var _averageRates = await _transactionRepo.CalculateItemsAverageRates(lastDate_FinancialYear, FinancialYear, _HOStockList.Select(x => x.ItemCode).ToList());

                foreach (var item in _HOStockList)
                {
                    if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AveragePurchaseRate != 0)
                    {
                        item.PurchaseRate = _averageRates[item.ItemCode].AveragePurchaseRate ?? 0;
                        item.CreditAmount = (item.PurchaseRate) * item.Quantity;
                    }
                }

                BranchWiseStockValue.Add(new AccountVM
                {
                    BranchCode = Constants.HEADOFFICE,
                    OpeningAmount = _HOStockList.Sum(x => (x.Quantity * x.PurchaseRate)),
                    TotalBalance = _HOStockList.Sum(x => x.Quantity)
                });
            }

            // For HeadOffice
            var _headOfficeStockGDWise = (await _itemRepository.GetHeadOfficeStockItemAndGDWise(new ItemFilterVM
            {
                To = lastDate_FinancialYear,
                FinancialYear = FinancialYear,
            })).ToDictionary(x => x.StoreCode + x.ItemCode);

            var _requiredItems = _headOfficeStockGDWise.GroupBy(x => x.Value.ItemCode).Select(x => x.Key).ToList();
            var _requiredStores = _headOfficeStockGDWise.GroupBy(x => x.Value.StoreCode).Select(x => x.Key).ToList();

            var _averageRatesForHeadOfficeStock = await _transactionRepo.CalculateItemsAverageRates(lastDate_FinancialYear, FinancialYear, _requiredItems);

            foreach (var item in _requiredItems)
            {
                foreach (var store in _requiredStores)
                {
                    if (_headOfficeStockGDWise.ContainsKey(store + item) && _averageRatesForHeadOfficeStock.ContainsKey(item))
                    {
                        _headOfficeStockGDWise[store + item].PurchaseRate = _averageRatesForHeadOfficeStock[item].AveragePurchaseRate ?? 0;
                        _headOfficeStockGDWise[store + item].ActualRate = _averageRatesForHeadOfficeStock[item].AverageActualRate;
                    }
                }
            }

            OpeningStockEntries.AddRange(_headOfficeStockGDWise.Values);

            //Stock Updation
            var _result = await _transactionRepo.UPDATE_OPENING_STOCK_ENTRIES(FinancialYear, OpeningStockEntries, ExcludeBranchList);

            //Account Balances Updation
            await _ledgerRepo.UPDATE_OPENING_ACCOUNTS_ENTRIES(FinancialYear, BranchWiseStockValue.Where(x => x.OpeningAmount != 0).ToList(), ExcludeBranchList);

            //Serial Number Opening Balance Updation (carry forward in-stock serials to next year)
            await _transactionRepo.UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER_FOR_CLOSING(FinancialYear, ExcludeBranchList);

            return _result;
        }

        //For Closing On the SM Average
        public async Task<int> FINANCIAL_YEAR_CLOSING_FOR_SPECIFIC_BRANCH(string FinancialYear, List<string> BranchList, string RateType)
        {
            List<Transaction> OpeningStockEntries = new();

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            List<AccountVM> BranchWiseStockValue = new();

            //For Branches
            foreach (var _branch in BranchList)
            {
                if (_branch != Constants.HEADOFFICE)
                {
                    var _branchStockList = (await _itemRepository.ItemStock(new ItemFilterVM
                    {
                        To = lastDate_FinancialYear,
                        FinancialYear = FinancialYear,
                        ViewType = Constants.ALLDATA,
                        SaleType = Constants.ALLDATA,
                        RateType = RateType,
                        ZoneCode = "fc921c55",
                        BranchCode = _branch,
                        EmployeeCode = Constants.ALLDATA,
                        TypeCode = Constants.ALLDATA,
                        CompanyCode = Constants.ALLDATA,
                        CategoryCode = Constants.ALLDATA,
                        ItemCode = Constants.ALLDATA,
                        Status = Constants.ALLDATA,
                        StoreCode = Constants.ALLDATA,
                        SubCategoryCode = Constants.ALLDATA,
                        AverageType = "WA"
                    })).Select(x => new Transaction
                    {
                        CreationDate = DateTime.UtcNow,
                        TransactionDate = lastDate_FinancialYear,
                        TransactionYear = newFinancialYear,
                        Type = TransactionType.BIL,
                        CompanyCode = _branch,
                        ItemCode = x.ItemCode,
                        Quantity = x.Stock ?? 0,
                        PurchaseRate = x.Rate ?? 0,
                        Description = Constants.OPENING_STOCK,
                        CreatedBy = Constants.SYSTEM_FY_CLOSING,
                    }).ToList();

                    if (_branchStockList != null && _branchStockList.Count > 0)
                    {
                        var _averageRates = await _transactionRepo.CalculateItemsAverageRates_ForBranch_WithSimpleAverage(lastDate_FinancialYear, FinancialYear, _branchStockList.Select(x => x.ItemCode).ToList(), _branch);

                        foreach (var item in _branchStockList)
                        {
                            if (_averageRates.ContainsKey(item.ItemCode))
                            {
                                item.PurchaseRate = _averageRates[item.ItemCode].AveragePurchaseRate ?? 0;
                                item.CreditAmount = (item.PurchaseRate) * item.Quantity;
                            }
                        }

                        OpeningStockEntries.AddRange(_branchStockList);

                        BranchWiseStockValue.Add(new AccountVM
                        {
                            BranchCode = _branch,
                            OpeningAmount = _branchStockList.Sum(x => (x.Quantity * x.PurchaseRate)),
                            TotalBalance = _branchStockList.Sum(x => x.Quantity)
                        });
                    }
                }
            }

            //Stock Updation
            var _result = await _transactionRepo.UPDATE_OPENING_STOCK_ENTRIES_FOR_SPECIFIC_BRANCH(FinancialYear, OpeningStockEntries, BranchList);

            //Account Balances Updation
            await _ledgerRepo.UPDATE_OPENING_ACCOUNTS_ENTRIES_FOR_SPECIFIC_BRANCH(FinancialYear, BranchWiseStockValue.Where(x => x.OpeningAmount != 0).ToList(), BranchList);

            return _result;
        }
        #endregion

        #region SERIAL NUMBER OPENING ENTRIES
        public async Task<int> ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(ItemSerialNumberVM serialNumberVM)
        {
            if (string.IsNullOrEmpty(serialNumberVM.FinancialYear)) throw new Exception("Invalid Financial Year");

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(_FinancialYear.GetPreviousFinancialYear(serialNumberVM.FinancialYear));

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            List<ItemSerialNumberHistory> OpeningBalances = new();

            foreach (var serialNumber in serialNumberVM.SerialNumbers)
            {
                OpeningBalances.Add(new ItemSerialNumberHistory
                {
                    BranchCode = serialNumberVM.BranchCode,
                    StoreCode = serialNumberVM.StoreCode,
                    TransactionDate = lastDate_FinancialYear,
                    CreationDate = DateTime.UtcNow,
                    TransactionYear = newFinancialYear,
                    Type = TransactionType.BIL,
                    Quantity = 1,
                    ItemCode = serialNumberVM.ItemCode,
                    SerialNumber = serialNumber,
                    Status = 1
                });
            }

            return await _transactionRepo.ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(OpeningBalances);
        }

        public async Task<int> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id, string SerialNumber)
        {
            return await _transactionRepo.UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(Id, SerialNumber);
        }

        public async Task<int> DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id)
        {
            return await _transactionRepo.DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(Id);
        }

        public async Task<List<ItemSerialNumberHistory>> GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(string ItemCode, string BranchCode, string? StoreCode)
        {
            return await _transactionRepo.GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(ItemCode, BranchCode, StoreCode);
        }

        //Standalone: carry forward in-stock serial numbers as next year opening balance
        public async Task<int> CLOSE_FINANCIAL_YEAR_SERIAL_NUMBER_OPENING(string FinancialYear, List<string> ExcludeBranchList)
        {
            return await _transactionRepo.UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER_FOR_CLOSING(FinancialYear, ExcludeBranchList);
        }
        #endregion

        public async Task<List<dynamic>> ItemStatus(ItemFilterVM salesFilter)
        {
            var _result = await _itemRepository.ItemStatus(salesFilter);

            return await _result.ToDynamicListAsync();
        }

        public async Task<List<dynamic>> ItemStatusWithAverageRates(ItemFilterVM salesFilter)
        {
            var _result = await _itemRepository.ItemStatus(salesFilter);

            var _averageRates = await _transactionRepo.CalculateItemsAverageRates(salesFilter.To, salesFilter.FinancialYear, _result.Select(x => x.ItemCode).ToList());

            foreach (var item in _result)
            {
                if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AverageActualRate != 0)
                    item.AverageActualRate = _averageRates[item.ItemCode].AverageActualRate;
            }

            return await _result.ToDynamicListAsync();
        }

        public async Task<List<ItemStockVM>> ItemStock(ItemFilterVM salesFilter)
        {
            var _result = await _itemRepository.ItemStock(salesFilter);

            if (salesFilter.BranchCode == Constants.HEADOFFICE)
            {
                if (salesFilter.RateType == RatesCode.AverageActualRate || salesFilter.RateType == RatesCode.AveragePurchaseRate)
                {
                    var _averageRates = await _transactionRepo.CalculateItemsAverageRates(salesFilter.To, salesFilter.FinancialYear, _result.Select(x => x.ItemCode).ToList());

                    foreach (var item in _result)
                    {
                        if (salesFilter.RateType == RatesCode.AverageActualRate)
                        {
                            if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AverageActualRate != 0)
                                item.Rate = _averageRates[item.ItemCode].AverageActualRate;
                        }

                        if (salesFilter.RateType == RatesCode.AveragePurchaseRate)
                        {
                            if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AveragePurchaseRate != 0)
                                item.Rate = _averageRates[item.ItemCode].AveragePurchaseRate;
                        }
                    }
                }
            }
            else
            {
                //Here Purchase Rate is Used Because Branch Purchases on the basis of SM Rate
                if (salesFilter.RateType == RatesCode.AverageSMRate)
                {
                    Dictionary<string, ItemAverageRate> _averageRates = new();

                    if (salesFilter.AverageType == AVERAGE_TYPE.PERPETUAL)
                        _averageRates = await _transactionRepo.CalculateItemsAverageRates_ForBranch(salesFilter.To, salesFilter.FinancialYear, _result.Select(x => x.ItemCode).ToList(), salesFilter.BranchCode);
                    else
                        _averageRates = await _transactionRepo.CalculateItemsAverageRates_ForBranch_WithSimpleAverage(salesFilter.To, salesFilter.FinancialYear, _result.Select(x => x.ItemCode).ToList(), salesFilter.BranchCode);

                    foreach (var item in _result)
                    {
                        if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AveragePurchaseRate != 0)
                            item.Rate = _averageRates[item.ItemCode].AveragePurchaseRate;
                    }
                }
            }

            return _result;
        }

        public async Task<List<ItemStockVM>> ItemStock_SerialNumberWise(ItemFilterVM salesFilter)
        {
            return await _itemRepository.ItemStock_SerialNumberWise(salesFilter);
        }

        public async Task<List<ItemStockVM>> ItemStock_SerialNumberWise_OpeningStock(ItemFilterVM salesFilter)
        {
            return await _itemRepository.ItemStock_SerialNumberWise_OpeningStock(salesFilter);
        }

        public async Task<bool> SerialNumberChecking(string TransactionType, string BranchCode, string? StoreCode, string SerialNumber, string ItemCode)
        {
            return await _headerRepo.SerialNumberChecking(TransactionType, BranchCode, StoreCode, SerialNumber, ItemCode);
        }

        public async Task<dynamic> ItemStock_CompanyWise(ItemFilterVM salesFilter)
        {
            var _result = await ItemStock(salesFilter);

            return _result.GroupBy(x => new { x.CompanyCode, x.CompanyName })
                .Select(x => new
                {
                    CompanyCode = x.Key.CompanyCode,
                    CompanyName = x.Key.CompanyName,
                    Stock = x.Sum(y => y.Stock),
                    Amount = x.Sum(y => y.Amount)
                })
                .OrderBy(x => x.CompanyCode);
        }

        public async Task<dynamic> ItemStock_CategoryWise(ItemFilterVM salesFilter)
        {
            var _result = await ItemStock(salesFilter);

            return _result.GroupBy(x => new { x.CategoryCode, x.CategoryName })
                .Select(x => new
                {
                    CategoryCode = x.Key.CategoryCode,
                    CategoryName = x.Key.CategoryName,
                    Stock = x.Sum(y => y.Stock),
                    Amount = x.Sum(y => y.Amount)
                })
                .OrderBy(x => x.CategoryCode);
        }

        public async Task<MonthlySaleComparisonResult> MonthlySaleComparisonReport(ItemFilterVM salesFilter)
        {
            var _monthlyReport = await _transactionRepo.MonthlySaleComparisonReport(salesFilter);

            salesFilter.FinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(salesFilter.To);

            var _result = await ItemStock(salesFilter);

            if (salesFilter.ViewType == "ITEM_WISE")
            {
                var _itemStock = _result.GroupBy(x => new { x.ItemCode, x.ItemDescription })
                .Select(x => new
                {
                    ItemCode = x.Key.ItemCode,
                    ItemDescription = x.Key.ItemDescription,
                    Stock = x.Sum(y => y.Stock),
                    Amount = x.Sum(y => y.Amount)
                })
                .ToDictionary(x => x.ItemCode + "");

                foreach (var item in _monthlyReport.Reports)
                {
                    if (_itemStock.ContainsKey(item.ItemCode + ""))
                    {
                        item.Stock = _itemStock[item.ItemCode + ""].Stock ?? 0;
                        item.StockAmount = _itemStock[item.ItemCode + ""].Amount ?? 0;
                    }
                }
            }
            else if (salesFilter.ViewType == "COMPANY_WISE")
            {
                var _companyStock = _result.GroupBy(x => new { x.CompanyCode, x.CompanyName })
                .Select(x => new
                {
                    CompanyCode = x.Key.CompanyCode,
                    CompanyName = x.Key.CompanyName,
                    Stock = x.Sum(y => y.Stock),
                    Amount = x.Sum(y => y.Amount)
                })
                .ToDictionary(x => x.CompanyCode + "");

                foreach (var item in _monthlyReport.Reports)
                {
                    if (_companyStock.ContainsKey(item.ItemCode + ""))
                    {
                        item.Stock = _companyStock[item.ItemCode + ""].Stock ?? 0;
                        item.StockAmount = _companyStock[item.ItemCode + ""].Amount ?? 0;
                    }
                }

            }
            else if (salesFilter.ViewType == "CATEGORY_WISE")
            {
                var _categoryStock = _result.GroupBy(x => new { x.CategoryCode, x.CategoryName })
                .Select(x => new
                {
                    CategoryCode = x.Key.CategoryCode,
                    CategoryName = x.Key.CategoryName,
                    Stock = x.Sum(y => y.Stock),
                    Amount = x.Sum(y => y.Amount)
                })
                .ToDictionary(x => x.CategoryCode + "");

                foreach (var item in _monthlyReport.Reports)
                {
                    if (_categoryStock.ContainsKey(item.ItemCode + ""))
                    {
                        item.Stock = _categoryStock[item.ItemCode + ""].Stock ?? 0;
                        item.StockAmount = _categoryStock[item.ItemCode + ""].Amount ?? 0;
                    }
                }
            }
            else if (salesFilter.ViewType == "BRANCH_WISE")
            {
                var _branchWiseStock = (await BranchWiseItemStock(salesFilter)).ToDictionary(x => x.BranchCode!);

                foreach (var item in _monthlyReport.Reports)
                {
                    if (_branchWiseStock.ContainsKey(item.ItemCode + ""))
                    {
                        item.Stock = _branchWiseStock[item.ItemCode + ""].Stock ?? 0;
                        item.StockAmount = _branchWiseStock[item.ItemCode + ""].Amount ?? 0;
                    }
                }
            }

            return _monthlyReport;
        }

        public async Task<List<SaleVsStockReportVM>> ItemStockVsSaleComparison(ItemFilterVM salesFilter)
        {
            var _headOfficeStockData = (await _itemRepository.ItemStock(salesFilter)).ToDictionary(x => x.ItemCode);

            if (salesFilter.BranchCode == Constants.HEADOFFICE)
            {
                if (salesFilter.RateType == RatesCode.AverageActualRate || salesFilter.RateType == RatesCode.AveragePurchaseRate)
                {
                    var _averageRates = await _transactionRepo.CalculateItemsAverageRates(salesFilter.To, salesFilter.FinancialYear, _headOfficeStockData.Values.Select(x => x.ItemCode).ToList());

                    foreach (var item in _headOfficeStockData.Values)
                    {
                        if (salesFilter.RateType == RatesCode.AverageActualRate)
                        {
                            if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AverageActualRate != 0)
                                item.Rate = _averageRates[item.ItemCode].AverageActualRate;
                        }

                        if (salesFilter.RateType == RatesCode.AveragePurchaseRate)
                        {
                            if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AveragePurchaseRate != 0)
                                item.Rate = _averageRates[item.ItemCode].AveragePurchaseRate;
                        }
                    }
                }
            }
            else
            {
                //Here Purchase Rate is Used Because Branch Purchases on the basis of SM Rate
                if (salesFilter.RateType == RatesCode.AverageSMRate)
                {
                    Dictionary<string, ItemAverageRate> _averageRates = new();

                    if (salesFilter.AverageType == AVERAGE_TYPE.PERPETUAL)
                        _averageRates = await _transactionRepo.CalculateItemsAverageRates_ForBranch(salesFilter.To, salesFilter.FinancialYear, _headOfficeStockData.Values.Select(x => x.ItemCode).ToList(), salesFilter.BranchCode);
                    else
                        _averageRates = await _transactionRepo.CalculateItemsAverageRates_ForBranch_WithSimpleAverage(salesFilter.To, salesFilter.FinancialYear, _headOfficeStockData.Values.Select(x => x.ItemCode).ToList(), salesFilter.BranchCode);

                    foreach (var item in _headOfficeStockData.Values)
                    {
                        if (_averageRates.ContainsKey(item.ItemCode) && _averageRates[item.ItemCode].AveragePurchaseRate != 0)
                            item.Rate = _averageRates[item.ItemCode].AveragePurchaseRate;
                    }
                }
            }

            Dictionary<string, SaleVM> _SaleData = new();

            if (salesFilter.BranchCode == Constants.HEADOFFICE)
                _SaleData = (await _transactionRepo.ItemSale(salesFilter.From, salesFilter.To, "PS", "12,Credit", -1, salesFilter.CategoryCode, salesFilter.CompanyCode, salesFilter.RateType, salesFilter.ItemCode, Constants.ALLDATA, salesFilter.SeriesCode)).ToDictionary(x => x.Code + "");
            else
                _SaleData = (await _transactionRepo.ItemSale(salesFilter.From, salesFilter.To, salesFilter.BranchCode, Constants.ALLDATA, -1, salesFilter.CategoryCode, salesFilter.CompanyCode, salesFilter.RateType, salesFilter.ItemCode, Constants.ALLDATA, salesFilter.SeriesCode)).ToDictionary(x => x.Code + "");


            var _items = await _itemRepository.GetItemsDictionary();

            List<SaleVsStockReportVM> _saleVsStockReport = new();

            foreach (var item in _items.Values)
            {
                SaleVsStockReportVM _entry = new SaleVsStockReportVM();

                if (_headOfficeStockData.ContainsKey(item.ItemCode))
                {
                    _entry.StockQuantity = _headOfficeStockData[item.ItemCode].Stock ?? 0;
                    _entry.StockAmount = (_headOfficeStockData[item.ItemCode].Rate * _entry.StockQuantity) ?? 0;
                }

                if (_SaleData.ContainsKey(item.ItemCode))
                {
                    _entry.SaleQuantity = (int)_SaleData[item.ItemCode].Count;
                    _entry.SaleAmount = (int)_SaleData[item.ItemCode].Total;
                }

                if (_entry.StockQuantity != 0 || _entry.SaleQuantity != 0)
                {
                    _entry.ItemCode = item.ItemCode;
                    _entry.ItemName = item.ItemDescription;

                    _entry.CategoryCode = item.CategoryCode;
                    _entry.CategoryName = item.Category?.Description;

                    _entry.CompanyCode = item.CompanyCode;
                    _entry.CompanyName = item.Company?.Description;

                    _saleVsStockReport.Add(_entry);
                }
            }

            return _saleVsStockReport;
        }

        public async Task<dynamic> ItemStockVsSaleComparison_CompanyWise(ItemFilterVM salesFilter)
        {
            var _result = await ItemStockVsSaleComparison(salesFilter);

            return _result.GroupBy(x => new { x.CompanyCode, x.CompanyName })
                .Select(x => new
                {
                    CompanyCode = x.Key.CompanyCode,
                    CompanyName = x.Key.CompanyName,
                    StockQuantity = x.Sum(y => y.StockQuantity),
                    StockAmount = x.Sum(y => y.StockAmount),
                    SaleQuantity = x.Sum(y => y.SaleQuantity),
                    SaleAmount = x.Sum(y => y.SaleAmount),

                })
                .OrderBy(x => x.CompanyCode);
        }

        public async Task<dynamic> ItemStockVsSaleComparison_CategoryWise(ItemFilterVM salesFilter)
        {
            var _result = await ItemStockVsSaleComparison(salesFilter);

            return _result.GroupBy(x => new { x.CategoryCode, x.CategoryName })
                .Select(x => new
                {
                    CategoryCode = x.Key.CategoryCode,
                    CategoryName = x.Key.CategoryName,
                    StockQuantity = x.Sum(y => y.StockQuantity),
                    StockAmount = x.Sum(y => y.StockAmount),
                    SaleQuantity = x.Sum(y => y.SaleQuantity),
                    SaleAmount = x.Sum(y => y.SaleAmount)
                })
                .OrderBy(x => x.CategoryCode);
        }

        public async Task<List<BranchWiseStockVM>> BranchWiseItemStock(ItemFilterVM salesFilter)
        {
            return await _itemRepository.BranchWiseItemStock(salesFilter);
        }

        public async Task<dynamic> SaleComparison(SaleComparisonVM salesFilter)
        {
            return await _itemRepository.SaleComparison(salesFilter);
        }

        public async Task<List<dynamic>> ItemReOrderLevelReport_HO(ItemFilterVM salesFilter)
        {
            return await _itemRepository.ItemReOrderLevelReport_HO(salesFilter);
        }

        public async Task<List<dynamic>> ItemMinimumLevelReport_HO(ItemFilterVM salesFilter)
        {
            return await _itemRepository.ItemMinimumLevelReport_HO(salesFilter);
        }

        public async Task<List<dynamic>> SlowMovingItems(ItemFilterVM filter)
        {
            if (filter.Value != null)
                //Subtract Days According to Given Value
                filter.From = filter.To.AddDays((double)filter.Value * (-1));
            else
                throw new Exception("Days cannot be empty!");

            return await _itemRepository.SlowMovingItems(filter);
        }

        public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_BranchWiseSummary(ItemFilterVM filter)
        {
            if (filter.Value != null)
                //Subtract Days According to Given Value
                filter.From = filter.To.AddDays((double)filter.Value * (-1));
            else
                throw new Exception("Days cannot be empty!");

            return await _itemRepository.NoActivityItemReport_BranchWiseSummary(filter);
        }

        public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_CategoryWiseSummary(ItemFilterVM filter)
        {
            if (filter.Value != null)
                //Subtract Days According to Given Value
                filter.From = filter.To.AddDays((double)filter.Value * (-1));
            else
                throw new Exception("Days cannot be empty!");

            return await _itemRepository.NoActivityItemReport_CategoryWiseSummary(filter);
        }

        public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_CompanyWiseSummary(ItemFilterVM filter)
        {
            if (filter.Value != null)
                //Subtract Days According to Given Value
                filter.From = filter.To.AddDays((double)filter.Value * (-1));
            else
                throw new Exception("Days cannot be empty!");

            return await _itemRepository.NoActivityItemReport_CompanyWiseSummary(filter);
        }

        public async Task<List<StockVSPayableAverageVM>> StockVSPayableReport_DayWiseCalculation(ItemFilterVM filter)
        {
            var _companyWiseMargin = (await _transactionRepo.CompaniesSale(filter.From, filter.To, Constants.PRIMARY_SALE, filter.SaleType, -1, Constants.ALLDATA, filter.RateType, null, Constants.ALLDATA, Constants.ALLDATA, Constants.ALLDATA, Constants.ALLDATA)).ToDictionary(x => x.Code + "");

            var report = await _itemRepository.StockVSPayableReport_DayWiseCalculation(filter);

            foreach (var companies in report)
            {
                if (_companyWiseMargin.ContainsKey(companies.CompanyCode))
                {
                    companies.Profit = _companyWiseMargin[companies.CompanyCode].Count3;
                }
            }

            return report;
        }
    }
}
