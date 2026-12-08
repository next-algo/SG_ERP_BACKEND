using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Repository;
using System.Text.RegularExpressions;

namespace ERP.Service.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IHeaderRepo _saleHeaderRepository;
        private readonly ITransactionRepo _saleDetailRepository;
        private readonly IBranchRepo _branchRepository;

        public DashboardService(IHeaderRepo dashboardRepository, IBranchRepo branchRepository, ITransactionRepo saleDetailRepository, IUserRepo _userRepository)
        {
            _saleHeaderRepository = dashboardRepository;
            _branchRepository = branchRepository;
            _saleDetailRepository = saleDetailRepository;

            /*if (Common.UserSession.AllowedBranchesCode.Count == 0)
            {
                Common.UserSession.AllowedBranchesCode = _userRepository.FindUserBranchesByUsername(Common.UserSession.UserID).Result.Select(b => b.BranchCode).ToList();
            }*/
        }

        /// <summary>
        /// Get All Sale Cash+Credit+Installment with Quantity and Amount
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        public async Task<List<SaleVM>> GetCCISaleWithAQ(ItemFilterVM salesFilter)
        {
            //GetCCISaleWithAQ = Get Cash Credit Instalment Sale With Amount and Quantity
            var _combineSale = await _saleDetailRepository.GetCCISaleWithAQ(salesFilter);

            List<SaleVM> _sale = new List<SaleVM>
            {
                new SaleVM
                {
                    Name = Common.SaleCode.Cash,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Cash),
                    Total = _combineSale.GetSum(Common.SaleCode.Cash)
                },
                new SaleVM
                {
                    Name = Common.SaleCode.Installment,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Installment),
                    Total = _combineSale.GetSum(Common.SaleCode.Installment)
                },
                new SaleVM
                {
                    Name = Common.SaleCode.Credit,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Credit),
                    Total = _combineSale.GetSum(Common.SaleCode.Credit)
                }
            };

            return _sale;

        }

        public async Task<SaleMonthWiseVM> GetTotalSaleMonthWise(ItemFilterVM salesFilter)
        {
            var _sale = await _saleDetailRepository.GetTotalSaleMonthWise(salesFilter);

            SaleMonthWiseVM _monthWiseSale = new SaleMonthWiseVM
            {
                Months = new List<string>(),
                Sale = new List<double>()
            };

            //One entry per month of the Date Range (Count = Month, Count4 = Year), so the range can span any number of years
            var _currentMonth = new DateTime(salesFilter.From.Year, salesFilter.From.Month, 1);
            var _lastMonth = new DateTime(salesFilter.To.Year, salesFilter.To.Month, 1);

            while (_currentMonth <= _lastMonth)
            {
                _monthWiseSale.Months.Add(_DateTime.GetMonthName(_currentMonth.Month) + " " + _currentMonth.ToString("yyyy"));
                _monthWiseSale.Sale.Add(_sale.FirstOrDefault(x => x.Count4 == _currentMonth.Year && x.Count == _currentMonth.Month)?.Total ?? 0);

                _currentMonth = _currentMonth.AddMonths(1);
            }

            return _monthWiseSale;
        }
        public async Task<SaleMonthWiseVM> GetTotalSaleMonthWiseCumulative(ItemFilterVM salesFilter)
        {
            SaleMonthWiseVM _sale = await GetTotalSaleMonthWise(salesFilter);

            double _prevSale = 0;
            for (int i = 0; i < _sale.Sale.Count; i++)
            {
                _sale.Sale[i] += _prevSale;
                _prevSale = _sale.Sale[i];
            }

            return _sale;
        }

        public async Task<List<SaleVM>> GetBranchWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetBranchWiseSale(salesFilter);
        }

        public async Task<List<SaleVM>> GetZoneWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetZoneWiseSale(salesFilter);
        }
        public async Task<List<SaleVM>> GetTypeWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetTypeWiseSale(salesFilter);
        }
        public async Task<List<SaleVM>> GetCompanyWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetCompanyWiseSale(salesFilter);
        }
        public async Task<List<SaleVM>> GetCategoryWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetCategoryWiseSale(salesFilter);
        }

        public async Task<List<SaleVM>> GetCapacityWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetCapacityWiseSale(salesFilter);
        }

        public async Task<List<SaleVM>> GetSeriesWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetSeriesWiseSale(salesFilter);
        }

        public async Task<List<SaleVM>> GetItemWiseSale(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetItemWiseSale(salesFilter);
        }
        public async Task<List<SaleVM>> GetEmployeeWiseSale(ItemFilterVM salesFilter)
        {
            var _salesData = await _saleDetailRepository.GetEmployeeWiseSale(salesFilter);

            //Remove Phone Number and ()
            _salesData.ForEach(x => x.Code = Regex.Replace(x.Code, @"[\d-()*,]", string.Empty).Trim());
            return _salesData;
        }

        public async Task<List<SaleVM>> GetSale(DateTime from, DateTime to)
        {
            #region Get_All_Type_Sale
            var _combineSale = await _saleHeaderRepository.GetCombineSale(from, to);
            List<SaleVM> _sale = new List<SaleVM>
            {
                new SaleVM
                {
                    Name = Common.SaleCode.Cash,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Cash),
                    Total = _combineSale.GetSum(Common.SaleCode.Cash)
                },
                new SaleVM
                {
                    Name = Common.SaleCode.Installment,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Installment),
                    Total = _combineSale.GetSum(Common.SaleCode.Installment)
                },
                new SaleVM
                {
                    Name = Common.SaleCode.Credit,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Credit),
                    Total = _combineSale.GetSum(Common.SaleCode.Credit)
                }
            };
            #endregion

            return _sale;

        }

        public async Task<long> GetSaleSum(DateTime from, DateTime to, string saleType)
        {
            return await _saleHeaderRepository.SaleSum(from, to, saleType);
        }
        public async Task<long> GetSaleCount(DateTime from, DateTime to, string saleType)
        {
            return await _saleHeaderRepository.SaleCount(from, to, saleType);
        }

        public async Task<SaleMonthWiseVM> SaleMonthWise(DateTime From, DateTime To, string SaleType)
        {
            var _sale = await _saleHeaderRepository.SaleMonthWise(From, To, SaleType);

            SaleMonthWiseVM _beforeCurrentYear = new SaleMonthWiseVM();
            SaleMonthWiseVM _duringCurrentYear = new SaleMonthWiseVM();

            foreach (var item in _sale)
            {
                int monthNumber = (int)item.Count;
                if (monthNumber >= 1 && monthNumber <= 6)
                {
                    _duringCurrentYear.Sale.Add(item.Total);
                    _duringCurrentYear.Months.Add(_DateTime.GetMonthName(monthNumber) + " " + To.ToString("yyyy"));
                }
                else
                {
                    _beforeCurrentYear.Sale.Add(item.Total);
                    _beforeCurrentYear.Months.Add(_DateTime.GetMonthName(monthNumber) + " " + To.AddYears(-1).ToString("yyyy"));
                }
            }

            _beforeCurrentYear.Months.AddRange(_duringCurrentYear.Months);
            _beforeCurrentYear.Sale.AddRange(_duringCurrentYear.Sale);

            return _beforeCurrentYear;
        }

        public async Task<SaleMonthWiseVM> SaleMonthWiseCumulative(DateTime From, DateTime To, string SaleType)
        {
            SaleMonthWiseVM _beforeCurrentYear = await SaleMonthWise(From, To, SaleType);

            double _prevSale = 0;
            for (int i = 0; i < _beforeCurrentYear.Sale.Count; i++)
            {
                _beforeCurrentYear.Sale[i] += _prevSale;
                _prevSale = _beforeCurrentYear.Sale[i];
            }

            return _beforeCurrentYear;
        }

        public async Task<List<SaleVM>> BranchWiseSale(DateTime From, DateTime To, string SaleType, int Count)
        {
            return await _saleHeaderRepository.BranchWiseSale(From, To, SaleType, Count);
        }

        public async Task<List<SaleVM>> BranchWiseSaleCount(DateTime From, DateTime To, string SaleType, int Count)
        {
            return await _saleHeaderRepository.BranchWiseSaleCount(From, To, SaleType, Count);
        }

        public async Task<List<SaleVM>> TopEmployees(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {

            var _salesData = await _saleHeaderRepository.TopEmployees(From, To, SaleType, Count, SortType);

            //Remove Phone Number and ()
            _salesData.ForEach(x => x.Code = Regex.Replace(x.Code, @"[\d-()*,]", string.Empty).Trim());

            return _salesData;
        }

        public async Task<List<SaleVM>> TopCompanies(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            return await _saleDetailRepository.TopCompanies(From, To, SaleType, Count, SortType);
        }

        public async Task<List<SaleVM>> TopCategory(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            return await _saleDetailRepository.TopCategory(From, To, SaleType, Count, SortType);
        }

        public async Task<List<SaleVM>> TopEmployeesByCount(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            var _result = await _saleDetailRepository.TopEmployeeByCount(From, To, SaleType, Count, SortType);

            _result.ForEach(x => x.Code = Regex.Replace(x.Code, @"[\d-()*,]", string.Empty).Trim());

            return _result;
        }

        #region Margin Dashboard Methods

        public async Task<List<SaleVM>> GetCCISaleWithAQWithMargin(ItemFilterVM salesFilter)
        {
            //GetCCISaleWithAQ = Get Cash Credit Instalmment Sale With Amount and Quantity, With Margin
            var _combineSale = await _saleDetailRepository.GetCCISaleWithAQWithMargin(salesFilter);

            List<SaleVM> _sale = new List<SaleVM>
            {
                new SaleVM
                {
                    Name = Common.SaleCode.Cash,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Cash),
                    Total = _combineSale.GetSum(Common.SaleCode.Cash),
                    Count3 = _combineSale.GetTotalMargin(Common.SaleCode.Cash)
                },
                new SaleVM
                {
                    Name = Common.SaleCode.Installment,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Installment),
                    Total = _combineSale.GetSum(Common.SaleCode.Installment),
                    Count3 = _combineSale.GetTotalMargin(Common.SaleCode.Installment)
                },
                new SaleVM
                {
                    Name = Common.SaleCode.Credit,
                    Count = _combineSale.GetSaleCount(Common.SaleCode.Credit),
                    Total = _combineSale.GetSum(Common.SaleCode.Credit),
                    Count3 = _combineSale.GetTotalMargin(Common.SaleCode.Credit)
                }
            };

            return _sale;

        }

        public async Task<SaleMonthWiseVM> GetTotalSaleMonthWiseWithMargin(ItemFilterVM salesFilter)
        {
            var _sale = await _saleDetailRepository.GetTotalSaleMonthWiseWithMargin(salesFilter);

            SaleMonthWiseVM _monthWiseSale = new SaleMonthWiseVM
            {
                Months = new List<string>(),
                Sale = new List<double>(),
                Margin = new List<double?>()
            };

            //One entry per month of the Date Range (Count = Month, Count4 = Year), so the range can span any number of years
            var _currentMonth = new DateTime(salesFilter.From.Year, salesFilter.From.Month, 1);
            var _lastMonth = new DateTime(salesFilter.To.Year, salesFilter.To.Month, 1);

            while (_currentMonth <= _lastMonth)
            {
                var _monthSale = _sale.FirstOrDefault(x => x.Count4 == _currentMonth.Year && x.Count == _currentMonth.Month);

                _monthWiseSale.Months.Add(_DateTime.GetMonthName(_currentMonth.Month) + " " + _currentMonth.ToString("yyyy"));
                _monthWiseSale.Sale.Add(_monthSale?.Total ?? 0);
                _monthWiseSale.Margin.Add(_monthSale?.Count3 ?? 0);

                _currentMonth = _currentMonth.AddMonths(1);
            }

            return _monthWiseSale;
        }

        public async Task<SaleMonthWiseVM> GetTotalSaleMonthWiseCumulativeWithMargin(ItemFilterVM salesFilter)
        {
            SaleMonthWiseVM _sale = await GetTotalSaleMonthWiseWithMargin(salesFilter);

            double? _prevMargin = 0;
            for (int i = 0; i < _sale.Margin.Count; i++)
            {
                _sale.Margin[i] += _prevMargin;
                _prevMargin = _sale.Margin[i];
            }

            return _sale;
        }

        public async Task<List<SaleVM>> GetBranchWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetBranchWiseSaleWithMargin(salesFilter));
        }
        public async Task<List<SaleVM>> GetBranchWiseSaleAndStockWithMargin(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetBranchWiseSaleAndStockWithMargin(salesFilter);
        }

        public async Task<List<SaleVM>> GetZoneWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetZoneWiseSaleWithMargin(salesFilter));
        }
        public async Task<List<SaleVM>> GetTypeWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetTypeWiseSaleWithMargin(salesFilter));
        }

        public async Task<List<SaleVM>> GetCategoryWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetCategoryWiseSaleWithMargin(salesFilter));
        }

        public async Task<List<SaleVM>> GetCompanyWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetCompanyWiseSaleWithMargin(salesFilter));
        }

        public async Task<List<SaleVM>> GetCapacityWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetCapacityWiseSaleWithMargin(salesFilter));
        }

        public async Task<List<SaleVM>> GetSeriesWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetSeriesWiseSaleWithMargin(salesFilter));
        }

        public async Task<List<SaleVM>> GetItemWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            return CalculateMargins(await _saleDetailRepository.GetItemWiseSaleWithMargin(salesFilter));
        }

        public async Task<List<SaleVM>> GetEmployeeWiseSaleWithMargin(ItemFilterVM salesFilter)
        {
            var _salesData = await _saleDetailRepository.GetEmployeeWiseSaleWithMargin(salesFilter);

            //Remove Phone Number and ()
            _salesData.ForEach(x => x.Code = Regex.Replace(x.Code, @"[\d-()*,]", string.Empty).Trim());
            return CalculateMargins(_salesData);
        }


        #endregion


        /// <summary>
        /// Used to Calculate Margins
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        List<SaleVM> CalculateMargins(List<SaleVM> data)
        {
            //Get Sum of Total Group Margin
            var _totalGroupMargin = data.Sum(x => x.Count3);

            //Calculating Percentages of Margins
            foreach (var item in data)
            {
                //Group Margin Percentage
                item.Margin1 = (item.Count3 / _totalGroupMargin) * 100;
                //Amount - Margin Percentage
                item.Margin2 = (item.Count3 / item.Total) * 100;
            }

            return data.Where(x => x.Total != 0 || x.Count3 != 0).ToList();
        }

        /// <summary>
        /// Used to Calculate Complaint Percentages
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        List<SaleVM> CalculateComplaintPercentages(List<SaleVM> data)
        {
            //Get Sum of Total Group Margin
            var _totalGroupMargin = data.Sum(x => x.Count2);

            //Calculating Percentages of Margins
            foreach (var item in data)
            {
                //Group Margin Percentage
                item.Margin1 = _totalGroupMargin == 0 ? 0 : (item.Count3 / _totalGroupMargin) * 100;
                //Amount - Margin Percentage
                item.Margin2 = (item.Count2 == 0) ? 0 : (item.Count3 / item.Count2) * 100;
            }

            return data.Where(x => x.Count2 != 0 || x.Count3 != 0).ToList();
        }


        #region Complaint VS Sale Dashboard
        public async Task<SaleVM> GetSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetSaleWithComplaint(salesFilter);
        }

        public async Task<SaleMonthWiseVM> GetMonthWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var _sale = await _saleDetailRepository.GetMonthWiseSaleWithComplaint(salesFilter);

            SaleMonthWiseVM _monthWiseSale = new SaleMonthWiseVM
            {
                Months = new List<string>(),
                Sale = new List<double>(),
                Margin = new List<double?>()
            };

            //One entry per month of the Date Range (Count = Month, Count4 = Year), so the range can span any number of years
            var _currentMonth = new DateTime(salesFilter.From.Year, salesFilter.From.Month, 1);
            var _lastMonth = new DateTime(salesFilter.To.Year, salesFilter.To.Month, 1);

            while (_currentMonth <= _lastMonth)
            {
                var _monthSale = _sale.FirstOrDefault(x => x.Count4 == _currentMonth.Year && x.Count == _currentMonth.Month);

                _monthWiseSale.Months.Add(_DateTime.GetMonthName(_currentMonth.Month) + " " + _currentMonth.ToString("yyyy"));
                _monthWiseSale.Sale.Add(_monthSale?.Count2 ?? 0);
                _monthWiseSale.Margin.Add(_monthSale?.Count3 ?? 0);

                _currentMonth = _currentMonth.AddMonths(1);
            }

            return _monthWiseSale;

        }

        public async Task<SaleMonthWiseVM> GetMonthWiseCumulativeSaleWithComplaint(ItemFilterVM salesFilter)
        {
            var _sale = await GetMonthWiseSaleWithComplaint(salesFilter);

            double? _prevMargin = 0;
            for (int i = 0; i < _sale.Margin.Count; i++)
            {
                _sale.Margin[i] += _prevMargin;
                _prevMargin = _sale.Margin[i];
            }

            return _sale;
        }

        public async Task<List<SaleVM>> GetBranchWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetBranchWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetTypeWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetTypeWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetCategoryWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetCategoryWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetCompanyWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetCompanyWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetCapacityWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetCapacityWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetSeriesWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetSeriesWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetItemWiseSaleWithComplaint(ItemFilterVM salesFilter)
        {
            return CalculateComplaintPercentages(await _saleDetailRepository.GetItemWiseSaleWithComplaint(salesFilter));
        }

        public async Task<List<SaleVM>> GetComplaintTypeWiseData(ItemFilterVM salesFilter)
        {
            return await _saleDetailRepository.GetComplaintTypeWiseData(salesFilter);
        }
        #endregion
    }
}
