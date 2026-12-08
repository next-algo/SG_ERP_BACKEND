using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ERP.Repository.QueryableExtension
{
    public static class Extension
    {
        #region Generic
        public static IQueryable<T> WhereIf<T>(
           this IQueryable<T> queryable,
           bool condition,
           Expression<Func<T, bool>> predicate)
        {
            if (condition)
            {
                return queryable.Where(predicate);
            }
            return queryable;
        }
        public static IEnumerable<T> WhereIf<T>(
           this IEnumerable<T> queryable,
           bool condition,
           Expression<Func<T, bool>> predicate)
        {
            if (condition)
            {
                return queryable.Where(predicate.Compile());
            }
            return queryable;
        }
        #endregion

        #region Transaction Table

        public static IQueryable<Header> WhereSaleType(
           this IQueryable<Header> _query,
           string saleType)
        {
            //For New Cash Sale Module
            if (saleType == SaleCode.Cash_Sales)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(SaleCode.Cash) || x.ReferenceCode == null);

            //For Cash or Credit Card or Installment
            if (saleType == SaleCode.Cash_Only || saleType == SaleCode.Cash_CreditCard || saleType == SaleCode.Installment)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(saleType));

            //For Credit Only
            else if (saleType == SaleCode.Credit)
                _query = _query
                        .Where(x => !x.ReferenceCode.StartsWith(SaleCode.Cash) && x.ReferenceCode != null &&
                               !x.ReferenceCode.StartsWith(SaleCode.Installment));
            return _query;
        }

        //OLD FUNCTION
        //public static IQueryable<Transaction> WhereSaleType(
        //    this IQueryable<Transaction> _query,
        //    string saleType)
        //{
        //    //For Cash & Credit Sale
        //    if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Credit))
        //        _query = _query
        //                .Where(x => !x.ReferenceCode.StartsWith(SaleCode.Installment));

        //    //For Cash & Installment Sale
        //    else if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Installment))
        //        _query = _query
        //                .Where(x => x.ReferenceCode.StartsWith(SaleCode.Cash) ||
        //                       x.ReferenceCode.StartsWith(SaleCode.Installment));
        //    //For Credit & Installment
        //    else if (saleType.Contains(SaleCode.Credit) && saleType.Contains(SaleCode.Installment))
        //        _query = _query
        //                .Where(x => !x.ReferenceCode.StartsWith(SaleCode.Cash));
        //    //For Cash or Installment
        //    else if (saleType == SaleCode.Cash || saleType == SaleCode.Installment)
        //        _query = _query
        //                .Where(x => x.ReferenceCode.StartsWith(saleType));
        //    //For Credit Only
        //    else if (saleType == SaleCode.Credit)
        //        _query = _query
        //                .Where(x => !x.ReferenceCode.StartsWith(SaleCode.Cash) &&
        //                       !x.ReferenceCode.StartsWith(SaleCode.Installment));
        //    return _query;
        //}


        public static IQueryable<Transaction> WhereSaleType(
            this IQueryable<Transaction> _query,
            string saleType)
        {
            //For Cash & Credit Sale
            if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Credit))
                _query = _query
                        .Where(x =>
                         x.ReferenceCode == null ||
                        !x.ReferenceCode.StartsWith(SaleCode.Installment));

            //For Cash & Installment Sale
            else if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x =>
                         x.ReferenceCode == null ||
                         x.ReferenceCode.StartsWith(SaleCode.Cash) ||
                         x.ReferenceCode.StartsWith(SaleCode.Installment));
            //For Credit & Installment
            else if (saleType.Contains(SaleCode.Credit) && saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x =>
                        x.ReferenceCode != null &&
                        !x.ReferenceCode.StartsWith(SaleCode.Cash));

            //For Cash Only
            else if (saleType == SaleCode.Cash)
                _query = _query
                        .Where(x =>
                        x.ReferenceCode == null ||
                        x.ReferenceCode.StartsWith(saleType));

            //For Cash or Installment
            else if (saleType == SaleCode.Installment)
                _query = _query
                        .Where(x =>
                        x.ReferenceCode.StartsWith(saleType));

            //For Credit Only
            else if (saleType == SaleCode.Credit)
                _query = _query
                        .Where(x =>
                        x.ReferenceCode != null &&
                        !x.ReferenceCode.StartsWith(SaleCode.Cash) &&
                        !x.ReferenceCode.StartsWith(SaleCode.Installment));
            return _query;
        }

        public static IQueryable<Master> WhereSaleType(
           this IQueryable<Master> _query,
           string saleType)
        {
            //For Cash or Credit Card or Installment
            if (saleType == SaleCode.Cash_Only || saleType == SaleCode.Cash_CreditCard || saleType == SaleCode.Installment)
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(saleType));
            //For Credit Only
            else if (saleType == SaleCode.Credit)
                _query = _query
                        .Where(x => !x.AccountCode.StartsWith(SaleCode.Cash) &&
                               !x.AccountCode.StartsWith(SaleCode.Installment));
            return _query;
        }

        public static IQueryable<Transaction> WhereRate(
           this IQueryable<Transaction> _query,
           string rateAndComparisonType)
        {
            var _requiredData = rateAndComparisonType.Split(",");

            if (_requiredData[0].ToUpper() == RateType.FIX)
            {
                if (string.Compare(_requiredData[1], Comparison.GREATER) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount > (x.FixRate * x.Quantity) && x.FixRate != 0) : (x.CreditAmount > (x.FixRate * x.Quantity) && x.FixRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.EQUAL) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount == (x.FixRate * x.Quantity) && x.FixRate != 0) : (x.CreditAmount == (x.FixRate * x.Quantity) && x.FixRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.LESS) == 0)
                    _query = _query
                             .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount < (x.FixRate * x.Quantity) && x.FixRate != 0) : (x.CreditAmount < (x.FixRate * x.Quantity) && x.FixRate != 0));
            }
            else if (_requiredData[0].ToUpper() == RateType.HALAF)
            {
                if (string.Compare(_requiredData[1], Comparison.GREATER) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount > (x.HalafRate * x.Quantity) && x.HalafRate != 0) : (x.CreditAmount > (x.HalafRate * x.Quantity) && x.HalafRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.EQUAL) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount == (x.HalafRate * x.Quantity) && x.HalafRate != 0) : (x.CreditAmount == (x.HalafRate * x.Quantity) && x.HalafRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.LESS) == 0)
                    _query = _query
                             .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount < (x.HalafRate * x.Quantity) && x.HalafRate != 0) : (x.CreditAmount < (x.HalafRate * x.Quantity) && x.HalafRate != 0));
            }
            else if (_requiredData[0].ToUpper() == RateType.SM)
            {
                if (string.Compare(_requiredData[1], Comparison.GREATER) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount > (x.SalemanRate * x.Quantity) && x.SalemanRate != 0) : (x.CreditAmount > (x.SalemanRate * x.Quantity) && x.SalemanRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.EQUAL) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount == (x.SalemanRate * x.Quantity) && x.SalemanRate != 0) : (x.CreditAmount == (x.SalemanRate * x.Quantity) && x.SalemanRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.LESS) == 0)
                    _query = _query
                             .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount < (x.SalemanRate * x.Quantity) && x.SalemanRate != 0) : (x.CreditAmount < (x.SalemanRate * x.Quantity) && x.SalemanRate != 0));
            }
            else if (_requiredData[0].ToUpper() == RateType.LOCK)
            {
                if (string.Compare(_requiredData[1], Comparison.GREATER) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount > (x.LockRate * x.Quantity) && x.LockRate != 0) : (x.CreditAmount > (x.LockRate * x.Quantity) && x.LockRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.EQUAL) == 0)
                    _query = _query
                            .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount == (x.LockRate * x.Quantity) && x.LockRate != 0) : (x.CreditAmount == (x.LockRate * x.Quantity) && x.LockRate != 0));

                else if (string.Compare(_requiredData[1], Comparison.LESS) == 0)
                    _query = _query
                             .Where(x => x.Type == Common.TransactionType.INV ? (x.DebitAmount < (x.LockRate * x.Quantity) && x.LockRate != 0) : (x.CreditAmount < (x.LockRate * x.Quantity) && x.LockRate != 0));
            }

            return _query;
        }

        public static IQueryable<Transaction> FromDate(
           this IQueryable<Transaction> _query,
           string financialYear)
        {
            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                DateTime financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

                return _query
                    .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear == financialYear);
            }
            else
            {
                DateTime financialYearStart = new DateTime(int.Parse(financialYear), 1, 1).AddDays(-1);

                return _query
                    .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear == financialYear);
            }
        }

        public static IQueryable<Transaction> FromDateTwoYear(
            this IQueryable<Transaction> _query,
            string financialYear)
        {
            DateTime financialYearStart = new DateTime();

            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddYears(-1).AddDays(-1);
            }
            else
            {
                financialYearStart = new DateTime(int.Parse(financialYear), 1, 1).AddYears(-1).AddDays(-1);
            }

            var _previousFinancialYear = _FinancialYear.GetPreviousFinancialYear(financialYear);

            var _previousToPreviousFinancialYear = _FinancialYear.GetPreviousFinancialYear(_previousFinancialYear);

            return _query
                        .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear != _previousToPreviousFinancialYear)
                        .Where(x => // ✅ Include all regular entries (HeaderId != null)
                                    (x.HeaderId != null)
                                    ||
                                    // ✅ Include ONLY opening balances of previous FY
                                    x.HeaderId == null && x.TransactionYear == _previousFinancialYear); // Opening Balance
        }

        public static IQueryable<ItemSerialNumberHistory> FromDate(
           this IQueryable<ItemSerialNumberHistory> _query,
           string financialYear)
        {
            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                DateTime financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

                return _query
                    .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear == financialYear);
            }
            else
            {
                DateTime financialYearStart = new DateTime(int.Parse(financialYear), 1, 1).AddDays(-1);

                return _query
                    .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear == financialYear);
            }
        }


        public static IQueryable<MC_Transaction> FromDate(
           this IQueryable<MC_Transaction> _query,
           string financialYear)
        {
            var _parts = financialYear.Split('-');
            if (_parts.Count() != 2)
                throw new Exception("Invalid Financial Year!");

            DateTime financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

            return _query
                .Where(x => x.TransactionDate.Date >= financialYearStart.Date && x.TransactionYear == financialYear);
        }

        public static IQueryable<MMK_Transaction> FromDate(
          this IQueryable<MMK_Transaction> _query,
          string financialYear)
        {
            var _parts = financialYear.Split('-');
            if (_parts.Count() != 2)
                throw new Exception("Invalid Financial Year!");

            DateTime financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

            return _query
                .Where(x => x.TransactionDate.Date >= financialYearStart.Date && x.TransactionYear == financialYear);
        }

        public static IQueryable<KNS_Transaction> FromDate(
          this IQueryable<KNS_Transaction> _query,
          string financialYear)
        {
            var _parts = financialYear.Split('-');
            if (_parts.Count() != 2)
                throw new Exception("Invalid Financial Year!");

            DateTime financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

            return _query
                .Where(x => x.TransactionDate.Date >= financialYearStart.Date && x.TransactionYear == financialYear);
        }
        #endregion

        #region Item Table
        public static IQueryable<Item> WhereStatus(
           this IQueryable<Item> _query,
           string status)
        {
            if (status.ToUpper() == "0")
                return _query.Where(x => x.Status == (int)Status.NotActive);

            if (status.ToUpper() == "1")
                return _query.Where(x => x.Status == (int)Status.Active);

            return _query;
        }

        public static IQueryable<dynamic> WhereIfSelect(
          this IQueryable<Item> _query,
          string? _getAllFields)
        {

            if (_getAllFields?.ToUpper() != Common.Constants.ALLDATA)
                return _query
                .Select(m => new
                {
                    ItemCode = m.ItemCode,
                    ItemDescription = m.ItemDescription,
                    CompanyCode = m.CompanyCode,
                    CategoryCode = m.CategoryCode,
                });
            else
                return _query
                .Select(m => new
                {
                    ItemCode = m.ItemCode,
                    ItemDescription = m.ItemDescription,
                    CompanyCode = m.CompanyCode,
                    CapacityName = m.Capacity.Description,
                    SeriesName = m.Series.Description,
                    TypeName = m.Type.Description,
                    CompanyName = m.Company.Description,
                    CategoryCode = m.CategoryCode,
                    CategoryName = m.Category.Description,
                    ItemType = m.ItemType,
                    m.ActualRate,
                    m.PurchaseRate,
                    m.SalemanRate,
                    m.SaleRate,
                    m.RetailRate,
                    m.FixRate,
                    m.LockRate,
                    m.HalafRate,
                    m.GroupRate,
                    m.PCTCode,
                    m.TaxRate,
                    m.TaxStatus,
                    m.CashCommision,
                    m.FixCommision,
                    //Discount Columns
                    SalesmanCommission = m.SalesmanCommission ?? 0,
                    EarlyPaymentDiscount = m.EarlyPaymentDiscount ?? 0,
                    RebateDiscount = m.RebateDiscount ?? 0,
                    SpecialDiscount = m.SpecialDiscount ?? 0,
                    SlabDiscount = m.SlabDiscount ?? 0,
                    SellInIncentive = m.SellInIncentive ?? 0,
                    SellOutIncentive = m.SellOutIncentive ?? 0,
                    QuarterDiscount = m.QuarterDiscount ?? 0,
                    TourDiscount = m.TourDiscount ?? 0,
                    Other1 = m.Other1 ?? 0,
                    Other2 = m.Other2 ?? 0,
                    Other3 = m.Other3 ?? 0,
                    Other4 = m.Other4 ?? 0,
                    Other5 = m.Other5 ?? 0,
                    AnnualIncentive = m.AnnualIncentive ?? 0,
                    HeadOfficeOverhead = m.HeadOfficeOverhead ?? 0,

                    SalesTax = m.SalesTax ?? 0,
                    DiscountOnInvoice = m.DiscountOnInvoice ?? 0,
                    AdvanceIncomeTax = m.AdvanceIncomeTax ?? 0,

                    m.BMTurnoverPercentage_Part1,
                    m.SMTurnoverPercentage,

                    IsSerialNumberRequired = m.IsSerialNumberRequired,
                    IsRequiredMRPInSaleInvoicePrint = m.IsRequiredMRPInSaleInvoicePrint,

                    m.Status
                });
        }
        #endregion

        #region Ledger Table
        public static IQueryable<Ledger> FromDate(
            this IQueryable<Ledger> _query,
            string financialYear)
        {
            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                DateTime financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

                return _query
                    .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear == financialYear);
            }
            else
            {
                DateTime financialYearStart = new DateTime(int.Parse(financialYear), 1, 1).AddDays(-1);

                return _query
                    .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear == financialYear);
            }
        }

        public static IQueryable<Ledger> FromDateTwoYear(
            this IQueryable<Ledger> _query,
            string financialYear)
        {
            DateTime financialYearStart = new DateTime();

            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                financialYearStart = new DateTime(int.Parse(_parts[0]), 7, 1).AddYears(-1).AddDays(-1);
            }
            else
            {
                financialYearStart = new DateTime(int.Parse(financialYear), 1, 1).AddYears(-1).AddDays(-1);
            }

            var _previousFinancialYear = _FinancialYear.GetPreviousFinancialYear(financialYear);

            var _previousToPreviousFinancialYear = _FinancialYear.GetPreviousFinancialYear(_previousFinancialYear);

            return _query
                        .Where(x => x.TransactionDate >= financialYearStart && x.TransactionYear != _previousToPreviousFinancialYear)
                        .Where(x => // ✅ Include all regular entries (HeaderId != null)
                                    (x.HeaderId != null)
                                    ||
                                    // ✅ Include ONLY opening balances of previous FY
                                    x.HeaderId == null && x.TransactionYear == _previousFinancialYear); // Opening Balance
        }

        public static IQueryable<Ledger> WhereExpenseType(
            this IQueryable<Ledger> _query,
            string saleType)
        {
            //For Cash & Credit Sale
            if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Credit))
                _query = _query
                        .Where(x => !x.AccountCode.StartsWith(ExpenseType.InstallmentExpense));

            //For Cash & Installment Sale
            else if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(ExpenseType.AllExpense));
            //For Credit & Installment
            else if (saleType.Contains(SaleCode.Credit) && saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(ExpenseType.AllExpense));
            //For Cash or Credit
            else if (saleType == SaleCode.Cash || saleType == SaleCode.Credit)
                _query = _query
                        .Where(x => !x.AccountCode.StartsWith(ExpenseType.InstallmentExpense));
            //For Credit Only
            else if (saleType == SaleCode.Installment)
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(ExpenseType.InstallmentExpense));

            return _query;
        }

        public static IQueryable<Ledger> WhereProfitType(
            this IQueryable<Ledger> _query,
            string saleType)
        {
            if (saleType.ToUpper() == Constants.ALLDATA)
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(Constants.OTHER_INCOME));

            //For Cash & Credit Sale
            if (saleType.Contains(SaleCode.Cash) || saleType.Contains(SaleCode.Credit))
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(Constants.OTHER_INCOME_CASH_CREDIT));

            //For Installment Only
            else if (saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(Constants.OTHER_INCOME_INSTALLMENT));

            return _query;
        }

        public static IQueryable<Ledger> WhereProfitAdjustmentType(
           this IQueryable<Ledger> _query,
           string saleType)
        {
            if (saleType.ToUpper() == Constants.ALLDATA)
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(Constants.OTHER_INCOME_ADJUSTMENT_ALL));

            //For Cash & Credit Sale
            if (saleType.Contains(SaleCode.Cash) || saleType.Contains(SaleCode.Credit))
                _query = _query
                        .Where(x => x.AccountCode == Constants.OTHER_INCOME_ADJUSTMENT_CASH_CREDIT);

            //For Installment Only
            else if (saleType == SaleCode.Installment)
                _query = _query
                        .Where(x => x.AccountCode == Constants.OTHER_INCOME_ADJUSTMENT_INSTALLMENT);

            return _query;
        }
        public static IEnumerable<dynamic> WhereExpenseType(
            this IEnumerable<dynamic> _query,
            string saleType)
        {
            //For Cash & Credit Sale
            if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Credit))
                _query = _query
                        .Where(x => !x.AccountCode.StartsWith(ExpenseType.InstallmentExpense));

            //For Cash & Installment Sale
            else if (saleType.Contains(SaleCode.Cash) && saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(ExpenseType.AllExpense));
            //For Credit & Instalmment
            else if (saleType.Contains(SaleCode.Credit) && saleType.Contains(SaleCode.Installment))
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(ExpenseType.AllExpense));
            //For Cash or Credit
            else if (saleType == SaleCode.Cash || saleType == SaleCode.Credit)
                _query = _query
                        .Where(x => !x.AccountCode.StartsWith(ExpenseType.InstallmentExpense));
            //For Credit Only
            else if (saleType == SaleCode.Installment)
                _query = _query
                        .Where(x => x.AccountCode.StartsWith(ExpenseType.InstallmentExpense));

            return _query;
        }

        #endregion

        #region Master Table

        public static IQueryable<dynamic> WhereIfSelect(
           this IQueryable<Master> _query,
           string? _getAllFields)
        {

            if (_getAllFields?.ToUpper() == Common.Constants.ALLDATA)
                return _query
                .Include(x => x.Control)
                .Include(x => x.Company)
                .Select(m => new
                {
                    Id = m.Id,
                    AccountCode = m.AccountCode,
                    AccountDescription = m.AccountDescription.Trim(),
                    Description = m.AccountDescription.Trim(),
                    Branch = m.Branch.Description.Trim(),
                    BranchCode = m.BranchCode.Trim(),
                    m.DebitAmount,
                    m.CreditAmount,
                    m.Status,
                    m.ControlCode,
                    ControlName = m.Control.Name,
                    m.CompanyCode,
                    CompanyName = m.Company.Description,
                    m.CreditDays,
                    m.CreditLimit,
                    m.CardPercentage,
                    m.NTNNumber,
                    m.STRNNumber,
                    m.TaxPercentage,
                });
            else
                return _query
                .Select(m => new
                {
                    Id = m.Id,
                    AccountCode = m.AccountCode,
                    AccountDescription = m.AccountCode + " - " + m.AccountDescription.Trim(),
                    Description = m.AccountDescription.Trim(),
                    Branch = m.Branch.Description.Trim(),
                    BranchCode = m.BranchCode.Trim(),
                    m.TaxPercentage,
                });
        }
        #endregion






    }

}
