using AutoMapper;
using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Common.ViewModel.FBR_POS;
using ERP.Common.ViewModel.Report;
using ERP.Repository;
using ERP.Repository.OldModel;
using ERP.Repository.QueryableExtension;
using ERP.Repository.Repository;
using ERP.Repository.Repository.CashVoucher;
using Microsoft.EntityFrameworkCore;

namespace ERP.Service.Services.Report
{
    public class ReportService : IReportService
    {
        private readonly IHeaderRepo _headerRepo;
        private readonly ITransactionRepo _transactionRepo;
        private readonly ILedgerRepo _ledgerRepo;
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IItemRepo _itemRepo;
        private readonly IMasterRepo _masterRepo;
        private readonly IMapper _mapper;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IControlGroupRepo _controlGroupRepo;

        public ReportService(IHeaderRepo dashboardRepository, ITransactionRepo saleDetailRepository, ILedgerRepo cashVoucherRepo, IItemRepo itemRepo, IMasterRepo masterRepo, IMapper mapper, IViewRenderService viewRenderService, IConverter converter, IEmployeeRepo employeeRepo, IControlGroupRepo controlGroupRepo)
        {
            _headerRepo = dashboardRepository;
            _transactionRepo = saleDetailRepository;
            _ledgerRepo = cashVoucherRepo;
            _itemRepo = itemRepo;
            _masterRepo = masterRepo;
            _mapper = mapper;
            _viewRenderService = viewRenderService;
            _converter = converter;
            _employeeRepo = employeeRepo;
            _controlGroupRepo = controlGroupRepo;
        }

        public async Task<List<Repository.Header>> CustomerReport(DateTime From, DateTime To, string SaleType, string Branch, string Search)
        {
            return await _headerRepo.CustomerReport(From, To, SaleType, Branch, Search);
        }
        public async Task<List<RepeatedMobileNumberReportVM>> CustomerReportWithRepeatedMobileNumber(DateTime From, DateTime To, string SaleType, string Branch, string Search, char Status)
        {
            return await _headerRepo.CustomerReportWithRepeatedMobileNumber(From, To, SaleType, Branch, Search, Status);
        }

        public async Task<List<SaleVM>> CategoriesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? CapacityCode, string? SeriesCode)
        {
            var _result = await _transactionRepo.CategoriesSale(From, To, BranchCode, SaleType, Count, RateType, CompanyCode, CustomerCode, Search, CategoryCode, CapacityCode, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToList(); // Remove Sale Having Zero Quantity due to Sale Return
        }

        public async Task<List<SaleVM>> BranchWiseSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode)
        {
            var _result = await _transactionRepo.BranchWiseSaleWithFixAndLockRate(From, To, BranchCode, SaleType, Count, RateType, CompanyCode, CustomerCode, Search, CategoryCode, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList();
        }

        public async Task<List<SaleVM>> CategoriesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode)
        {
            var _result = await _transactionRepo.CategoriesSaleWithFixAndLockRate(From, To, BranchCode, SaleType, Count, RateType, CompanyCode, CustomerCode, Search, CategoryCode, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList();
        }

        public async Task<List<YearlyItemSaleComparisonReportVM>> CategoriesSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM)
        {
            var _result = await _transactionRepo.CategoriesSale(comparisonQueryVM.CurrentFrom, comparisonQueryVM.CurrentTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.RateType, comparisonQueryVM.CompanyCode, comparisonQueryVM.CustomerCode, comparisonQueryVM.Search, comparisonQueryVM.CategoryCode, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _currentYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            _result = await _transactionRepo.CategoriesSale(comparisonQueryVM.PreviousFrom, comparisonQueryVM.PreviousTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.RateType, comparisonQueryVM.CompanyCode, comparisonQueryVM.CustomerCode, comparisonQueryVM.Search, comparisonQueryVM.CategoryCode, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _previousYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            List<YearlyItemSaleComparisonReportVM> report = new List<YearlyItemSaleComparisonReportVM>();

            foreach (var item in _currentYearResult.Values)
            {
                YearlyItemSaleComparisonReportVM row = new();

                row.Code = item.Code;
                row.Name = item.Name;

                row.CurrentQuantity = item.Count;
                row.CurrentAmount = item.Total;

                if (item.Code != null && _previousYearResult.ContainsKey(item.Code))
                {
                    row.PreviousQuantity = _previousYearResult[item.Code].Count;
                    row.PreviousAmount = _previousYearResult[item.Code].Total;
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

        public async Task<List<SaleVM>> CompaniesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode)
        {
            var _result = await _transactionRepo.CompaniesSale(From, To, BranchCode, SaleType, Count, CategoryCode, RateType, CustomerCode, Search, CompanyCode, CapacityCode, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToList(); // Remove Sale Having Zero Quantity due to Sale Return
        }

        public async Task<List<SaleVM>> CompaniesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? SeriesCode)
        {
            var _result = await _transactionRepo.CompaniesSaleWithFixAndLockRate(From, To, BranchCode, SaleType, Count, CategoryCode, RateType, CustomerCode, Search, CompanyCode, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList();
        }

        public async Task<List<YearlyItemSaleComparisonReportVM>> CompaniesSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM)
        {
            var _result = await _transactionRepo.CompaniesSale(comparisonQueryVM.CurrentFrom, comparisonQueryVM.CurrentTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.CategoryCode, comparisonQueryVM.RateType, comparisonQueryVM.CustomerCode, comparisonQueryVM.Search, comparisonQueryVM.CompanyCode, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _currentYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            _result = await _transactionRepo.CompaniesSale(comparisonQueryVM.PreviousFrom, comparisonQueryVM.PreviousTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.CategoryCode, comparisonQueryVM.RateType, comparisonQueryVM.CustomerCode, comparisonQueryVM.Search, comparisonQueryVM.CompanyCode, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _previousYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            List<YearlyItemSaleComparisonReportVM> report = new List<YearlyItemSaleComparisonReportVM>();

            foreach (var item in _currentYearResult.Values)
            {
                YearlyItemSaleComparisonReportVM row = new();

                row.Code = item.Code;
                row.Name = item.Name;

                row.CurrentQuantity = item.Count;
                row.CurrentAmount = item.Total;

                if (item.Code != null && _previousYearResult.ContainsKey(item.Code))
                {
                    row.PreviousQuantity = _previousYearResult[item.Code].Count;
                    row.PreviousAmount = _previousYearResult[item.Code].Total;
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
        public async Task<List<YearlyItemSaleComparisonReportVM>> BranchSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM)
        {
            var _result = await _transactionRepo.BranchesSale(comparisonQueryVM.CurrentFrom, comparisonQueryVM.CurrentTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.CategoryCode, comparisonQueryVM.RateType, comparisonQueryVM.CustomerCode, comparisonQueryVM.Search, comparisonQueryVM.CompanyCode, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _currentYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            _result = await _transactionRepo.BranchesSale(comparisonQueryVM.PreviousFrom, comparisonQueryVM.PreviousTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.CategoryCode, comparisonQueryVM.RateType, comparisonQueryVM.CustomerCode, comparisonQueryVM.Search, comparisonQueryVM.CompanyCode, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _previousYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            List<YearlyItemSaleComparisonReportVM> report = new List<YearlyItemSaleComparisonReportVM>();

            var _branchCodes = _currentYearResult.Keys.Union(_previousYearResult.Keys);

            foreach (var _branchCode in _branchCodes)
            {
                var _current = _currentYearResult.ContainsKey(_branchCode) ? _currentYearResult[_branchCode] : null;
                var _previous = _previousYearResult.ContainsKey(_branchCode) ? _previousYearResult[_branchCode] : null;

                YearlyItemSaleComparisonReportVM row = new();

                row.Code = _current?.Code ?? _previous?.Code;
                row.Name = _current?.Name ?? _previous?.Name;

                row.CurrentQuantity = _current?.Count ?? 0;
                row.CurrentAmount = _current?.Total ?? 0;

                row.PreviousQuantity = _previous?.Count ?? 0;
                row.PreviousAmount = _previous?.Total ?? 0;

                report.Add(row);
            }

            return report;
        }


        public async Task<List<SaleVM>> ItemSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? CapacityCode, string? SeriesCode)
        {
            var _result = await _transactionRepo.ItemSale(From, To, BranchCode, SaleType, Count, CategoryCode, CompanyCode, RateType, Search, CapacityCode, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToList(); // Remove Sale Having Zero Quantity due to Sale Return
        }

        public async Task<List<SaleVM>> ItemSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? SeriesCode)
        {
            var _result = await _transactionRepo.ItemSaleWithFixAndLockRate(From, To, BranchCode, SaleType, Count, CategoryCode, CompanyCode, RateType, Search, SeriesCode);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList(); // Remove Sale Having Zero Quantity due to Sale Return
        }


        public async Task<List<SaleVM>> BranchWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _result = await _transactionRepo.BranchWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList();
        }

        public async Task<List<SaleVM>> CompanyWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _result = await _transactionRepo.CompanyWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList();
        }

        public async Task<List<SaleVM>> CategoryWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var _result = await _transactionRepo.CategoryWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
            return _result.Where(x => !(x.Count == 0 && x.Total == 0)).ToList();
        }

        public async Task<List<dynamic>> SaleWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            return await _transactionRepo.SaleWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
        }


        public async Task<List<YearlyItemSaleComparisonReportVM>> ItemSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM)
        {
            var _result = await _transactionRepo.ItemSale(comparisonQueryVM.CurrentFrom, comparisonQueryVM.CurrentTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.CategoryCode, comparisonQueryVM.CompanyCode, comparisonQueryVM.RateType, comparisonQueryVM.Search, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _currentYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            _result = await _transactionRepo.ItemSale(comparisonQueryVM.PreviousFrom, comparisonQueryVM.PreviousTo, comparisonQueryVM.BranchCode, comparisonQueryVM.SaleType, comparisonQueryVM.Count, comparisonQueryVM.CategoryCode, comparisonQueryVM.CompanyCode, comparisonQueryVM.RateType, comparisonQueryVM.Search, Constants.ALLDATA, comparisonQueryVM.SeriesCode);
            var _previousYearResult = _result.Where(x => !(x.Count == 0 && x.Count3 == 0 && x.Total == 0)).ToDictionary(x => x.Code + ""); // Remove Sale Having Zero Quantity due to Sale Return

            List<YearlyItemSaleComparisonReportVM> report = new List<YearlyItemSaleComparisonReportVM>();

            foreach (var item in _currentYearResult.Values)
            {
                YearlyItemSaleComparisonReportVM row = new();

                row.Code = item.Code;
                row.Name = item.Name;

                row.CurrentQuantity = item.Count;
                row.CurrentAmount = item.Total;

                if (item.Code != null && _previousYearResult.ContainsKey(item.Code))
                {
                    row.PreviousQuantity = _previousYearResult[item.Code].Count;
                    row.PreviousAmount = _previousYearResult[item.Code].Total;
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

        public async Task<List<ItemSaleReportVM>> ItemSaleReport(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            return await _transactionRepo.ItemSaleReport(From, To, BranchCode, SaleType, ItemFilter, Search);
        }

        public async Task<List<ItemSaleReportVM>> ItemSaleReportGroupByBranch(DateTime From, DateTime To, string SaleType, string ItemFilter, string Search)
        {
            return await _transactionRepo.ItemSaleReportGroupByBranch(From, To, SaleType, ItemFilter, Search);
        }

        public async Task<List<ItemSaleReportVM>> ItemSaleReportGroupBySaleMan(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            return await _transactionRepo.ItemSaleReportGroupBySaleMan(From, To, BranchCode, SaleType, ItemFilter, Search);
        }

        public async Task<dynamic> ItemSaleQuantityAmountGraph(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            var _result = await _transactionRepo.ItemSaleQuantityAmountGraph(From, To, BranchCode, SaleType, ItemFilter, Search);
            double[] _amountArray = new double[12];
            int[] _quantityArray = new int[12];

            //Financial Year Month Placements
            //foreach (var item in _result)
            //{
            //    _amountArray[((item.MonthId - 1) + 6) % 12] = item.Amount;
            //    _quantityArray[((item.MonthId - 1) + 6) % 12] = item.Quantity;
            //}

            //Full Year Month Placement
            _result = _result.OrderBy(x => x.MonthId).ToList();
            foreach (var item in _result)
            {
                _amountArray[item.MonthId - 1] = item.Amount;
                _quantityArray[item.MonthId - 1] = item.Quantity;
            }

            return new
            {
                AmountArray = _amountArray,
                TotalAmount = _amountArray.Sum(),
                QuantityArray = _quantityArray,
                TotalQuantity = _quantityArray.Sum()
            };
        }

        #region CashVoucher 
        public async Task<dynamic> PaymentAndCollectionVoucherDetail(DateTime From, DateTime To, string BranchCode, string Type)
        {
            return await _ledgerRepo.PaymentAndCollectionVoucherDetail(From, To, BranchCode, Type);
        }

        public async Task<dynamic> PaymentAndCollectionGroupByCodeWithBalance(DateTime From, DateTime To, string BranchCode, string Type, string FinancialYear)
        {
            return await _ledgerRepo.PaymentAndCollectionGroupByCodeWithBalance(From, To, BranchCode, Type, FinancialYear);
        }
        #endregion

        public async Task<List<LedgerVM>> GeneralLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TRNType)
        {
            if (string.Equals(TRNType, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                var _openingBalance = await _ledgerRepo.CalculateOpeningBalance(From, BranchCode, AccountCode, FinancialYear);

                List<LedgerVM> _ledger = new List<LedgerVM>
                {
                    new LedgerVM { DateTime = null,Type = TransactionType.OPN, Description = Common.Constants.OPENING_BALANCE, Balance = _openingBalance, Credit = 0, Debit = 0 }
                };

                _ledger.AddRange(await _ledgerRepo.GetLedgers(From, To, BranchCode, AccountCode, FinancialYear));

                double _runningBalance = _openingBalance;
                for (int i = 1; i < _ledger.Count; i++)
                {
                    _ledger[i].Balance = _runningBalance + (_ledger[i].Debit - _ledger[i].Credit);
                    _runningBalance = (double)_ledger[i].Balance;
                }

                return _ledger;
            }
            else
            {
                List<LedgerVM> _ledger = new List<LedgerVM>();
                var _allTransactions = await _ledgerRepo.GetLedgers(From, To, BranchCode, AccountCode, FinancialYear);
                foreach (var item in _allTransactions)
                {
                    if (TRNType.ToUpper().Contains(item.Type.ToUpper()))
                    {
                        _ledger.Add(item);
                    }
                }
                return _ledger;
            }
        }

        public async Task<List<ItemHistoryBySerialNumberVM>> GetItemHistoryBySerialNumber(DateTime? From, DateTime? To, string BranchCode, string StoreCode, string SerialNumber, string SearchType)
        {
            return await _ledgerRepo.GetItemHistoryBySerialNumber(From, To, BranchCode, StoreCode, SerialNumber, SearchType);
        }

        public async Task<List<SalaryLedgerReportVM>> GetSalaryLedgers(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType)
        {
            return await _ledgerRepo.GetSalaryLedgers(From, To, BranchCode, EmployeeCode, SalaryType);
        }

        public async Task<List<SalaryLedgerReportVM>> GetSalarySummary(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType, string EmployeeType)
        {
            return await _ledgerRepo.GetSalarySummary(From, To, BranchCode, EmployeeCode, SalaryType, EmployeeType);
        }

        public async Task<List<SalaryDetailLedgerSummaryVM>> GetSalarySummary_GroupByCNIC(DateTime From, DateTime To, string EmployeeName)
        {
            return await _ledgerRepo.GetSalarySummary_GroupByCNIC(From, To, EmployeeName);
        }
        public async Task<List<SalaryDetailLedgerSummaryVM>> GetSalaryDetail_ByCNIC(DateTime From, DateTime To, string employeeCNIC)
        {
            return await _ledgerRepo.GetSalaryDetail_ByCNIC(From, To, employeeCNIC);
        }

        public async Task<dynamic> GetSalarySummary_GroupByCNIC_ExcelData(DateTime From, DateTime To, string EmployeeName)
        {
            return await _ledgerRepo.GetSalarySummary_GroupByCNIC_ExcelData(From, To, EmployeeName);
        }


        public async Task<List<LedgerVM>> ControlLedger(DateTime From, DateTime To, string BranchCode, string ControlCode, string FinancialYear, string TRNType)
        {
            return await ControlCodesLedger(From, To, BranchCode, SplitCodes(ControlCode), FinancialYear, TRNType);
        }

        public async Task<List<LedgerVM>> ControlLedgerDetail(DateTime From, DateTime To, string BranchCode, string ControlCode, string FinancialYear, string TRNType)
        {
            return await ControlCodesLedgerDetail(From, To, BranchCode, SplitCodes(ControlCode), FinancialYear, TRNType);
        }

        /// <summary>
        /// Control Group Ledger (STM-1431): the Control Ledger of every control code in the chosen groups.
        /// </summary>
        public async Task<List<LedgerVM>> ControlGroupLedger(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TRNType)
        {
            return await ControlCodesLedger(From, To, BranchCode, await ControlCodesOfGroups(ControlGroupCode), FinancialYear, TRNType);
        }

        /// <summary>
        /// Control Group Detail Ledger (STM-1431): the Control Detail Ledger of every control code in the chosen groups.
        /// </summary>
        public async Task<List<LedgerVM>> ControlGroupLedgerDetail(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TRNType)
        {
            return await ControlCodesLedgerDetail(From, To, BranchCode, await ControlCodesOfGroups(ControlGroupCode), FinancialYear, TRNType);
        }

        private static string[] SplitCodes(string? codes)
        {
            return (codes ?? string.Empty)
                   .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                   .Distinct()
                   .ToArray();
        }

        private async Task<string[]> ControlCodesOfGroups(string? controlGroupCode)
        {
            var _groups = SplitCodes(controlGroupCode);

            if (_groups.Length == 0)
                throw new Exception("Select a Control Group.");

            var _codes = await _controlGroupRepo.GetControlCodesOfGroups(_groups);

            if (_codes.Length == 0)
                throw new Exception("The selected Control Group has no Control Codes.");

            return _codes;
        }

        /// <summary>
        /// Ledger lines of the accounts under these control codes. "ALL" = opening row + every entry with a
        /// running balance; a type list = only those types, no opening and no balance.
        /// </summary>
        private async Task<List<LedgerVM>> ControlCodesLedger(DateTime From, DateTime To, string BranchCode, string[] ControlCodes, string FinancialYear, string TRNType)
        {
            var _all = string.Equals(TRNType, "ALL", StringComparison.OrdinalIgnoreCase);
            var _entries = await _ledgerRepo.GetLedgersUsingControlCode(From, To, BranchCode, ControlCodes, FinancialYear);

            if (!_all)
                return _entries.Where(x => TRNType.ToUpper().Contains(x.Type.ToUpper())).ToList();

            var _openingBalance = await _ledgerRepo.CalculateOpeningBalanceUsingControlCode(From, BranchCode, ControlCodes, FinancialYear);

            var _ledger = new List<LedgerVM>
            {
                new LedgerVM { DateTime = null, Type = TransactionType.OPN, Description = Common.Constants.OPENING_BALANCE, Balance = _openingBalance, Credit = 0, Debit = 0 }
            };

            _ledger.AddRange(_entries);

            var _runningBalance = _openingBalance;
            for (int i = 1; i < _ledger.Count; i++)
            {
                _ledger[i].Balance = _runningBalance + (_ledger[i].Debit - _ledger[i].Credit);
                _runningBalance = (double)_ledger[i].Balance;
            }

            return _ledger;
        }

        /// <summary>
        /// Supplier style ledger: stock documents (REC/ISS/INV/SRN/BIL/PRN) show their item lines, BPV shows
        /// the net amount and its tax as two lines, everything else shows the ledger line. Item lines are
        /// looked up by document (number + type) instead of scanning the whole list for every entry.
        /// </summary>
        private async Task<List<LedgerVM>> ControlCodesLedgerDetail(DateTime From, DateTime To, string BranchCode, string[] ControlCodes, string FinancialYear, string TRNType)
        {
            var _all = string.Equals(TRNType, "ALL", StringComparison.OrdinalIgnoreCase);
            var _stockTypes = new[] { TransactionType.REC, TransactionType.ISS, TransactionType.INV, TransactionType.SRN, TransactionType.BIL, TransactionType.PRN };

            var _itemLines = (await _ledgerRepo.GetItemLinesUsingControlCode(From, To, BranchCode, ControlCodes))
                             .ToLookup(x => (x.TransactionNumber, x.Type));

            var _allLedger = await _ledgerRepo.GetLedgersUsingControlCode(From, To, BranchCode, ControlCodes, FinancialYear);

            var _supplierLedger = new List<LedgerVM>();
            double _openingBalance = 0;

            if (_all)
            {
                _openingBalance = await _ledgerRepo.CalculateOpeningBalanceUsingControlCode(From, BranchCode, ControlCodes, FinancialYear);
                _supplierLedger.Add(new LedgerVM { DateTime = DateTime.MinValue, Type = TransactionType.OPN, Description = Common.Constants.OPENING_BALANCE, Balance = _openingBalance, Credit = 0, Debit = 0, Quantity = 0 });
            }

            foreach (var _entry in _allLedger)
            {
                if (!_all && !TRNType.ToUpper().Contains(_entry.Type.ToUpper()))
                    continue;

                if (_stockTypes.Any(t => _entry.Type.Contains(t)))
                {
                    _supplierLedger.AddRange(_itemLines[(_entry.TransactionNumber, _entry.Type)]);
                }
                else if (_entry.Type.ToUpper() == TransactionType.BPV)
                {
                    //Net Amount Entry
                    _supplierLedger.Add(new LedgerVM
                    {
                        DateTime = _entry.DateTime,
                        AccountCode = _entry.AccountCode,
                        ControlCode = _entry.ControlCode,
                        Reference = _entry.Reference,
                        TransactionNumber = _entry.TransactionNumber,
                        Type = _entry.Type,
                        Description = _entry.Description,
                        Debit = _entry.NetAmount,
                        Credit = _entry.Credit,
                        Balance = 0,
                    });

                    if (_entry.TaxAmount > 0)
                    {
                        //Tax Amount Entry
                        _supplierLedger.Add(new LedgerVM
                        {
                            DateTime = _entry.DateTime,
                            AccountCode = _entry.AccountCode,
                            ControlCode = _entry.ControlCode,
                            Reference = _entry.Reference,
                            TransactionNumber = _entry.TransactionNumber,
                            Type = _entry.Type,
                            Description = _entry.Description + " - TAX",
                            Debit = _entry.TaxAmount,
                            Credit = _entry.Credit,
                            Balance = 0,
                        });
                    }
                }
                else
                {
                    _supplierLedger.Add(_entry);
                }
            }

            _supplierLedger = _supplierLedger
                              .OrderBy(x => x.DateTime.Value.Date)
                              .ThenBy(x => x.Reference)
                              .ToList();

            if (_all)
            {
                var _runningBalance = _openingBalance;
                for (int i = 1; i < _supplierLedger.Count; i++)
                {
                    _supplierLedger[i].Balance = _runningBalance + (_supplierLedger[i].Debit - _supplierLedger[i].Credit);
                    _runningBalance = (double)_supplierLedger[i].Balance;
                }
            }

            return _supplierLedger;
        }

        public async Task<List<BankRegisterVM>> BankRegister(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TRNType)
        {
            if (string.Equals(TRNType, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                var _openingBalance = await _ledgerRepo.CalculateOpeningBalance(From, BranchCode, AccountCode, FinancialYear);

                List<BankRegisterVM> _bankRegister = new List<BankRegisterVM>
                {
                    new BankRegisterVM { DateTime = null,Type = TransactionType.OPN, Description = Common.Constants.OPENING_BALANCE, Balance = _openingBalance, Credit = 0, Debit = 0 }
                };

                _bankRegister.AddRange(await _ledgerRepo.GetBankLedger(From, To, BranchCode, AccountCode, FinancialYear));

                double _runningBalance = _openingBalance;
                for (int i = 1; i < _bankRegister.Count; i++)
                {
                    _bankRegister[i].Balance = _runningBalance + (_bankRegister[i].Debit - _bankRegister[i].Credit);
                    _runningBalance = (double)_bankRegister[i].Balance;
                }
                return _bankRegister;
            }
            else
            {
                List<BankRegisterVM> _bankRegister = new List<BankRegisterVM>();
                var _allTransactions = await _ledgerRepo.GetBankLedger(From, To, BranchCode, AccountCode, FinancialYear);
                foreach (var item in _allTransactions)
                {
                    if (TRNType.ToUpper().Contains(item.Type.ToUpper()))
                    {
                        _bankRegister.Add(item);
                    }
                }
                return _bankRegister;
            }
        }


        public async Task<List<LedgerVM>> SupplierLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TRNType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (string.Equals(TRNType, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                var _openingBalance = await _ledgerRepo.CalculateOpeningBalance(From, BranchCode, AccountCode, FinancialYear);

                List<LedgerVM> _supplierLedger = new List<LedgerVM>
                {
                    new LedgerVM { DateTime = DateTime.MinValue, Type = TransactionType.OPN, Description = Common.Constants.OPENING_BALANCE, Balance = _openingBalance, Credit = 0, Debit = 0, Quantity = 0 }
                };

                var _allTransactions = await (await _transactionRepo.GetAll())
                                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.CompanyCode == BranchCode && x.ReferenceCode == AccountCode && (x.Type == TransactionType.REC || x.Type == TransactionType.ISS || x.Type == TransactionType.INV || x.Type == TransactionType.SRN || x.Type == TransactionType.BIL || x.Type == TransactionType.PRN))
                                        .Select(x => new LedgerVM
                                        {
                                            DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                            Reference = x.TransactionNumber + _Converter.TypeConverter(x.Type),
                                            TransactionNumber = x.TransactionNumber,
                                            Type = x.Type,
                                            Description = x.Item.ItemDescription,
                                            Debit = x.DebitAmount,
                                            Credit = x.CreditAmount,
                                            Balance = 0,
                                            Quantity = x.Quantity,

                                            CategoryName = x.Item.Category.Description.Trim(),
                                            GstInvoiceNumber = x.Header.GSTInv,
                                            GstInvoiceDate = x.Header.InvDate,
                                            ReferenceOrDo = x.Header.ReferenceDescription,
                                        })
                                        .ToListAsync();

                var _allLedger = await _ledgerRepo.GetLedgers(From, To, BranchCode, AccountCode, FinancialYear);
                //Fill the supplier ledger
                for (int i = 0; i < _allLedger.Count; i++)
                {
                    if (_allLedger[i].Type.Contains(TransactionType.REC) || _allLedger[i].Type.Contains(TransactionType.ISS) || _allLedger[i].Type.Contains(TransactionType.INV) || _allLedger[i].Type.Contains(TransactionType.SRN) || _allLedger[i].Type.Contains(TransactionType.BIL) || _allLedger[i].Type.Contains(TransactionType.PRN))
                    {
                        //Insert Data at Last Index
                        _supplierLedger.InsertRange(_supplierLedger.Count, _allTransactions.Where(x => x.TransactionNumber == _allLedger[i].TransactionNumber && x.Type == _allLedger[i].Type));
                    }
                    else
                    {
                        if (_allLedger[i].Type.ToUpper() == TransactionType.BPV)
                        {
                            //Net Amount Entry
                            _supplierLedger.Add(new LedgerVM
                            {
                                DateTime = _allLedger[i].DateTime,
                                Reference = _allLedger[i].Reference,
                                TransactionNumber = _allLedger[i].TransactionNumber,
                                Type = _allLedger[i].Type,
                                Description = _allLedger[i].Description,
                                Debit = _allLedger[i].NetAmount,
                                Credit = _allLedger[i].Credit,
                                Balance = 0,
                            });

                            //Tax Amount Entry
                            _supplierLedger.Add(new LedgerVM
                            {
                                DateTime = _allLedger[i].DateTime,
                                Reference = _allLedger[i].Reference,
                                TransactionNumber = _allLedger[i].TransactionNumber,
                                Type = _allLedger[i].Type,
                                Description = _allLedger[i].Description + " - TAX",
                                Debit = _allLedger[i].TaxAmount,
                                Credit = _allLedger[i].Credit,
                                Balance = 0,
                            });
                        }
                        else
                        {
                            _supplierLedger.Add(_allLedger[i]);
                        }
                    }
                }

                _supplierLedger = _supplierLedger
                                                .OrderBy(x => x.DateTime.Value.Date)
                                                .ThenBy(x => x.Reference)
                                                .ToList();

                double _runningBalance = _openingBalance;
                for (int i = 1; i < _supplierLedger.Count; i++)
                {
                    _supplierLedger[i].Balance = _runningBalance + (_supplierLedger[i].Debit - _supplierLedger[i].Credit);
                    _runningBalance = (double)_supplierLedger[i].Balance;
                }

                return _supplierLedger;
            }
            else
            {
                List<LedgerVM> _supplierLedger = new List<LedgerVM>();

                var _allTransactions = await (await _transactionRepo.GetAll())
                                       .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.CompanyCode == BranchCode && x.ReferenceCode == AccountCode && (x.Type == TransactionType.REC || x.Type == TransactionType.ISS || x.Type == TransactionType.INV || x.Type == TransactionType.SRN || x.Type == TransactionType.BIL || x.Type == TransactionType.PRN))
                                       .Select(x => new LedgerVM
                                       {
                                           DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                           Reference = x.TransactionNumber + _Converter.TypeConverter(x.Type),
                                           TransactionNumber = x.TransactionNumber,
                                           Type = x.Type,
                                           Description = x.Item.ItemDescription,
                                           Debit = x.DebitAmount,
                                           Credit = x.CreditAmount,
                                           Balance = 0,
                                           Quantity = x.Quantity,

                                           CategoryName = x.Item.Category.Description.Trim(),
                                           GstInvoiceNumber = x.Header.GSTInv,
                                           GstInvoiceDate = x.Header.InvDate,
                                           ReferenceOrDo = x.Header.ReferenceDescription,
                                       })
                                       .ToListAsync();

                var _allLedger = await _ledgerRepo.GetLedgers(From, To, BranchCode, AccountCode, FinancialYear);
                //Fill the supplier ledger
                for (int i = 0; i < _allLedger.Count; i++)
                {
                    if (_allLedger[i].Type.Contains(TransactionType.REC) || _allLedger[i].Type.Contains(TransactionType.ISS) || _allLedger[i].Type.Contains(TransactionType.INV) || _allLedger[i].Type.Contains(TransactionType.SRN) || _allLedger[i].Type.Contains(TransactionType.BIL) || _allLedger[i].Type.Contains(TransactionType.PRN))
                    {
                        if (TRNType.ToUpper().Contains(_allLedger[i].Type.ToUpper()))
                        {
                            //Insert Data at Last Index
                            _supplierLedger.InsertRange(_supplierLedger.Count, _allTransactions.Where(x => x.TransactionNumber == _allLedger[i].TransactionNumber && x.Type == _allLedger[i].Type));
                        }
                    }
                    else
                    {
                        if (TRNType.ToUpper().Contains(_allLedger[i].Type.ToUpper()))
                        {
                            if (_allLedger[i].Type.ToUpper() == TransactionType.BPV)
                            {
                                //Net Amount Entry
                                _supplierLedger.Add(new LedgerVM
                                {
                                    DateTime = _allLedger[i].DateTime,
                                    Reference = _allLedger[i].Reference,
                                    TransactionNumber = _allLedger[i].TransactionNumber,
                                    Type = _allLedger[i].Type,
                                    Description = _allLedger[i].Description,
                                    Debit = _allLedger[i].NetAmount,
                                    Credit = _allLedger[i].Credit,
                                    Balance = 0,
                                });

                                //Tax Amount Entry
                                _supplierLedger.Add(new LedgerVM
                                {
                                    DateTime = _allLedger[i].DateTime,
                                    Reference = _allLedger[i].Reference,
                                    TransactionNumber = _allLedger[i].TransactionNumber,
                                    Type = _allLedger[i].Type,
                                    Description = _allLedger[i].Description + " - TAX",
                                    Debit = _allLedger[i].TaxAmount,
                                    Credit = _allLedger[i].Credit,
                                    Balance = 0,
                                });
                            }
                            else
                            {
                                _supplierLedger.Add(_allLedger[i]);
                            }
                        }
                    }
                }

                return _supplierLedger
                                    .OrderBy(x => x.DateTime.Value.Date)
                                    .ThenBy(x => x.Reference)
                                    .ToList();
            }
        }

        public async Task<List<ItemLedgerVM>> ItemLedger(DateTime From, DateTime To, string BranchCode, string StoreCode, string ItemCode, string _TransactionType, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Pre-calculate date range in UTC (IMPORTANT)
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            // Calculate the opening balance for a specific item based on parameters
            var _openingBalance = await _itemRepo.CalculateItemOpeningBalanceOfBranch(From, BranchCode, StoreCode, ItemCode, FinancialYear);

            // Initialize a ledger list and add the opening balance as the first entry
            List<ItemLedgerVM> _ledger = new List<ItemLedgerVM>
            {
                new ItemLedgerVM { DateTime = null,  Type = TransactionType.OPN, Description = Constants.OPENING_BALANCE, Balance = _openingBalance }
            };

            // Retrieve transactions based on specific criteria and populate the ledger
            _ledger.AddRange(await (await _transactionRepo.GetAll())
                                    .FromDate(FinancialYear)
                                    .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode && x.ItemCode == ItemCode && x.TransactionStatus != TransactionStatus.PENDING)
                                    .WhereIf(StoreCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(StoreCode), x => x.StoreCode == StoreCode)
                                    .WhereIf(_TransactionType.ToUpper() != Constants.ALLDATA, x => _TransactionType.ToUpper().Contains(x.Type.ToUpper()))
                                    .GroupJoin(
                                        await _masterRepo.Get(),
                                        transaction => new { ac = transaction.ReferenceCode, cc = transaction.CompanyCode },
                                        master => new { ac = master.AccountCode, cc = master.BranchCode },
                                        (transaction, masters) => new { transaction, masters }
                                    )
                                    .SelectMany(
                                        x => x.masters.DefaultIfEmpty(),
                                        (x, master) => new ItemLedgerVM
                                        {
                                            DateTime = x.transaction.TransactionDate.AddHours(_utcTimeOffset),
                                            Reference = x.transaction.TransactionNumber + _Converter.TypeConverter(x.transaction.Type),
                                            GRNNumber = x.transaction.Header.GRNNumber,
                                            TransactionNumber = x.transaction.TransactionNumber,
                                            Type = x.transaction.Type,
                                            StoreCode = x.transaction.StoreCode,
                                            StoreName = x.transaction.Store.Description,
                                            Description = ((x.transaction.Type == TransactionType.REC || x.transaction.Type == TransactionType.ISS || x.transaction.Type == TransactionType.BIL || x.transaction.Type == TransactionType.PRN) ? master.AccountDescription ?? "" : (x.transaction.Type == TransactionType.MOV ? x.transaction.Item.ItemDescription : "")),
                                            Purchase = x.transaction.Type == TransactionType.BIL ? x.transaction.Quantity : 0,
                                            PurchaseReturn = x.transaction.Type == TransactionType.PRN ? x.transaction.Quantity : 0,
                                            Issue = x.transaction.Type == TransactionType.ISS ? x.transaction.Quantity : 0,
                                            Receive = x.transaction.Type == TransactionType.REC ? x.transaction.Quantity : 0,
                                            Sale = x.transaction.Type == TransactionType.INV ? x.transaction.Quantity : 0,
                                            SaleReturn = x.transaction.Type == TransactionType.SRN ? x.transaction.Quantity : 0,
                                            MovementIss = (x.transaction.Type == TransactionType.MOV && x.transaction.Quantity < 0) ? -x.transaction.Quantity : 0, //Multiply by -1 to make it positive
                                            MovementRec = (x.transaction.Type == TransactionType.MOV && x.transaction.Quantity > 0) ? x.transaction.Quantity : 0,
                                            Balance = 0,
                                        }
                                    )
                                .ToListAsync());


            //_ledger.AddRange(await (await _transactionRepo.GetAll())
            //                        .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.CompanyCode == BranchCode && x.ItemCode == ItemCode)
            //                        .WhereIf(StoreCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(StoreCode), x => x.StoreCode == StoreCode)
            //                        .WhereIf(_TransactionType.ToUpper() != Constants.ALLDATA, x => _TransactionType.ToUpper().Contains(x.Type.ToUpper()))
            //                        .Join(await _masterRepo.Get(), Transactions => new { ac = Transactions.ReferenceCode, cc = Transactions.CompanyCode }, Masters => new { ac = Masters.AccountCode, cc = Masters.BranchCode }, (Transactions, Masters) => new { Transactions, Masters })
            //                        .Select(x => new ItemLedgerVM
            //                        {
            //                            DateTime = x.Transactions.TransactionDate,
            //                            Reference = x.Transactions.TransactionNumber + _Converter.TypeConverter(x.Transactions.Type),
            //                            TransactionNumber = x.Transactions.TransactionNumber,
            //                            Type = x.Transactions.Type,
            //                            StoreCode = x.Transactions.StoreCode,
            //                            Description = (x.Transactions.Type == TransactionType.REC || x.Transactions.Type == TransactionType.ISS || x.Transactions.Type == TransactionType.BIL || x.Transactions.Type == TransactionType.PRN) ? x.Masters.AccountDescription : "",
            //                            Purchase = x.Transactions.Type == TransactionType.BIL ? x.Transactions.Quantity : 0,
            //                            PurchaseReturn = x.Transactions.Type == TransactionType.PRN ? x.Transactions.Quantity : 0,
            //                            Issue = x.Transactions.Type == TransactionType.ISS ? x.Transactions.Quantity : 0,
            //                            Receive = x.Transactions.Type == TransactionType.REC ? x.Transactions.Quantity : 0,
            //                            Sale = x.Transactions.Type == TransactionType.INV ? x.Transactions.Quantity : 0,
            //                            SaleReturn = x.Transactions.Type == TransactionType.SRN ? x.Transactions.Quantity : 0,
            //                            Balance = 0,
            //                        })
            //                        .ToListAsync());

            // Retrieve all transaction headers meeting specific criteria and create a dictionary
            var _allTransactionHeaders = await (await _headerRepo.GetAll())
                                    .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.BranchCode == BranchCode && (x.Type == TransactionType.INV || x.Type == TransactionType.SRN))
                                    .Select(x => new ItemLedgerVM
                                    {
                                        TransactionNumber = x.TransactionNumber,
                                        Type = x.Type,
                                        Description = x.CustomerName,
                                        AccountCode = x.ReferenceCode,
                                    })

                                    .ToDictionaryAsync(x => x.TransactionNumber + x.Type);
            // Order the ledger by DateTime
            _ledger = _ledger.OrderBy(x => x.DateTime).ToList();

            // Calculate running balance based on transaction types and update ledger balances
            double _runningBalance = _openingBalance;
            for (int i = 1; i < _ledger.Count; i++)
            {
                if (string.Equals(_TransactionType, Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
                {
                    // Calculate balance based on various transaction types
                    _ledger[i].Balance = _runningBalance + ((_ledger[i].Purchase + _ledger[i].SaleReturn + _ledger[i].Receive + _ledger[i].MovementRec) - (_ledger[i].PurchaseReturn + _ledger[i].Sale + _ledger[i].Issue + _ledger[i].MovementIss));
                    _runningBalance = (double)_ledger[i].Balance;
                }
                // Update descriptions for specific transaction types from the header information
                _ledger[i].Description = (_ledger[i].Type == TransactionType.INV || _ledger[i].Type == TransactionType.SRN) ? _allTransactionHeaders[_ledger[i].TransactionNumber + _ledger[i].Type].Description : _ledger[i].Description;

            }
            // Return the ledger
            return _ledger;
        }

        public async Task<dynamic> SerialNumberLedger(DateTime From, DateTime To, string SerialNumber, string CompanyCode, string CategoryCode)
        {
            return await _transactionRepo.SerialNumberLedger(From, To, SerialNumber, CompanyCode, CategoryCode);
        }
        public async Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates(DateTime ToDate, string FinancialYear, List<string> RequiredItems)
        {
            return await _transactionRepo.CalculateItemsAverageRates(ToDate, FinancialYear, RequiredItems);
        }

        public async Task<List<ItemEvaluationReportVM>> CalculateItemEvaluationReport(ItemEvaluationQueryVM queryVM, Transaction OpeningBalance)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (queryVM.BranchCode != Constants.HEADOFFICE)
                throw new Exception("Only Head Office Code Allowed!");

            //>>>>>>>>>>>>>>>>>>>>>>FOR HEAD OFFICE ONLY<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<

            var _requiredTransactionTypes = new string[] { "REC", "ISS", "BIL", "PRN", "INV", "SRN" };

            // Calculate the opening balance for a specific item based on parameters
            var _openingBalance = OpeningBalance;

            // Initialize a ledger list and add the opening balance as the first entry
            List<ItemEvaluationReportVM> _itemEvaluationReport =
            [
                new ItemEvaluationReportVM { DateTime = null, Rate = queryVM.RateType == RatesCode.PurchaseRate ? _openingBalance.PurchaseRate :
                                                                                                                  _openingBalance.ActualRate,
                                             Type = TransactionType.OPN, Description = Constants.OPENING_BALANCE, Balance = _openingBalance.Quantity, AverageRate = queryVM.RateType == RatesCode.PurchaseRate ?
                                                                                                                                                                    _openingBalance.PurchaseRate :
                                                                                                                                                                    _openingBalance.ActualRate },
                // Retrieve transactions based on specific criteria and populate the ledger
                .. await (await _transactionRepo.GetAll())
                                        .FromDate(queryVM.FinancialYear)
                                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= queryVM.From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= queryVM.To.Date && x.CompanyCode == queryVM.BranchCode && x.ItemCode == queryVM.ItemCode)
                                        .Where(x => _requiredTransactionTypes.Contains(x.Type))
                                        .GroupJoin(
                                            await _masterRepo.Get(),
                                            transaction => new { ac = transaction.ReferenceCode, cc = transaction.CompanyCode },
                                            master => new { ac = master.AccountCode, cc = master.BranchCode },
                                            (transaction, masters) => new { transaction, masters }
                                        )
                                        .SelectMany(
                                            x => x.masters.DefaultIfEmpty(),
                                            (x, master) => new ItemEvaluationReportVM
                                            {
                                                Id = x.transaction.Id,
                                                DateTime = x.transaction.TransactionDate.AddHours(_utcTimeOffset),
                                                TransactionNumber = x.transaction.TransactionNumber,
                                                Rate = (x.transaction.Type == TransactionType.BIL) ?
                                                                                                    (queryVM.RateType == RatesCode.PurchaseRate ? x.transaction.PurchaseRate : x.transaction.ActualRate) :
                                                                                                    ((x.transaction.Type == TransactionType.PRN) ?
                                                                                                                                                  x.transaction.PurchaseRate :  x.transaction.SalemanRate),
                                                Type = x.transaction.Type,
                                                //Description = ((x.transaction.Type == TransactionType.REC || x.transaction.Type == TransactionType.ISS || x.transaction.Type == TransactionType.BIL || x.transaction.Type == TransactionType.PRN) ? master.AccountDescription ?? "" : ""),
                                                Description = master.AccountDescription ?? "",
                                                Purchase = x.transaction.Type == TransactionType.BIL ? x.transaction.Quantity : 0,
                                                PurchaseReturn = x.transaction.Type == TransactionType.PRN ? x.transaction.Quantity : 0,
                                                Issue = x.transaction.Type == TransactionType.ISS ? x.transaction.Quantity : 0,
                                                Receive = x.transaction.Type == TransactionType.REC ? x.transaction.Quantity : 0,
                                                Sale = x.transaction.Type == TransactionType.INV ? x.transaction.Quantity : 0,
                                                SaleReturn = x.transaction.Type == TransactionType.SRN ? x.transaction.Quantity : 0,
                                                Quantity = x.transaction.Quantity,
                                                Balance = 0,
                                            }
                                        )
                                    .ToListAsync(),
            ];

            // Order the ledger by DateTime
            _itemEvaluationReport = _itemEvaluationReport
                                                        .OrderBy(x => x.DateTime)
                                                        .ThenBy(x => x.Id) // Order on Id, if Date is same
                                                        .ToList();

            // Calculate running balance based on transaction types and update ledger balances
            double _runningBalance = _openingBalance.Quantity;
            double _runningAverageRateAmount = _itemEvaluationReport.FirstOrDefault().AverageRate * _openingBalance.Quantity ?? 0;
            double _tempAverageRate = queryVM.RateType == RatesCode.PurchaseRate ? _openingBalance.PurchaseRate : _openingBalance.ActualRate ?? 0;
            for (int i = 1; i < _itemEvaluationReport.Count; i++)
            {
                // Calculate balance based on various transaction types
                _itemEvaluationReport[i].Balance = _runningBalance + ((_itemEvaluationReport[i].Purchase + _itemEvaluationReport[i].SaleReturn + _itemEvaluationReport[i].Receive)
                                                                   - (_itemEvaluationReport[i].PurchaseReturn + _itemEvaluationReport[i].Sale + _itemEvaluationReport[i].Issue));
                _runningBalance = _itemEvaluationReport[i].Balance ?? 0;

                if (_itemEvaluationReport[i].Type == TransactionType.BIL && _runningBalance != 0)
                {
                    _itemEvaluationReport[i].AverageRate = (_runningAverageRateAmount + (_itemEvaluationReport[i].Rate * _itemEvaluationReport[i].Purchase)) / _runningBalance;
                    _tempAverageRate = _itemEvaluationReport[i].AverageRate ?? 0;
                }
                else
                    _itemEvaluationReport[i].AverageRate = _tempAverageRate;
                _runningAverageRateAmount = _itemEvaluationReport[i].AverageRate * _runningBalance ?? 0;
            }
            return _itemEvaluationReport;
        }

        public async Task<List<ItemEvaluationReportVM>> CalculateItemEvaluationReport_ForBranch(ItemEvaluationQueryVM queryVM, Transaction OpeningBalance)
        {
            if (queryVM.BranchCode == Constants.HEADOFFICE)
                throw new Exception("Only Branch Code Allowed!");

            //>>>>>>>>>>>>>>>>>>>>>>FOR Branch ONLY<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<

            var _requiredTransactionTypes = new string[] { "REC", "ISS", "BIL", "PRN", "INV", "SRN" };

            // Calculate the opening balance for a specific item based on parameters
            var _openingBalance = OpeningBalance;

            // Initialize a ledger list and add the opening balance as the first entry
            List<ItemEvaluationReportVM> _itemEvaluationReport =
            [
                new ItemEvaluationReportVM { DateTime = null, Rate = _openingBalance.PurchaseRate,
                                             Type = TransactionType.OPN, Description = Constants.OPENING_BALANCE, Balance = _openingBalance.Quantity, AverageRate = _openingBalance.PurchaseRate  },

                // Retrieve transactions based on specific criteria and populate the ledger
                .. await (await _transactionRepo.GetAll())
                                        .FromDate(queryVM.FinancialYear)
                                        .Where(x => x.TransactionDate.Date >= queryVM.From.Date && x.TransactionDate.Date <= queryVM.To.Date && x.CompanyCode == queryVM.BranchCode && x.ItemCode == queryVM.ItemCode)
                                        .Where(x => _requiredTransactionTypes.Contains(x.Type))
                                        .GroupJoin(
                                            await _masterRepo.Get(),
                                            transaction => new { ac = transaction.ReferenceCode, cc = transaction.CompanyCode },
                                            master => new { ac = master.AccountCode, cc = master.BranchCode },
                                            (transaction, masters) => new { transaction, masters }
                                        )
                                        .SelectMany(
                                            x => x.masters.DefaultIfEmpty(),
                                            (x, master) => new ItemEvaluationReportVM
                                            {
                                                DateTime = x.transaction.TransactionDate,
                                                TransactionNumber = x.transaction.TransactionNumber,
                                                Rate = (x.transaction.Type == TransactionType.BIL || x.transaction.Type == TransactionType.PRN) ? x.transaction.PurchaseRate :
                                                                                                    ((x.transaction.Type == TransactionType.ISS || x.transaction.Type == TransactionType.REC) ?
                                                                                                                                                  x.transaction.SalemanRate :  x.transaction.SaleRate),
                                                Type = x.transaction.Type,
                                                Description = master.AccountDescription ?? "",
                                                Purchase = x.transaction.Type == TransactionType.BIL ? x.transaction.Quantity : 0,
                                                PurchaseReturn = x.transaction.Type == TransactionType.PRN ? x.transaction.Quantity : 0,
                                                Issue = x.transaction.Type == TransactionType.ISS ? x.transaction.Quantity : 0,
                                                Receive = x.transaction.Type == TransactionType.REC ? x.transaction.Quantity : 0,
                                                Sale = x.transaction.Type == TransactionType.INV ? x.transaction.Quantity : 0,
                                                SaleReturn = x.transaction.Type == TransactionType.SRN ? x.transaction.Quantity : 0,
                                                Quantity = x.transaction.Quantity,
                                                Balance = 0,
                                            }
                                        )
                                    .ToListAsync(),
            ];

            // Order the ledger by DateTime
            _itemEvaluationReport = _itemEvaluationReport
                                                        .OrderBy(x => x.DateTime)
                                                        .ToList();

            // Calculate running balance based on transaction types and update ledger balances
            double _runningBalance = _openingBalance.Quantity;
            double _runningAverageRateAmount = _itemEvaluationReport.FirstOrDefault().AverageRate * _openingBalance.Quantity ?? 0;
            double _tempAverageRate = _openingBalance.PurchaseRate;
            for (int i = 1; i < _itemEvaluationReport.Count; i++)
            {
                // Calculate balance based on various transaction types
                _itemEvaluationReport[i].Balance = _runningBalance + ((_itemEvaluationReport[i].Purchase + _itemEvaluationReport[i].SaleReturn + _itemEvaluationReport[i].Receive)
                                                                   - (_itemEvaluationReport[i].PurchaseReturn + _itemEvaluationReport[i].Sale + _itemEvaluationReport[i].Issue));
                _runningBalance = _itemEvaluationReport[i].Balance ?? 0;

                if ((_itemEvaluationReport[i].Type == TransactionType.BIL || _itemEvaluationReport[i].Type == TransactionType.REC) && _runningBalance != 0)
                {
                    _itemEvaluationReport[i].AverageRate = (_runningAverageRateAmount + (_itemEvaluationReport[i].Rate * (_itemEvaluationReport[i].Purchase + _itemEvaluationReport[i].Receive))) / _runningBalance;
                    _tempAverageRate = _itemEvaluationReport[i].AverageRate ?? 0;
                }
                else
                    _itemEvaluationReport[i].AverageRate = _tempAverageRate;
                _runningAverageRateAmount = _itemEvaluationReport[i].AverageRate * _runningBalance ?? 0;
            }
            return _itemEvaluationReport;
        }

        public async Task<List<ItemEvaluationReportVM>> CalculateItemEvaluationReport_ForBranch_WithSimpleAverage(ItemEvaluationQueryVM queryVM, Transaction OpeningBalance, Transaction? OpeningBalanceOfFinancialYear)
        {
            if (queryVM.BranchCode == Constants.HEADOFFICE)
                throw new Exception("Only Branch Code Allowed!");

            //>>>>>>>>>>>>>>>>>>>>>>FOR Branch ONLY<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<

            var _requiredTransactionTypes = new string[] { "REC", "ISS", "BIL", "PRN", "INV", "SRN" };

            // Calculate the opening balance for a specific item based on parameters
            var _openingBalance = OpeningBalance;

            // Initialize a ledger list and add the opening balance as the first entry
            List<ItemEvaluationReportVM> _itemEvaluationReport =
            [
                new ItemEvaluationReportVM { DateTime = null,  Rate = _openingBalance.PurchaseRate,
                                             Type = TransactionType.OPN, Description = Constants.OPENING_BALANCE, Balance = _openingBalance.Quantity, AverageRate = _openingBalance.PurchaseRate  },

                // Retrieve transactions based on specific criteria and populate the ledger
                .. await (await _transactionRepo.GetAll())
                                        .FromDate(queryVM.FinancialYear)
                                        .Where(x => x.TransactionDate.Date >= queryVM.From.Date && x.TransactionDate.Date <= queryVM.To.Date && x.CompanyCode == queryVM.BranchCode && x.ItemCode == queryVM.ItemCode)
                                        .Where(x => _requiredTransactionTypes.Contains(x.Type))
                                        .GroupJoin(
                                            await _masterRepo.Get(),
                                            transaction => new { ac = transaction.ReferenceCode, cc = transaction.CompanyCode },
                                            master => new { ac = master.AccountCode, cc = master.BranchCode },
                                            (transaction, masters) => new { transaction, masters }
                                        )
                                        .SelectMany(
                                            x => x.masters.DefaultIfEmpty(),
                                            (x, master) => new ItemEvaluationReportVM
                                            {
                                                DateTime = x.transaction.TransactionDate,
                                                TransactionNumber = x.transaction.TransactionNumber,
                                                Rate = (x.transaction.Type == TransactionType.BIL || x.transaction.Type == TransactionType.PRN) ? x.transaction.PurchaseRate :
                                                                                                    ((x.transaction.Type == TransactionType.ISS || x.transaction.Type == TransactionType.REC) ?
                                                                                                                                                  x.transaction.SalemanRate :  x.transaction.SaleRate),
                                                Type = x.transaction.Type,
                                                Description = master.AccountDescription ?? "",
                                                Purchase = x.transaction.Type == TransactionType.BIL ? x.transaction.Quantity : 0,
                                                PurchaseReturn = x.transaction.Type == TransactionType.PRN ? x.transaction.Quantity : 0,
                                                Issue = x.transaction.Type == TransactionType.ISS ? x.transaction.Quantity : 0,
                                                Receive = x.transaction.Type == TransactionType.REC ? x.transaction.Quantity : 0,
                                                Sale = x.transaction.Type == TransactionType.INV ? x.transaction.Quantity : 0,
                                                SaleReturn = x.transaction.Type == TransactionType.SRN ? x.transaction.Quantity : 0,
                                                Quantity = x.transaction.Quantity,
                                                Balance = 0,
                                            }
                                        )
                                    .ToListAsync(),
            ];

            List<Transaction> _allTransactions = new();
            if (queryVM.From.Date != _FinancialYear.GetStartingDate(queryVM.FinancialYear).AddDays(1))
            {
                _allTransactions = [
                // Retrieve transactions based on specific criteria and populate the ledger
                .. await (await _transactionRepo.GetAll())
                                        .FromDate(queryVM.FinancialYear)
                                        .Where(x=>x.Type == TransactionType.REC || x.Type == TransactionType.BIL)
                                        .Where(x => x.TransactionDate.Date <= queryVM.To.Date && x.CompanyCode == queryVM.BranchCode && x.ItemCode == queryVM.ItemCode)
                                        .Select(x=> new Transaction
                                        {
                                                TransactionDate = x.TransactionDate,
                                                Type = x.Type,
                                                CreditAmount = x.CreditAmount,
                                                Quantity = x.Quantity,
                                        })
                                       .OrderBy(x => x.TransactionDate)
                                       .ToListAsync(),
                ];
            }


            // Order the ledger by DateTime
            _itemEvaluationReport = _itemEvaluationReport
                                                         .OrderBy(x => x.DateTime)
                                                         .ToList();

            // Calculate running balance based on transaction types and update ledger balances
            double _runningBalance = _openingBalance.Quantity;
            double _runningPurchaseQuantityBalance = _openingBalance.Quantity;
            double _runningPurchaseAmount = (_openingBalance.Quantity * _openingBalance.PurchaseRate);
            double _runningAverageRateAmount = _itemEvaluationReport.FirstOrDefault().AverageRate * _openingBalance.Quantity ?? 0;
            double _tempAverageRate = _openingBalance.PurchaseRate;
            for (int i = 1; i < _itemEvaluationReport.Count; i++)
            {
                // Calculate balance based on various transaction types
                _itemEvaluationReport[i].Balance = _runningBalance + ((_itemEvaluationReport[i].Purchase + _itemEvaluationReport[i].SaleReturn + _itemEvaluationReport[i].Receive)
                                                                   - (_itemEvaluationReport[i].PurchaseReturn + _itemEvaluationReport[i].Sale + _itemEvaluationReport[i].Issue));
                _runningBalance = _itemEvaluationReport[i].Balance ?? 0;

                if (queryVM.From.Date == _FinancialYear.GetStartingDate(queryVM.FinancialYear).AddDays(1))
                {
                    if ((_itemEvaluationReport[i].Type == TransactionType.BIL || _itemEvaluationReport[i].Type == TransactionType.REC))
                    {
                        var _totalPurchaseQuantity = (_itemEvaluationReport[i].Purchase + _itemEvaluationReport[i].Receive) ?? 0;
                        _itemEvaluationReport[i].AverageRate = ((_runningPurchaseAmount + (_itemEvaluationReport[i].Rate * (_totalPurchaseQuantity))) / (_totalPurchaseQuantity + _runningPurchaseQuantityBalance));
                        _runningPurchaseQuantityBalance += _totalPurchaseQuantity;
                        _runningPurchaseAmount += (_totalPurchaseQuantity * _itemEvaluationReport[i].Rate) ?? 0;
                        _tempAverageRate = _itemEvaluationReport[i].AverageRate ?? 0;
                    }
                    else
                        _itemEvaluationReport[i].AverageRate = _tempAverageRate;

                    _runningAverageRateAmount = _itemEvaluationReport[i].AverageRate ?? 0;
                }
                else
                {
                    if ((_itemEvaluationReport[i].Type == TransactionType.BIL || _itemEvaluationReport[i].Type == TransactionType.REC))
                    {

                        _itemEvaluationReport[i].AverageRate = (_allTransactions.Where(x => x.TransactionDate <= _itemEvaluationReport[i].DateTime).Sum(x => x.CreditAmount) / _allTransactions.Where(x => x.TransactionDate <= _itemEvaluationReport[i].DateTime).Sum(x => x.Quantity));
                        _tempAverageRate = _itemEvaluationReport[i].AverageRate ?? 0;
                    }
                    else
                        _itemEvaluationReport[i].AverageRate = _tempAverageRate;

                    _runningAverageRateAmount = _itemEvaluationReport[i].AverageRate ?? 0;
                }
            }
            return _itemEvaluationReport;
        }

        public async Task<List<ItemEvaluationReportVM>> ItemEvaluationReport(ItemEvaluationQueryVM queryVM)
        {
            Transaction _openingBalance = new Transaction();

            Transaction _openingBalanceResult_StartFinancialYear = new Transaction();

            if (queryVM.From.Date == _FinancialYear.GetStartingDate(queryVM.FinancialYear).AddDays(1).Date)
            {
                // Calculate the opening balance for a specific item based on parameters
                _openingBalance = await _itemRepo.GetOpeningBalanceEntryOfItem(queryVM.BranchCode, queryVM.ItemCode, queryVM.FinancialYear);
            }
            else
            {
                //If Date is not 01/07 then First of all we need to calculate opening average rate then we will find running average

                //1. - Calculate Opening Average Rate
                ItemEvaluationQueryVM tempQueryVM = new ItemEvaluationQueryVM
                {
                    FinancialYear = queryVM.FinancialYear,
                    BranchCode = queryVM.BranchCode,
                    From = _FinancialYear.GetStartingDate(queryVM.FinancialYear).AddDays(1),
                    To = queryVM.From.AddDays(-1),
                    ItemCode = queryVM.ItemCode,
                    RateType = queryVM.RateType,
                };

                //1. A - First of all we will find 01/07 opening average rate 
                _openingBalanceResult_StartFinancialYear = await _itemRepo.GetOpeningBalanceEntryOfItem(queryVM.BranchCode, queryVM.ItemCode, queryVM.FinancialYear);

                //1. B - Then we will find running average of Item

                List<ItemEvaluationReportVM> _itemEvaluationResult = new List<ItemEvaluationReportVM>();

                if (queryVM.BranchCode == Constants.HEADOFFICE)
                    _itemEvaluationResult = await CalculateItemEvaluationReport(tempQueryVM, _openingBalanceResult_StartFinancialYear);
                else
                {
                    if (queryVM.AverageType == AVERAGE_TYPE.PERPETUAL)
                        _itemEvaluationResult = await CalculateItemEvaluationReport_ForBranch(tempQueryVM, _openingBalanceResult_StartFinancialYear);
                    else
                        _itemEvaluationResult = await CalculateItemEvaluationReport_ForBranch_WithSimpleAverage(tempQueryVM, _openingBalanceResult_StartFinancialYear, null);
                }


                //Here we will pick last entry - For Opening Average
                _openingBalance = new Transaction
                {
                    ItemCode = queryVM.ItemCode,
                    PurchaseRate = _itemEvaluationResult.LastOrDefault().AverageRate ?? 0,
                    ActualRate = _itemEvaluationResult.LastOrDefault().AverageRate,
                    Quantity = (int)(_itemEvaluationResult.LastOrDefault().Balance ?? 0)
                };
            }

            if (queryVM.BranchCode == Constants.HEADOFFICE)
                return await CalculateItemEvaluationReport(queryVM, _openingBalance);
            else
            {
                if (queryVM.AverageType == AVERAGE_TYPE.PERPETUAL)
                    return await CalculateItemEvaluationReport_ForBranch(queryVM, _openingBalance);
                else
                    return await CalculateItemEvaluationReport_ForBranch_WithSimpleAverage(queryVM, _openingBalance, _openingBalanceResult_StartFinancialYear);
            }

        }


        public async Task<dynamic> GetMobileLedger(string BranchCode, string Search)
        {
            return await _headerRepo.GetMobileLedger(BranchCode, Search);
        }
        public async Task<dynamic> BranchExpense(DateTime From, DateTime To, string BranchCode, string Type, string SaleType)
        {
            return await _ledgerRepo.BranchExpense(From, To, BranchCode, Type, SaleType);
        }

        public async Task<dynamic> BranchExpenseGroupByCode(DateTime From, DateTime To, string BranchCode, string Type, string SaleType)
        {
            return await _ledgerRepo.BranchExpenseGroupByCode(From, To, BranchCode, Type, SaleType);
        }

        public async Task<dynamic> BranchWiseExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType)
        {
            return await _ledgerRepo.BranchWiseExpenseComparison(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode, SaleType);
        }
        public async Task<dynamic> BranchWiseExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType)
        {
            return await _ledgerRepo.BranchWiseExpenseComparison_SecondLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode, SaleType);
        }
        public async Task<dynamic> BranchWiseExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType, string SecondLevelAccount)
        {
            return await _ledgerRepo.BranchWiseExpenseComparison_ThirdLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode, SaleType, SecondLevelAccount);
        }

        public async Task<dynamic> HeadOfficeExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string? BranchCode)
        {
            return await _ledgerRepo.HeadOfficeExpenseComparison(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode);
        }
        public async Task<dynamic> HeadOfficeExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string FirstLevelAccount, string? BranchCode)
        {
            return await _ledgerRepo.HeadOfficeExpenseComparison_SecondLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, FirstLevelAccount, BranchCode);
        }
        public async Task<dynamic> HeadOfficeExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string SecondLevelAccount, string? BranchCode)
        {
            return await _ledgerRepo.HeadOfficeExpenseComparison_ThirdLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, SecondLevelAccount, BranchCode);
        }

        public async Task<dynamic> TrialBalance(DateTime From, DateTime To, string BranchCode, string Level, string FinancialYear, string AccountCode)
        {
            return await _ledgerRepo.TrialBalance(From, To, BranchCode, Level, FinancialYear, AccountCode);
        }

        public async Task<dynamic> BalanceReport(BalanceReportVM balanceReportVM)
        {
            return await _ledgerRepo.BalanceReport(balanceReportVM);
        }

        public async Task<dynamic> ControlCodeBalanceReport(ControlCodeBalanceReportVM balanceReportVM)
        {
            return await _ledgerRepo.ControlCodeBalanceReport(balanceReportVM);
        }

        public async Task<dynamic> ShopBalanceComparisonReport(BalanceReportVM balanceReportVM)
        {
            return await _ledgerRepo.ShopBalanceComparisonReport(balanceReportVM);
        }

        public async Task<dynamic> ReceivableAgeing(DateTime TillDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap)
        {
            return await _ledgerRepo.ReceivableAgeing(TillDate, BranchCode, AccountCode, FinancialYear, DaysGap);
        }

        public async Task<dynamic> PayableAgeing(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap)
        {
            return await _ledgerRepo.PayableAgeing(ToDate, BranchCode, AccountCode, FinancialYear, DaysGap);
        }

        public async Task<dynamic> BranchOtherIncome(DateTime From, DateTime To, string BranchCode, string Type)
        {
            return await _ledgerRepo.BranchOtherIncome(From, To, BranchCode, Type);
        }

        public async Task<dynamic> GetMonthlyProfitReport(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetMonthlyProfitReport(salesFilter);
        }

        public async Task<dynamic> GetProfitReportSummary(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetBranchProfitReportSummary(salesFilter);
        }

        public async Task<dynamic> GetBranchProfitReportSummary_Yearly(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetBranchProfitReportSummary_Yearly(salesFilter);
        }

        public async Task<List<YearlyItemSaleComparisonReportVM>> YearlyPurchaseComparison(YearlyPurchaseComparisonQueryVM comparisonQueryVM)
        {
            return await _transactionRepo.YearlyPurchaseComparison(comparisonQueryVM);
        }
        public async Task<dynamic> GetSaleWithMargin(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetSaleWithMargin(salesFilter);
        }

        public async Task<dynamic> SaleDetailReport_HO(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.SaleDetailReport_HO(salesFilter);
        }

        public async Task<dynamic> ItemMovementReport_HO(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.ItemMovementReport_HO(salesFilter);
        }

        public async Task<dynamic> CustomerSaleMarginDetailReport_HO(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.CustomerSaleMarginDetailReport_HO(salesFilter);
        }

        public async Task<dynamic> CustomerSaleMarginSummaryReport_HO(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.CustomerSaleMarginSummaryReport_HO(salesFilter);
        }

        public async Task<dynamic> SaleReport(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.SaleReport(salesFilter);
        }

        public async Task<dynamic> SaleReturnReport(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.SaleReturnReport(salesFilter);
        }

        public async Task<dynamic> PurchaseReport(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.PurchaseReport(salesFilter);
        }

        public async Task<dynamic> PurchaseReportSummary(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.PurchaseReportSummary(salesFilter);
        }

        public async Task<dynamic> PurchaseOrderReport(ItemFilterVM filter)
        {
            return await _transactionRepo.PurchaseOrderReport(filter);
        }

        public async Task<dynamic> PurchaseOrderToGRNReport(ItemFilterVM filter)
        {
            return await _transactionRepo.PurchaseOrderToGRNReport(filter);
        }

        public async Task<dynamic> GRNToPurchaseReport(ItemFilterVM filter)
        {
            return await _transactionRepo.GRNToPurchaseReport(filter);
        }

        public async Task<dynamic> PurchaseTaxRegister(ItemFilterVM filter)
        {
            return await _transactionRepo.PurchaseTaxRegister(filter);
        }

        public async Task<List<JournalVoucherVM>> JournalVoucher(DateTime From, DateTime To, string BranchCode)
        {
            List<JournalVoucherVM> _data = await _ledgerRepo.JournalVoucher(From, To, BranchCode);
            var jvData = new List<JournalVoucherHeaderVM>();

            foreach (var item in _data)
            {
                if (jvData.Where(x => x.TransactionNumber == item.TransactionNumber).Count() == 0)
                {
                    var singleVoucher = _data.Where(x => x.TransactionNumber == item.TransactionNumber).ToList();
                    double _debit = 0;
                    double _credit = 0;
                    foreach (var voucher in singleVoucher)
                    {
                        _debit += voucher.DebitAmount;
                        _credit += voucher.CreditAmount;
                    }

                    var _defaultOrFirstJV = singleVoucher.FirstOrDefault();

                    singleVoucher.Add(new JournalVoucherVM { CreditAmount = _credit, DebitAmount = _debit });

                    jvData.Add(new JournalVoucherHeaderVM { CreationDate = _defaultOrFirstJV.CreationDate, TransactionNumber = _defaultOrFirstJV.TransactionNumber, JournalVouchers = singleVoucher });
                }
            }

            jvData = jvData
                     .OrderBy(x => x.CreationDate)
                     .ToList();
            _data.Clear();

            foreach (var list in jvData)
                _data.AddRange(list.JournalVouchers);

            return _data;
        }





        public async Task<dynamic> SaleTaxRegister(ItemFilterVM filter)
        {
            return await _transactionRepo.SaleTaxRegister(filter);
        }

        public async Task<dynamic> TaxDeductionRegister(TaxDeductionRegisterQueryVM queryVM)
        {
            return await _ledgerRepo.TaxDeductionRegister(queryVM);
        }



        #region FBR_SALES_REPORT
        public async Task<FBR_SaleReportVM_Summary> FBRSaleReportHeader(DateTime From, DateTime To, string Type, string Status, string BranchCode)
        {
            FBR_SaleReportVM_Summary summary = new();
            summary.Report = await _headerRepo.FBRSaleReportHeader(From, To, Type, Status, BranchCode);
            summary.Sent = summary.Report.Count(x => x.InvoiceNumber != "" && x.InvoiceNumber != null && !x.InvoiceNumber.StartsWith("E_") && x.InvoiceNumber != ERROR.ERR_NOT_SEND);
            summary.Failed = summary.Report.Count(x => x.InvoiceNumber != null && (x.InvoiceNumber == "" || x.InvoiceNumber.StartsWith("E_")));
            summary.NS_FBR = summary.Report.Count(x => x.InvoiceNumber == null || x.InvoiceNumber == ERROR.ERR_NOT_SEND);
            return summary;
        }
        public async Task<dynamic> FBRSaleReportDetail(int TransactionId)
        {
            return await _headerRepo.FBRSaleReportDetail(TransactionId);
        }

        public async Task<string> SendInvoiceAgainToFBR(int TransactionId, UserSessionVM userSession)
        {
            return await _headerRepo.SendInvoiceAgainToFBR(TransactionId, userSession);
        }

        public async Task SendAllFailedInvoicesAgainToFBR()
        {
            await _headerRepo.SendAllFailedInvoicesAgainToFBR();
        }
        #endregion


        #region FINANCIAL REPORTS
        public async Task<IncomeStatementVM> HeadOfficeIncomeStatement(string FinancialYear, DateTime From, DateTime To)
        {
            return await _ledgerRepo.HeadOfficeIncomeStatement(FinancialYear, From, To);
        }

        public async Task<IncomeStatementVM> BranchIncomeStatement(string FinancialYear, DateTime From, DateTime To, string BranchCode)
        {
            return await _ledgerRepo.BranchIncomeStatement(FinancialYear, From, To, BranchCode);
        }
        #endregion

        public async Task<dynamic> ItemIssueReceiveComparison(DateTime From, DateTime To, string Type, string BranchCode, string? SeriesCode)
        {
            return await _transactionRepo.ItemIssueReceiveComparison(From, To, Type, BranchCode, SeriesCode);
        }

        public async Task<dynamic> ItemIssueReceiveComparisonByItemCode(DateTime From, DateTime To, string BranchCode, string ItemCode, string Type, double Rate)
        {
            return await _transactionRepo.ItemIssueReceiveComparisonByItemCode(From, To, BranchCode, ItemCode, Type, Rate);
        }

        public async Task<dynamic> GetInvoicePaymentReport(InvoicePaymentQueryVM queryParameters)
        {
            return await _headerRepo.GetInvoicePaymentReport(queryParameters);
        }
        public async Task<dynamic> CashBookLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _openingBalance = await _ledgerRepo.CalculateOpeningBalance(From, BranchCode, AccountCode, FinancialYear);

            List<LedgerVM> _ledger = new List<LedgerVM>();

            var _allTransactions = await (await _transactionRepo.GetAll())
                                    .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.CompanyCode == BranchCode && x.ReferenceCode == AccountCode && (x.Type == TransactionType.REC || x.Type == TransactionType.ISS || x.Type == TransactionType.INV || x.Type == TransactionType.SRN || x.Type == TransactionType.BIL || x.Type == TransactionType.PRN))
                                    .Select(x => new LedgerVM
                                    {
                                        DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                        Reference = x.TransactionNumber + _Converter.TypeConverter(x.Type),
                                        TransactionNumber = x.TransactionNumber,
                                        Type = x.Type,
                                        Description = /*x.ColorCode +*/ " " + x.Item.ItemDescription,
                                        Debit = x.DebitAmount,
                                        Credit = x.CreditAmount,
                                        Balance = 0,
                                        Quantity = x.Quantity,
                                    })
                                    .ToListAsync();

            var _allLedger = await _ledgerRepo.GetLedgersForCashBook(From, To, BranchCode, AccountCode, FinancialYear);
            //Fill the supplier ledger
            for (int i = 0; i < _allLedger.Count; i++)
            {
                if (_allLedger[i].Type.Contains(TransactionType.REC) || _allLedger[i].Type.Contains(TransactionType.ISS) || _allLedger[i].Type.Contains(TransactionType.INV) || _allLedger[i].Type.Contains(TransactionType.SRN) || _allLedger[i].Type.Contains(TransactionType.BIL) || _allLedger[i].Type.Contains(TransactionType.PRN))
                {
                    //Insert Data at Last Index
                    _ledger.InsertRange(_ledger.Count, _allTransactions.Where(x => x.TransactionNumber == _allLedger[i].TransactionNumber && x.Type == _allLedger[i].Type));
                }
                else
                {
                    if (_allLedger[i].Type.ToUpper() == TransactionType.BPV || _allLedger[i].Type.ToUpper() == TransactionType.BRV || _allLedger[i].Type.ToUpper() == TransactionType.CPV || _allLedger[i].Type.ToUpper() == TransactionType.CRV)
                    {
                        //Net Amount Entry
                        _ledger.Add(new LedgerVM
                        {
                            DateTime = _allLedger[i].DateTime,
                            Reference = _allLedger[i].Reference,
                            TransactionNumber = _allLedger[i].TransactionNumber,
                            Type = _allLedger[i].Type,
                            Description = _allLedger[i].Description,
                            //Because we do Searching on ReferenceCode
                            Debit = _allLedger[i].Credit,
                            Credit = _allLedger[i].Debit,
                            Balance = 0,
                        });
                    }
                    else
                    {
                        _ledger.Add(_allLedger[i]);
                    }
                }
            }

            _ledger = _ledger
                    .OrderBy(x => x.DateTime.Value.Date)
                    .ThenBy(x => x.Reference)
                    .ToList();

            return new
            {
                OpeningBalance = _openingBalance,
                Receipts = _ledger.Where(x => x.Debit > 0).Select(x => new
                {
                    TransactionNumber = x.TransactionNumber,
                    Type = x.Type,
                    Description = x.Description,
                    Quantity = x.Quantity,
                    Amount = x.Debit,
                }),
                Payments = _ledger.Where(x => x.Credit > 0).Select(x => new
                {
                    TransactionNumber = x.TransactionNumber,
                    Type = x.Type,
                    Description = x.Description,
                    Quantity = x.Quantity,
                    Amount = x.Credit,
                }),
                ClosingBalance = ((_openingBalance + _ledger.Sum(x => x.Debit)) - _ledger.Sum(x => x.Credit)),
            };
        }
    }
}
