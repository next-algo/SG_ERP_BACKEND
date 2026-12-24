using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Common.ViewModel.FBR_POS;
using ERP.Common.ViewModel.Header;
using ERP.Common.ViewModel.Report;
using ERP.Repository.Model.Domain;
using ERP.Repository.OldModel;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Linq.Dynamic.Core;
using System.Net.Http.Headers;
using System.Text;

namespace ERP.Repository.Repository
{
    public class HeaderRepo : IHeaderRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;
        private readonly IMapper _mapper;

        private readonly IGodownFeedNotifier? _godownFeed;

        public HeaderRepo(DbContext dbContext, IMapper mapper, IGodownFeedNotifier? godownFeed = null/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _godownFeed = godownFeed;
            //_testingDbContext = testingDbContext;
        }

        #region Godown Save Lock
        //Two tabs (or two users) with the same sale / demand / sale return / branch issue open could press save at the
        //same moment: each save's "already delivered / received?" check ran before the other's document existed, so
        //both were saved. A PostgreSQL advisory lock per source document makes those saves take turns - the second
        //one waits, then its check finds the first one's document and stops.
        //The lock sits on its own small connection, so the save's own connection and behaviour are untouched, and
        //PostgreSQL drops it by itself if that connection is ever lost.

        private const int GODOWN_LOCK_CLASS = 7151;
        private const int GODOWN_LOCK_WAIT_SECONDS = 60;

        //Keys this request already holds (HeaderRepo is scoped per request): the sale return receive takes the lock
        //in the controller and again inside InsertHeadOfficeItemReceive - the second call must not wait on the first.
        private readonly HashSet<string> _godownLocksHeld = new();

        public async Task<IAsyncDisposable> LockGodownDocument(string? Key)
        {
            if (string.IsNullOrWhiteSpace(Key) || !_godownLocksHeld.Add(Key))
                return new GodownDocumentLock(null, null);

            //Clone keeps the credentials of the context's own connection
            var _connection = (Npgsql.NpgsqlConnection)((ICloneable)_dbContext.Database.GetDbConnection()).Clone();

            try
            {
                await _connection.OpenAsync();

                await using var _command = new Npgsql.NpgsqlCommand(
                    $"SET lock_timeout = '{GODOWN_LOCK_WAIT_SECONDS}s'; SELECT pg_advisory_lock(@class, hashtext(@key));", _connection);
                _command.Parameters.AddWithValue("class", GODOWN_LOCK_CLASS);
                _command.Parameters.AddWithValue("key", Key);
                await _command.ExecuteNonQueryAsync();
            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == Npgsql.PostgresErrorCodes.LockNotAvailable)
            {
                _godownLocksHeld.Remove(Key);
                await _connection.DisposeAsync();
                throw new Exception("Another user is saving this document right now. Please wait a moment and try again.");
            }
            catch
            {
                _godownLocksHeld.Remove(Key);
                await _connection.DisposeAsync();
                throw;
            }

            return new GodownDocumentLock(_connection, () => _godownLocksHeld.Remove(Key));
        }

        private sealed class GodownDocumentLock : IAsyncDisposable
        {
            private Npgsql.NpgsqlConnection? _connection;
            private readonly Action? _onReleased;

            public GodownDocumentLock(Npgsql.NpgsqlConnection? connection, Action? onReleased)
            {
                _connection = connection;
                _onReleased = onReleased;
            }

            public async ValueTask DisposeAsync()
            {
                var _held = _connection;
                _connection = null;
                if (_held == null)
                    return;

                try
                {
                    await using var _command = new Npgsql.NpgsqlCommand("SELECT pg_advisory_unlock_all(); RESET lock_timeout;", _held);
                    await _command.ExecuteNonQueryAsync();
                }
                catch
                {
                    //Closing the connection below releases the lock anyway
                }
                finally
                {
                    await _held.DisposeAsync();
                    _onReleased?.Invoke();
                }
            }
        }
        #endregion

        #region Godown Live Feed
        //Every save of a document a godown status screen lists passes through Insert / Update here, so the live feed
        //is raised from these two places instead of from each of the many sale / demand / return / issue screens.

        /// <summary>Godowns a document touches: its header godown plus every line's godown.</summary>
        private static HashSet<string> GodownsOf(Header? header)
        {
            var _stores = new HashSet<string>();

            if (header == null)
                return _stores;

            if (!string.IsNullOrWhiteSpace(header.StoreCode))
                _stores.Add(header.StoreCode.Trim());

            foreach (var line in header.Transactions ?? Enumerable.Empty<Transaction>())
                if (!string.IsNullOrWhiteSpace(line.StoreCode))
                    _stores.Add(line.StoreCode.Trim());

            foreach (var line in header.Details ?? Enumerable.Empty<Detail>())
                if (!string.IsNullOrWhiteSpace(line.StoreCode))
                    _stores.Add(line.StoreCode.Trim());

            return _stores;
        }

        /// <summary>
        /// Branch sales, demands and returns feed Sale Status / Sale Return Status; branch issues feed Item Receive Auto;
        /// head-office issues and receives flip a row to delivered on every other godown user's screen.
        /// </summary>
        private static bool IsGodownFeedDocument(string? type, string? branchCode) => type switch
        {
            TransactionType.INV or TransactionType.SRN or TransactionType.DMD => branchCode != Constants.HEADOFFICE,
            TransactionType.ISS => true,
            TransactionType.REC => branchCode == Constants.HEADOFFICE,
            _ => false
        };

        private void PublishGodownFeed(string? type, string? branchCode, string? number, string? financialYear, string action, IEnumerable<string> storeCodes)
        {
            if (_godownFeed == null || !IsGodownFeedDocument(type, branchCode) || string.IsNullOrEmpty(number))
                return;

            var _stores = storeCodes.Distinct().ToList();

            if (_stores.Count == 0)
                return;

            try
            {
                _godownFeed.Publish(new GodownFeedEvent(type!, branchCode ?? "", number, financialYear, action), _stores);
            }
            catch
            {
                //The feed is a convenience - the save has already succeeded and must stay that way
            }
        }
        #endregion


        public async Task<IQueryable<Header>> GetAll()
        {
            return _dbContext.Headers;
        }

        //FinancialYear is optional: the scan-time check runs while the user is typing, so
        //when the caller doesn't send one, IsSerialNumberItemInStock falls back to the
        //year we are currently in.
        public async Task<bool> SerialNumberChecking(string TransactionType, string BranchCode, string? StoreCode, string SerialNumber, string ItemCode, string? FinancialYear = null)
        {
            //if (TransactionType == Common.TransactionType.BIL)
            //{
            //    if (await IsSerialNumberItemInStock(BranchCode, StoreCode, SerialNumber, ItemCode))
            //        throw new Exception($"Serial Number {SerialNumber} of Item {ItemCode} already exists.");
            //}
            //else
            //{
            //    if (!await IsSerialNumberItemInStock(BranchCode, StoreCode, SerialNumber, ItemCode))
            //        throw new Exception($"Serial Number {SerialNumber} is not available in stock.");
            //}


            if (TransactionType == Common.TransactionType.BIL && BranchCode == Constants.HEADOFFICE)
            {
                if (await IsSerialNumberItemInStock(BranchCode: Constants.ALLDATA, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: Constants.ALLDATA, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} already exists. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.PRN && BranchCode == Constants.HEADOFFICE)
            {
                if (!await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: StoreCode, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in stock in GD {StoreCode}. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.ISS && BranchCode == Constants.HEADOFFICE)
            {
                if (!await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: StoreCode, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in stock in GD {StoreCode}. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.REC && BranchCode == Constants.HEADOFFICE)
            {
                //Here We Don't Need To Check Anything Because Entry will be Automated
            }
            if (TransactionType == Common.TransactionType.MOV && BranchCode == Constants.HEADOFFICE)
            {
                //In Case of Issue we Need to check that if there is stock or not
                if (!await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: StoreCode, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in stock in GD {StoreCode}. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.INV && BranchCode == Constants.HEADOFFICE)
            {
                if (!await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: StoreCode, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in stock in GD {StoreCode}. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.SRN && BranchCode == Constants.HEADOFFICE)
            {
                if (await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is already available in Head Office. Please Verify Serial Number!");
            }


            //Branch Level Checks
            if (TransactionType == Common.TransactionType.BIL && BranchCode != Constants.HEADOFFICE)
            {
                if (await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: Constants.ALLDATA, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} already exists in Showroom. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.PRN && BranchCode != Constants.HEADOFFICE)
            {
                if (!await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
            }

            if (TransactionType == Common.TransactionType.INV && BranchCode != Constants.HEADOFFICE)
            {
                if (StoreCode == Constants.SHOWROOM && !await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.SRN && BranchCode != Constants.HEADOFFICE)
            {
                if (StoreCode == Constants.SHOWROOM && await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is already available in Showroom. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.ISS && BranchCode != Constants.HEADOFFICE)
            {
                if (!await IsSerialNumberItemInStock(BranchCode: BranchCode, StoreCode: Constants.ALLDATA, SerialNumber, ItemCode: ItemCode, FinancialYear: FinancialYear))
                    throw new Exception($"Serial Number {SerialNumber} of item {ItemCode} is not available in Showroom. Please Verify Serial Number!");
            }
            if (TransactionType == Common.TransactionType.REC && BranchCode != Constants.HEADOFFICE)
            {
                //Here We Don't Need To Check Anything Because Entry will be Automated
            }

            return true;
        }

        public async Task<bool> IsSerialNumberUnique(string SerialNumber)
        {
            return await _dbContext.ItemSerialNumberHistories
                .AnyAsync(x => x.SerialNumber == SerialNumber);
        }
        public async Task<bool> IsSerialNumberItemInStock(string BranchCode, string? StoreCode, string SerialNumber, string ItemCode, string? FinancialYear = null)
        {
            /* Serial stock is counted PER FINANCIAL YEAR.
               The year-end closing job writes a fresh opening (BIL) row for every serial
               still in stock, so summing a serial's whole lifetime counts the previous
               years' movements a second time and reports every carried-forward serial as
               +1 too many - which then blocks its Sale Return with "already available in
               Showroom". Match on TransactionYear, NEVER on the date: the opening row is
               dated the last day of the OLD year but tagged with the NEW one.
               No year passed (e.g. the live scan-time check) => the year we are in now. */
            var _financialYear = string.IsNullOrWhiteSpace(FinancialYear)
                ? _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now())
                : FinancialYear;

            var query = _dbContext.ItemSerialNumberHistories
                .Where(x => x.SerialNumber == SerialNumber && x.Transaction.TransactionStatus != TransactionStatus.PENDING)
                .Where(x => x.TransactionYear == _financialYear)
                .WhereIf(ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.ItemCode == ItemCode)
                .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => x.BranchCode == BranchCode)
                .WhereIf(StoreCode?.ToUpper() != Common.Constants.ALLDATA, x => x.StoreCode == StoreCode);

            var stockCount = await query.SumAsync(x =>
                (x.Type == Common.TransactionType.INV ||
                 x.Type == Common.TransactionType.PRN ||
                 x.Type == Common.TransactionType.ISS)
                ? -x.Quantity     // OUT transaction
                : x.Quantity      // IN transaction
            );

            return stockCount > 0;  // true => serial is currently in stock
        }

        public async Task<List<SaleVM>> GetCombineSale(DateTime From, DateTime To)
        {
            return await _dbContext.Headers
               .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive)
               .GroupBy(x => new
               {
                   code = x.ReferenceCode.Substring(0, 2)
               })
               .Select(g => new SaleVM
               {
                   Name = g.Key.code,
                   Count = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                   Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total)
               })
               .ToListAsync();
        }
        public async Task<List<SaleVM>> GetCombineSale(ItemFilterVM salesFilter)
        {
            return await _dbContext.Headers
               .Where(x => x.TransactionDate.Date >= salesFilter.From.Date && x.TransactionDate.Date <= salesFilter.To.Date && x.Branch.Status != (int)Common.Status.NotActive)
               .GroupBy(x => new
               {
                   code = x.ReferenceCode.Substring(0, 2)
               })
               .Select(g => new SaleVM
               {
                   Name = g.Key.code,
                   Count = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                   Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total)
               })
               .ToListAsync();
        }

        public bool CheckItemCodeLength(List<Item> items)
        {
            foreach (var item in items)
            {
                if (item.TaxStatus.Trim() == "Y")
                    return true;
            }
            return false;

            foreach (var item in items)
            {
                if (item.ItemCode.Length > 50)
                    throw new Exception($"Item {item.ItemCode} Code Length Exceeded");
            }
            return true;
        }

        public async Task<long> SaleSum(DateTime From, DateTime To, string SaleType)
        {
            if (SaleType == Common.SaleCode.Credit)
                return await _dbContext.Headers
                .Where(x => x.TransactionDate.Date >= From.Date &&
                       x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                       (!x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                       !x.ReferenceCode.StartsWith(Common.SaleCode.Installment)))
                .Select(x => Convert.ToInt64(x.Total)).SumAsync();



            return await _dbContext.Headers
                .Where(x => x.TransactionDate.Date >= From.Date &&
                       x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                       x.ReferenceCode.StartsWith(SaleType))
                .Select(x => Convert.ToInt64(x.Total)).SumAsync();
        }
        public async Task<long> SaleCount(DateTime From, DateTime To, string SaleType)
        {
            if (SaleType == Common.SaleCode.Credit)
                return await _dbContext.Headers
                .Where(x => x.TransactionDate.Date >= From.Date &&
                       x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                       (!x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                       !x.ReferenceCode.StartsWith(Common.SaleCode.Installment)))
                .CountAsync();

            return await _dbContext.Headers
                .Where(x => x.TransactionDate.Date >= From.Date &&
                       x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                       x.ReferenceCode.StartsWith(SaleType))
                .CountAsync();
        }
        public async Task<List<SaleVM>> SaleMonthWise(DateTime From, DateTime To, string SaleType)
        {
            if (SaleType == Common.SaleCode.All)
                return await (from inv in _dbContext.Headers
                              where inv.TransactionDate.Date >= From.Date && inv.TransactionDate.Date <= To.Date && inv.Branch.Status != (int)Common.Status.NotActive
                              group inv by inv.TransactionDate.Month into grp
                              select new SaleVM
                              {
                                  Total = (long)grp.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                                  Count = grp.Key
                              })
                              .ToListAsync();

            else if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                return await (from inv in _dbContext.Headers
                              where inv.TransactionDate.Date >= From.Date && inv.TransactionDate.Date <= To.Date && inv.Branch.Status != (int)Common.Status.NotActive && inv.ReferenceCode.StartsWith(SaleType)
                              group inv by inv.TransactionDate.Month into grp
                              select new SaleVM
                              {
                                  Total = (long)grp.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                                  Count = grp.Key
                              })
                              .ToListAsync();
            else
                return await (from inv in _dbContext.Headers
                              where inv.TransactionDate.Date >= From.Date && inv.TransactionDate.Date <= To.Date && inv.Branch.Status != (int)Common.Status.NotActive &&
                              (!inv.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !inv.ReferenceCode.StartsWith(Common.SaleCode.Installment))
                              group inv by inv.TransactionDate.Month into grp
                              select new SaleVM
                              {
                                  Total = (long)grp.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                                  Count = grp.Key
                              })
                              .ToListAsync();
        }
        public async Task<List<SaleVM>> BranchWiseSale(DateTime From, DateTime To, string SaleType, int count)
        {
            if (SaleType == Common.SaleCode.All)
                return count > 0 ? await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive)
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.BranchCode,
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                        Name = g.Key.Name.Trim(),
                    })
                    .OrderByDescending(x => x.Total)
                    .Take(count)
                    .ToListAsync()
                    :
                    await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive)
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.BranchCode,
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                        Name = g.Key.Name.Trim(),
                    })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync()
                    ;

            else if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                return count > 0 ? await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.ReferenceCode.StartsWith(SaleType) && x.Branch.Status != (int)Common.Status.NotActive)
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.BranchCode,
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                        Name = g.Key.Name.Trim(),
                    })
                    .OrderByDescending(x => x.Total)
                    .Take(count)
                    .ToListAsync()
                    :
                    await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.ReferenceCode.StartsWith(SaleType) && x.Branch.Status != (int)Common.Status.NotActive)
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.BranchCode,
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                        Name = g.Key.Name.Trim(),
                    })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync()
                    ;
            else
                return count > 0 ? await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                              (!x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment)))
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.BranchCode,
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                        Name = g.Key.Name.Trim(),
                    })
                    .OrderByDescending(x => x.Total)
                    .Take(count)
                    .ToListAsync()
                    :
                    await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                              (!x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment)))
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.BranchCode,
                        Total = (long)g.Sum(x => x.Type == Common.TransactionType.INV ? x.Total : -x.Total),
                        Name = g.Key.Name.Trim(),
                    })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync()
                    ;
        }
        public async Task<List<SaleVM>> BranchWiseSaleCount(DateTime From, DateTime To, string SaleType, int count)
        {
            if (SaleType == Common.SaleCode.All)
                return count > 0 ? await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive)
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                     .Select(g => new SaleVM
                     {
                         Code = g.Key.BranchCode,
                         Total = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                         Name = g.Key.Name.Trim(),
                     })
                    .OrderByDescending(x => x.Total)
                    .Take(count)
                    .ToListAsync()
                    :
                    await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive)
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                     .Select(g => new SaleVM
                     {
                         Code = g.Key.BranchCode,
                         Total = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                         Name = g.Key.Name.Trim(),
                     })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync()
                    ;

            else if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                return count > 0 ? await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.ReferenceCode.StartsWith(SaleType) && x.Branch.Status != (int)Common.Status.NotActive)
                     .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                     .Select(g => new SaleVM
                     {
                         Code = g.Key.BranchCode,
                         Total = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                         Name = g.Key.Name.Trim(),
                     })
                    .OrderByDescending(x => x.Total)
                    .Take(count)
                    .ToListAsync()
                    :
                    await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.ReferenceCode.StartsWith(SaleType) && x.Branch.Status != (int)Common.Status.NotActive)
                     .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                     .Select(g => new SaleVM
                     {
                         Code = g.Key.BranchCode,
                         Total = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                         Name = g.Key.Name.Trim(),
                     })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync()
                    ;
            else
                return count > 0 ? await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                              (!x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment)))
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                     .Select(g => new SaleVM
                     {
                         Code = g.Key.BranchCode,
                         Total = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                         Name = g.Key.Name.Trim(),
                     })
                    .OrderByDescending(x => x.Total)
                    .Take(count)
                    .ToListAsync()
                    :
                     await _dbContext.Headers
                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.Branch.Status != (int)Common.Status.NotActive &&
                              (!x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment)))
                    .GroupBy(v => new { v.BranchCode, v.Branch.Name })
                     .Select(g => new SaleVM
                     {
                         Code = g.Key.BranchCode,
                         Total = g.Count(x => x.Type == Common.TransactionType.INV) - g.Count(x => x.Type == Common.TransactionType.SRN),
                         Name = g.Key.Name.Trim(),
                     })
                    .OrderByDescending(x => x.Total)
                    .ToListAsync()
                    ;
        }
        public async Task<List<Header>> CustomerReport(DateTime From, DateTime To, string SaleType, string Branch, string Search)
        {

            var _query = _dbContext.Headers
                        .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && x.BranchCode == Branch && (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN));

            if (Search != "null")
                _query = _query
                       .Where(x => x.CustomerName.ToUpper().Contains(Search.ToUpper()) ||
                                   x.MobileNumber.ToUpper().Contains(Search.ToUpper()));

            if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(SaleType));
            else if (SaleType == Common.SaleCode.Credit)
                _query = _query
                        .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment));

            _query = _query
                    .Select(g => new Header
                    {
                        TransactionDate = g.TransactionDate,
                        TransactionNumber = g.TransactionNumber,
                        CustomerName = g.CustomerName,
                        MobileNumber = g.MobileNumber,
                        Total = g.Type == Common.TransactionType.INV ? g.Total : -g.Total
                    });
            return await _query.ToListAsync();
        }
        public async Task<List<RepeatedMobileNumberReportVM>> CustomerReportWithRepeatedMobileNumber(DateTime From, DateTime To, string SaleType, string Branch, string Search, char Status)
        {
            var offset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-offset);
            var toDate = To.Date.AddDays(1).AddHours(-offset);

            IQueryable<Header> _query = _dbContext.Headers
                .AsNoTracking()
                .Where(x => x.TransactionDate >= fromDate
                 && x.TransactionDate < toDate
                 && x.BranchCode == Branch
                 && (x.Type == Common.TransactionType.INV) &&
                 !string.IsNullOrEmpty(x.MobileNumber));

            // Search Filter
            if (!string.IsNullOrWhiteSpace(Search) && !string.Equals(Search, "null", StringComparison.OrdinalIgnoreCase))
            {
                Search = Search.Trim();

                _query = _query.Where(x =>
                    x.MobileNumber.Contains(Search) ||
                    x.CustomerName.ToUpper().Contains(Search.ToUpper()));
            }

            var saleTypes = (SaleType ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (!saleTypes.Contains(SaleCode.All, StringComparer.OrdinalIgnoreCase))
            {
                bool cash = saleTypes.Contains(SaleCode.Cash);
                bool installment = saleTypes.Contains(SaleCode.Installment);
                bool credit = saleTypes.Contains(SaleCode.Credit, StringComparer.OrdinalIgnoreCase);

                if ((cash || installment || credit) && !(cash && installment && credit))
                {
                    _query = _query.Where(x =>
                        (cash && x.ReferenceCode.StartsWith(SaleCode.Cash)) ||
                        (installment && x.ReferenceCode.StartsWith(SaleCode.Installment)) ||
                        (credit && !x.ReferenceCode.StartsWith(SaleCode.Cash) && !x.ReferenceCode.StartsWith(SaleCode.Installment)));
                }
            }

            var result = await _query
               .Select(x => new RepeatedMobileNumberReportVM
               {
                   TransactionNumber = x.TransactionNumber,
                   TransactionDate = x.TransactionDate,
                   MobileNumber = x.MobileNumber,
                   CustomerName = x.CustomerName,
                   TotalSaleAmount = x.Type == TransactionType.INV ? x.Total : -x.Total,
               }).ToListAsync();

            var requiredMobileNumbers = result
                                         .GroupBy(x => x.MobileNumber)
                                         .Select(x => x.Key)
                                         .ToList();

            var repeatCount = await _dbContext.Headers
                .Where(x => requiredMobileNumbers.Contains(x.MobileNumber!) && x.Type == Common.TransactionType.INV && x.BranchCode == Branch)
                .GroupBy(x => x.MobileNumber)
                .Select(x => new
                {
                    MobileNumber = x.Key,
                    RepeatCount = x.Count()

                }).ToDictionaryAsync(x => x.MobileNumber!, x => x.RepeatCount);


            foreach (var record in result)
            {
                if (repeatCount.ContainsKey(record.MobileNumber))
                {
                    record.RepeatCount = repeatCount[record.MobileNumber];
                }
                else
                {
                    record.RepeatCount = 0;
                }
            }

            if (Status == CustomerReportRepeatStatus.New)
            {
                result = result.Where(x => x.RepeatCount == 1).ToList();
            }
            else if (Status == CustomerReportRepeatStatus.Repeated)
            {
                result = result.Where(x => x.RepeatCount != 1).ToList();
            }

            return result.OrderBy(x => x.TransactionDate).ToList();
        }

        public async Task<List<SaleVM>> TopEmployees(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            var _query = _dbContext.Headers
                        .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date);

            if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
                _query = _query
                        .Where(x => x.ReferenceCode.StartsWith(SaleType) && x.Branch.Status != (int)Common.Status.NotActive);
            else if (SaleType == Common.SaleCode.Credit)
                _query = _query
                        .Where(x => !x.ReferenceCode.StartsWith(Common.SaleCode.Cash) &&
                               !x.ReferenceCode.StartsWith(Common.SaleCode.Installment) && x.Branch.Status != (int)Common.Status.NotActive);

            var _finalQuery = _query
                    .Join(_dbContext.Employees.Where(x => x.Branch.Status != (int)Common.Status.NotActive), o => new { ec = o.EmployeeCode, cc = o.BranchCode }, i => new { ec = i.Code, cc = i.BranchCode }, (o, i) => new { i, o })
                    .GroupBy(v => new { v.o.EmployeeCode, v.o.BranchCode, empName = v.i.Name, comName = v.o.Branch.Abbreviation })
                    .Select(g => new SaleVM
                    {
                        Code = g.Key.empName.Trim(),
                        Total = (long)(SortType == Common.SortType.Amount
                                ? g.Sum(x => x.o.Type == Common.TransactionType.INV ? x.o.Total : -x.o.Total)
                                : g.Count(x => x.o.Type == Common.TransactionType.INV) - g.Count(x => x.o.Type == Common.TransactionType.SRN)),
                        Name = g.Key.comName.Trim(),
                        Field1 = g.Key.EmployeeCode,
                        Field2 = g.Key.BranchCode,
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
        public async Task<dynamic> GetInvoicePaymentReport(InvoicePaymentQueryVM queryParameters)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _reportCreatedOn = new DateTime(2024, 12, 01);

            var _invoiceRecords = await _dbContext.Headers
                                                  .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= _reportCreatedOn.Date && x.Type == TransactionType.INV)
                                                  .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
                                                  .WhereIf(queryParameters.SalemanCode.ToUpper() != Constants.ALLDATA, x => queryParameters.SalemanCode.Contains(x.EmployeeCode))
                                                  .WhereIf(queryParameters.SaleType == SaleCode.Cash, x => x.ReferenceCode == null && x.TemporaryPaymentDetail != null)
                                                  .WhereIf(queryParameters.SaleType == SaleCode.CreditCode, x => x.ReferenceCode.StartsWith(SaleCode.CreditCode))
                                                  //Only Required Cash and Credit Sales
                                                  .WhereIf(queryParameters.SaleType.ToUpper() == Constants.ALLDATA, x => (x.ReferenceCode == null && x.TemporaryPaymentDetail != null) ||
                                                                                                                          x.ReferenceCode.StartsWith(SaleCode.CreditCode))
                                                  .Join(_dbContext.Employees, Header => new { ec = Header.EmployeeCode, cc = Header.BranchCode }, Employee => new { ec = Employee.Code, cc = Employee.BranchCode }, (Header, Employee) => new { Header, Employee })
                                                  .Select(x => new InvoicePaymentReportVM
                                                  {
                                                      InvoiceId = x.Header.Id,
                                                      InvoiceNumber = x.Header.TransactionNumber,
                                                      BranchCode = x.Header.BranchCode,
                                                      BranchName = x.Header.Branch.Name.Trim(),
                                                      BranchAbbreviation = x.Header.Branch.Abbreviation.Trim(),
                                                      EmployeeCode = x.Header.EmployeeCode,
                                                      EmployeeName = x.Employee.Name.Trim(),
                                                      ReferenceCode = x.Header.ReferenceCode,
                                                      TemporaryPaymentDetail = x.Header.TemporaryPaymentDetail,
                                                      Total = x.Header.Total,
                                                      TransactionDate = x.Header.TransactionDate.AddHours(_utcTimeOffset),
                                                      CreditDays = x.Header.CreditDay ?? 0,
                                                  })
                                                  .ToListAsync();

            var _requiredInvoiceIds = _invoiceRecords.Select(x => x.InvoiceId).ToList();

            var _saleReturnRecords = await _dbContext.Headers
                                                  .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= _reportCreatedOn.Date && x.Type == TransactionType.SRN && _requiredInvoiceIds.Contains(x.InvoiceId ?? 0))
                                                  .GroupBy(x => x.InvoiceId)
                                                  .Select(x => new
                                                  {
                                                      InvoiceId = x.Key,
                                                      TotalAmount = x.Sum(x => x.Total)
                                                  })
                                                  .ToDictionaryAsync(x => x.InvoiceId + "");

            var _paymentReceiveVouchers = await _dbContext.Headers
                                                  .Where(x => x.Type == TransactionType.CRV && _requiredInvoiceIds.Contains(x.ReferenceTransactionId ?? 0))
                                                  .GroupBy(x => x.ReferenceTransactionId)
                                                  .Select(x => new
                                                  {
                                                      InvoiceId = x.Key,
                                                      PaymentDetails = x.OrderBy(x => x.TransactionDate).ToList()
                                                  })
                                                  .ToDictionaryAsync(x => x.InvoiceId + "");

            foreach (var invoice in _invoiceRecords)
            {
                if (invoice.ReferenceCode == null && invoice.TemporaryPaymentDetail != null)
                {
                    invoice.DueAmount = invoice.TemporaryPaymentDetail.Amount ?? 0;
                    invoice.InvoiceType = SaleCode.Cash;
                }


                if (invoice.ReferenceCode != null)
                {
                    invoice.DueAmount = invoice.Total;
                    invoice.InvoiceType = SaleCode.CreditCode;
                }


                if (_paymentReceiveVouchers.ContainsKey(invoice.InvoiceId.ToString() + ""))
                {
                    var _paymentDetails = _paymentReceiveVouchers[invoice.InvoiceId.ToString() + ""].PaymentDetails;

                    foreach (var payment in _paymentDetails)
                    {
                        if (payment.CashPaymentDetail != null)
                            invoice.CashAmount += payment.CashPaymentDetail.Amount ?? 0;

                        if (payment.OnlinePaymentDetail != null)
                            invoice.OnlineAmount += payment.OnlinePaymentDetail.Amount ?? 0;

                        if (payment.ChequePaymentDetail != null)
                            invoice.ChequeAmount += payment.ChequePaymentDetail.Amount ?? 0;

                        if (payment.CreditCardPaymentDetail != null)
                            invoice.CreditCardAmount += payment.CreditCardPaymentDetail.Amount ?? 0;

                        invoice.LastPaymentReceived = payment.TransactionDate.AddHours(_utcTimeOffset);
                    }
                }

                if (_saleReturnRecords.ContainsKey(invoice.InvoiceId?.ToString() + ""))
                {
                    invoice.SaleReturnAdjustment = _saleReturnRecords[invoice.InvoiceId?.ToString() + ""].TotalAmount;
                }

                if (invoice.CreditDays != 0)
                    invoice.InvoiceDueDays = (_DateTime.Now() - invoice.TransactionDate.Value.AddDays(invoice.CreditDays)).Days;
            }

            return _invoiceRecords
                .WhereIf(queryParameters.InvoiceStatus.Contains(InvoiceStatus.OVERDUE.ToString()) && queryParameters.InvoiceStatus.Contains(InvoiceStatus.PENDING.ToString()), x => x.Status == InvoiceStatus.OVERDUE || x.Status == InvoiceStatus.PENDING)
                .WhereIf(queryParameters.InvoiceStatus.Contains(InvoiceStatus.DONE.ToString()) && queryParameters.InvoiceStatus.Contains(InvoiceStatus.OVERDUE.ToString()), x => x.Status == InvoiceStatus.DONE || x.Status == InvoiceStatus.OVERDUE)
                .WhereIf(queryParameters.InvoiceStatus.Contains(InvoiceStatus.DONE.ToString()) && queryParameters.InvoiceStatus.Contains(InvoiceStatus.PENDING.ToString()), x => x.Status == InvoiceStatus.DONE || x.Status == InvoiceStatus.PENDING)
                .WhereIf(queryParameters.InvoiceStatus == InvoiceStatus.PENDING.ToString(), x => x.Status == InvoiceStatus.PENDING)
                .WhereIf(queryParameters.InvoiceStatus == InvoiceStatus.OVERDUE.ToString(), x => x.Status == InvoiceStatus.OVERDUE)
                .WhereIf(queryParameters.InvoiceStatus == InvoiceStatus.DONE.ToString(), x => x.Status == InvoiceStatus.DONE)
                .OrderBy(x => x.BranchCode)
                .ThenBy(x => x.EmployeeCode)
                .ThenBy(x => x.InvoiceNumber);
        }
        public async Task<dynamic> GetMobileLedger(string BranchCode, string Search)
        {
            // Getting Invoice Details
            var _customerRecord = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.INV || x.Type == TransactionType.SRN)
                .Where(x => x.MobileNumber == Search &&
                            x.BranchCode == BranchCode)
                .Include(x => x.Transactions)
                .ThenInclude(x => x.Item)
                .ToListAsync();

            List<MobileLedgerVM> mobileLedgers = new List<MobileLedgerVM>();

            foreach (var record in _customerRecord)
            {
                foreach (var item in record.Transactions)
                {
                    mobileLedgers.Add(new MobileLedgerVM
                    {
                        Date = item.TransactionDate,
                        TransactionNumber = item.TransactionNumber,
                        TransactionType = item.Type,
                        Description = item.Item.ItemDescription,
                        Quantity = item.Type == TransactionType.INV ? item.Quantity : -item.Quantity,
                        Total = item.Type == TransactionType.INV ? item.DebitAmount : -item.CreditAmount,
                        Rate = item.Type == TransactionType.INV ? (item.DebitAmount / item.Quantity) : -(item.CreditAmount / item.Quantity)
                    });
                }
            }

            return mobileLedgers;
        }
        public async Task<dynamic> GetPaymentReceiveStatus(DateTime From, DateTime To, string PaymentNature, string Type, string Search, string BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Getting Head Office BRV which is Received from Payment Receive Status
            var _headOfficeReceivedPayments = await _dbContext.Headers
                .Where(x => (x.Type == TransactionType.BRV || x.Type == TransactionType.CRV) && x.FromTransactionNumber != null && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date)
                .ToDictionaryAsync(x => x.FromTransactionNumber + x.BranchCode1 + x.TransactionYear);


            var _branchPayments = await _dbContext.Headers
                                                  .Where(x => x.Type == TransactionType.CPV && x.BranchCode != Constants.HEADOFFICE &&
                                                              x.HOCode != null &&
                                                              x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)

                                                  .WhereIf(PaymentNature == HOPaymentTypes.CASH, x => x.HOCode.StartsWith("12-01"))
                                                  .WhereIf(PaymentNature == HOPaymentTypes.BANK, x => x.HOCode.StartsWith("12-02") &&
                                                                                                      x.ReferenceCode != "12-01-010")
                                                  .WhereIf(PaymentNature == HOPaymentTypes.CREDIT_CARD, x => x.HOCode.StartsWith("12-02-006") &&
                                                                                                      x.ReferenceCode == "12-03-001")
                                                  .WhereIf(PaymentNature == HOPaymentTypes.CHEQUE, x => x.HOCode.StartsWith("12-02") &&
                                                                                                      x.ReferenceCode == "12-01-010")
                                                  .WhereIf(BranchCode?.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode))

                                                  // Joining with Customer table to get related data
                                                  .Join(
                                                        _dbContext.Masters.Where(x => x.BranchCode == Constants.HEADOFFICE),
                                                        header => new { code = header.HOCode },
                                                        master => new { code = master.AccountCode, },
                                                        (header, master) => new { header, master }
                                                       )
                                                  .Select(x => new PaymentReceiveStatusVM
                                                  {
                                                      Id = x.header.Id,
                                                      Date = x.header.TransactionDate.AddHours(_utcTimeOffset),
                                                      TransactionNumber = x.header.TransactionNumber,
                                                      TransactionYear = x.header.TransactionYear,
                                                      BranchCode = x.header.BranchCode,
                                                      BranchName = x.header.Branch.Name.Trim(),
                                                      HeadOffice_Debit_AccountCode = x.header.HOCode,
                                                      HeadOffice_Debit_AccountName = x.master.AccountDescription,
                                                      HeadOffice_Credit_AccountCode = x.header.Branch.BranchAccount,
                                                      Amount = x.header.Total,
                                                      CNIC = x.header.CNIC,
                                                      TrnId = x.header.TrnId,
                                                      FromBankName = x.header.FromBankName,
                                                      AccountTitle = x.header.AccountTitle,
                                                      ChequeNumber = x.header.ChequeNumber,
                                                      Remarks = x.header.Remarks + $" AG: CPV# {x.header.TransactionNumber} {x.header.Branch.Name.Trim()}",
                                                  })
                                                  .OrderBy(x => x.BranchCode)
                                                  .ThenBy(x => x.TransactionNumber)
                                                  .ToListAsync();

            foreach (var record in _branchPayments)
            {
                if (_headOfficeReceivedPayments.ContainsKey(record.TransactionNumber + record.BranchCode + record.TransactionYear))
                {
                    record.BRV_Number = _headOfficeReceivedPayments[record.TransactionNumber + record.BranchCode + record.TransactionYear].TransactionNumber;
                }
            }

            return _branchPayments
                    .WhereIf(Type != Constants.ALLDATA, x => x.BRV_Number == null)
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.BranchName.ToUpper().Contains(Search.ToUpper()));
        }

        public async Task<dynamic> GetItemReceiveAuto_Branch(string Type, string Search, string BranchCode1, string? FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _currentTransactionYear = string.IsNullOrEmpty(FinancialYear) ? _FinancialYear.GetCurrentFinancialYear() : FinancialYear;

            // Getting Head Office BRV which is Received from Payment Receive Status
            var _branchReceiveTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.REC && x.BranchCode == BranchCode1 && x.Total != 0 && x.Transactions.Count != 0 && x.TransactionYear == _currentTransactionYear && x.ReferenceCode == Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES)
                .ToDictionaryAsync(x => x.IssueNumber + x.BranchCode);


            var _headOfficeIssueTransactions = await _dbContext.Headers
                                                  .Where(x => x.Type == TransactionType.ISS && x.BranchCode == Constants.HEADOFFICE && x.BranchCode1 == BranchCode1 && x.TransactionYear == _currentTransactionYear)
                                                  .Select(x => new BranchItemReceiveAutoVM
                                                  {
                                                      Id = x.Id,
                                                      IssueDate = x.TransactionDate,
                                                      IssueNumber = x.TransactionNumber,
                                                      BranchCode = x.BranchCode,
                                                      BranchName = x.Branch.Name.Trim(),
                                                      DONumber = x.OrderNumber ?? "",
                                                      Description = x.Remarks,
                                                      Quantity = x.Transactions.Sum(x => x.Quantity),
                                                      Remarks = x.OrderNumber + $" REC FROM HO, ISS# {x.TransactionNumber} {x.TransactionDate.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy")}",
                                                      ReceiveAutoDetailVMs = x.Transactions
                                                      .Select(x => new BranchItemReceiveAutoDetailVM
                                                      {
                                                          Id = x.Id,
                                                          Description = x.Description,
                                                          DebitAmount = x.DebitAmount,
                                                          CreditAmount = x.CreditAmount,
                                                          ItemCode = x.ItemCode,
                                                          Quantity = x.Quantity,
                                                          PurchaseRate = x.PurchaseRate,
                                                          SaleRate = x.SaleRate,
                                                          SalemanRate = x.SalemanRate,
                                                          FixRate = x.FixRate,
                                                          ActualRate = x.ActualRate,

                                                          SerialNumbers = x.SerialNumbers,

                                                          //Discount Fields
                                                          SalesmanCommission = x.SalesmanCommission ?? 0,
                                                          EarlyPaymentDiscount = x.EarlyPaymentDiscount,
                                                          RebateDiscount = x.RebateDiscount,
                                                          SpecialDiscount = x.SpecialDiscount,
                                                          SlabDiscount = x.SlabDiscount,
                                                          SellInIncentive = x.SellInIncentive,
                                                          SellOutIncentive = x.SellOutIncentive,
                                                          QuarterDiscount = x.QuarterDiscount,
                                                          TourDiscount = x.TourDiscount,
                                                          Other1 = x.Other1,
                                                          Other2 = x.Other2,
                                                          Other3 = x.Other3,
                                                          Other4 = x.Other4,
                                                          Other5 = x.Other5,
                                                          AnnualIncentive = x.AnnualIncentive,
                                                          HeadOfficeOverhead = x.HeadOfficeOverhead,

                                                          IsSerialNumberRequired = x.Item.IsSerialNumberRequired,

                                                          HalafRate = x.HalafRate,
                                                          StoreCode = x.StoreCode
                                                      })
                                                      .ToList(),
                                                  })
                                                  .Where(x => x.Quantity != 0)
                                                  .OrderBy(x => x.IssueDate)
                                                  .ToListAsync();

            foreach (var record in _headOfficeIssueTransactions)
            {
                if (_branchReceiveTransactions.ContainsKey(record.IssueNumber + BranchCode1))
                {
                    record.ReceiveNumber = _branchReceiveTransactions[record.IssueNumber + BranchCode1].TransactionNumber ?? "";
                    record.ReceiveDate = _branchReceiveTransactions[record.IssueNumber + BranchCode1].TransactionDate;
                }
            }

            return _headOfficeIssueTransactions
                    .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => x.ReceiveNumber == "")
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.IssueNumber.ToUpper().Contains(Search.ToUpper()) || x.DONumber.ToUpper().Contains(Search.ToUpper()) || x.ReceiveNumber.ToUpper().Contains(Search.ToUpper()));
        }

        public async Task<dynamic> GetItemReceiveAuto_HeadOffice(string Type, string Search, string StoreCode, string? FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _currentTransactionYear = string.IsNullOrEmpty(FinancialYear) ? _FinancialYear.GetCurrentFinancialYear() : FinancialYear;

            var _headOfficeReceiveTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.REC && x.BranchCode == Constants.HEADOFFICE && x.Transactions.Where(x => x.StoreCode == StoreCode).Count() > 0 && x.Total != 0 && x.TransactionYear == _currentTransactionYear)
                //Exlude Item Receive Voucher Against Sale Return
                .Where(x => x.FromTransactionNumber == null)
                .ToDictionaryAsync(x => x.IssueNumber + x.BranchCode1);

            var _branchIssueTransactions = await _dbContext.Headers
                                                  .Where(x => x.Type == TransactionType.ISS && x.BranchCode != Constants.HEADOFFICE && x.Transactions.Where(x => x.StoreCode == StoreCode).Count() > 0 && x.TransactionYear == _currentTransactionYear)
                                                  //Only Requird Normal Branch Item Issues (Not Required Item Issues Which are Against SRN)
                                                  .Where(x => x.TrnId == null)
                                                  .Select(x => new BranchItemReceiveAutoVM
                                                  {
                                                      Id = x.Id,
                                                      BranchHOCode = x.Branch.BranchAccount,
                                                      BranchCode = x.BranchCode,
                                                      BranchName = x.Branch.Name.Trim(),
                                                      IssueDate = x.TransactionDate,
                                                      IssueNumber = x.TransactionNumber,
                                                      DONumber = x.OrderNumber ?? "",
                                                      Description = x.Remarks,
                                                      Quantity = x.Transactions.Where(x => x.StoreCode == StoreCode).Sum(x => x.Quantity),
                                                      Remarks = x.OrderNumber + $" REC AT HO, FROM {x.Branch.Abbreviation.Trim()} ISS# {x.TransactionNumber} {x.TransactionDate.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy")}",
                                                      ReceiveAutoDetailVMs = x.Transactions.Where(x => x.StoreCode == StoreCode)
                                                      .Select(x => new BranchItemReceiveAutoDetailVM
                                                      {
                                                          Id = x.Id,
                                                          Description = x.Description,
                                                          DebitAmount = x.DebitAmount,
                                                          CreditAmount = x.CreditAmount,
                                                          ItemCode = x.ItemCode,
                                                          Quantity = x.Quantity,
                                                          PurchaseRate = x.PurchaseRate,
                                                          SaleRate = x.SaleRate,
                                                          SalemanRate = x.SalemanRate,
                                                          FixRate = x.FixRate,
                                                          ActualRate = x.ActualRate,

                                                          SerialNumbers = x.SerialNumbers,

                                                          //Discount Fields
                                                          SalesmanCommission = x.SalesmanCommission ?? 0,
                                                          EarlyPaymentDiscount = x.EarlyPaymentDiscount,
                                                          RebateDiscount = x.RebateDiscount,
                                                          SpecialDiscount = x.SpecialDiscount,
                                                          SlabDiscount = x.SlabDiscount,
                                                          SellInIncentive = x.SellInIncentive,
                                                          SellOutIncentive = x.SellOutIncentive,
                                                          QuarterDiscount = x.QuarterDiscount,
                                                          TourDiscount = x.TourDiscount,
                                                          Other1 = x.Other1,
                                                          Other2 = x.Other2,
                                                          Other3 = x.Other3,
                                                          Other4 = x.Other4,
                                                          Other5 = x.Other5,
                                                          AnnualIncentive = x.AnnualIncentive,
                                                          HeadOfficeOverhead = x.HeadOfficeOverhead,

                                                          IsSerialNumberRequired = x.Item.IsSerialNumberRequired,

                                                          HalafRate = x.HalafRate,
                                                          StoreCode = x.StoreCode
                                                      })
                                                      .ToList(),
                                                  })
                                                  .Where(x => x.Quantity != 0)
                                                  .OrderBy(x => x.IssueDate)
                                                  .ToListAsync();

            foreach (var record in _branchIssueTransactions)
            {
                if (_headOfficeReceiveTransactions.ContainsKey(record.IssueNumber + record.BranchCode))
                {
                    record.ReceiveNumber = _headOfficeReceiveTransactions[record.IssueNumber + record.BranchCode].TransactionNumber ?? "";
                    record.ReceiveDate = _headOfficeReceiveTransactions[record.IssueNumber + record.BranchCode].TransactionDate;
                }

                //Sent back on Receive - the save is refused if the branch changed this issue in the meantime
                record.SourceStamp = GodownSourceStamp.Compute(record.ReceiveAutoDetailVMs.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)));
            }

            return _branchIssueTransactions
                    .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => x.ReceiveNumber == "")
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.IssueNumber.ToUpper().Contains(Search.ToUpper()) || x.DONumber.ToUpper().Contains(Search.ToUpper()) || x.ReceiveNumber.ToUpper().Contains(Search.ToUpper()));
        }

        public async Task<dynamic> GetItemSaleStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _currentTransactionYear = string.IsNullOrEmpty(FinancialYear) ? _FinancialYear.GetCurrentFinancialYear() : FinancialYear;

            var _headOfficeIssueTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.ISS && x.BranchCode == Constants.HEADOFFICE && x.StoreCode == StoreCode && x.Total != 0 && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionYear == _currentTransactionYear)
                .Include(x => x.Transactions)
                .ToDictionaryAsync(x => x.IssueNumber + x.OrderNumber + x.BranchCode1 + x.StoreCode);
            //INV
            var _branchDmd_InvTransactions = await _dbContext.Headers
                                                  .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.TransactionYear == _currentTransactionYear)
                                                  .Where(x => (x.Type == TransactionType.INV) && x.BranchCode != Constants.HEADOFFICE && x.Transactions.Where(x => x.StoreCode == StoreCode).Count() > 0)
                                                  .Select(x => new HeadOfficeItemStatusAutoVM
                                                  {
                                                      Id = x.Id,
                                                      Datetime = x.TransactionDate.AddHours(_utcTimeOffset),
                                                      Type = x.Type,
                                                      TransactionNumber = x.TransactionNumber,
                                                      Remarks = x.CustomerName,
                                                      MobileNumber = x.MobileNumber,
                                                      ProductCount = x.Transactions.Where(x => x.StoreCode == StoreCode).Sum(x => x.Quantity),
                                                      EmployeeCode = x.EmployeeCode,
                                                      BranchAccountInHO = x.Branch.BranchAccount,
                                                      BranchCode = x.BranchCode,
                                                      BranchName = x.Branch.Name.Trim(),
                                                      Description = $"ISSUE AG: INV # {x.TransactionNumber} {x.Branch.Name.Trim()}",
                                                      ItemStatusAutoDetailVM = x.Transactions.Where(x => x.StoreCode == StoreCode)
                                                      .Select(x => new HeadOfficeItemStatusAutoDetailVM
                                                      {
                                                          Id = x.Id,
                                                          Description = x.Description,
                                                          //DebitAmount = x.DebitAmount,
                                                          DebitAmount = (x.Quantity * x.SalemanRate) ?? 0,
                                                          CreditAmount = x.CreditAmount,
                                                          ItemCode = x.ItemCode,
                                                          Quantity = x.Quantity,
                                                          PurchaseRate = x.PurchaseRate,
                                                          SaleRate = x.SaleRate,
                                                          SalemanRate = x.SalemanRate,
                                                          FixRate = x.FixRate,
                                                          ActualRate = x.ActualRate,
                                                          HalafRate = x.HalafRate,

                                                          SerialNumbers = x.SerialNumbers,

                                                          //Discount Fields
                                                          SalesmanCommission = x.SalesmanCommission ?? 0,
                                                          EarlyPaymentDiscount = x.EarlyPaymentDiscount,
                                                          RebateDiscount = x.RebateDiscount,
                                                          SpecialDiscount = x.SpecialDiscount,
                                                          SlabDiscount = x.SlabDiscount,
                                                          SellInIncentive = x.SellInIncentive,
                                                          SellOutIncentive = x.SellOutIncentive,
                                                          QuarterDiscount = x.QuarterDiscount,
                                                          TourDiscount = x.TourDiscount,
                                                          Other1 = x.Other1,
                                                          Other2 = x.Other2,
                                                          Other3 = x.Other3,
                                                          Other4 = x.Other4,
                                                          Other5 = x.Other5,
                                                          AnnualIncentive = x.AnnualIncentive,
                                                          HeadOfficeOverhead = x.HeadOfficeOverhead,

                                                          IsSerialNumberRequired = x.Item.IsSerialNumberRequired,

                                                          StoreCode = x.StoreCode
                                                      })
                                                      .ToList(),
                                                  })
                                                  .Where(x => x.ProductCount != 0)
                                                  .ToListAsync();
            //DMD
            _branchDmd_InvTransactions.AddRange(await _dbContext.Headers
                                                 .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.TransactionYear == _currentTransactionYear)
                                                 .Where(x => (x.Type == TransactionType.DMD) && x.BranchCode != Constants.HEADOFFICE && x.StoreCode == StoreCode)
                                                 .Select(x => new HeadOfficeItemStatusAutoVM
                                                 {
                                                     Id = x.Id,
                                                     Datetime = x.TransactionDate.AddHours(_utcTimeOffset),
                                                     Type = x.Type,
                                                     TransactionNumber = x.TransactionNumber,
                                                     Remarks = x.Remarks,
                                                     MobileNumber = x.MobileNumber,
                                                     ProductCount = x.Details.Sum(x => x.Quantity),
                                                     EmployeeCode = x.EmployeeCode,
                                                     BranchAccountInHO = x.Branch.BranchAccount,
                                                     BranchCode = x.BranchCode,
                                                     BranchName = x.Branch.Name.Trim(),
                                                     Description = $"ISSUE AG: DMD # {x.TransactionNumber} {x.Branch.Name.Trim()}",
                                                     ItemStatusAutoDetailVM = x.Details
                                                     .Select(x => new HeadOfficeItemStatusAutoDetailVM
                                                     {
                                                         Id = x.Id,
                                                         Description = x.Description,
                                                         DebitAmount = x.DebitAmount,
                                                         CreditAmount = x.CreditAmount,
                                                         ItemCode = x.ItemCode,
                                                         Quantity = x.Quantity,
                                                         PurchaseRate = x.PurchaseRate,
                                                         SaleRate = x.SaleRate,
                                                         SalemanRate = x.SalemanRate,
                                                         FixRate = x.FixRate,
                                                         ActualRate = x.ActualRate,
                                                         HalafRate = x.HalafRate,

                                                         SerialNumbers = x.SerialNumbers,

                                                         //Discount Fields
                                                         SalesmanCommission = x.Item.SalesmanCommission ?? 0,
                                                         EarlyPaymentDiscount = x.Item.EarlyPaymentDiscount ?? 0,
                                                         RebateDiscount = x.Item.RebateDiscount ?? 0,
                                                         SpecialDiscount = x.Item.SpecialDiscount ?? 0,
                                                         SlabDiscount = x.Item.SlabDiscount ?? 0,
                                                         SellInIncentive = x.Item.SellInIncentive ?? 0,
                                                         SellOutIncentive = x.Item.SellOutIncentive ?? 0,
                                                         QuarterDiscount = x.Item.QuarterDiscount ?? 0,
                                                         TourDiscount = x.Item.TourDiscount ?? 0,
                                                         Other1 = x.Item.Other1 ?? 0,
                                                         Other2 = x.Item.Other2 ?? 0,
                                                         Other3 = x.Item.Other3 ?? 0,
                                                         Other4 = x.Item.Other4 ?? 0,
                                                         Other5 = x.Item.Other5 ?? 0,
                                                         AnnualIncentive = x.Item.AnnualIncentive ?? 0,
                                                         HeadOfficeOverhead = x.Item.HeadOfficeOverhead ?? 0,

                                                         IsSerialNumberRequired = x.Item.IsSerialNumberRequired,

                                                         StoreCode = x.StoreCode
                                                     })
                                                     .ToList(),
                                                 })
                                                 .Where(x => x.ProductCount != 0)
                                                 .ToListAsync());

            _branchDmd_InvTransactions = _branchDmd_InvTransactions
                                        .OrderBy(x => x.Datetime)
                                        .ToList();

            foreach (var record in _branchDmd_InvTransactions)
            {
                //Sent back on Issue / Resolve - the save is refused if the branch changed this sale / demand in the meantime
                record.SourceStamp = GodownSourceStamp.Compute(record.ItemStatusAutoDetailVM.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)));

                if (record.Type == TransactionType.INV && _headOfficeIssueTransactions.ContainsKey(record.TransactionNumber + record.BranchCode + StoreCode))
                {
                    foreach (var item in record.ItemStatusAutoDetailVM)
                    {
                        var ItemIssueList = _headOfficeIssueTransactions[record.TransactionNumber + record.BranchCode + StoreCode].Transactions;

                        var _requiredItemFromItemIssue = ItemIssueList.FirstOrDefault(x => x.ItemCode == item.ItemCode && x.Quantity == item.Quantity && x.Status != 5);
                        if (_requiredItemFromItemIssue != null)
                        {
                            //D Stands for Delivered
                            item.Status = Constants.DELIVERED;
                            //We are required to delete the scaned entry
                            //So there is no conflict if same ItemCode Exists
                            _requiredItemFromItemIssue.Status = 5;
                        }
                        else
                        {
                            item.Status = Constants.NOT_DELIVERED;
                        }
                    }

                    record.IssueNumber = _headOfficeIssueTransactions[record.TransactionNumber + record.BranchCode + StoreCode].TransactionNumber ?? "";
                    record.IssueId = _headOfficeIssueTransactions[record.TransactionNumber + record.BranchCode + StoreCode].Id;
                    record.Status = (
                        record.ItemStatusAutoDetailVM.Where(x => x.Status == Constants.NOT_DELIVERED).Count() > 0
                     || record.ItemStatusAutoDetailVM.Count != _headOfficeIssueTransactions[record.TransactionNumber + record.BranchCode + StoreCode].Transactions.Count) ?

                        Constants.NOT_DELIVERED :
                        Constants.DELIVERED;
                }
                else if (record.Type == TransactionType.DMD && _headOfficeIssueTransactions.ContainsKey(record.TransactionNumber + record.TransactionNumber + record.BranchCode + StoreCode))
                {
                    foreach (var item in record.ItemStatusAutoDetailVM)
                    {
                        var ItemIssueList = _headOfficeIssueTransactions[record.TransactionNumber + record.TransactionNumber + record.BranchCode + StoreCode].Transactions;

                        var _requiredItemFromItemIssue = ItemIssueList.FirstOrDefault(x => x.ItemCode == item.ItemCode && x.Quantity == item.Quantity && x.Status != 5);
                        if (_requiredItemFromItemIssue != null)
                        {
                            //D Stands for Delivered
                            item.Status = Constants.DELIVERED;
                            //We are required to delete the scaned entry
                            //So there is no conflict if same ItemCode Exists
                            _requiredItemFromItemIssue.Status = 5;
                        }
                        else
                        {
                            item.Status = Constants.NOT_DELIVERED;
                        }
                    }

                    record.IssueNumber = _headOfficeIssueTransactions[record.TransactionNumber + record.TransactionNumber + record.BranchCode + StoreCode].TransactionNumber ?? "";
                    record.IssueId = _headOfficeIssueTransactions[record.TransactionNumber + record.TransactionNumber + record.BranchCode + StoreCode].Id;

                    record.Status = (
                        record.ItemStatusAutoDetailVM.Where(x => x.Status == Constants.NOT_DELIVERED).Count() > 0
                     || record.ItemStatusAutoDetailVM.Count != _headOfficeIssueTransactions[record.TransactionNumber + record.TransactionNumber + record.BranchCode + StoreCode].Transactions.Count) ?

                        Constants.NOT_DELIVERED :
                        Constants.DELIVERED;
                }
            }

            return _branchDmd_InvTransactions
                    .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => x.IssueNumber == "" || x.Status == Constants.NOT_DELIVERED)
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.IssueNumber.ToUpper().Contains(Search.ToUpper()) || x.Remarks.ToUpper().Contains(Search.ToUpper()) || x.TransactionNumber.ToUpper().Contains(Search.ToUpper()) || x.BranchName.ToUpper().Contains(Search.ToUpper()));
        }

        public async Task<dynamic> GetItemSaleReturnStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _currentTransactionYear = string.IsNullOrEmpty(FinancialYear) ? _FinancialYear.GetCurrentFinancialYear() : FinancialYear;

            var _headOfficeReceiveTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.REC && x.BranchCode == Constants.HEADOFFICE && x.StoreCode == StoreCode && x.Total != 0 && x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionYear == _currentTransactionYear)
                .ToDictionaryAsync(x => x.FromTransactionNumber + x.BranchCode1 + x.StoreCode);

            var _branchSRNTransactions = await _dbContext.Headers
                                                  .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.TransactionYear == _currentTransactionYear)
                                                  .Where(x => (x.Type == TransactionType.SRN) && x.BranchCode != Constants.HEADOFFICE && x.Transactions.Where(x => x.StoreCode == StoreCode).Count() > 0)
                                                  .Select(x => new HeadOfficeItemStatusAutoVM
                                                  {
                                                      Id = x.Id,
                                                      Datetime = x.TransactionDate,
                                                      Type = x.Type,
                                                      TransactionNumber = x.TransactionNumber,
                                                      InvoiceNumber = x.Invoice.TransactionNumber,
                                                      Remarks = x.CustomerName,
                                                      MobileNumber = x.MobileNumber,
                                                      ProductCount = x.Transactions.Where(x => x.StoreCode == StoreCode).Sum(x => x.Quantity),
                                                      EmployeeCode = x.EmployeeCode,
                                                      BranchAccountInHO = x.Branch.BranchAccount,
                                                      BranchCode = x.BranchCode,
                                                      BranchName = x.Branch.Name.Trim(),
                                                      Description = $"RECEIVE AG: SRN # {x.TransactionNumber} {x.Branch.Name.Trim()}",
                                                      ItemStatusAutoDetailVM = x.Transactions.Where(x => x.StoreCode == StoreCode)
                                                      .Select(x => new HeadOfficeItemStatusAutoDetailVM
                                                      {
                                                          Id = x.Id,
                                                          Description = x.Description,
                                                          //DebitAmount = x.DebitAmount,
                                                          DebitAmount = x.DebitAmount,
                                                          CreditAmount = (x.Quantity * x.SalemanRate) ?? 0,
                                                          ItemCode = x.ItemCode,
                                                          Quantity = x.Quantity,
                                                          PurchaseRate = x.PurchaseRate,
                                                          SaleRate = x.SaleRate,
                                                          SalemanRate = x.SalemanRate,
                                                          FixRate = x.FixRate,
                                                          ActualRate = x.ActualRate,

                                                          SerialNumbers = x.SerialNumbers,

                                                          //Discount Fields
                                                          SalesmanCommission = x.SalesmanCommission ?? 0,
                                                          EarlyPaymentDiscount = x.EarlyPaymentDiscount,
                                                          RebateDiscount = x.RebateDiscount,
                                                          SpecialDiscount = x.SpecialDiscount,
                                                          SlabDiscount = x.SlabDiscount,
                                                          SellInIncentive = x.SellInIncentive,
                                                          SellOutIncentive = x.SellOutIncentive,
                                                          QuarterDiscount = x.QuarterDiscount,
                                                          TourDiscount = x.TourDiscount,
                                                          Other1 = x.Other1,
                                                          Other2 = x.Other2,
                                                          Other3 = x.Other3,
                                                          Other4 = x.Other4,
                                                          Other5 = x.Other5,
                                                          AnnualIncentive = x.AnnualIncentive,
                                                          HeadOfficeOverhead = x.HeadOfficeOverhead,

                                                          IsSerialNumberRequired = x.Item.IsSerialNumberRequired,

                                                          HalafRate = x.HalafRate,
                                                          StoreCode = x.StoreCode
                                                      })
                                                      .ToList(),
                                                  })
                                                  .Where(x => x.ProductCount != 0)
                                                  .ToListAsync();

            _branchSRNTransactions = _branchSRNTransactions
                                        .OrderBy(x => x.Datetime)
                                        .ToList();

            foreach (var record in _branchSRNTransactions)
            {
                if (_headOfficeReceiveTransactions.ContainsKey(record.TransactionNumber + record.BranchCode + StoreCode))
                {
                    record.IssueNumber = _headOfficeReceiveTransactions[record.TransactionNumber + record.BranchCode + StoreCode].TransactionNumber ?? "";
                    record.BranchIssueNumber = _headOfficeReceiveTransactions[record.TransactionNumber + record.BranchCode + StoreCode].IssueNumber ?? "";
                }

                //Sent back on Receive - the save is refused if the branch changed this sale return in the meantime
                record.SourceStamp = GodownSourceStamp.Compute(record.ItemStatusAutoDetailVM.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)));
            }

            return _branchSRNTransactions
                    .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => x.IssueNumber == "")
                    .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.IssueNumber.ToUpper().Contains(Search.ToUpper()) || x.Remarks.ToUpper().Contains(Search.ToUpper()) || x.TransactionNumber.ToUpper().Contains(Search.ToUpper()) || x.BranchName.ToUpper().Contains(Search.ToUpper()));
        }

        /// <summary>
        /// Current lines of the branch document a godown status screen works from - sale (INV), demand (DMD),
        /// sale return (SRN) or a normal branch issue to HO (ISS) - read the same way the status lists read them.
        /// Exists = false when the document is gone (deleted). For a demand every line belongs to the godown on its
        /// header, so HeaderStoreCode is returned for the caller to compare.
        /// </summary>
        public async Task<(bool Exists, string? HeaderStoreCode, List<GodownSourceLine> Lines)> GetGodownSourceLines(string SourceType, string Number, string BranchCode, string FinancialYear)
        {
            var _query = _dbContext.Headers
                                   .Where(x => x.Type == SourceType &&
                                               x.TransactionNumber == Number &&
                                               x.BranchCode == BranchCode &&
                                               x.BranchCode != Constants.HEADOFFICE &&
                                               x.TransactionYear == FinancialYear);

            //Item Receive Auto lists normal branch issues only (an issue made against a sale return carries TrnId)
            if (SourceType == TransactionType.ISS)
                _query = _query.Where(x => x.TrnId == null);

            if (SourceType == TransactionType.DMD)
            {
                var _demand = await _query
                                    .Select(x => new
                                    {
                                        x.StoreCode,
                                        Lines = x.Details.Select(d => new { d.ItemCode, d.StoreCode, d.Quantity }).ToList()
                                    })
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync();

                if (_demand == null)
                    return (false, null, new());

                return (true, _demand.StoreCode, _demand.Lines.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)).ToList());
            }

            var _document = await _query
                                  .Select(x => new
                                  {
                                      Lines = x.Transactions.Select(t => new { t.ItemCode, t.StoreCode, t.Quantity }).ToList()
                                  })
                                  .AsNoTracking()
                                  .FirstOrDefaultAsync();

            if (_document == null)
                return (false, null, new());

            return (true, null, _document.Lines.Select(x => new GodownSourceLine(x.ItemCode ?? "", x.StoreCode ?? "", x.Quantity)).ToList());
        }

        public async Task<bool> HeadOffice_ItemIssueDuplicateChecker(string IssueNumber, string OrderNumber, string BranchCode1, string StoreCode)
        {
            var _headOfficeIssueTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.ISS && x.BranchCode == Constants.HEADOFFICE && x.Total != 0 && x.TransactionYear == _FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.IssueNumber == IssueNumber && x.OrderNumber == OrderNumber && x.BranchCode1 == BranchCode1 && x.StoreCode == StoreCode)
                .ToListAsync();

            if (_headOfficeIssueTransactions == null || _headOfficeIssueTransactions.Count == 0)
                return true;

            return false;
        }

        /// <summary>
        /// Head Office issues stock from a godown against a branch sale invoice. This returns
        /// what has actually left the godown so far, grouped by (ItemCode, StoreCode).
        ///
        /// One invoice can draw from several godowns, and each godown issues separately, so this
        /// is deliberately per item+godown rather than per invoice: a line whose godown has not
        /// issued yet must stay editable.
        /// </summary>
        public async Task<List<IssuedLineVM>> GetIssuedQuantitiesAgainstSale(string TransactionNumber, string BranchCode, string TransactionYear)
        {
            var _issuedLines = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.ISS
                         && x.BranchCode == Constants.HEADOFFICE
                         && x.Total != 0
                         && x.OrderNumber == TransactionNumber
                         && x.BranchCode1 == BranchCode
                         && x.TransactionYear == TransactionYear
                         //An issue raised against a branch demand carries the demand number in
                         //IssueNumber; one raised against a sale leaves it empty. Invoice and
                         //demand numbers overlap heavily, so without this filter a demand's
                         //issue would lock an unrelated invoice that shares its number.
                         && (x.IssueNumber == null || x.IssueNumber == ""))
                .SelectMany(x => x.Transactions, (h, t) => new
                {
                    IssueNumber = h.TransactionNumber,
                    t.ItemCode,
                    t.StoreCode,
                    t.Quantity
                })
                .AsNoTracking()
                .ToListAsync();

            //Grouped in memory: string.Join has no SQL translation, and this is a single
            //invoice's worth of rows.
            //Trimmed to match the sale view models, whose ItemCode/StoreCode getters trim.
            return _issuedLines
                .GroupBy(x => new { ItemCode = (x.ItemCode ?? "").Trim(), StoreCode = (x.StoreCode ?? "").Trim() })
                .Select(g => new IssuedLineVM
                {
                    ItemCode = g.Key.ItemCode,
                    StoreCode = g.Key.StoreCode,
                    Quantity = g.Sum(y => y.Quantity),
                    IssueNumbers = string.Join(", ", g.Select(y => y.IssueNumber).Distinct().OrderBy(y => y))
                })
                .ToList();
        }

        public async Task<bool> HeadOffice_ItemReceiveDuplicateChecker(string IssueNumber, string BranchCode1)
        {
            var _headOfficeReceiveTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.REC && x.BranchCode == Constants.HEADOFFICE && x.Total != 0 && x.TransactionYear == _FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.IssueNumber == IssueNumber && x.BranchCode1 == BranchCode1)
                .ToListAsync();

            if (_headOfficeReceiveTransactions == null || _headOfficeReceiveTransactions.Count == 0)
                return true;

            return false;
        }

        public async Task<bool> HeadOffice_SaleReturnStatus_ItemReceiveDuplicateChecker(string FromTransactionNumber, string BranchCode1, string StoreCode)
        {
            var _headOfficeReceiveTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.REC && x.BranchCode == Constants.HEADOFFICE && x.StoreCode == StoreCode && x.Total != 0 && x.TransactionYear == _FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.FromTransactionNumber == FromTransactionNumber && x.BranchCode1 == BranchCode1)
                .ToListAsync();

            if (_headOfficeReceiveTransactions == null || _headOfficeReceiveTransactions.Count == 0)
                return true;

            return false;
        }

        public async Task<bool> Branch_ItemReceiveDuplicateChecker(string IssueNumber, string BranchCode1)
        {
            var _currentTransactionYear = _FinancialYear.GetCurrentFinancialYear();

            // Getting Head Office BRV which is Received from Payment Receive Status
            var _branchReceiveTransactions = await _dbContext.Headers
                .Where(x => x.Type == TransactionType.REC && x.BranchCode == BranchCode1 && x.Total != 0 && x.Transactions.Count != 0 && x.TransactionYear == _currentTransactionYear && x.ReferenceCode == Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES)
                .Where(x => x.IssueNumber == IssueNumber && x.BranchCode == BranchCode1)
                .ToListAsync();

            if (_branchReceiveTransactions == null || _branchReceiveTransactions.Count == 0)
                return true;

            return false;
        }

        public async Task<bool> HeadOffice_PaymentReceiveDuplicateChecker(string FromTransactionNumber, string BranchCode1, string? FinancialYear)
        {
            // Getting Head Office BRV which is Received from Payment Receive Status
            var _headOfficeReceivedPayments = await _dbContext.Headers
                .Where(x => (x.Type == TransactionType.BRV || x.Type == TransactionType.CRV) && x.BranchCode == Constants.HEADOFFICE)
                .WhereIf(FinancialYear != null, x => x.TransactionYear == FinancialYear)
                .WhereIf(FinancialYear == null, x => x.TransactionYear == _FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.FromTransactionNumber == FromTransactionNumber && x.BranchCode1 == BranchCode1)
                .ToListAsync();

            if (_headOfficeReceivedPayments == null || _headOfficeReceivedPayments.Count == 0)
                return true;

            return false;
        }


        public async Task<List<Header>> GetItemMovement(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<Header> _allData = _dbContext.Headers
                                             .Where(x => x.Status != (int)Status.Deleted)
                                             .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                             .Where(x => x.BranchCode == Constants.HEADOFFICE)
                                             .Where(x => x.Type == TransactionType.MOV)
                                             .Where(x => x.StoreCode == queryParameters.ReportType || x.StoreCode == null)
                                             .WhereIf(_queryParams[1] == "P", x => x.Transactions.Where(x => x.TransactionStatus == Common.TransactionStatus.PENDING).Count() > 0)
                                             .WhereIf(_queryParams[1] == "D", x => x.Transactions.Where(x => x.TransactionStatus == Common.TransactionStatus.PENDING).Count() == 0)
                                             .Include(x => x.Transactions.OrderBy(x => x.Id));

            if (queryParameters.OrderBy != "null" && queryParameters.OrderBy != "transactionStatus")
            {
                _allData = _allData.OrderBy(queryParameters.FindSortOrder());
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
        public async Task<List<Transaction>> GetItemMovementReceive(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<Transaction> _allData = _dbContext.Transactions
                                             .Where(x => x.Quantity > 0)
                                             .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                             .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                             .Where(x => x.Type == TransactionType.MOV)
                                             .Where(x => x.StoreCode == queryParameters.ReportType || x.StoreCode == null)
                                             .WhereIf(_queryParams[1] == "P", x => x.TransactionStatus == TransactionStatus.PENDING)
                                             .WhereIf(_queryParams[1] == "D", x => x.TransactionStatus == null)
                                             .Include(x => x.Header);

            if (queryParameters.OrderBy != "null" && queryParameters.OrderBy != "fromStoreCode")
            {
                _allData = _allData.OrderBy(queryParameters.FindSortOrder());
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

        public async Task<Header> GetItemMovementReceiveById(ItemMovementReceiveQueryParameters queryParameters)
        {
            var _allData = await _dbContext.Headers
                                            .Where(x => x.Type == TransactionType.MOV && x.TransactionYear == queryParameters.FinancialYear && x.TransactionNumber == queryParameters.TransactionNumber)
                                            .Include(x => x.Transactions.OrderBy(x => x.Id).Where(x => x.StoreCode == queryParameters.StoreCode))
                                            .FirstOrDefaultAsync();

            return _allData;
        }
        public async Task<int> ItemMovementReceiveAcknowledge(int receivingEntryId, UserSessionVM UserSession)
        {
            var _clickedEntry = await _dbContext.Transactions
                                                .Include(x => x.Header)
                                                .ThenInclude(x => x.Transactions)
                                                 .ThenInclude(x => x.ItemSerialNumberHistories)
                                                .Include(x => x.ItemSerialNumberHistories)
                                                .FirstOrDefaultAsync(x => x.Id == receivingEntryId);

            if (_clickedEntry == null)
                throw new Exception("Record Not Found!");

            if (_clickedEntry.TransactionStatus == null)
                throw new Exception("Already Acknowledged!");

            var _itemMovementEntryList = _clickedEntry.Header.Transactions
                                                         .Where(x => x.ItemCode == _clickedEntry.ItemCode &&
                                                                   x.ItemSerial?.ToUpper() == _clickedEntry.ItemSerial?.ToUpper() &&
                                                                   x.StoreCode == Constants.STOCK_IN_TRANSIT_STORE &&
                                                                   x.Quantity == -_clickedEntry.Quantity)
                                                         .ToList();
            if (_itemMovementEntryList.Count() == 0)
                throw new Exception("Entry Not Found in Item Movement!");

            if (_itemMovementEntryList.Count() > 1)
                throw new Exception("Duplication Error Occurred in Item Movement!");

            var _itemMovementEntry = _itemMovementEntryList.FirstOrDefault();

            _clickedEntry.ModificationDate = DateTime.UtcNow;
            _clickedEntry.ModifiedBy = UserSession.UserName;

            _clickedEntry.CreationDate = DateTime.UtcNow;
            _clickedEntry.CreatedBy = UserSession.UserName;


            //_clickedEntry.TransactionDate = DateTime.UtcNow;
            _clickedEntry.TransactionDate = _clickedEntry.Header.TransactionDate;
            _clickedEntry.TransactionStatus = null;

            foreach (var serialNumberItem in _clickedEntry.ItemSerialNumberHistories)
            {
                serialNumberItem.TransactionDate = _clickedEntry.TransactionDate;

                serialNumberItem.CreationDate = _clickedEntry.CreationDate;
                serialNumberItem.CreatedBy = _clickedEntry.CreatedBy;

                serialNumberItem.ModificationDate = _clickedEntry.ModificationDate;
                serialNumberItem.ModifiedBy = _clickedEntry.ModifiedBy;
            }

            _itemMovementEntry.ModificationDate = DateTime.UtcNow;
            _itemMovementEntry.ModifiedBy = UserSession.UserName;

            _itemMovementEntry.CreationDate = DateTime.UtcNow;
            _itemMovementEntry.CreatedBy = UserSession.UserName;


            //_itemMovementEntry.TransactionDate = DateTime.UtcNow;
            _itemMovementEntry.TransactionDate = _clickedEntry.Header.TransactionDate;
            _itemMovementEntry.TransactionStatus = null;

            foreach (var serialNumberItem in _itemMovementEntry.ItemSerialNumberHistories)
            {
                serialNumberItem.TransactionDate = _itemMovementEntry.TransactionDate;

                serialNumberItem.CreationDate = _itemMovementEntry.CreationDate;
                serialNumberItem.CreatedBy = _itemMovementEntry.CreatedBy;

                serialNumberItem.ModificationDate = _itemMovementEntry.ModificationDate;
                serialNumberItem.ModifiedBy = _itemMovementEntry.ModifiedBy;
            }

            _dbContext.Update(_itemMovementEntry);

            // Save changes to the database
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<Header> GetPurchaseDetailsByPO(string PurchaseOrderNumber, string FinancialYear)
        {
            var _purchaseOrder = await _dbContext.Headers
                                                 .Where(x => x.TransactionYear == FinancialYear)
                                                 .Where(x => x.BranchCode == Constants.HEADOFFICE)
                                                 .Where(x => x.Type == TransactionType.ORD && x.TransactionNumber == PurchaseOrderNumber)
                                                 .Include(x => x.Details)
                                                    .ThenInclude(x => x.Item)
                                                 .FirstOrDefaultAsync();

            if (_purchaseOrder == null)
                throw new Exception("Purchase Order Not Found!");

            var _purchaseDetails = await _dbContext.Transactions
                                                   .Where(x => x.TransactionYear == FinancialYear)
                                                   .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                   .Where(x => x.Type == TransactionType.BIL && x.OrderNumber == PurchaseOrderNumber)
                                                   .ToListAsync();

            foreach (var detail in _purchaseOrder.Details)
            {
                detail.Quantity -= _purchaseDetails.Where(x => x.ItemCode == detail.ItemCode).Sum(x => x.Quantity);
                _purchaseOrder.Transactions.Add(new Transaction
                {
                    ItemCode = detail.ItemCode,
                    Item = detail.Item,
                    Description = detail.Description,
                    Quantity = detail.Quantity,

                    //Get Current Values of All Fields
                    PurchaseRate = detail.Item.PurchaseRate ?? 0,
                    ActualRate = detail.Item.ActualRate,

                    //Discount Fields
                    SalesmanCommission = detail.Item.SalesmanCommission ?? 0,
                    EarlyPaymentDiscount = detail.Item.EarlyPaymentDiscount ?? 0,
                    RebateDiscount = detail.Item.RebateDiscount ?? 0,
                    SpecialDiscount = detail.Item.SpecialDiscount ?? 0,
                    SlabDiscount = detail.Item.SlabDiscount ?? 0,
                    SellInIncentive = detail.Item.SellInIncentive ?? 0,
                    SellOutIncentive = detail.Item.SellOutIncentive ?? 0,
                    QuarterDiscount = detail.Item.QuarterDiscount ?? 0,
                    TourDiscount = detail.Item.TourDiscount ?? 0,
                    Other1 = detail.Item.Other1 ?? 0,
                    Other2 = detail.Item.Other2 ?? 0,
                    Other3 = detail.Item.Other3 ?? 0,
                    Other4 = detail.Item.Other4 ?? 0,
                    Other5 = detail.Item.Other5 ?? 0,
                    AnnualIncentive = detail.Item.AnnualIncentive ?? 0,
                    HeadOfficeOverhead = detail.Item.HeadOfficeOverhead ?? 0,

                    RetailRate = detail.Item.RetailRate,

                    TaxAmount = detail.Item.SalesTax ?? 0,
                    IncomeTax = detail.Item.AdvanceIncomeTax ?? 0,
                    DiscountAmount = detail.Item.DiscountOnInvoice ?? 0,
                    IsSerialNumberRequired = detail.Item.IsSerialNumberRequired,
                });
            }

            _purchaseOrder.Transactions = _purchaseOrder.Transactions.Where(x => x.Quantity > 0).ToList();

            if (_purchaseOrder.Transactions.Count == 0)
            {
                var uniqueTransactionNumbers = string.Join(", ",
                                                               _purchaseDetails
                                                                .Select(x => x.TransactionNumber)
                                                                .Distinct());

                throw new Exception($"All Items of this Purchase Order are Already Purchased in PUR # {uniqueTransactionNumbers}!");

            }

            return _purchaseOrder;
        }
        public async Task<Header> GetPurchaseDetailsByGRN(string GRNNumber, string FinancialYear)
        {
            var _goodsReceiveNote = await _dbContext.Headers
                                                 .Where(x => x.TransactionYear == FinancialYear)
                                                 .Where(x => x.BranchCode == Constants.HEADOFFICE)
                                                 .Where(x => x.Type == TransactionType.GRN && x.TransactionNumber == GRNNumber)
                                                 .Include(x => x.Details)
                                                    .ThenInclude(x => x.Item)
                                                 .FirstOrDefaultAsync();

            if (_goodsReceiveNote == null)
                throw new Exception("Purchase Order Not Found!");

            var _purchaseDetails = await _dbContext.Transactions
                                                   .Where(x => x.TransactionYear == FinancialYear)
                                                   .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                   .Where(x => x.Type == TransactionType.BIL && x.Header.GRNNumber == GRNNumber)
                                                   .ToListAsync();

            foreach (var detail in _goodsReceiveNote.Details)
            {
                detail.Quantity -= _purchaseDetails.Where(x => x.ItemCode == detail.ItemCode && x.StoreCode == x.StoreCode).Sum(x => x.Quantity);

                //Here I also remove received serial numbers
                detail.SerialNumbers = detail.SerialNumbers?
                                                        .Except(_purchaseDetails
                                                                .Where(x => x.ItemCode == detail.ItemCode)
                                                                .SelectMany(x => x.SerialNumbers ?? new List<string>())
                                                                .ToList() ?? new List<string>())
                                                        .ToList();

                _goodsReceiveNote.Transactions.Add(new Transaction
                {
                    ItemCode = detail.ItemCode,
                    Item = detail.Item,
                    Description = detail.Description,
                    Quantity = detail.Quantity,
                    StoreCode = detail.StoreCode,

                    //Patch Same Rates which are in GRN
                    PurchaseRate = detail.PurchaseRate ?? 0,
                    ActualRate = detail.ActualRate,
                    RetailRate = detail.RetailRate,

                    TaxAmount = detail.Item.SalesTax ?? 0,
                    IncomeTax = detail.Item.AdvanceIncomeTax ?? 0,
                    DiscountAmount = detail.Item.DiscountOnInvoice ?? 0,

                    //Discount Fields
                    SalesmanCommission = detail.Item.SalesmanCommission ?? 0,
                    EarlyPaymentDiscount = detail.Item.EarlyPaymentDiscount ?? 0,
                    RebateDiscount = detail.Item.RebateDiscount ?? 0,
                    SpecialDiscount = detail.Item.SpecialDiscount ?? 0,
                    SlabDiscount = detail.Item.SlabDiscount ?? 0,
                    SellInIncentive = detail.Item.SellInIncentive ?? 0,
                    SellOutIncentive = detail.Item.SellOutIncentive ?? 0,
                    QuarterDiscount = detail.Item.QuarterDiscount ?? 0,
                    TourDiscount = detail.Item.TourDiscount ?? 0,
                    Other1 = detail.Item.Other1 ?? 0,
                    Other2 = detail.Item.Other2 ?? 0,
                    Other3 = detail.Item.Other3 ?? 0,
                    Other4 = detail.Item.Other4 ?? 0,
                    Other5 = detail.Item.Other5 ?? 0,
                    AnnualIncentive = detail.Item.AnnualIncentive ?? 0,
                    HeadOfficeOverhead = detail.Item.HeadOfficeOverhead ?? 0,

                    SerialNumbers = detail.SerialNumbers,

                    IsSerialNumberRequired = detail.Item.IsSerialNumberRequired,
                });
            }

            _goodsReceiveNote.Transactions = _goodsReceiveNote.Transactions.Where(x => x.Quantity > 0).ToList();

            if (_goodsReceiveNote.Transactions.Count == 0)
            {
                var uniqueTransactionNumbers = string.Join(", ",
                                                               _purchaseDetails
                                                                .Select(x => x.TransactionNumber)
                                                                .Distinct());

                throw new Exception($"All Items of this GRN are Already Converted in PUR # {uniqueTransactionNumbers}!");

            }

            return _goodsReceiveNote;
        }

        public async Task<Header> GetGRNDetailsByPO(string PurchaseOrderNumber, string FinancialYear)
        {
            var _purchaseOrder = await _dbContext.Headers
                                                 .Where(x => x.TransactionYear == FinancialYear)
                                                 .Where(x => x.BranchCode == Constants.HEADOFFICE)
                                                 .Where(x => x.Type == TransactionType.ORD && x.TransactionNumber == PurchaseOrderNumber)
                                                 .Include(x => x.Details)
                                                    .ThenInclude(x => x.Item)
                                                 .FirstOrDefaultAsync();

            if (_purchaseOrder == null)
                throw new Exception("Purchase Order Not Found!");

            var _grnDetails = await _dbContext.Details
                                                   .Where(x => x.BranchCode == Constants.HEADOFFICE)
                                                   .Where(x => x.Type == TransactionType.GRN && x.Header.OrderNumber == PurchaseOrderNumber && x.Header.Subject == FinancialYear)
                                                   .ToListAsync();

            foreach (var detail in _purchaseOrder.Details)
            {
                detail.Quantity -= _grnDetails.Where(x => x.ItemCode == detail.ItemCode).Sum(x => x.Quantity);
                //Get Current Values of All Fields
                detail.PurchaseRate = detail.Item.PurchaseRate ?? 0;
                detail.ActualRate = detail.Item.ActualRate;

                detail.RetailRate = detail.Item.RetailRate;

                detail.TaxAmount = detail.Item.SalesTax ?? 0;
                detail.IncomeTax = detail.Item.AdvanceIncomeTax ?? 0;
                detail.DiscountAmount = detail.Item.DiscountOnInvoice ?? 0;
                detail.IsSerialNumberRequired = detail.Item.IsSerialNumberRequired;
            }

            _purchaseOrder.Details = _purchaseOrder.Details.Where(x => x.Quantity > 0).ToList();

            if (_purchaseOrder.Details.Count == 0)
            {
                var uniqueTransactionNumbers = string.Join(", ",
                                                               _grnDetails
                                                                .Select(x => x.TransactionNumber)
                                                                .Distinct());

                throw new Exception($"All Items of this Purchase Order are Already Added in GRN # {uniqueTransactionNumbers}!");
            }

            return _purchaseOrder;
        }

        public async Task<Header> GetPurchaseReturnDetailsByPUR(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            var _purchase = await _dbContext.Headers
                                        .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                        .Where(x => x.BranchCode == _queryParams[0])
                                        .Where(x => x.Type == _queryParams[1] && x.TransactionNumber == queryParameters.Search)
                                        .Include(x => x.Transactions)
                                         .ThenInclude(x => x.Item)
                                        .FirstOrDefaultAsync();

            if (_purchase == null)
                throw new Exception("Purchase Not Found!");

            var _purchaseReturnDetails = await _dbContext.Transactions
                                                   .Where(x => x.CompanyCode == _queryParams[0])
                                                   .Where(x => x.Type == TransactionType.PRN && x.Header.ReferenceTransactionId == _purchase.Id)
                                                   .GroupBy(x => x.ItemCode)
                                                   .Select(x => new Transaction
                                                   {
                                                       ItemCode = x.Key,
                                                       Quantity = x.Sum(x => x.Quantity)
                                                   })
                                                   .ToListAsync();

            foreach (var purchaseReturnItem in _purchaseReturnDetails)
            {
                var TotalReturnQuantity = purchaseReturnItem.Quantity;

                var _itemDetails = _purchase.Transactions.Where(x => x.ItemCode == purchaseReturnItem.ItemCode);

                foreach (var item in _itemDetails)
                {
                    if (TotalReturnQuantity > item.Quantity)
                    {
                        TotalReturnQuantity -= item.Quantity;
                        item.Quantity = 0;

                    }
                    else
                    {
                        item.Quantity -= TotalReturnQuantity;
                        TotalReturnQuantity = 0;
                    }

                    if (TotalReturnQuantity == 0)
                        break;
                }
            }

            _purchase.Transactions = _purchase.Transactions.Where(x => x.Quantity > 0).ToList();

            if (_purchase.Transactions.Count == 0)
            {
                var uniqueTransactionNumbers = string.Join(", ",
                                                await _dbContext.Transactions
                                                    .Where(x => x.CompanyCode == _queryParams[0])
                                                    .Where(x => x.Type == TransactionType.PRN &&
                                                                x.Header.ReferenceTransactionId == _purchase.Id)
                                                    .Select(x => x.TransactionNumber)
                                                    .Distinct()
                                                    .ToListAsync()
                                              );

                throw new Exception($"All Items of this Purchase are Already Returned in PRN # {uniqueTransactionNumbers}!");
            }
            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters
                                          .FirstOrDefaultAsync(x => x.BranchCode == _queryParams[0] && x.AccountCode == _purchase.ReferenceCode);
            #endregion

            if (_master != null)
                _purchase.ReferenceAccountName = _master.AccountDescription;

            return _purchase;
        }

        public async Task<Header> GetSaleReturnDetailsByINV(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            var _sale = await _dbContext.Headers
                                        .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                        .Where(x => x.BranchCode == _queryParams[0])
                                        .Where(x => x.Type == _queryParams[1] && x.TransactionNumber == queryParameters.Search)
                                        .Include(x => x.Transactions)
                                         .ThenInclude(x => x.Item)
                                          .ThenInclude(x => x.Category)
                                        .FirstOrDefaultAsync();

            if (_sale == null)
                throw new Exception("Sale Not Found!");

            var _saleReturnDetails = await _dbContext.Transactions
                                                   .Where(x => x.CompanyCode == _queryParams[0])
                                                   .Where(x => x.Type == TransactionType.SRN && x.Header.InvoiceId == _sale.Id)
                                                   .GroupBy(x => x.ItemCode)
                                                   .Select(x => new Transaction
                                                   {
                                                       ItemCode = x.Key,
                                                       Quantity = x.Sum(x => x.Quantity),
                                                   })
                                                   .ToListAsync();

            foreach (var saleReturnItem in _saleReturnDetails)
            {
                var TotalReturnQuantity = saleReturnItem.Quantity;

                var _itemDetails = _sale.Transactions.Where(x => x.ItemCode == saleReturnItem.ItemCode);

                foreach (var item in _itemDetails)
                {
                    if (TotalReturnQuantity > item.Quantity)
                    {
                        TotalReturnQuantity -= item.Quantity;
                        item.Quantity = 0;

                    }
                    else
                    {
                        item.Quantity -= TotalReturnQuantity;
                        TotalReturnQuantity = 0;
                    }

                    if (TotalReturnQuantity == 0)
                        break;
                }
            }

            _sale.Transactions = _sale.Transactions.Where(x => x.Quantity > 0).ToList();

            if (_sale.Transactions.Count == 0)
            {
                var uniqueTransactionNumbers = string.Join(", ",
                                                 await _dbContext.Transactions
                                                      .Where(x => x.CompanyCode == _queryParams[0])
                                                      .Where(x => x.Type == TransactionType.SRN && x.Header.InvoiceId == _sale.Id)
                                                      .Select(x => x.TransactionNumber)
                                                      .Distinct()
                                                      .ToListAsync()
                                               );

                throw new Exception($"All Items of this Sale are Already Returned in SRN # {uniqueTransactionNumbers}!");

            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters
                                          .FirstOrDefaultAsync(x => x.BranchCode == _queryParams[0] && x.AccountCode == _sale.ReferenceCode);
            #endregion

            if (_master != null)
                _sale.ReferenceAccountName = _master.AccountDescription;


            #region Update Current Saleman Rate
            var _requiredItemList = _sale.Transactions.Select(x => x.ItemCode);
            var latestItemPricesDictionary = await _dbContext.Items.Where(x => _requiredItemList.Contains(x.ItemCode)).ToDictionaryAsync(x => x.ItemCode);

            foreach (var item in _sale.Transactions)
            {
                if (!latestItemPricesDictionary.ContainsKey(item.ItemCode))
                    throw new Exception($"Item Code {item.ItemCode} is Not found in Item List!");

                item.SalemanRate = latestItemPricesDictionary[item.ItemCode].SalemanRate;
            }
            #endregion

            return _sale;
        }

        public async Task<List<Header>> GetItemSale(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<Header> _allData = _dbContext.Headers
                                                    .WhereSaleType(queryParameters.ReportType)
                                                    .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                                    .Where(x => x.BranchCode == _queryParams[0])
                                                    .Where(x => x.Type == _queryParams[1] && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                                    .Include(x => x.Transactions)
                                                     .ThenInclude(x => x.Item)
                                                    .Include(x => x.Ledgers);

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters
                .WhereSaleType(queryParameters.ReportType)
                .Where(x => x.BranchCode == _queryParams[0])
                .ToDictionaryAsync(x => x.AccountCode);
            #endregion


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

            var _result = await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            foreach (var item in _result)
            {
                if (item.ReferenceCode != null && _master.ContainsKey(item.ReferenceCode))
                    item.ReferenceAccountName = _master[item.ReferenceCode].AccountDescription;
            }

            return _result;
        }

        public async Task<Header?> GetItemSaleDetail(GetSaleDetailParameters queryParameters)
        {
            var requiredTransactions = new string[] { TransactionType.INV };

            var transactionNumber = "";
            var maxTransactionNumber = "";
            Header? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                   .WhereSaleType(queryParameters.SaleType)
                                                   .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                   .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                   .Where(x => requiredTransactions.Contains(x.Type))
                                                   .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .WhereSaleType(queryParameters.SaleType)
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type))
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                //Loop Control Variable (If iterations are more than 10000 then just break it and throw error)
                int iteration = 0;
                while (true)
                {
                    if (iteration == 10000)
                        return null;

                    var transactionNumberInInteger = int.Parse(transactionNumber);

                    if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                        return new Header { TransactionNumber = transactionNumber };

                    if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                        return new Header { TransactionNumber = transactionNumber };

                    if (transactionNumberInInteger > int.Parse(maxTransactionNumber))
                    {
                        _header = await _dbContext.Headers
                                                  .WhereSaleType(queryParameters.SaleType)
                                                  .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                  .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                  .Where(x => requiredTransactions.Contains(x.Type))
                                                  .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                  .FirstOrDefaultAsync(x => x.TransactionNumber == maxTransactionNumber);
                        break;
                    }

                    if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
                    {
                        _header = await _dbContext.Headers
                                                  .WhereSaleType(queryParameters.SaleType)
                                                  .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                  .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                  .Where(x => requiredTransactions.Contains(x.Type))
                                                  .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                  .FirstOrDefaultAsync(x => x.TransactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER);
                        break;
                    }

                    transactionNumber = (transactionNumberInInteger + queryParameters.UpOrDown).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');

                    _header = await _dbContext.Headers
                                              .WhereSaleType(queryParameters.SaleType)
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                    if (_header == null & queryParameters.UpOrDown == 0)
                        return null;

                    if (_header != null)
                        break;

                    iteration += 1;
                }
            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode && x.AccountCode == _header.ReferenceCode);
            #endregion

            if (_master != null)
                _header.ReferenceAccountName = _master.AccountDescription;

            return _header;
        }

        public async Task<Header?> GetItemSaleDetailOptimized(GetSaleDetailParameters queryParameters)
        {
            var requiredTransactions = new string[] { TransactionType.INV };

            var transactionNumber = "";
            var maxTransactionNumber = "";
            Header? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                   .WhereSaleType(queryParameters.SaleType)
                                                   .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                   .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                   .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                                   .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .WhereSaleType(queryParameters.SaleType)
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumberInInteger > int.Parse(maxTransactionNumber ?? "0"))
                {
                    _header = await _dbContext.Headers
                                              .WhereSaleType(queryParameters.SaleType)
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                               .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == maxTransactionNumber);
                }

                if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
                {
                    _header = await _dbContext.Headers
                                              .WhereSaleType(queryParameters.SaleType)
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER);
                }

                if (queryParameters.UpOrDown > 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .WhereSaleType(queryParameters.SaleType)
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) > 0)
                                              .MinAsync(x => x.TransactionNumber);
                }
                else if (queryParameters.UpOrDown < 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .WhereSaleType(queryParameters.SaleType)
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) < 0)
                                              .MaxAsync(x => x.TransactionNumber);
                }

                _header = await _dbContext.Headers
                                          .WhereSaleType(queryParameters.SaleType)
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);


                if (_header == null)
                {
                    //Check the Sale Type
                    _header = await _dbContext.Headers
                                          .WhereSaleType(Constants.ALLDATA)
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type) && x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                    if (_header != null)
                    {
                        if (string.IsNullOrEmpty(_header.ReferenceCode))
                        {
                            throw new Exception("Sale # " + transactionNumber + " is a Cash Sale. Please View this Sale in New Cash Sale Module.");
                        }
                        if (_header.ReferenceCode.StartsWith(SaleCode.Cash_Only))
                        {
                            throw new Exception("Sale # " + transactionNumber + " is a Cash Sale. Please View this Sale in Cash Sale Module.");
                        }
                        else if (_header.ReferenceCode.StartsWith(SaleCode.Cash_CreditCard))
                        {
                            throw new Exception("Sale # " + transactionNumber + " is a Credit Card Sale. Please View this Sale in Credit Card Sale Module.");
                        }
                        else
                        {
                            throw new Exception("Sale # " + transactionNumber + " is a Credit Sale. Please View this Sale in Credit Sale Module.");
                        }
                    }

                    return null;
                }
            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode && x.AccountCode == _header.ReferenceCode);
            #endregion

            if (_master != null)
                _header.ReferenceAccountName = _master.AccountDescription;

            return _header;
        }


        public async Task<Header?> GetItemPurchaseDetailOptimized(GetSaleDetailParameters queryParameters)
        {
            var requiredTransactions = new string[] { TransactionType.BIL };

            var transactionNumber = "";
            var maxTransactionNumber = "";
            Header? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                   .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                   .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                   .Where(x => requiredTransactions.Contains(x.Type))
                                                   .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type))
                                          .Include(x => x.Ledgers)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumberInInteger > int.Parse(maxTransactionNumber))
                {
                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Include(x => x.Ledgers)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                               .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == maxTransactionNumber);
                }

                if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
                {
                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Include(x => x.Ledgers)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER);
                }

                if (queryParameters.UpOrDown > 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) > 0)
                                              .MinAsync(x => x.TransactionNumber);
                }
                else if (queryParameters.UpOrDown < 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) < 0)
                                              .MaxAsync(x => x.TransactionNumber);
                }

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type))
                                          .Include(x => x.Ledgers)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);


                if (_header == null)
                    return null;
            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode && x.AccountCode == _header.ReferenceCode);
            #endregion

            if (_master != null)
                _header.ReferenceAccountName = _master.AccountDescription;

            return _header;
        }
        public async Task<Header?> GetItemGRNDetailOptimized(GetSaleDetailParameters queryParameters)
        {
            var requiredTransactions = new string[] { TransactionType.GRN };

            var transactionNumber = "";
            var maxTransactionNumber = "";
            Header? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                   .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                   .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                   .Where(x => requiredTransactions.Contains(x.Type))
                                                   .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type))
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumberInInteger > int.Parse(maxTransactionNumber))
                {
                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Include(x => x.Details.OrderBy(x => x.Id))
                                               .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == maxTransactionNumber);
                }

                if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
                {
                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Include(x => x.Details.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER);
                }

                if (queryParameters.UpOrDown > 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) > 0)
                                              .MinAsync(x => x.TransactionNumber);
                }
                else if (queryParameters.UpOrDown < 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => requiredTransactions.Contains(x.Type))
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) < 0)
                                              .MaxAsync(x => x.TransactionNumber);
                }

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => requiredTransactions.Contains(x.Type))
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);


                if (_header == null)
                    return null;
            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode && x.AccountCode == _header.ReferenceCode);
            #endregion

            if (_master != null)
                _header.ReferenceAccountName = _master.AccountDescription;

            return _header;
        }

        public async Task<dynamic> GetPurchaseOrderStatus(GetDetailParameters queryParameters)
        {
            var transactionNumber = "";
            var maxTransactionNumber = "";
            PurchaseOrderStatusHeaderVM? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                    .Where(x => x.Type == queryParameters.Type &&
                                                                x.TransactionYear == queryParameters.TransactionYear &&
                                                                x.BranchCode == queryParameters.BranchCode)
                                                    .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => x.Type == queryParameters.Type && x.TransactionNumber == transactionNumber)
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                          .Select(x => new PurchaseOrderStatusHeaderVM
                                          {
                                              TransactionNumber = x.TransactionNumber,
                                              TransactionDate = x.TransactionDate,
                                              Remarks = x.Remarks,
                                              ReferenceCode = x.ReferenceCode,
                                              Details = x.Details.GroupBy(x => new { x.ItemCode, x.Description }).Select(y => new PurchaseOrderStatusDetailVM
                                              {
                                                  ItemCode = y.Key.ItemCode,
                                                  Description = y.Key.Description,
                                                  OrderQuantity = y.Sum(z => z.Quantity),
                                              }),
                                          })
                                         .FirstOrDefaultAsync();

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                while (true)
                {
                    if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                        return null;

                    if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                        return null;

                    transactionNumber = (transactionNumberInInteger + queryParameters.UpOrDown).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');

                    _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => x.Type == queryParameters.Type && x.TransactionNumber == transactionNumber)
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                          .Select(x => new PurchaseOrderStatusHeaderVM
                                          {
                                              TransactionNumber = x.TransactionNumber,
                                              TransactionDate = x.TransactionDate,
                                              Remarks = x.Remarks,
                                              ReferenceCode = x.ReferenceCode,
                                              Details = x.Details.GroupBy(x => new { x.ItemCode, x.Description }).Select(y => new PurchaseOrderStatusDetailVM
                                              {
                                                  ItemCode = y.Key.ItemCode,
                                                  Description = y.Key.Description,
                                                  OrderQuantity = y.Sum(z => z.Quantity),
                                              }),
                                          })
                                         .FirstOrDefaultAsync();

                    if (_header != null)
                        break;
                }
            }

            if (_header == null)
                return null;

            #region Chart Of Account Of Branch
            _header.ReferenceAccountName = (await _dbContext.Masters
                                                            .FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode &&
                                                                                      x.AccountCode == _header.ReferenceCode)).AccountDescription;
            #endregion

            var _purchaseQuery = _dbContext.Transactions
                                         .Where(x => (x.Type == Common.TransactionType.BIL || x.Type == Common.TransactionType.PRN) &&
                                                      x.CompanyCode == Constants.HEADOFFICE && x.Header.OrderNumber == _header.TransactionNumber && x.TransactionYear == queryParameters.TransactionYear);

            var _purchaseResult = await _purchaseQuery
                                      .GroupBy(v => new { v.ItemCode, v.OrderNumber })
                                      .Select(x => new
                                      {
                                          Item = x.Key.ItemCode,
                                          OrderNumber = x.Key.OrderNumber,
                                          Quantity = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : -x.Quantity),
                                      })
                                      .ToDictionaryAsync(x => x.Item + "");

            if (_purchaseResult.Count > 0)
            {
                foreach (var item in _header.Details)
                {
                    if (_purchaseResult.ContainsKey(item.ItemCode))
                        item.PurchaseQuantity = _purchaseResult[item.ItemCode].Quantity;
                }
            }

            return _header;
        }
        public async Task<dynamic> GetPurchaseOrderToGRNStatus(GetDetailParameters queryParameters)
        {
            var transactionNumber = "";
            var maxTransactionNumber = "";
            PurchaseOrderStatusHeaderVM? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                    .Where(x => x.Type == queryParameters.Type &&
                                                                x.TransactionYear == queryParameters.TransactionYear &&
                                                                x.BranchCode == queryParameters.BranchCode)
                                                    .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => x.Type == queryParameters.Type && x.TransactionNumber == transactionNumber)
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                          .Select(x => new PurchaseOrderStatusHeaderVM
                                          {
                                              TransactionNumber = x.TransactionNumber,
                                              TransactionDate = x.TransactionDate,
                                              Remarks = x.Remarks,
                                              ReferenceCode = x.ReferenceCode,
                                              Details = x.Details.GroupBy(x => new { x.ItemCode, x.Description }).Select(y => new PurchaseOrderStatusDetailVM
                                              {
                                                  ItemCode = y.Key.ItemCode,
                                                  Description = y.Key.Description,
                                                  OrderQuantity = y.Sum(z => z.Quantity),
                                              }),
                                          })
                                         .FirstOrDefaultAsync();

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                while (true)
                {
                    if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                        return null;

                    if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                        return null;

                    transactionNumber = (transactionNumberInInteger + queryParameters.UpOrDown).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');

                    _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => x.Type == queryParameters.Type && x.TransactionNumber == transactionNumber)
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                          .Select(x => new PurchaseOrderStatusHeaderVM
                                          {
                                              TransactionNumber = x.TransactionNumber,
                                              TransactionDate = x.TransactionDate,
                                              Remarks = x.Remarks,
                                              ReferenceCode = x.ReferenceCode,
                                              Details = x.Details.GroupBy(x => new { x.ItemCode, x.Description }).Select(y => new PurchaseOrderStatusDetailVM
                                              {
                                                  ItemCode = y.Key.ItemCode,
                                                  Description = y.Key.Description,
                                                  OrderQuantity = y.Sum(z => z.Quantity),
                                              }),
                                          })
                                         .FirstOrDefaultAsync();

                    if (_header != null)
                        break;
                }
            }

            if (_header == null)
                return null;

            #region Chart Of Account Of Branch
            _header.ReferenceAccountName = (await _dbContext.Masters
                                                            .FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode &&
                                                                                      x.AccountCode == _header.ReferenceCode)).AccountDescription;
            #endregion

            var _grnQuery = _dbContext.Details
                                           .Where(x => (x.Type == Common.TransactionType.GRN) &&
                                                        x.BranchCode == Constants.HEADOFFICE &&
                                                        x.Header.OrderNumber == _header.TransactionNumber &&
                                                        x.TransactionYear == queryParameters.TransactionYear);

            var _purchaseResult = await _grnQuery
                                          .GroupBy(v => new { v.ItemCode, v.OrderNumber })
                                          .Select(x => new
                                          {
                                              Item = x.Key.ItemCode,
                                              OrderNumber = x.Key.OrderNumber,
                                              Quantity = x.Sum(x => x.Quantity),
                                          })
                                          .ToDictionaryAsync(x => x.Item + "");

            if (_purchaseResult.Count > 0)
            {
                foreach (var item in _header.Details)
                {
                    if (_purchaseResult.ContainsKey(item.ItemCode))
                        item.PurchaseQuantity = _purchaseResult[item.ItemCode].Quantity;
                }
            }

            return _header;
        }
        public async Task<dynamic> GetGRNToPurchaseStatus(GetDetailParameters queryParameters)
        {
            var transactionNumber = "";
            var maxTransactionNumber = "";
            PurchaseOrderStatusHeaderVM? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                    .Where(x => x.Type == queryParameters.Type &&
                                                                x.TransactionYear == queryParameters.TransactionYear &&
                                                                x.BranchCode == queryParameters.BranchCode)
                                                    .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => x.Type == queryParameters.Type && x.TransactionNumber == transactionNumber)
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                          .Select(x => new PurchaseOrderStatusHeaderVM
                                          {
                                              TransactionNumber = x.TransactionNumber,
                                              TransactionDate = x.TransactionDate,
                                              Remarks = x.Remarks,
                                              ReferenceCode = x.ReferenceCode,
                                              Details = x.Details.GroupBy(x => new { x.ItemCode, Description = x.Item.ItemDescription }).Select(y => new PurchaseOrderStatusDetailVM
                                              {
                                                  ItemCode = y.Key.ItemCode,
                                                  Description = y.Key.Description,
                                                  OrderQuantity = y.Sum(z => z.Quantity),
                                              }),
                                          })
                                         .FirstOrDefaultAsync();

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                while (true)
                {
                    if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                        return null;

                    if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                        return null;

                    transactionNumber = (transactionNumberInInteger + queryParameters.UpOrDown).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');

                    _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => x.Type == queryParameters.Type && x.TransactionNumber == transactionNumber)
                                          .Include(x => x.Details.OrderBy(x => x.Id))
                                          .Select(x => new PurchaseOrderStatusHeaderVM
                                          {
                                              TransactionNumber = x.TransactionNumber,
                                              TransactionDate = x.TransactionDate,
                                              Remarks = x.Remarks,
                                              ReferenceCode = x.ReferenceCode,
                                              Details = x.Details.GroupBy(x => new { x.ItemCode, Description = x.Item.ItemDescription }).Select(y => new PurchaseOrderStatusDetailVM
                                              {
                                                  ItemCode = y.Key.ItemCode,
                                                  Description = y.Key.Description,
                                                  OrderQuantity = y.Sum(z => z.Quantity),
                                              }),
                                          })
                                         .FirstOrDefaultAsync();

                    if (_header != null)
                        break;
                }
            }

            if (_header == null)
                return null;

            #region Chart Of Account Of Branch
            _header.ReferenceAccountName = (await _dbContext.Masters
                                                            .FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode &&
                                                                                      x.AccountCode == _header.ReferenceCode)).AccountDescription;
            #endregion

            var _purchaseQuery = _dbContext.Transactions
                                         .Where(x => (x.Type == Common.TransactionType.BIL || x.Type == Common.TransactionType.PRN) &&
                                                      x.CompanyCode == Constants.HEADOFFICE && x.Header.GRNNumber == _header.TransactionNumber && x.TransactionYear == queryParameters.TransactionYear);

            var _purchaseResult = await _purchaseQuery
                                      .GroupBy(v => new { v.ItemCode, v.Header.GRNNumber })
                                      .Select(x => new
                                      {
                                          Item = x.Key.ItemCode,
                                          GRNNumber = x.Key.GRNNumber,
                                          Quantity = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : -x.Quantity),
                                      })
                                      .ToDictionaryAsync(x => x.Item + "");

            if (_purchaseResult.Count > 0)
            {
                foreach (var item in _header.Details)
                {
                    if (_purchaseResult.ContainsKey(item.ItemCode))
                        item.PurchaseQuantity = _purchaseResult[item.ItemCode].Quantity;
                }
            }

            return _header;
        }

        public async Task<dynamic?> GetItemSaleDetailForCRV(GetSaleDetailParameters queryParameters)
        {
            var _invoice = await _dbContext.Headers
                                           .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                           .Where(x => x.BranchCode == queryParameters.BranchCode)
                                           .Where(x => x.Type == TransactionType.INV)
                                           .WhereIf(!string.IsNullOrEmpty(queryParameters.AccountCode?.Trim()), x => x.ReferenceCode == queryParameters.AccountCode)
                                           .WhereIf(!string.IsNullOrEmpty(queryParameters.TransactionNumber?.Trim()), x => x.TransactionNumber == queryParameters.TransactionNumber)
                                           .FirstOrDefaultAsync();

            if (_invoice == null)
                throw new Exception("Invoice Not Found!");

            var _saleReturn = await _dbContext.Headers
                                           .Where(x => x.Type == TransactionType.SRN && x.InvoiceId == _invoice.Id)
                                           .ToListAsync();

            double _receivedAmount = await _dbContext.Headers
                                           .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                           .Where(x => x.BranchCode == queryParameters.BranchCode)
                                           .Where(x => x.Type == TransactionType.CRV)
                                           .Where(x => x.ReferenceTransactionId == _invoice.Id)
                                           .SumAsync(x => x.Ledgers.Sum(x => x.CreditAmount));

            //Also Less It From Temporary Balance
            if (_saleReturn != null && _saleReturn.Count > 0)
                _invoice.TemporaryPaymentDetail.Amount -= _saleReturn.Sum(x => x.Total);

            if ((_invoice.ReferenceCode == null && _invoice.TemporaryPaymentDetail == null))
            {
                throw new Exception("This invoice has no outstanding payment!");
            }

            if (_invoice.ReferenceCode != null && _invoice.ReferenceCode.StartsWith(SaleCode.Cash))
            {
                throw new Exception("This invoice has no outstanding payment!");
            }

            string AccountCode = "";
            double DueAmount = 0;

            if ((_invoice.ReferenceCode == null && _invoice.TemporaryPaymentDetail != null))
            {
                if (_invoice.TemporaryPaymentDetail.Amount <= _receivedAmount)
                {
                    throw new Exception("This invoice has no outstanding payment!");
                }

                AccountCode = _invoice.TemporaryPaymentDetail.AccountCode ?? "";
                DueAmount = _invoice.TemporaryPaymentDetail.Amount ?? 0;
            }
            else
            {
                if (_invoice.Total == _receivedAmount)
                {
                    throw new Exception("This invoice has no outstanding payment!");
                }

                AccountCode = _invoice.ReferenceCode ?? "";
                DueAmount = _invoice.Total;
            }


            if (string.IsNullOrEmpty(AccountCode))
                throw new Exception("Invoice Account Not Found!");

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode && x.AccountCode == AccountCode);
            #endregion

            if (_master != null)
                _invoice.ReferenceAccountName = _master.AccountDescription;

            return new
            {
                invoiceId = _invoice.Id,
                invoiceNumber = _invoice.TransactionNumber,
                accountCode = AccountCode,
                accountDescription = _invoice.ReferenceAccountName,
                mobileNumber = _invoice.MobileNumber,
                customerName = _invoice.CustomerName,
                remarks = _invoice.Remarks,
                total = DueAmount,
                salemanCode = _invoice.EmployeeCode,
                receivedAmount = _receivedAmount
            };
        }

        public async Task<Header?> GetRequiredTransaction(string transactionNumber, string branchCode, string transactionYear, string type)
        {
            var requiredTransaction = await _dbContext.Headers
                            .Include(x => x.Transactions.OrderBy(x => x.Id))
                                .ThenInclude(x => x.Item)
                            .Include(x => x.Details.OrderBy(x => x.Id))
                                .ThenInclude(x => x.Item)
                            .Include(x => x.Ledgers)
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.TransactionYear == transactionYear && x.BranchCode == branchCode && x.Type == type && x.TransactionNumber == transactionNumber);

            if (requiredTransaction == null)
                return null;

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == branchCode && x.AccountCode == requiredTransaction.ReferenceCode);
            #endregion

            if (_master != null)
                requiredTransaction.ReferenceAccountName = _master.AccountDescription;

            return requiredTransaction;
        }

        public async Task<Header?> AddIncentivePolicyAccordingToDates(Header header)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredItems = header.Transactions.Select(x => x.ItemCode);

            // Get Items With Incentive Details
            var _requiredItemsDictionary = await _dbContext.Items
                                           .Where(x => _requiredItems.Contains(x.ItemCode))
                                           .Select(x => new
                                           {
                                               x.ItemCode,
                                               x.Company.IsIncentiveAllowed,
                                               x.Company.IncentiveApplicableOn
                                           })
                                           .ToDictionaryAsync(x => x.ItemCode);

            // Get Commands (Cost Sheet) of required items, applicability checked per item below
            var _commandsList = await _dbContext.PriceChangeDetails
                                         .Where(x =>
                                             _requiredItems.Contains(x.ItemCode) &&
                                             x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET &&
                                             x.PriceChangeHeader.CostSheetType == CostSheetType.COMMAND)
                                         .Include(x => x.PriceChangeHeader)
                                         .AsNoTracking()
                                         .ToListAsync();

            // Command window is matched on the command's own ApplicableDateField (INVDATE/TRNDATE)
            var _transactionDateOnly = DateOnly.FromDateTime(header.TransactionDate.Date);
            var _invoiceDateOnly = DateOnly.FromDateTime((header.InvDate ?? header.TransactionDate).Date);

            foreach (var item in header.Transactions)
            {
                if (!_requiredItemsDictionary.ContainsKey(item.ItemCode!))
                {
                    throw new Exception("Item Code Not Found!");
                }

                var IncentiveApplicableOn = _requiredItemsDictionary[item.ItemCode!].IncentiveApplicableOn ?? ApplicableDateField.TRANSACTION_DATE;

                var PolicyDate = DateTime.Now;

                if (IncentiveApplicableOn == ApplicableDateField.INVOICE_DATE)
                    PolicyDate = header.InvDate ?? DateTime.Now;
                else
                    PolicyDate = header.TransactionDate;

                var price = await _dbContext.PriceChangeDetails
                                             .OrderByDescending(x => x.CreationDate)
                                             .Where(x =>
                                                 x.ItemCode == item.ItemCode &&
                                                 x.CreationDate.AddHours(_utcTimeOffset).Date <= PolicyDate.Date &&
                                                 x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET &&
                                                 x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY)
                                             .FirstOrDefaultAsync();

                // Command has priority over policy when its applicable date range covers this entry
                // Pick order mirrors the posting path (UpdateAllPurchaseTransactionsAccordingToUpdatedCostSheet):
                // the command entered last wins, so a re-calculation cannot revert an entry to an older command
                // that merely has a later ApplicableFrom. Ties fall back to ApplicableFrom, then Id.
                var command = _commandsList
                                .Where(x => x.ItemCode == item.ItemCode)
                                .Where(x =>
                                {
                                    var _commandDate = x.PriceChangeHeader!.ApplicableDateField == ApplicableDateField.INVOICE_DATE
                                                        ? _invoiceDateOnly
                                                        : _transactionDateOnly;

                                    return x.PriceChangeHeader.ApplicableFrom != null &&
                                           x.PriceChangeHeader.ApplicableFrom <= _commandDate &&
                                           (x.PriceChangeHeader.ApplicableTo == null || _commandDate <= x.PriceChangeHeader.ApplicableTo);
                                })
                                .OrderByDescending(x => x.CreationDate)
                                .ThenByDescending(x => x.PriceChangeHeader!.ApplicableFrom)
                                .ThenByDescending(x => x.PriceChangeHeader!.Id)
                                .ThenByDescending(x => x.Id)
                                .FirstOrDefault();

                if (command != null)
                {
                    // VALUE_FOR_UNCHANGED_PRICE (-2) in a command field means "keep policy value"
                    double PickValue(double? commandValue, double? policyValue)
                        => commandValue == Constants.VALUE_FOR_UNCHANGED_PRICE ? (policyValue ?? 0) : (commandValue ?? 0);

                    item.SalesmanCommission = PickValue(command.SalesmanCommission, price?.SalesmanCommission);
                    item.EarlyPaymentDiscount = PickValue(command.EarlyPaymentDiscount, price?.EarlyPaymentDiscount);
                    item.RebateDiscount = PickValue(command.RebateDiscount, price?.RebateDiscount);
                    item.SpecialDiscount = PickValue(command.SpecialDiscount, price?.SpecialDiscount);
                    item.SlabDiscount = PickValue(command.SlabDiscount, price?.SlabDiscount);
                    item.SellInIncentive = PickValue(command.SellInIncentive, price?.SellInIncentive);
                    item.SellOutIncentive = PickValue(command.SellOutIncentive, price?.SellOutIncentive);
                    item.QuarterDiscount = PickValue(command.QuarterDiscount, price?.QuarterDiscount);
                    item.TourDiscount = PickValue(command.TourDiscount, price?.TourDiscount);
                    item.Other1 = PickValue(command.Other1, price?.Other1);
                    item.Other2 = PickValue(command.Other2, price?.Other2);
                    item.Other3 = PickValue(command.Other3, price?.Other3);
                    item.Other4 = PickValue(command.Other4, price?.Other4);
                    item.Other5 = PickValue(command.Other5, price?.Other5);
                    item.AnnualIncentive = PickValue(command.AnnualIncentive, price?.AnnualIncentive);
                    item.HeadOfficeOverhead = PickValue(command.HeadOfficeOverhead, price?.HeadOfficeOverhead);

                    continue;
                }

                item.SalesmanCommission = price == null ? 0 : price.SalesmanCommission;
                item.EarlyPaymentDiscount = price == null ? 0 : price.EarlyPaymentDiscount ?? 0;
                item.RebateDiscount = price == null ? 0 : price.RebateDiscount ?? 0;
                item.SpecialDiscount = price == null ? 0 : price.SpecialDiscount ?? 0;
                item.SlabDiscount = price == null ? 0 : price.SlabDiscount ?? 0;
                item.SellInIncentive = price == null ? 0 : price.SellInIncentive ?? 0;
                item.SellOutIncentive = price == null ? 0 : price.SellOutIncentive ?? 0;
                item.QuarterDiscount = price == null ? 0 : price.QuarterDiscount ?? 0;
                item.TourDiscount = price == null ? 0 : price.TourDiscount ?? 0;
                item.Other1 = price == null ? 0 : price.Other1 ?? 0;
                item.Other2 = price == null ? 0 : price.Other2 ?? 0;
                item.Other3 = price == null ? 0 : price.Other3 ?? 0;
                item.Other4 = price == null ? 0 : price.Other4 ?? 0;
                item.Other5 = price == null ? 0 : price.Other5 ?? 0;
                item.AnnualIncentive = price == null ? 0 : price.AnnualIncentive ?? 0;
                item.HeadOfficeOverhead = price == null ? 0 : price.HeadOfficeOverhead ?? 0;
            }

            return header;
        }

        public async Task<Header?> AddIncentivePolicyAccordingToPurchase(Header header)
        {
            // Fetch purchase transactions once and index by ItemCode
            var purchaseTransactionMap = await _dbContext.Transactions
                .Where(x => x.HeaderId == header.ReferenceTransactionId)
                .ToDictionaryAsync(x => x.ItemCode!);

            foreach (var item in header.Transactions)
            {
                if (!purchaseTransactionMap.TryGetValue(item.ItemCode!, out var purchaseItem))
                {
                    throw new Exception(
                        $"Item Code {item.ItemCode} not found in Purchase #{header.ReferenceTransactionId}!"
                    );
                }

                item.SalesmanCommission = purchaseItem.SalesmanCommission;
                item.EarlyPaymentDiscount = purchaseItem.EarlyPaymentDiscount;
                item.RebateDiscount = purchaseItem.RebateDiscount;
                item.SpecialDiscount = purchaseItem.SpecialDiscount;
                item.SlabDiscount = purchaseItem.SlabDiscount;
                item.SellInIncentive = purchaseItem.SellInIncentive;
                item.SellOutIncentive = purchaseItem.SellOutIncentive;
                item.QuarterDiscount = purchaseItem.QuarterDiscount;
                item.TourDiscount = purchaseItem.TourDiscount;
                item.Other1 = purchaseItem.Other1;
                item.Other2 = purchaseItem.Other2;
                item.Other3 = purchaseItem.Other3;
                item.Other4 = purchaseItem.Other4;
                item.Other5 = purchaseItem.Other5;
                item.AnnualIncentive = purchaseItem.AnnualIncentive;
                item.HeadOfficeOverhead = purchaseItem.HeadOfficeOverhead;
            }

            return header;
        }


        #region CORE METHODS
        public async Task<List<FBR_SaleReportVM>> FBRSaleReportHeader(DateTime From, DateTime To, string Type, string Status, string BranchCode)
        {
            var requiredTransaction = new string[] { TransactionType.INV, TransactionType.SRN };

            return await _dbContext.Headers
                                    .Where(x => x.TransactionDate.Date >= From.Date && x.TransactionDate.Date <= To.Date && requiredTransaction.Contains(x.Type))
                                    .WhereIf(Type == TransactionType.INV, x => x.Type == TransactionType.INV)
                                    .WhereIf(Type == TransactionType.SRN, x => x.Type == TransactionType.SRN)
                                    .WhereIf(Status == "AF", x => x.UniqueCode != null && (x.UniqueCode == "" || x.UniqueCode.StartsWith("E_")))
                                    .WhereIf(Status == "S", x => x.UniqueCode != "" && x.UniqueCode != null && !x.UniqueCode.StartsWith("E_") && x.UniqueCode != ERROR.ERR_NOT_SEND)
                                    .WhereIf(Status == ERROR.ERR_NOT_SEND, x => x.UniqueCode == null || x.UniqueCode == ERROR.ERR_NOT_SEND)
                                    .WhereIf(Status == ERROR.ERR_FBR_STATUS_OFF, x => x.UniqueCode == ERROR.ERR_FBR_STATUS_OFF)
                                    .WhereIf(Status == ERROR.ERR_POSID_EMPTY, x => x.UniqueCode == ERROR.ERR_POSID_EMPTY)
                                    .WhereIf(Status == ERROR.ERR_FBR_TOKEN_EMPTY, x => x.UniqueCode == ERROR.ERR_FBR_TOKEN_EMPTY)
                                    .WhereIf(Status == ERROR.ERR_KNOWN_ERROR_RECEIVED_FROM_FBR, x => x.UniqueCode == ERROR.ERR_KNOWN_ERROR_RECEIVED_FROM_FBR)
                                    .WhereIf(Status == ERROR.ERR_UNKNOWN_ERROR_RECEIVED_FROM_FBR, x => x.UniqueCode == ERROR.ERR_UNKNOWN_ERROR_RECEIVED_FROM_FBR)
                                    .WhereIf(Status == ERROR.ERR_ERROR_WHILE_CALLING_API, x => x.UniqueCode == ERROR.ERR_ERROR_WHILE_CALLING_API)
                                    .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode))
                                    .Select(x => new FBR_SaleReportVM
                                    {
                                        Id = x.Id,
                                        InvoiceNumber = x.UniqueCode,
                                        RetryCount = x.RetryCount,
                                        SendToFBR = x.SendToFBR,
                                        RetryDate = x.RetryDate,
                                        BranchCode = x.BranchCode,
                                        BranchName = x.Branch.Abbreviation.Trim(),
                                        Type = x.Type,
                                        TransactionDate = x.TransactionDate,
                                        TransactionNumber = x.TransactionNumber,
                                        CustomerName = x.CustomerName,
                                        MobileNumber = x.MobileNumber,
                                        CustomerAddress = x.Address,
                                        CustomerCNIC = x.CNIC,
                                        CustomerNTN = x.NTN,
                                        Quantity = x.Type == TransactionType.INV ? x.Transactions.Sum(x => x.Quantity) : -x.Transactions.Sum(x => x.Quantity),
                                        TaxAmount = x.Type == TransactionType.INV ? x.Transactions.Sum(x => x.TaxAmount) : -x.Transactions.Sum(x => x.TaxAmount),
                                        TotalSaleAmount = x.Type == TransactionType.INV ? x.Total : -x.Total,
                                        MRPInclusiveTaxAmount = x.Transactions.Sum(x => x.Quantity * (x.Type == TransactionType.INV ? x.RetailRate : -x.RetailRate)) ?? 0,
                                        Discount = x.Type == TransactionType.INV ? (x.Transactions.Sum(x => (x.RetailRate - x.SaleRate) * x.Quantity) ?? 0) : -(x.Transactions.Sum(x => (x.RetailRate - x.SaleRate) * x.Quantity) ?? 0),
                                        Status = (x.UniqueCode != null && (x.UniqueCode == "" || x.UniqueCode.StartsWith("E_"))) ? 'F' :
                                                                                                                                        ((x.UniqueCode != "" && x.UniqueCode != null && !x.UniqueCode.StartsWith("E_") && x.UniqueCode != ERROR.ERR_NOT_SEND) ? 'S' : 'O'),
                                    })
                                    .OrderBy(x => x.TransactionDate)
                                    .ToListAsync();
        }
        public async Task<dynamic> FBRSaleReportDetail(int TransactionId)
        {
            return await _dbContext.Headers
                                   .Where(x => x.Id == TransactionId)
                                   .Select(x => new
                                   {
                                       TransactionDate = x.TransactionDate,
                                       TransactionNumber = x.TransactionNumber,
                                       CustomerName = x.CustomerName,
                                       MobileNumber = x.MobileNumber,
                                       CustomerAddress = x.Address,
                                       CustomerCNIC = x.CNIC,
                                       CustomerNTN = x.NTN,
                                       TaxAmount = x.Transactions.Sum(x => x.TaxAmount),
                                       TotalSaleAmount = x.Total,
                                       Discount = x.Transactions.Sum(x => (x.RetailRate - x.SaleRate) * x.Quantity) ?? 0,
                                       FBRLogs = x.FBRLogs,
                                       SaleAmount = (x.Total - x.Transactions.Sum(x => x.TaxAmount)),
                                       ReportDetailVM = x.Transactions.Select(y => new FBR_SaleReportDetailVM
                                       {
                                           ItemCode = y.ItemCode,
                                           ItemDescription = y.Description,
                                           ItemPCTCode = y.Item.PCTCode,
                                           Rate = y.Item.RetailRate - y.TaxAmount ?? 0,
                                           Quantity = y.Quantity,
                                           Amount = (y.SaleRate * y.Quantity) - y.TaxAmount ?? 0,
                                           TaxAmount = y.TaxAmount,
                                           Discount = ((y.RetailRate - y.SaleRate) * y.Quantity) ?? 0,
                                           MRPInclusiveTax = (y.RetailRate * y.Quantity) ?? 0
                                       })
                                   })
                                   .ToListAsync();
        }
        public async Task SendAllFailedInvoicesAgainToFBR()
        {
            var _FailedInvoices = await _dbContext.Headers
                .Include(x => x.Transactions)
                .Where(x => x.CreationDate.Date >= new DateTime(2025, 5, 29).Date) //Not Need to Update Older Invoices
                .Where(x => (x.RetryCount == null || x.RetryCount <= 5) && x.UniqueCode != null && (x.UniqueCode == "" || x.UniqueCode.StartsWith("E_")))
                .ToListAsync();

            FBRLog fbrLog = new FBRLog();

            foreach (var invoice in _FailedInvoices)
            {
                var FBRNumber = await UploadInvoiceToFBR(invoice);

                if (invoice.RetryCount == null)
                    invoice.RetryCount = 1;
                else
                    invoice.RetryCount++;
                invoice.RetryDate = DateTime.UtcNow;

                if (FBRNumber != "" && FBRNumber != null && !FBRNumber.StartsWith("E_") && FBRNumber != ERROR.ERR_NOT_SEND)
                    invoice.SendToFBR = DateTime.UtcNow;

                if (invoice.FBRLogs == null)
                    invoice.FBRLogs = new List<FBRLog>();

                fbrLog.DateTime = DateTime.UtcNow;
                fbrLog.FBRCode = FBRNumber;
                fbrLog.RetryBy = "ERP_FBR_JOB";
                invoice.FBRLogs.Add(fbrLog);

                var _allItems = await _dbContext.Headers
                                                .Where(x => x.Id == invoice.Id)
                                                .ExecuteUpdateAsync(x => x
                                                                           .SetProperty(c => c.UniqueCode, c => FBRNumber)
                                                                           .SetProperty(c => c.RetryCount, c => invoice.RetryCount)
                                                                           .SetProperty(c => c.RetryDate, c => invoice.RetryDate)
                                                                           .SetProperty(c => c.SendToFBR, c => invoice.SendToFBR)
                                                                           .SetProperty(c => c.FBRLogs, c => invoice.FBRLogs));


            }
        }

        public async Task<string> SendInvoiceAgainToFBR(int TransactionId, UserSessionVM userSession)
        {
            var invoice = await _dbContext.Headers
                                          .Include(x => x.Transactions)
                                          .FirstOrDefaultAsync(x => x.Id == TransactionId);

            if (invoice == null)
                throw new Exception($"No Record Found Against Transaction # {TransactionId}");

            var FBRNumber = await UploadInvoiceToFBR(invoice);

            FBRLog fbrLog = new FBRLog();

            if (invoice.RetryCount == null)
                invoice.RetryCount = 1;
            else
                invoice.RetryCount++;

            invoice.RetryDate = DateTime.UtcNow;

            if (FBRNumber != "" && FBRNumber != null && !FBRNumber.StartsWith("E_") && FBRNumber != ERROR.ERR_NOT_SEND)
                invoice.SendToFBR = DateTime.UtcNow;

            if (invoice.FBRLogs == null)
                invoice.FBRLogs = new List<FBRLog>();

            fbrLog.DateTime = DateTime.UtcNow;
            fbrLog.FBRCode = FBRNumber;
            fbrLog.RetryBy = userSession.UserName;
            invoice.FBRLogs.Add(fbrLog);

            var _allItems = await _dbContext.Headers
            .Where(x => x.Id == invoice.Id)
            .ExecuteUpdateAsync(x => x
                                        .SetProperty(c => c.UniqueCode, c => FBRNumber)
                                        .SetProperty(c => c.RetryCount, c => invoice.RetryCount)
                                        .SetProperty(c => c.RetryDate, c => invoice.RetryDate)
                                        .SetProperty(c => c.SendToFBR, c => invoice.SendToFBR)
                                        .SetProperty(c => c.FBRLogs, c => invoice.FBRLogs));

            if (FBRNumber != "" && FBRNumber != null && !FBRNumber.StartsWith("E_") && FBRNumber != ERROR.ERR_NOT_SEND)
                return FBRNumber;
            else
                throw new Exception("Error While Sending Invoice to FBR: " + FBRNumber);
        }

        public async Task<string?> UploadInvoiceToFBR(Header header)
        {
            var itemCodeList = header.Transactions.Select(x => x.ItemCode).ToList();

            var requiredItemList = await _dbContext.Items
                                                   .Where(x => itemCodeList.Contains(x.ItemCode))
                                                   .ToDictionaryAsync(x => x.ItemCode);

            var _fbrStatus = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == FBR.FBR_STATUS);

            if (_fbrStatus == null || _fbrStatus.Value == FBR.NO)
                return ERROR.ERR_FBR_STATUS_OFF;

            //POS Id and FBR token both belong to the branch that made the sale, so read
            //them together from that branch. AsNoTracking so a Branch already tracked by
            //this context can't serve a stale token.
            var branchFBRSetting = await _dbContext.Branches
                                                   .AsNoTracking()
                                                   .Where(x => x.Code == header.BranchCode)
                                                   .Select(x => new { x.POSId, x.FBRToken })
                                                   .FirstOrDefaultAsync();

            var posID = branchFBRSetting?.POSId;

            if (posID == null || posID == 0)
                return ERROR.ERR_POSID_EMPTY;

            var fbrToken = branchFBRSetting?.FBRToken?.Trim();

            if (string.IsNullOrEmpty(fbrToken))
                return ERROR.ERR_FBR_TOKEN_EMPTY;

            if (!CheckItemCodeLength(requiredItemList.Values.ToList()))
            {
                return ERROR.ERR_NOT_SEND;
            }
            else
            {
                FBR_InvoiceVM invoiceVM = new();

                invoiceVM.POSID = (int)posID;

                if (!string.IsNullOrEmpty(header.NTN) && header.Type != TransactionType.SRN)
                    invoiceVM.BuyerNTN = header.NTN;

                if (!string.IsNullOrEmpty(header.CNIC?.Replace("-", "")) && header.Type != TransactionType.SRN)
                    invoiceVM.BuyerCNIC = header.CNIC.Replace("-", "");

                if (!string.IsNullOrEmpty(header.CustomerName?.Trim()))
                    invoiceVM.BuyerName = header.CustomerName?.Trim();

                if (!string.IsNullOrEmpty(header.MobileNumber?.Trim()))
                    invoiceVM.BuyerPhoneNumber = header.MobileNumber?.Trim();

                #region ItemWiseDataPopulate
                foreach (var item in header.Transactions)
                {
                    FBR_InvoiceDetailVM detail = new();

                    detail.ItemCode = item.ItemCode.Trim();
                    detail.ItemName = item.Description.Trim();

                    var requiredItemDetail = new Item();

                    if (requiredItemList.ContainsKey(item.ItemCode))
                        requiredItemDetail = requiredItemList[item.ItemCode];

                    //if (string.IsNullOrEmpty(requiredItemList[saleReturnItem.ItemCode].PCTCode?.Trim()))
                    //    throw new Exception($"PCT Code is not available of Item {saleReturnItem.ItemCode}");

                    detail.PCTCode = requiredItemList[item.ItemCode].PCTCode ?? "";

                    detail.Quantity = item.Quantity;

                    detail.TaxRate = (float)(requiredItemList[item.ItemCode].TaxRate ?? 0);
                    detail.TaxCharged = item.TaxAmount;

                    detail.SaleValue = ((item.SaleRate * item.Quantity) - item.TaxAmount) ?? 0;
                    detail.Discount = ((item.RetailRate - item.SaleRate) * item.Quantity) ?? 0;
                    detail.FurtherTax = 0;
                    detail.TotalAmount = (item.SaleRate * item.Quantity) ?? 0;

                    if (header.Type == TransactionType.INV)
                    {
                        //3rd Schedule New
                        detail.InvoiceType = 11;
                        detail.RefUSIN = header.Type;
                    }
                    else if (header.Type == TransactionType.SRN)
                    {
                        //3rd Schedule Credit
                        detail.InvoiceType = 12;
                        detail.RefUSIN = header.Type;
                    }
                    else
                        throw new Exception($"Invalid Transaction Type {header.Type} in FBR Module!");

                    invoiceVM.Items.Add(detail);
                }
                #endregion

                invoiceVM.USIN = header.TransactionNumber ?? "";
                invoiceVM.RefUSIN = header.Type ?? "";

                invoiceVM.TotalSaleValue = invoiceVM.Items.Sum(x => x.SaleValue);
                invoiceVM.TotalTaxCharged = invoiceVM.Items.Sum(x => x.TaxCharged);
                invoiceVM.TotalQuantity = invoiceVM.Items.Sum(x => x.Quantity);
                invoiceVM.Discount = invoiceVM.Items.Sum(x => x.Discount);
                invoiceVM.FurtherTax = 0;

                invoiceVM.TotalBillAmount = header.Transactions.Sum(x => x.SaleRate * x.Quantity) ?? 0;

                //Cash
                invoiceVM.PaymentMode = 1;

                if (header.Type == TransactionType.INV)
                {
                    //New
                    invoiceVM.InvoiceType = 1;
                }
                else if (header.Type == TransactionType.SRN)
                {
                    //Credit
                    invoiceVM.InvoiceType = 3;
                }
                else
                    throw new Exception($"Invalid Transaction Type {header.Type} in FBR Module!");

                try
                {
                    HttpClient Client = new HttpClient();
                    var content = new StringContent(JsonConvert.SerializeObject(invoiceVM), Encoding.UTF8, "application/json");

                    #region Local API Calling
                    //HttpResponseMessage response = await Client.PostAsync(FBR_URL.Local_URL, content);
                    #endregion

                    #region Cloud API Calling

                    //Token comes from the selling branch (read above), not from GlobalVariables,
                    //so each branch posts to FBR under its own registration.
                    Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", fbrToken);
                    System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    HttpResponseMessage response = await Client.PostAsync(FBR_URL.Cloud_URL, content);
                    #endregion

                    if (response.IsSuccessStatusCode)
                    {
                        string responseContent = await response.Content.ReadAsStringAsync();

                        // Deserialize the response content into the InvoiceResponse object
                        InvoiceResponse invoiceResponse = JsonConvert.DeserializeObject<InvoiceResponse>(responseContent);

                        if (Constants.REQUIRED_DONE_API_LOGS)
                        {
                            await _dbContext.SingleInsertAsync(new APIFaultLog
                            {
                                API_Url = "New INV/SRN Send to FBR",
                                Data = System.Text.Json.JsonSerializer.Serialize(invoiceVM),
                                TransactionMode = TransactionMode.CREATE,
                                Username = header.CreatedBy,
                                Status = 'D',
                            });

                            if (invoiceResponse.Code == "100")
                            {
                                await _dbContext.SingleInsertAsync(new APIFaultLog
                                {
                                    API_Url = "Object Received From FBR",
                                    Data = System.Text.Json.JsonSerializer.Serialize(invoiceResponse),
                                    TransactionMode = TransactionMode.CREATE,
                                    Username = header.CreatedBy,
                                    Status = 'D',
                                });
                            }
                            else
                            {
                                await _dbContext.SingleInsertAsync(new APIFaultLog
                                {
                                    API_Url = "Known Error Received From FBR",
                                    Data = System.Text.Json.JsonSerializer.Serialize(new
                                    {
                                        Object = invoiceVM,
                                        FBR_Response = invoiceResponse
                                    }),
                                    TransactionMode = TransactionMode.CREATE,
                                    Username = header.CreatedBy,
                                    Status = 'F',
                                });
                            }
                        }
                        return invoiceResponse.Code == "100" ? invoiceResponse.InvoiceNumber : ERROR.ERR_KNOWN_ERROR_RECEIVED_FROM_FBR;
                    }
                    else
                    {
                        await _dbContext.SingleInsertAsync(new APIFaultLog
                        {
                            API_Url = "Unknown Error Received From FBR",
                            Data = System.Text.Json.JsonSerializer.Serialize(new
                            {
                                Object = invoiceVM,
                                FBR_Response = response
                            }),
                            TransactionMode = TransactionMode.CREATE,
                            Username = header.CreatedBy,
                            Status = 'F',
                            ErrorMessage = "Error Received After Calling API!"
                        });

                        return ERROR.ERR_UNKNOWN_ERROR_RECEIVED_FROM_FBR;
                    }
                }
                catch (Exception ex)
                {
                    await _dbContext.SingleInsertAsync(new APIFaultLog
                    {
                        API_Url = "UploadInvoiceToFBR() CATCH BLOCK",
                        Data = System.Text.Json.JsonSerializer.Serialize(invoiceVM),
                        TransactionMode = TransactionMode.CREATE,
                        Username = header.CreatedBy,
                        Status = 'F',
                        ErrorMessage = "Error While Calling FBR API! " + ex?.Message + " - " + ex?.InnerException?.Message
                    });

                    return ERROR.ERR_ERROR_WHILE_CALLING_API;
                }
            }
        }
        public async Task<string> GetTransactionNumber(Header header)
        {
            var code = await _dbContext.Headers
                                       .Where(x => x.Type == header.Type && x.TransactionYear == header.TransactionYear && x.BranchCode == header.BranchCode)
                                       //For this we've separate function to generate TransactionNumber
                                       .Where(x => x.SubType != TransactionSubType.NEW_INSTALLMENT_SALE)
                                       .IgnoreQueryFilters()
                                       .MaxAsync(x => x.TransactionNumber);
            if (code != null)
            {
                var maxId = int.Parse(code);
                return (maxId + 1).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');
            }

            // In Case if there is not record available
            return Common.Constants.DEFAULT_TRANSACTION_NUMBER;
        }

        public async Task<List<Header>> Get(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<Header> _allData = _dbContext.Headers
                                                    .WhereIf(_queryParams[1] == SalaryType.SLY, x => x.SalaryType == queryParameters.ReportType)
                                                    .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                                    .Where(x => x.BranchCode == _queryParams[0])
                                                    .Where(x => x.Type == _queryParams[1])
                                                    .Include(x => x.ReferenceTransaction)
                                                    .Include(x => x.Transactions)
                                                     .ThenInclude(x => x.Item)
                                                    .Include(x => x.Ledgers)
                                                    .Include(x => x.Details.OrderBy(x => x.Id))
                                                      .ThenInclude(x => x.Item);

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters
                .Where(x => x.BranchCode == _queryParams[0])
                .ToDictionaryAsync(x => x.AccountCode);
            #endregion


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

            var _result = await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            foreach (var item in _result)
            {
                if (item.ReferenceCode != null && _master.ContainsKey(item.ReferenceCode))
                    item.ReferenceAccountName = _master[item.ReferenceCode].AccountDescription;
            }

            return _result;

        }
        public async Task<List<Header>> GetVouchers(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            IQueryable<Header> _allData = _dbContext.Headers
                                                    .WhereIf(queryParameters.ReportType == PaymentMode.CASH, x => x.CashPaymentDetail != null)
                                                    .WhereIf(queryParameters.ReportType == PaymentMode.ONLINE, x => x.OnlinePaymentDetail != null)
                                                    .WhereIf(queryParameters.ReportType == PaymentMode.CHEQUE, x => x.ChequePaymentDetail != null)
                                                    .WhereIf(queryParameters.ReportType == PaymentMode.CREDITCARD, x => x.CreditCardPaymentDetail != null)
                                                    //To GET Normal JVs
                                                    .WhereIf(string.IsNullOrEmpty(queryParameters.ControlCode) && _queryParams[1] == TransactionType.JVR, x => x.SubType == null)

                                                    //To GET Incentive JVs
                                                    .WhereIf(!string.IsNullOrEmpty(queryParameters.ControlCode) && _queryParams[1] == TransactionType.JVR, x => queryParameters.ControlCode.Contains(x.SubType))

                                                    .WhereIf(queryParameters.CategoryCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(queryParameters.CategoryCode?.Trim()), x => x.ReferenceTransaction.TransactionNumber.Contains(queryParameters.CategoryCode.Trim() ?? ""))
                                                    .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                                    .Where(x => x.BranchCode == _queryParams[0])
                                                    .Where(x => x.Type == _queryParams[1])
                                                    .Include(x => x.ReferenceTransaction)
                                                    .Include(x => x.Transactions)
                                                     .ThenInclude(x => x.Item)
                                                    .Include(x => x.Ledgers)
                                                    .Include(x => x.Details.OrderBy(x => x.Id));

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters
                .Where(x => x.BranchCode == _queryParams[0])
                .ToDictionaryAsync(x => x.AccountCode);
            #endregion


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

            var _result = await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            foreach (var item in _result)
            {
                if (item.ReferenceCode != null && _master.ContainsKey(item.ReferenceCode))
                    item.ReferenceAccountName = _master[item.ReferenceCode].AccountDescription;
            }

            return _result;

        }
        public async Task<List<Header>> GetVoucherByInvoiceId(VoucherQueryParameters queryParameters)
        {
            return await _dbContext.Headers
                             .Where(x => x.Type == queryParameters.Type && x.ReferenceTransactionId == queryParameters.InvoiceId && x.ReferenceCode == queryParameters.AccountCode)
                             .Include(x => x.Ledgers)
                             .AsNoTracking()
                             .ToListAsync();

        }
        public async Task<Header?> GetTransactionByHeaderId(int id)
        {
            return await _dbContext.Headers
                             .AsNoTracking()
                             .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Header> GetSaleOrderDetail(QueryParameters queryParameters)
        {
            var _queryParams = queryParameters.FilterDescription.Split(',');

            if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

            var saleOrder = await _dbContext.Headers
                                            .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                            .Where(x => x.BranchCode == _queryParams[0])
                                            .Where(x => x.Type == _queryParams[1])
                                            .Include(x => x.Details.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                            .FirstOrDefaultAsync(x => x.TransactionNumber == queryParameters.Search);

            if (saleOrder == null)
                throw new Exception("Sale Order Not Found!");

            var _alreadyAddedInvBySaleOrderDetails = await _dbContext.Transactions
                                                   .Where(x => x.CompanyCode == _queryParams[0])
                                                   .Where(x => x.Type == TransactionType.INV)
                                                   .Where(x => x.Header.Subject == queryParameters.FinancialYear && x.Header.OrderNumber == queryParameters.Search)
                                                   .ToListAsync();

            foreach (var detail in saleOrder.Details)
            {
                detail.Quantity -= _alreadyAddedInvBySaleOrderDetails.Where(x => x.ItemCode == detail.ItemCode).Sum(x => x.Quantity);
            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters
                .FirstOrDefaultAsync(x => x.BranchCode == _queryParams[0] && x.AccountCode == saleOrder.ReferenceCode);
            #endregion

            if (saleOrder.ReferenceCode != null && _master != null)
                saleOrder.ReferenceAccountName = _master.AccountDescription;

            saleOrder.Details = saleOrder.Details.Where(x => x.Quantity > 0).ToList();

            if (saleOrder.Details.Count == 0)
            {
                var uniqueTransactionNumbers = string.Join(", ",
                                                               _alreadyAddedInvBySaleOrderDetails
                                                                   .Select(x => x.TransactionNumber)
                                                                   .Distinct());

                throw new Exception($"All Items of this Sale Order are Already Invoiced in INV # {uniqueTransactionNumbers}!");

            }

            return saleOrder;
        }

        public async Task<Header?> GetDetail(GetDetailParameters queryParameters)
        {
            var transactionNumber = "";
            var maxTransactionNumber = "";
            Header? _header = null;

            maxTransactionNumber = await _dbContext.Headers
                                                   .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                                   .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                   .Where(x => queryParameters.Type == x.Type)
                                                   .MaxAsync(x => x.TransactionNumber);

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                transactionNumber = maxTransactionNumber;

                _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => queryParameters.Type == x.Type)
                                          .Include(x => x.Ledgers)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                if (_header == null)
                    return null;
            }
            else
            {
                transactionNumber = queryParameters.TransactionNumber;

                var transactionNumberInInteger = int.Parse(transactionNumber);

                if (transactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
                    return new Header { TransactionNumber = transactionNumber };

                if (transactionNumberInInteger > int.Parse(maxTransactionNumber))
                {
                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => queryParameters.Type == x.Type)
                                              .Include(x => x.Ledgers)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == maxTransactionNumber);
                }

                if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
                {
                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => queryParameters.Type == x.Type)
                                              .Include(x => x.Ledgers)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == Constants.DEFAULT_TRANSACTION_NUMBER);
                }

                if (queryParameters.UpOrDown > 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => queryParameters.Type == x.Type)
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) > 0)
                                              .MinAsync(x => x.TransactionNumber);

                    _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => queryParameters.Type == x.Type)
                                          .Include(x => x.Ledgers)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);

                }
                else if (queryParameters.UpOrDown < 0)
                {
                    transactionNumber = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => queryParameters.Type == x.Type)
                                              .Where(x => x.TransactionNumber.CompareTo(transactionNumber) < 0)
                                              .MaxAsync(x => x.TransactionNumber);

                    _header = await _dbContext.Headers
                                          .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .Where(x => queryParameters.Type == x.Type)
                                          .Include(x => x.Ledgers)
                                          .Include(x => x.Transactions.OrderBy(x => x.Id))
                                            .ThenInclude(x => x.Item)
                                          .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);
                }

                if (_header == null)
                {

                    transactionNumber = (transactionNumberInInteger + queryParameters.UpOrDown).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');

                    _header = await _dbContext.Headers
                                              .Where(x => x.TransactionYear == queryParameters.TransactionYear)
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => queryParameters.Type == x.Type)
                                              .Include(x => x.Ledgers)
                                              .Include(x => x.Transactions.OrderBy(x => x.Id))
                                                .ThenInclude(x => x.Item)
                                              .FirstOrDefaultAsync(x => x.TransactionNumber == transactionNumber);
                }

                if (_header == null & queryParameters.UpOrDown == 0)
                    return null;
            }

            #region Chart Of Account Of Branch
            var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == queryParameters.BranchCode && x.AccountCode == _header.ReferenceCode);
            #endregion

            if (_master != null)
                _header.ReferenceAccountName = _master.AccountDescription;

            return _header;
        }
        public async Task CheckChartOfAccountExist(IEnumerable<string?>? ChartOfAccount, string BranchCode)
        {
            if (ChartOfAccount == null || ChartOfAccount.Count() == 0)
                throw new Exception("Account Head Cannot Empty!");

            var chartOfAccountCount = await _dbContext.Masters
                                       .Where(x => ChartOfAccount.Contains(x.AccountCode) && x.BranchCode == BranchCode)
                                       .ToDictionaryAsync(x => x.AccountCode);

            if (chartOfAccountCount.Count == ChartOfAccount.Count())
                return;

            foreach (var account in ChartOfAccount)
            {
                if (!chartOfAccountCount.ContainsKey(account))
                {
                    throw new Exception($"Account {account} Not Found!");
                }
            }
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

        public async Task<Header> Insert(Header Entity)
        {
            var _isSerialNumberAllowed = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == SERIAL_NUMBER.IS_SERIAL_NO_ALLOWED_IN_SYSTEM)
                ?? new GlobalVariable { Value = SERIAL_NUMBER.NO };
            var _isSerialNumberRestricted = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == SERIAL_NUMBER.IS_SERIAL_NO_RESTRICTED_IN_SYSTEM)
                ?? new GlobalVariable { Value = SERIAL_NUMBER.NO };

            Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate);

            Entity.TransactionNumber = await GetTransactionNumber(Entity);

            //#region Handling Financial Year Updation
            //if (Entity.TransactionYear != _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now()))
            //{
            //    #region FIND USER ROLE
            //    var _userRole = await _dbContext.Users
            //                                    .Include(x => x.IRole)
            //                                    .FirstOrDefaultAsync(x => x.NormalizedUserName == Entity.CreatedBy.ToUpper());
            //    #endregion

            //    if (_userRole.IRole.Name != Roles.Admin && _userRole.IRole.Name != Roles.SuperAdmin)
            //        throw new Exception("Invalid Date! Only Current Financial Year date will be accepted.");
            //}
            //#endregion

            //For Audit Log
            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            Entity.Status = (int)Status.Active;

            #region FETCH ITEMS TO GET SERIAL NUMBER STATUS
            List<string?> _itemCodeList = _itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();

            if (Entity.Type == TransactionType.GRN)
                _itemCodeList = Entity.Details.Select(x => x.ItemCode).ToList();

            var _itemSerialStatus = await _dbContext.Items.Where(x => _itemCodeList.Contains(x.ItemCode))
                                                          .Select(x => new
                                                          {
                                                              x.ItemCode,
                                                              x.IsSerialNumberRequired
                                                          })
                                                          .ToDictionaryAsync(x => x.ItemCode);
            #endregion

            Dictionary<string, string> serialItemMap = new(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> transactionItemList = new();

            //adding transaction year and number
            foreach (var transaction in Entity.Transactions)
            {
                transaction.TransactionYear = Entity.TransactionYear;
                transaction.TransactionNumber = Entity.TransactionNumber;
                transaction.Type = Entity.Type;
                transaction.CompanyCode = Entity.BranchCode;
                transaction.TransactionDate = Entity.TransactionDate;

                //if (string.IsNullOrEmpty(saleReturnItem.Description))
                //    throw new Exception($"Description of Item {saleReturnItem.ItemCode} can't be empty!");

                //For Sale Order
                transaction.OrderDate = Entity.OrderDate;
                transaction.OrderNumber = Entity.OrderNumber;

                transaction.CreationDate = DateTime.UtcNow;
                transaction.CreatedBy = Entity.CreatedBy;

                transaction.Status = Entity.Status;

                transaction.Company = null;
                transaction.Item = null;
                transaction.Store = null;

                if (_isSerialNumberAllowed.Value == SERIAL_NUMBER.YES)
                {
                    //To Detect if the Serial Number is Blank
                    //If Serial Number List is Empty then the Foreach will not run
                    if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES && transaction.SerialNumbers.Count == 0 && _itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired)
                    {
                        bool shouldIgnoreSerialError =
                                                    (
                                                        transaction.CompanyCode != Constants.HEADOFFICE &&
                                                        transaction.Type == TransactionType.INV &&
                                                        transaction.StoreCode != Constants.SHOWROOM
                                                    )
                                                    ||
                                                    (
                                                        transaction.CompanyCode != Constants.HEADOFFICE &&
                                                        transaction.Type == TransactionType.SRN &&
                                                        transaction.StoreCode != Constants.SHOWROOM
                                                    );
                        //||
                        //(
                        //    transaction.CompanyCode != Constants.HEADOFFICE &&
                        //    transaction.Type == TransactionType.BIL &&
                        //    transaction.StoreCode == Constants.SHOWROOM
                        //)
                        //||
                        //(
                        //    transaction.CompanyCode != Constants.HEADOFFICE &&
                        //    transaction.Type == TransactionType.PRN &&
                        //    transaction.StoreCode == Constants.SHOWROOM
                        //);

                        if (!shouldIgnoreSerialError)
                        {
                            throw new Exception($"Serial Numbers are required for Item {transaction.ItemCode}!");
                        }
                    }

                    foreach (var serialNumber in transaction.SerialNumbers)
                    {
                        if (transaction.StoreCode != Constants.STOCK_IN_TRANSIT_STORE && transaction.Quantity > 0)
                        {
                            // Check duplicate across ALL transactions
                            if (serialItemMap.TryGetValue(serialNumber, out var existingItemCode))
                            {
                                throw new Exception(
                                    $"Serial Number {serialNumber} is already assigned to Item {existingItemCode}. " +
                                    $"It cannot be assigned again to Item {transaction.ItemCode}.");
                            }

                            serialItemMap[serialNumber] = transaction.ItemCode;
                        }

                        ItemSerialNumberHistory itemSerialNumberHistory = new();

                        itemSerialNumberHistory.CreationDate = DateTime.UtcNow;
                        itemSerialNumberHistory.CreatedBy = Entity.CreatedBy;

                        itemSerialNumberHistory.ModificationDate = null;
                        itemSerialNumberHistory.ModifiedBy = null;

                        itemSerialNumberHistory.Status = Entity.Status;

                        itemSerialNumberHistory.TransactionNumber = Entity.TransactionNumber;
                        itemSerialNumberHistory.TransactionDate = Entity.TransactionDate;
                        itemSerialNumberHistory.BranchCode = Entity.BranchCode;
                        itemSerialNumberHistory.TransactionYear = Entity.TransactionYear;
                        itemSerialNumberHistory.Type = Entity.Type;

                        itemSerialNumberHistory.ItemCode = transaction.ItemCode;
                        itemSerialNumberHistory.SerialNumber = serialNumber;
                        itemSerialNumberHistory.StoreCode = transaction.StoreCode;

                        itemSerialNumberHistory.Quantity = transaction.Quantity > 0 ? 1 : -1;

                        itemSerialNumberHistory.Item = null;
                        itemSerialNumberHistory.Store = null;

                        if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES)
                        {
                            if (transaction.SerialNumbers.Count != transaction.SerialNumbers.Distinct().Count())
                                throw new Exception($"Duplicate Serial Numbers Found in Item {transaction.ItemCode}!");

                            //Head Office Level Checks
                            if (Entity.Type == TransactionType.BIL && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (await IsSerialNumberItemInStock(BranchCode: Constants.ALLDATA, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: Constants.ALLDATA, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} already exists. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.PRN && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: itemSerialNumberHistory.StoreCode, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in stock in GD {itemSerialNumberHistory.StoreCode}. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.ISS && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: itemSerialNumberHistory.StoreCode, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in stock in GD {itemSerialNumberHistory.StoreCode}. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.REC && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");
                            }
                            if (Entity.Type == TransactionType.MOV && Entity.BranchCode == Constants.HEADOFFICE && itemSerialNumberHistory.StoreCode != Constants.STOCK_IN_TRANSIT_STORE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                //In Case of Issue we Need to check that if there is stock or not
                                if (itemSerialNumberHistory.Quantity < 0 && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: itemSerialNumberHistory.StoreCode, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in stock in GD {itemSerialNumberHistory.StoreCode}. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.INV && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: itemSerialNumberHistory.StoreCode, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in stock in GD {itemSerialNumberHistory.StoreCode}. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.SRN && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is already available in Head Office. Please Verify Serial Number!");
                            }

                            //Branch Level Checks
                            if (Entity.Type == TransactionType.BIL && Entity.BranchCode != Constants.HEADOFFICE)
                            {
                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && _itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: Constants.ALLDATA, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} already exists in Showroom. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.PRN && Entity.BranchCode != Constants.HEADOFFICE)
                            {
                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && _itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.INV && Entity.BranchCode != Constants.HEADOFFICE)
                            {
                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && _itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.SRN && Entity.BranchCode != Constants.HEADOFFICE)
                            {
                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && _itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (itemSerialNumberHistory.StoreCode == Constants.SHOWROOM && await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is already available in Showroom. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.ISS && Entity.BranchCode != Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                if (Entity.TrnId != TransactionType.SRN && !(await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear)))
                                    throw new Exception($"Serial Number {serialNumber} of item {transaction.ItemCode} is not available in Showroom. Please Verify Serial Number!");
                            }
                            if (Entity.Type == TransactionType.REC && Entity.BranchCode != Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");
                            }
                        }

                        transaction.ItemSerialNumberHistories.Add(itemSerialNumberHistory);
                    }
                }

                if (!transactionItemList.ContainsKey(transaction.ItemCode))
                    transactionItemList.Add(transaction.ItemCode, transaction.ItemCode);
            }

            if (transactionItemList.Count > 0)
                //Check All Item Exist Or Not
                await CheckItemCodeExist(transactionItemList.Keys);

            Dictionary<string, string> accountHeads = new();
            foreach (var ledger in Entity.Ledgers)
            {
                ledger.TransactionYear = Entity.TransactionYear;
                ledger.TransactionNumber = Entity.TransactionNumber;
                ledger.Type = Entity.Type;
                ledger.CompanyCode = Entity.BranchCode;
                ledger.TransactionDate = Entity.TransactionDate;

                ledger.CreationDate = DateTime.UtcNow;
                ledger.CreatedBy = Entity.CreatedBy;

                //For BPV
                ledger.ChequeDate = Entity.ChequeDate;
                ledger.ChequeNumber = Entity.ChequeNumber;

                ledger.Status = Entity.Status;

                ledger.Company = null;


                if (!accountHeads.ContainsKey(ledger.AccountCode))
                    accountHeads.Add(ledger.AccountCode, ledger.AccountCode);
            }
            if (accountHeads.Count > 0)
                //Check All Accounts Exist Or Not
                await CheckChartOfAccountExist(accountHeads.Keys, Entity.BranchCode);

            #region Account Entries Debit & Credit Check
            if (Entity.Ledgers != null && Entity.Ledgers.Count > 0)
            {
                if (Entity.Ledgers.Sum(x => x.DebitAmount - x.CreditAmount) != 0)
                    throw new Exception("This Transaction Doesn't Have Equal Debit & Credit!");
            }
            #endregion


            Dictionary<string, string> DetailItemList = new();
            foreach (var detail in Entity.Details)
            {
                detail.TransactionYear = Entity.TransactionYear;
                detail.TransactionNumber = Entity.TransactionNumber;
                detail.Type = Entity.Type;
                detail.BranchCode = Entity.BranchCode;
                detail.TransactionDate = Entity.TransactionDate;

                //For GRN
                detail.OrderDate = Entity.OrderDate;
                detail.OrderNumber = Entity.OrderNumber;

                detail.CreationDate = DateTime.UtcNow;
                detail.CreatedBy = Entity.CreatedBy;

                detail.Status = Entity.Status;

                detail.Branch = null;
                detail.Store = null;
                detail.Item = null;

                // Only Check For GRN
                if (_isSerialNumberAllowed.Value == SERIAL_NUMBER.YES && Entity.Type == TransactionType.GRN && Entity.BranchCode == Constants.HEADOFFICE)
                {
                    //To Detect if the Serial Number is Blank
                    //If Serial Number List is Empty then the Foreach will not run
                    if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES && detail.SerialNumbers.Count == 0 && _itemSerialStatus[detail.ItemCode ?? ""].IsSerialNumberRequired)
                    {
                        throw new Exception($"Serial Numbers are required for Item {detail.ItemCode}!");
                    }

                    foreach (var serialNumber in detail.SerialNumbers)
                    {
                        // Check duplicate across ALL transactions
                        if (serialItemMap.TryGetValue(serialNumber, out var existingItemCode))
                        {
                            throw new Exception(
                                $"Serial Number {serialNumber} is already assigned to Item {existingItemCode}. " +
                                $"It cannot be assigned again to Item {detail.ItemCode}.");
                        }

                        serialItemMap[serialNumber] = detail.ItemCode;

                        ItemSerialNumberHistory itemSerialNumberHistory = new();

                        itemSerialNumberHistory.CreationDate = DateTime.UtcNow;
                        itemSerialNumberHistory.CreatedBy = Entity.CreatedBy;

                        itemSerialNumberHistory.ModificationDate = null;
                        itemSerialNumberHistory.ModifiedBy = null;

                        itemSerialNumberHistory.Status = Entity.Status;

                        itemSerialNumberHistory.TransactionNumber = Entity.TransactionNumber;
                        itemSerialNumberHistory.TransactionDate = Entity.TransactionDate;
                        itemSerialNumberHistory.BranchCode = Entity.BranchCode;
                        itemSerialNumberHistory.TransactionYear = Entity.TransactionYear;
                        itemSerialNumberHistory.Type = Entity.Type;

                        itemSerialNumberHistory.ItemCode = detail.ItemCode;
                        itemSerialNumberHistory.SerialNumber = serialNumber;
                        itemSerialNumberHistory.StoreCode = detail.StoreCode;

                        itemSerialNumberHistory.Quantity = detail.Quantity > 0 ? 1 : -1;

                        itemSerialNumberHistory.Item = null;
                        itemSerialNumberHistory.Store = null;

                        if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES)
                        {
                            if (detail.SerialNumbers.Count != detail.SerialNumbers.Distinct().Count())
                                throw new Exception($"Duplicate Serial Numbers Found in Item {detail.ItemCode}!");

                            //Head Office Level Checks
                            if (Entity.Type == TransactionType.GRN && Entity.BranchCode == Constants.HEADOFFICE)
                            {
                                if (_itemSerialStatus[itemSerialNumberHistory.ItemCode ?? ""].IsSerialNumberRequired && detail.SerialNumbers.Count != Math.Abs(detail.Quantity))
                                    throw new Exception($"Please Scan All Serial Numbers of Item {detail.ItemCode}!");

                                if (await IsSerialNumberItemInStock(BranchCode: Constants.ALLDATA, StoreCode: Constants.ALLDATA, serialNumber, ItemCode: Constants.ALLDATA, FinancialYear: Entity.TransactionYear))
                                    throw new Exception($"Serial Number {serialNumber} of item {detail.ItemCode} already exists. Please Verify Serial Number!");
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(detail.ItemCode) // We have added check because in this we're also saving Employee Salary Data.
                    && !DetailItemList.ContainsKey(detail.ItemCode))
                    DetailItemList.Add(detail.ItemCode, detail.ItemCode);
            }

            if (DetailItemList.Count > 0)
                //Check All Item Exist Or Not
                await CheckItemCodeExist(DetailItemList.Keys);

            Entity.Branch = null;
            Entity.ReferenceTransaction = null;

            //Sale Quantity Checking Added by Sale Order
            #region Sale Checking Added by SaleOrder
            if (!string.IsNullOrEmpty(Entity.OrderNumber?.Trim()) && Entity.Type == TransactionType.INV)
            {
                // Step 1: Find the Sale Order
                var _saleOrder = await _dbContext.Headers
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Type == TransactionType.SOR &&
                        x.BranchCode == Entity.BranchCode &&
                        x.TransactionYear == Entity.Subject &&
                        x.TransactionNumber == Entity.OrderNumber);

                if (_saleOrder == null)
                    throw new Exception("Sale Order Not Found!");

                // Step 2: Find all already added Invoices against this Sale Order
                var _alreadyAddedSalesBySaleOrder = await _dbContext.Headers
                    .Include(x => x.Transactions)
                    .Where(x => x.OrderNumber == Entity.OrderNumber &&
                                x.BranchCode == Entity.BranchCode &&
                                x.Subject == Entity.Subject &&
                                x.Type == TransactionType.INV)
                    .ToListAsync();

                // Step 3: Calculate total already invoiced quantity and amount
                var totalInvoicedQty = _alreadyAddedSalesBySaleOrder.Sum(x => x.Transactions.Sum(t => t.Quantity));
                var totalInvoicedAmt = _alreadyAddedSalesBySaleOrder.Sum(x => x.Transactions.Sum(t => t.CreditAmount));

                // Step 4: Calculate Sale Order totals
                var totalSaleOrderQty = _saleOrder.Details.Sum(x => x.Quantity);
                var totalSaleOrderAmt = _saleOrder.Details.Sum(x => x.DebitAmount);

                // Step 5: Check combined totals (Existing + Current)
                var newTotalQty = totalInvoicedQty + Entity.Transactions.Sum(x => x.Quantity);
                var newTotalAmt = totalInvoicedAmt + Entity.Transactions.Sum(x => x.CreditAmount);

                if (newTotalQty > totalSaleOrderQty)
                    throw new Exception("Quantity cannot be greater than Sale Order quantity!");

                if (newTotalAmt > totalSaleOrderAmt)
                    throw new Exception("Amount cannot be greater than Sale Order amount!");
            }
            #endregion

            //Purchase Quantity Checking Added by Purchase Order
            #region Purchase Checking Added by PurchaseOrder
            if (!string.IsNullOrEmpty(Entity.OrderNumber?.Trim()) && Entity.Type == TransactionType.BIL)
            {
                // Step 1: Find the Purchase Order
                var _purchaseOrder = await _dbContext.Headers
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Type == TransactionType.ORD &&
                        x.BranchCode == Entity.BranchCode &&
                        x.TransactionYear == Entity.Subject &&
                        x.TransactionNumber == Entity.OrderNumber);

                if (_purchaseOrder == null)
                    throw new Exception("Purchase Order Not Found!");

                // Step 2: Find all already added Purchases against this Purchase Order
                var _alreadyAddedPurchasesByPurchaseOrder = await _dbContext.Headers
                    .Include(x => x.Transactions)
                    .Where(x => x.OrderNumber == Entity.OrderNumber &&
                                x.BranchCode == Entity.BranchCode &&
                                x.Subject == Entity.Subject &&
                                x.Type == TransactionType.BIL)
                    .ToListAsync();

                // Step 3: Calculate total already purchased quantity and amount
                var totalPurchasedQty = _alreadyAddedPurchasesByPurchaseOrder.Sum(x => x.Transactions.Sum(t => t.Quantity));
                //var totalPurchasedAmt = _alreadyAddedPurchasesByPurchaseOrder.Sum(x => x.Transactions.Sum(t => t.CreditAmount));

                // Step 4: Calculate Purchase Order totals
                var totalPOQty = _purchaseOrder.Details.Sum(x => x.Quantity);
                //var totalPOAmt = _purchaseOrder.Details.Sum(x => x.DebitAmount);

                // Step 5: Check combined totals (Existing + Current)
                var newTotalQty = totalPurchasedQty + Entity.Transactions.Sum(x => x.Quantity);
                //var newTotalAmt = totalPurchasedAmt + Entity.Transactions.Sum(x => x.CreditAmount);

                if (newTotalQty > totalPOQty)
                    throw new Exception("Quantity cannot be greater than Purchase Order quantity!");

                //if (newTotalAmt > totalPOAmt)
                //    throw new Exception("Amount cannot be greater than Sale Order amount!");
            }
            #endregion

            //GRN Quantity Checking Added by Purchase Order
            #region GRN Checking Added by PurchaseOrder
            if (!string.IsNullOrEmpty(Entity.OrderNumber?.Trim()) && Entity.Type == TransactionType.GRN)
            {
                // Step 1: Find the Purchase Order
                var _purchaseOrder = await _dbContext.Headers
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Type == TransactionType.ORD &&
                        x.BranchCode == Entity.BranchCode &&
                        x.TransactionYear == Entity.Subject &&
                        x.TransactionNumber == Entity.OrderNumber);

                if (_purchaseOrder == null)
                    throw new Exception("Purchase Order Not Found!");

                // Step 2: Find all already added Purchases against this Purchase Order
                var _alreadyAddedGRNByPurchaseOrder = await _dbContext.Headers
                    .Include(x => x.Details)
                    .Where(x => x.OrderNumber == Entity.OrderNumber &&
                                x.BranchCode == Entity.BranchCode &&
                                x.Subject == Entity.Subject &&
                                x.Type == TransactionType.GRN)
                    .ToListAsync();

                // Step 3: Calculate total already purchased quantity and amount
                var totalGRNQty = _alreadyAddedGRNByPurchaseOrder.Sum(x => x.Details.Sum(t => t.Quantity));
                //var totalPurchasedAmt = _alreadyAddedPurchasesByPurchaseOrder.Sum(x => x.Transactions.Sum(t => t.CreditAmount));

                // Step 4: Calculate Purchase Order totals
                var totalPOQty = _purchaseOrder.Details.Sum(x => x.Quantity);

                // Step 5: Check combined totals (Existing + Current)
                var newTotalQty = totalGRNQty + Entity.Details.Sum(x => x.Quantity);

                if (newTotalQty > totalPOQty)
                    throw new Exception($"Quantity cannot be greater than Purchase Order quantity!");
            }
            #endregion

            //Purchase Quantity Checking Added by GRN
            #region GRN Store + Item + Serial Validation
            if (!string.IsNullOrEmpty(Entity.GRNNumber?.Trim()) && Entity.Type == TransactionType.BIL)
            {
                // Step 1: Load GRN
                var _grn = await _dbContext.Headers
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Type == TransactionType.GRN &&
                        x.BranchCode == Entity.BranchCode &&
                        x.TransactionYear == Entity.Subject &&
                        x.TransactionNumber == Entity.GRNNumber);

                if (_grn == null)
                    throw new Exception("GRN Not Found!");

                // Step 2: Load already added purchases against this GRN
                var _alreadyAddedPurchases = await _dbContext.Headers
                    .Include(x => x.Transactions)
                    .Where(x => x.GRNNumber == Entity.GRNNumber &&
                                x.BranchCode == Entity.BranchCode &&
                                x.Subject == Entity.Subject &&
                                x.Type == TransactionType.BIL)
                    .ToListAsync();

                // Flatten existing serial numbers
                var alreadyUsedSerials = _alreadyAddedPurchases
                    .SelectMany(x => x.Transactions)
                    .SelectMany(x => x.SerialNumbers)
                    .ToHashSet();

                // Flatten GRN serial numbers
                var grnSerials = _grn.Details
                    .SelectMany(x => x.SerialNumbers)
                    .ToHashSet();

                // Step 3: Validate each purchase item
                foreach (var purchaseItem in Entity.Transactions)
                {
                    if (_itemSerialStatus[purchaseItem.ItemCode].IsSerialNumberRequired)
                    {
                        // 3.1 Quantity must match serial count
                        if (purchaseItem.Quantity != purchaseItem.SerialNumbers.Count)
                            throw new Exception(
                                $"Quantity must match serial count for Item {purchaseItem.ItemCode} in Store {purchaseItem.StoreCode}");

                        // 3.2 Validate serials against GRN
                        foreach (var serial in purchaseItem.SerialNumbers)
                        {
                            if (!grnSerials.Contains(serial))
                                throw new Exception(
                                    $"Invalid Serial {serial} for Item {purchaseItem.ItemCode} in Store {purchaseItem.StoreCode}");

                            if (alreadyUsedSerials.Contains(serial))
                                throw new Exception(
                                    $"Serial {serial} already used in another purchase invoice");
                        }
                    }

                    // 3.3 Quantity check (Item + Store wise)
                    var grnQty = _grn.Details
                        .Where(x => x.ItemCode == purchaseItem.ItemCode &&
                                    x.StoreCode == purchaseItem.StoreCode)
                        .Sum(x => x.Quantity);

                    var alreadyInvoicedQty = _alreadyAddedPurchases
                        .SelectMany(x => x.Transactions)
                        .Where(x => x.ItemCode == purchaseItem.ItemCode &&
                                    x.StoreCode == purchaseItem.StoreCode)
                        .Sum(x => x.Quantity);

                    var newTotalQty = alreadyInvoicedQty + purchaseItem.Quantity;

                    if (newTotalQty > grnQty)
                        throw new Exception(
                            $"Quantity exceeded for Item {purchaseItem.ItemCode} in Store {purchaseItem.StoreCode}");
                }
            }
            #endregion


            //Add Header to DB
            _dbContext.Headers.Add(Entity);

            #region FOR SALE RETURN CHECK
            if (Entity.Type == TransactionType.SRN && Entity.BranchCode != Constants.HEADOFFICE)
            {
                if (string.IsNullOrEmpty(Entity.ReferenceDescription?.Trim()))
                {
                    throw new Exception("Invoice # Cannot Empty!");
                }

                if (Entity.InvoiceId == null || Entity.InvoiceId == 0)
                {
                    throw new Exception("Invoice Id # Cannot Empty!");
                }

                var _saleReturnHeader = await _dbContext.Headers
                                                        .Include(x => x.Transactions)
                                                        .FirstOrDefaultAsync(x => x.Id == Entity.InvoiceId);

                if (Entity.Transactions.Sum(x => x.Quantity) > _saleReturnHeader.Transactions.Sum(x => x.Quantity))
                    throw new Exception("Quantity Cannot be Greater than Sale Quantity!");

                if (Entity.Transactions.Sum(x => x.CreditAmount) > _saleReturnHeader.Transactions.Sum(x => x.DebitAmount))
                    throw new Exception("Amount Cannot be Greater than Sale Amount!");

                var isSameDaySaleReturn = false;

                if (Entity.TransactionDate.Day == _saleReturnHeader.TransactionDate.Day)
                    isSameDaySaleReturn = true;

                foreach (var item in Entity.Transactions)
                {
                    if (!isSameDaySaleReturn && item.StoreCode == Constants.SHOWROOM)
                    {
                        throw new Exception("Showroom Code (02) Not Allowed After 1 Day!");
                    }
                }
            }
            #endregion

            #region FBR SALE CHECKS

            if ((Entity.Type == TransactionType.INV ||
                 Entity.Type == TransactionType.SRN) &&
                 Entity.BranchCode != Constants.HEADOFFICE)
            {
                var itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();

                if (itemCodeList.Count == 0)
                    throw new Exception("Item Count can not be Zero!");

                //var posID = (await _dbContext.Branches.FirstOrDefaultAsync(x => x.Code == Entity.BranchCode)).POSId;

                //if (posID == null || posID == 0)
                //    throw new Exception("POS ID Cannot be null!");
            }

            #endregion


            #region Validate Bank Transaction
            if ((Entity.Type == TransactionType.INV || Entity.Type == TransactionType.CRV) && Entity.OnlinePaymentDetail != null)
            {
                List<BankTransaction> bankTransactions = new();
                if (Entity.OnlinePaymentDetail.SaleTypeDetails == null || Entity.OnlinePaymentDetail.SaleTypeDetails.Count() == 0)
                {
                    bankTransactions.Add(new BankTransaction
                    {
                        AccountTitle = Entity.OnlinePaymentDetail.ChequeNumber?.Trim()?.ToUpper(),
                        Amount = Entity.OnlinePaymentDetail.Amount,
                        FromBank = Entity.OnlinePaymentDetail.FromBankName,
                        ToBank = Entity.OnlinePaymentDetail.ToBankName,
                        ReferenceNumber = Entity.OnlinePaymentDetail.TransactionId?.Trim()?.ToUpper(),
                        InvoiceId = Entity.Id
                    });
                }
                else
                {
                    foreach (var onlinePaymentDetailEntry in Entity.OnlinePaymentDetail.SaleTypeDetails)
                    {
                        bankTransactions.Add(new BankTransaction
                        {
                            AccountTitle = onlinePaymentDetailEntry.ChequeNumber?.Trim()?.ToUpper(),
                            Amount = onlinePaymentDetailEntry.Amount,
                            FromBank = onlinePaymentDetailEntry.FromBankName,
                            ToBank = onlinePaymentDetailEntry.ToBankName,
                            ReferenceNumber = onlinePaymentDetailEntry.TransactionId?.Trim()?.ToUpper(),
                            InvoiceId = Entity.Id
                        });
                    }
                }

                await ValidateBankTransactionRange(bankTransactions);
            }
            #endregion

            #region FOR CONCURRENCY ISSUE
            var _isAdded = 0;
            var maxRetries = 3;
            var retryCount = 0;
            var success = false;

            while (retryCount < maxRetries && !success)
            {
                try
                {
                    _isAdded = await _dbContext.SaveChangesAsync();
                    success = true;
                }
                catch (Exception ex)
                {
                    retryCount++;

                    if (retryCount >= maxRetries)
                    {
                        throw new Exception("Maximum retry attempts reached. Could not save the entity.", ex);
                    }

                    // Fetch a new transaction number and retry
                    Entity.TransactionNumber = await GetTransactionNumber(Entity);

                    foreach (var item in Entity.Transactions)
                    {
                        item.TransactionNumber = Entity.TransactionNumber;

                        foreach (var serialNumber in item.ItemSerialNumberHistories)
                        {
                            serialNumber.TransactionNumber = Entity.TransactionNumber;
                        }
                    }

                    foreach (var item in Entity.Ledgers)
                    {
                        item.TransactionNumber = Entity.TransactionNumber;
                    }

                    foreach (var item in Entity.Details)
                    {
                        item.TransactionNumber = Entity.TransactionNumber;
                    }
                }
            }
            #endregion

            if (_isAdded > 0)
            {


                #region Update Customer Mobile Directory
                if (Entity.Type == TransactionType.INV && !string.IsNullOrEmpty(Entity.MobileNumber))
                {
                    _isAdded = await InsertOrUpdateCustomerMobileDirectory(new CustomerMobileDirectory
                    {
                        MobileNumber = Entity.MobileNumber,
                        BranchCode = Entity.BranchCode,
                        Date = DateOnly.FromDateTime(Entity.TransactionDate),
                        CustomerName = Entity.CustomerName,
                        EmployeeCode = Entity.EmployeeCode,
                        Address = Entity.Address,
                        CNIC = Entity.CNIC,
                        NTN = Entity.NTN,
                        STN = Entity.STN,
                    });
                }
                #endregion

                #region Insert Bank Transaction
                if ((Entity.Type == TransactionType.INV || Entity.Type == TransactionType.CRV) && Entity.OnlinePaymentDetail != null)
                {
                    //_isAdded = await InsertBankTransaction(new BankTransaction
                    //{
                    //    AccountTitle = Entity.OnlinePaymentDetail.ChequeNumber?.Trim()?.ToUpper(),
                    //    Amount = Entity.OnlinePaymentDetail.Amount,
                    //    FromBank = Entity.OnlinePaymentDetail.FromBankName,
                    //    ToBank = Entity.OnlinePaymentDetail.ToBankName,
                    //    ReferenceNumber = Entity.OnlinePaymentDetail.TransactionId?.Trim()?.ToUpper(),
                    //    InvoiceId = Entity.Id
                    //});

                    List<BankTransaction> bankTransactions = new();
                    if (Entity.OnlinePaymentDetail.SaleTypeDetails == null || Entity.OnlinePaymentDetail.SaleTypeDetails.Count() == 0)
                    {
                        bankTransactions.Add(new BankTransaction
                        {
                            AccountTitle = Entity.OnlinePaymentDetail.ChequeNumber?.Trim()?.ToUpper(),
                            Amount = Entity.OnlinePaymentDetail.Amount,
                            FromBank = Entity.OnlinePaymentDetail.FromBankName,
                            ToBank = Entity.OnlinePaymentDetail.ToBankName,
                            ReferenceNumber = Entity.OnlinePaymentDetail.TransactionId?.Trim()?.ToUpper(),
                            InvoiceId = Entity.Id,
                            CreatedBy = Entity.CreatedBy,
                        });
                    }
                    else
                    {
                        foreach (var onlinePaymentDetailEntry in Entity.OnlinePaymentDetail.SaleTypeDetails)
                        {
                            bankTransactions.Add(new BankTransaction
                            {
                                AccountTitle = onlinePaymentDetailEntry.ChequeNumber?.Trim()?.ToUpper(),
                                Amount = onlinePaymentDetailEntry.Amount,
                                FromBank = onlinePaymentDetailEntry.FromBankName,
                                ToBank = onlinePaymentDetailEntry.ToBankName,
                                ReferenceNumber = onlinePaymentDetailEntry.TransactionId?.Trim()?.ToUpper(),
                                InvoiceId = Entity.Id,
                                CreatedBy = Entity.CreatedBy,
                            });
                        }
                    }

                    await InsertBankTransactionRange(bankTransactions);
                }
                #endregion

                var _updatedResult = await _dbContext.Headers
                      .Include(x => x.Ledgers)
                      .Include(x => x.Transactions)
                        .ThenInclude(x => x.Item)
                      .Include(x => x.Details)
                        .ThenInclude(x => x.Item)
                      .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                      .SingleOrDefaultAsync(q => q.Id == Entity.Id);

                #region Send Invoice to FBR
                if ((_updatedResult.Type == TransactionType.INV ||
                    _updatedResult.Type == TransactionType.SRN) &&
                    _updatedResult.BranchCode != Constants.HEADOFFICE &&
                    _updatedResult.SubType != TransactionSubType.NEW_INSTALLMENT_SALE &&
                    Constants.IS_PRODUCTION_ENVIROMENT)
                {
                    _updatedResult.UniqueCode = await UploadInvoiceToFBR(Entity);

                    if (_updatedResult.UniqueCode != "" && _updatedResult.UniqueCode != null && !_updatedResult.UniqueCode.StartsWith("E_") && _updatedResult.UniqueCode != ERROR.ERR_NOT_SEND)
                        _updatedResult.SendToFBR = DateTime.UtcNow;

                    var _allItems = await _dbContext.Headers
                    .Where(x => x.Id == _updatedResult.Id)
                    .AsNoTracking()
                    .ExecuteUpdateAsync(x => x
                                            .SetProperty(c => c.UniqueCode, c => _updatedResult.UniqueCode)
                                            .SetProperty(c => c.SendToFBR, c => _updatedResult.SendToFBR));
                }

                #endregion

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = _updatedResult.BranchCode,
                    Type = _updatedResult.Type,
                    TransactionNumber = _updatedResult.TransactionNumber,
                    TransactionYear = _updatedResult.TransactionYear,
                    Username = Entity.CreatedBy,
                    Priority = Priority.Medium,
                    Description = $"ADDED NEW TRANSACTION OF {_updatedResult.Type}",
                });

                PublishGodownFeed(_updatedResult.Type, _updatedResult.BranchCode, _updatedResult.TransactionNumber, _updatedResult.TransactionYear,
                                  GodownFeed.SAVED, GodownsOf(_updatedResult));

                return (_updatedResult) == null ? new Header() : _updatedResult;
            }

            return null;
        }

        public async Task<Header> Update(Header Entity)
        {
            var _isSerialNumberAllowed = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == SERIAL_NUMBER.IS_SERIAL_NO_ALLOWED_IN_SYSTEM)
                ?? new GlobalVariable { Value = SERIAL_NUMBER.NO };
            var _isSerialNumberRestricted = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == SERIAL_NUMBER.IS_SERIAL_NO_RESTRICTED_IN_SYSTEM)
                ?? new GlobalVariable { Value = SERIAL_NUMBER.NO };
            var _serialNumberImplementationDateValue = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == SERIAL_NUMBER.SERIAL_NO_IMPLEMENTATION_DATE);

            DateTime _serialNumberImplementationDate = DateTime.MinValue;

            if (_serialNumberImplementationDateValue != null &&
                !string.IsNullOrWhiteSpace(_serialNumberImplementationDateValue.Value))
            {
                var cleanValue = _serialNumberImplementationDateValue.Value.Trim('"');

                _serialNumberImplementationDate =
                    DateTime.Parse(
                        cleanValue,
                        null,
                        System.Globalization.DateTimeStyles.RoundtripKind
                    );
            }

            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            //In VM Transaction Year is not added, so we need to fill it accordingly. 
            Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate);

            var _existingEntity = await _dbContext.Headers
                                                  .Include(x => x.Details)
                                                  .Include(x => x.Transactions)
                                                    .ThenInclude(x => x.ItemSerialNumberHistories)
                                                  .Include(x => x.Ledgers)
                                                    .ThenInclude(x => x.Installment_Detail)
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);

            if (_existingEntity == null)
            {
                throw new ArgumentException("The entity could not be found in the database.");
            }

            //Godowns before the edit - a line moved to another godown must also refresh the godown it left
            var _godownsBeforeEdit = GodownsOf(_existingEntity);

            if (_existingEntity.TransactionNumber != Entity.TransactionNumber)
            {
                throw new Exception("Invalid Transaction Number!");
            }

            #region Header Updation
            if (_existingEntity == null)
                throw new Exception("The entity could not be found in the database.");

            if (_existingEntity.IsPosted == true)
                throw new Exception("This transaction is posted, you can't edit!");

            #region User Edit Days Check
            if (!Entity.ModifiedBy.Contains(Constants.ERP_SOFTWARE))
            {
                var _userEditDays = (await _dbContext.Users.FirstOrDefaultAsync(x => x.UserName.ToUpper() == Entity.ModifiedBy.ToUpper())).EditDays;
                var _daysDifference = DateTime.UtcNow - _existingEntity.CreationDate;

                if (_daysDifference.Days > _userEditDays && _userEditDays > 0)
                    throw new Exception($"You can only edit this transaction within {_userEditDays} days of its creation!");
                else if (_daysDifference.Days > _userEditDays && _userEditDays <= 0)
                    throw new Exception($"You have no access to edit this transaction!");

            }
            #endregion

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            //Header Properties
            if (Entity.TransactionDate != _existingEntity.TransactionDate)
            {
                var _transactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.TransactionDate);

                if (_transactionYear != _existingEntity.TransactionYear)
                    throw new Exception("Changes Not Allowed! This Date will change Financial Year!");

                _existingEntity.TransactionDate = _ValueComparison.IsUpdatedValue(_existingEntity.TransactionDate, _existingEntity.TransactionDate, Entity.TransactionDate, Entity.TransactionDate, "TransactionDate", ref headerChangeLog, "", "HEADER");
                _existingEntity.TransactionYear = _ValueComparison.IsUpdatedValue(_existingEntity.TransactionYear, _existingEntity.TransactionYear, Entity.TransactionYear, Entity.TransactionYear, "TransactionYear", ref headerChangeLog, "", "HEADER");
            }

            _existingEntity.ReferenceCode = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceCode, _existingEntity.ReferenceCode, Entity.ReferenceCode, Entity.ReferenceCode, "ReferenceCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.Remarks, _existingEntity.Remarks, Entity.Remarks, Entity.Remarks, "Remarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.Total = _ValueComparison.IsUpdatedValue(_existingEntity.Total, _existingEntity.Total, Entity.Total, Entity.Total, "Total", ref headerChangeLog, "", "HEADER");
            _existingEntity.EmployeeCode = _ValueComparison.IsUpdatedValue(_existingEntity.EmployeeCode, _existingEntity.EmployeeCode, Entity.EmployeeCode, Entity.EmployeeCode, "EmployeeCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.CustomerName = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerName, _existingEntity.CustomerName, Entity.CustomerName, Entity.CustomerName, "CustomerName", ref headerChangeLog, "", "HEADER");
            _existingEntity.ReferenceDescription = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceDescription, _existingEntity.ReferenceDescription, Entity.ReferenceDescription, Entity.ReferenceDescription, "ReferenceDescription", ref headerChangeLog, "", "HEADER");
            _existingEntity.GSTInv = _ValueComparison.IsUpdatedValue(_existingEntity.GSTInv, _existingEntity.GSTInv, Entity.GSTInv, Entity.GSTInv, "GSTInv", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvDate = _ValueComparison.IsUpdatedValue(_existingEntity.InvDate, _existingEntity.InvDate, Entity.InvDate, Entity.InvDate, "InvDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.CreditDay = _ValueComparison.IsUpdatedValue(_existingEntity.CreditDay, _existingEntity.CreditDay, Entity.CreditDay, Entity.CreditDay, "CreditDay", ref headerChangeLog, "", "HEADER");
            _existingEntity.GRNNumber = _ValueComparison.IsUpdatedValue(_existingEntity.GRNNumber, _existingEntity.GRNNumber, Entity.GRNNumber, Entity.GRNNumber, "GRNNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.OrderNumber = _ValueComparison.IsUpdatedValue(_existingEntity.OrderNumber, _existingEntity.OrderNumber, Entity.OrderNumber, Entity.OrderNumber, "OrderNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.OrderDate = _ValueComparison.IsUpdatedValue(_existingEntity.OrderDate, _existingEntity.OrderDate, Entity.OrderDate, Entity.OrderDate, "OrderDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.Address = _ValueComparison.IsUpdatedValue(_existingEntity.Address, _existingEntity.Address, Entity.Address, Entity.Address, "Address", ref headerChangeLog, "", "HEADER");
            _existingEntity.MobileNumber = _ValueComparison.IsUpdatedValue(_existingEntity.MobileNumber, _existingEntity.MobileNumber, Entity.MobileNumber, Entity.MobileNumber, "MobileNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.CashReceived = _ValueComparison.IsUpdatedValue(_existingEntity.CashReceived, _existingEntity.CashReceived, Entity.CashReceived, Entity.CashReceived, "CashReceived", ref headerChangeLog, "", "HEADER");
            _existingEntity.TotalInstallments = _ValueComparison.IsUpdatedValue(_existingEntity.TotalInstallments, _existingEntity.TotalInstallments, Entity.TotalInstallments, Entity.TotalInstallments, "TotalInstallments", ref headerChangeLog, "", "HEADER");
            _existingEntity.InstallmentAmount = _ValueComparison.IsUpdatedValue(_existingEntity.InstallmentAmount, _existingEntity.InstallmentAmount, Entity.InstallmentAmount, Entity.InstallmentAmount, "InstallmentAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.PromiseDate = _ValueComparison.IsUpdatedValue(_existingEntity.PromiseDate, _existingEntity.PromiseDate, Entity.PromiseDate, Entity.PromiseDate, "PromiseDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.ChequeNumber = _ValueComparison.IsUpdatedValue(_existingEntity.ChequeNumber, _existingEntity.ChequeNumber, Entity.ChequeNumber, Entity.ChequeNumber, "ChequeNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.ChequeDate = _ValueComparison.IsUpdatedValue(_existingEntity.ChequeDate, _existingEntity.ChequeDate, Entity.ChequeDate, Entity.ChequeDate, "ChequeDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.IssueDate = _ValueComparison.IsUpdatedValue(_existingEntity.IssueDate, _existingEntity.IssueDate, Entity.IssueDate, Entity.IssueDate, "IssueDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.IssueNumber = _ValueComparison.IsUpdatedValue(_existingEntity.IssueNumber, _existingEntity.IssueNumber, Entity.IssueNumber, Entity.IssueNumber, "IssueNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.HOCode = _ValueComparison.IsUpdatedValue(_existingEntity.HOCode, _existingEntity.HOCode, Entity.HOCode, Entity.HOCode, "HOCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.TrnId = _ValueComparison.IsUpdatedValue(_existingEntity.TrnId, _existingEntity.TrnId, Entity.TrnId, Entity.TrnId, "TrnId", ref headerChangeLog, "", "HEADER");
            _existingEntity.FromBankName = _ValueComparison.IsUpdatedValue(_existingEntity.FromBankName, _existingEntity.FromBankName, Entity.FromBankName, Entity.FromBankName, "FromBankName", ref headerChangeLog, "", "HEADER");
            _existingEntity.AccountTitle = _ValueComparison.IsUpdatedValue(_existingEntity.AccountTitle, _existingEntity.AccountTitle, Entity.AccountTitle, Entity.AccountTitle, "AccountTitle", ref headerChangeLog, "", "HEADER");

            _existingEntity.Subject = _ValueComparison.IsUpdatedValue(_existingEntity.Subject, _existingEntity.Subject, Entity.Subject, Entity.Subject, "Subject", ref headerChangeLog, "", "HEADER");
            _existingEntity.CardCharges = _ValueComparison.IsUpdatedValue(_existingEntity.CardCharges, _existingEntity.CardCharges, Entity.CardCharges, Entity.CardCharges, "CardCharges", ref headerChangeLog, "", "HEADER");

            _existingEntity.CNIC = _ValueComparison.IsUpdatedValue(_existingEntity.CNIC, _existingEntity.CNIC, Entity.CNIC, Entity.CNIC, "CNIC", ref headerChangeLog, "", "HEADER");
            _existingEntity.NTN = _ValueComparison.IsUpdatedValue(_existingEntity.NTN, _existingEntity.NTN, Entity.NTN, Entity.NTN, "NTN", ref headerChangeLog, "", "HEADER");
            _existingEntity.STN = _ValueComparison.IsUpdatedValue(_existingEntity.STN, _existingEntity.STN, Entity.STN, Entity.STN, "STN", ref headerChangeLog, "", "HEADER");
            _existingEntity.SalaryCode = _ValueComparison.IsUpdatedValue(_existingEntity.SalaryCode, _existingEntity.SalaryCode, Entity.SalaryCode, Entity.SalaryCode, "SalaryCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.SalaryType = _ValueComparison.IsUpdatedValue(_existingEntity.SalaryType, _existingEntity.SalaryType, Entity.SalaryType, Entity.SalaryType, "SalaryType", ref headerChangeLog, "", "HEADER");

            _existingEntity.StoreCode = _ValueComparison.IsUpdatedValue(_existingEntity.StoreCode, _existingEntity.StoreCode, Entity.StoreCode, Entity.StoreCode, "StoreCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.WelfareAmount = _ValueComparison.IsUpdatedValue(_existingEntity.WelfareAmount, _existingEntity.WelfareAmount, Entity.WelfareAmount, Entity.WelfareAmount, "WelfareAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.GroupId = _ValueComparison.IsUpdatedValue(_existingEntity.GroupId, _existingEntity.GroupId, Entity.GroupId, Entity.GroupId, "GroupId", ref headerChangeLog, "", "HEADER");
            _existingEntity.UniqueCode = _ValueComparison.IsUpdatedValue(_existingEntity.UniqueCode, _existingEntity.UniqueCode, Entity.UniqueCode, Entity.UniqueCode, "UniqueCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.ReferenceTransactionId = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceTransactionId, _existingEntity.ReferenceTransactionId, Entity.ReferenceTransactionId, Entity.ReferenceTransactionId, "ReferenceTransactionId", ref headerChangeLog, "", "HEADER");

            if (Entity.CashPaymentDetail != null)
            {
                if (_existingEntity.CashPaymentDetail == null)
                {
                    _existingEntity.CashPaymentDetail = new();
                }

                _existingEntity.CashPaymentDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingEntity.CashPaymentDetail.AccountCode, _existingEntity.CashPaymentDetail.AccountCode, Entity.CashPaymentDetail.AccountCode, Entity.CashPaymentDetail.AccountCode, "CashPaymentDetail.AccountCode", ref headerChangeLog, "", "HEADER");
                _existingEntity.CashPaymentDetail.Amount = _ValueComparison.IsUpdatedValue(_existingEntity.CashPaymentDetail.Amount, _existingEntity.CashPaymentDetail.Amount, Entity.CashPaymentDetail.Amount, Entity.CashPaymentDetail.Amount, "CashPaymentDetail.Amount", ref headerChangeLog, "", "HEADER");
            }
            else
            {
                _existingEntity.CashPaymentDetail = null;
            }

            if (Entity.ChequePaymentDetail != null)
            {
                if (_existingEntity.ChequePaymentDetail == null)
                {
                    _existingEntity.ChequePaymentDetail = new();
                }

                _existingEntity.ChequePaymentDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingEntity.ChequePaymentDetail.AccountCode, _existingEntity.ChequePaymentDetail.AccountCode, Entity.ChequePaymentDetail.AccountCode, Entity.ChequePaymentDetail.AccountCode, "ChequePaymentDetail.AccountCode", ref headerChangeLog, "", "HEADER");
                _existingEntity.ChequePaymentDetail.Amount = _ValueComparison.IsUpdatedValue(_existingEntity.ChequePaymentDetail.Amount, _existingEntity.ChequePaymentDetail.Amount, Entity.ChequePaymentDetail.Amount, Entity.ChequePaymentDetail.Amount, "ChequePaymentDetail.Amount", ref headerChangeLog, "", "HEADER");
                _existingEntity.ChequePaymentDetail.ChequeNumber = _ValueComparison.IsUpdatedValue(_existingEntity.ChequePaymentDetail.ChequeNumber, _existingEntity.ChequePaymentDetail.ChequeNumber, Entity.ChequePaymentDetail.ChequeNumber, Entity.ChequePaymentDetail.ChequeNumber, "ChequePaymentDetail.ChequeNumber", ref headerChangeLog, "", "HEADER");
                _existingEntity.ChequePaymentDetail.FromBankName = _ValueComparison.IsUpdatedValue(_existingEntity.ChequePaymentDetail.FromBankName, _existingEntity.ChequePaymentDetail.FromBankName, Entity.ChequePaymentDetail.FromBankName, Entity.ChequePaymentDetail.FromBankName, "ChequePaymentDetail.FromBankName", ref headerChangeLog, "", "HEADER");
                _existingEntity.ChequePaymentDetail.SaleTypeDetails = _ValueComparison.IsUpdatedValue(_existingEntity.ChequePaymentDetail.SaleTypeDetails, _existingEntity.ChequePaymentDetail.SaleTypeDetails, Entity.ChequePaymentDetail.SaleTypeDetails, Entity.ChequePaymentDetail.SaleTypeDetails, "ChequePaymentDetail.SaleTypeDetails", ref headerChangeLog, "", "HEADER");
            }
            else
            {
                _existingEntity.ChequePaymentDetail = null;
            }

            if (Entity.CreditCardPaymentDetail != null)
            {
                if (_existingEntity.CreditCardPaymentDetail == null)
                {
                    _existingEntity.CreditCardPaymentDetail = new();
                }

                _existingEntity.CreditCardPaymentDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardPaymentDetail.AccountCode, _existingEntity.CreditCardPaymentDetail.AccountCode, Entity.CreditCardPaymentDetail.AccountCode, Entity.CreditCardPaymentDetail.AccountCode, "CreditCardPaymentDetail.AccountCode", ref headerChangeLog, "", "HEADER");
                _existingEntity.CreditCardPaymentDetail.Amount = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardPaymentDetail.Amount, _existingEntity.CreditCardPaymentDetail.Amount, Entity.CreditCardPaymentDetail.Amount, Entity.CreditCardPaymentDetail.Amount, "CreditCardPaymentDetail.Amount", ref headerChangeLog, "", "HEADER");
                _existingEntity.CreditCardPaymentDetail.CardChargesPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardPaymentDetail.CardChargesPercentage, _existingEntity.CreditCardPaymentDetail.CardChargesPercentage, Entity.CreditCardPaymentDetail.CardChargesPercentage, Entity.CreditCardPaymentDetail.CardChargesPercentage, "CreditCardPaymentDetail.CardChargesPercentage", ref headerChangeLog, "", "HEADER");
                _existingEntity.CreditCardPaymentDetail.ToBankName = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardPaymentDetail.ToBankName, _existingEntity.CreditCardPaymentDetail.ToBankName, Entity.CreditCardPaymentDetail.ToBankName, Entity.CreditCardPaymentDetail.ToBankName, "CreditCardPaymentDetail.ToBankName", ref headerChangeLog, "", "HEADER");
                _existingEntity.CreditCardPaymentDetail.TransactionId = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardPaymentDetail.TransactionId, _existingEntity.CreditCardPaymentDetail.TransactionId, Entity.CreditCardPaymentDetail.TransactionId, Entity.CreditCardPaymentDetail.TransactionId, "CreditCardPaymentDetail.TransactionId", ref headerChangeLog, "", "HEADER");
                _existingEntity.CreditCardPaymentDetail.SaleTypeDetails = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardPaymentDetail.SaleTypeDetails, _existingEntity.CreditCardPaymentDetail.SaleTypeDetails, Entity.CreditCardPaymentDetail.SaleTypeDetails, Entity.CreditCardPaymentDetail.SaleTypeDetails, "CreditCardPaymentDetail.SaleTypeDetails", ref headerChangeLog, "", "HEADER");
            }
            else
            {
                _existingEntity.CreditCardPaymentDetail = null;
            }


            if (Entity.OnlinePaymentDetail != null)
            {

                if (_existingEntity.OnlinePaymentDetail == null)
                {
                    _existingEntity.OnlinePaymentDetail = new();
                }

                _existingEntity.OnlinePaymentDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.AccountCode, _existingEntity.OnlinePaymentDetail.AccountCode, Entity.OnlinePaymentDetail.AccountCode, Entity.OnlinePaymentDetail.AccountCode, "OnlinePaymentDetail.AccountCode", ref headerChangeLog, "", "HEADER");
                _existingEntity.OnlinePaymentDetail.Amount = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.Amount, _existingEntity.OnlinePaymentDetail.Amount, Entity.OnlinePaymentDetail.Amount, Entity.OnlinePaymentDetail.Amount, "OnlinePaymentDetail.Amount", ref headerChangeLog, "", "HEADER");
                _existingEntity.OnlinePaymentDetail.TransactionId = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.TransactionId, _existingEntity.OnlinePaymentDetail.TransactionId, Entity.OnlinePaymentDetail.TransactionId, Entity.OnlinePaymentDetail.TransactionId, "OnlinePaymentDetail.TransactionId", ref headerChangeLog, "", "HEADER");
                _existingEntity.OnlinePaymentDetail.FromBankName = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.FromBankName, _existingEntity.OnlinePaymentDetail.FromBankName, Entity.OnlinePaymentDetail.FromBankName, Entity.OnlinePaymentDetail.FromBankName, "OnlinePaymentDetail.FromBankName", ref headerChangeLog, "", "HEADER");
                _existingEntity.OnlinePaymentDetail.ToBankName = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.ToBankName, _existingEntity.OnlinePaymentDetail.ToBankName, Entity.OnlinePaymentDetail.ToBankName, Entity.OnlinePaymentDetail.ToBankName, "OnlinePaymentDetail.ToBankName", ref headerChangeLog, "", "HEADER");
                _existingEntity.OnlinePaymentDetail.ChequeNumber = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.ChequeNumber, _existingEntity.OnlinePaymentDetail.ChequeNumber, Entity.OnlinePaymentDetail.ChequeNumber, Entity.OnlinePaymentDetail.ChequeNumber, "OnlinePaymentDetail.AccountTitle", ref headerChangeLog, "", "HEADER");
                _existingEntity.OnlinePaymentDetail.SaleTypeDetails = _ValueComparison.IsUpdatedValue(_existingEntity.OnlinePaymentDetail.SaleTypeDetails, _existingEntity.OnlinePaymentDetail.SaleTypeDetails, Entity.OnlinePaymentDetail.SaleTypeDetails, Entity.OnlinePaymentDetail.SaleTypeDetails, "OnlinePaymentDetail.SaleTypeDetails", ref headerChangeLog, "", "HEADER");
            }
            else
            {
                _existingEntity.OnlinePaymentDetail = null;
            }


            if (Entity.TemporaryPaymentDetail != null)
            {
                if (_existingEntity.TemporaryPaymentDetail == null)
                {
                    _existingEntity.TemporaryPaymentDetail = new();
                }

                _existingEntity.TemporaryPaymentDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingEntity.TemporaryPaymentDetail.AccountCode, _existingEntity.TemporaryPaymentDetail.AccountCode, Entity.TemporaryPaymentDetail.AccountCode, Entity.TemporaryPaymentDetail.AccountCode, "TemporaryPaymentDetail.AccountCode", ref headerChangeLog, "", "HEADER");
                _existingEntity.TemporaryPaymentDetail.Amount = _ValueComparison.IsUpdatedValue(_existingEntity.TemporaryPaymentDetail.Amount, _existingEntity.TemporaryPaymentDetail.Amount, Entity.TemporaryPaymentDetail.Amount, Entity.TemporaryPaymentDetail.Amount, "TemporaryPaymentDetail.Amount", ref headerChangeLog, "", "HEADER");
            }
            else
            {
                _existingEntity.TemporaryPaymentDetail = null;
            }

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.CUser();
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            #endregion

            Dictionary<string, string> accountHeads = new();

            foreach (var ledger in Entity.Ledgers)
            {
                if (string.IsNullOrEmpty(ledger.AccountCode) && Entity.Type != TransactionType.SLY)
                    throw new Exception("Account Code cannot be empty!");

                ledger.TransactionNumber = Entity.TransactionNumber;
                ledger.TransactionYear = Entity.TransactionYear;
                ledger.Type = Entity.Type;
                ledger.CompanyCode = Entity.BranchCode;
                ledger.TransactionDate = Entity.TransactionDate;

                //For BPV
                ledger.ChequeDate = Entity.ChequeDate;
                ledger.ChequeNumber = Entity.ChequeNumber;

                ledger.Status = Entity.Status;

                if (!accountHeads.ContainsKey(ledger.AccountCode))
                    accountHeads.Add(ledger.AccountCode, ledger.AccountCode);
            }

            if (accountHeads.Count > 0)
                //Check All Accounts Exist Or Not
                await CheckChartOfAccountExist(accountHeads.Keys, Entity.BranchCode);

            #region Account Entries Debit & Credit Check
            if (Entity.Ledgers != null && Entity.Ledgers.Count > 0)
            {
                if (Entity.Ledgers.Sum(x => x.DebitAmount - x.CreditAmount) != 0)
                    throw new Exception("This Transaction Doesn't Have Equal Debit & Credit!");
            }
            #endregion

            #region FETCH ITEMS TO GET SERIAL NUMBER STATUS
            var _itemCodeList = Entity.Transactions.Select(x => x.ItemCode).ToList();

            if (Entity.Type == TransactionType.GRN)
                _itemCodeList = Entity.Details.Select(x => x.ItemCode).ToList();

            var _itemSerialStatus = await _dbContext.Items.Where(x => _itemCodeList.Contains(x.ItemCode))
                                                          .Select(x => new
                                                          {
                                                              x.ItemCode,
                                                              x.IsSerialNumberRequired
                                                          })
                                                          .ToDictionaryAsync(x => x.ItemCode);
            #endregion

            Dictionary<string, string> serialItemMap = new(StringComparer.OrdinalIgnoreCase);

            foreach (var transaction in Entity.Transactions)
            {
                if (string.IsNullOrEmpty(transaction.ItemCode))
                    throw new Exception("Item Code cannot be empty!");

                transaction.TransactionNumber = Entity.TransactionNumber;
                transaction.TransactionYear = Entity.TransactionYear;
                transaction.Type = Entity.Type;
                transaction.CompanyCode = Entity.BranchCode;
                transaction.TransactionDate = Entity.TransactionDate;

                //For Sale Order
                transaction.OrderDate = Entity.OrderDate;
                transaction.OrderNumber = Entity.OrderNumber;

                transaction.Status = Entity.Status;

                if (_isSerialNumberAllowed.Value == SERIAL_NUMBER.YES)
                {
                    if (transaction.SerialNumbers.Count != transaction.SerialNumbers.Distinct().Count())
                        throw new Exception($"Duplicate Serial Numbers Found in Item {transaction.ItemCode}!");

                    //To Detect if the Serial Number is Blank
                    //If Serial Number List is Empty then the Foreach will not run
                    if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES && transaction.SerialNumbers.Count == 0 && _itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && Entity.TransactionDate.Date > _serialNumberImplementationDate.Date)
                    {
                        bool shouldIgnoreSerialError =
                                                    (
                                                        transaction.CompanyCode != Constants.HEADOFFICE &&
                                                        transaction.Type == TransactionType.INV &&
                                                        transaction.StoreCode != Constants.SHOWROOM
                                                    )
                                                    ||
                                                    (
                                                        transaction.CompanyCode != Constants.HEADOFFICE &&
                                                        transaction.Type == TransactionType.SRN &&
                                                        transaction.StoreCode != Constants.SHOWROOM
                                                    )
                                                    ||
                                                    (
                                                        transaction.CompanyCode != Constants.HEADOFFICE &&
                                                        transaction.Type == TransactionType.BIL &&
                                                        transaction.StoreCode == Constants.SHOWROOM
                                                    )
                                                    ||
                                                    (
                                                        transaction.CompanyCode != Constants.HEADOFFICE &&
                                                        transaction.Type == TransactionType.PRN &&
                                                        transaction.StoreCode == Constants.SHOWROOM
                                                    );

                        if (!shouldIgnoreSerialError)
                        {
                            throw new Exception($"Serial Numbers are required for Item {transaction.ItemCode}!");
                        }
                    }

                    foreach (var serialNumber in transaction.SerialNumbers)
                    {
                        if (transaction.StoreCode != Constants.STOCK_IN_TRANSIT_STORE && transaction.Quantity > 0)
                        {
                            // Check duplicate across ALL transactions
                            if (serialItemMap.TryGetValue(serialNumber, out var existingItemCode))
                            {
                                throw new Exception(
                                    $"Serial Number {serialNumber} is already assigned to Item {existingItemCode}. " +
                                    $"It cannot be assigned again to Item {transaction.ItemCode}.");
                            }

                            serialItemMap[serialNumber] = transaction.ItemCode!;
                        }

                        ItemSerialNumberHistory itemSerialNumberHistory = new();

                        itemSerialNumberHistory.TransactionNumber = Entity.TransactionNumber;
                        itemSerialNumberHistory.TransactionDate = Entity.TransactionDate;
                        itemSerialNumberHistory.BranchCode = Entity.BranchCode;
                        itemSerialNumberHistory.TransactionYear = Entity.TransactionYear;
                        itemSerialNumberHistory.Type = Entity.Type;

                        itemSerialNumberHistory.ItemCode = transaction.ItemCode;
                        itemSerialNumberHistory.SerialNumber = serialNumber;
                        itemSerialNumberHistory.StoreCode = transaction.StoreCode;

                        itemSerialNumberHistory.Quantity = transaction.Quantity > 0 ? 1 : -1;

                        itemSerialNumberHistory.Status = Entity.Status;

                        transaction.ItemSerialNumberHistories.Add(itemSerialNumberHistory);
                    }
                }
            }

            #region FOR SALE RETURN CHECK
            if (Entity.Type == TransactionType.SRN && Entity.BranchCode != Constants.HEADOFFICE)
            {
                if (string.IsNullOrEmpty(Entity.ReferenceDescription?.Trim()))
                {
                    throw new Exception("Invoice # Cannot Empty!");
                }

                if (Entity.InvoiceId == null || Entity.InvoiceId == 0)
                {
                    throw new Exception("Invoice Id # Cannot Empty!");
                }

                var _saleReturnHeader = await _dbContext.Headers
                                                        .Include(x => x.Transactions)
                                                        .FirstOrDefaultAsync(x => x.Id == Entity.InvoiceId);

                if (Entity.Transactions.Sum(x => x.Quantity) > _saleReturnHeader.Transactions.Sum(x => x.Quantity))
                    throw new Exception("Quantity Cannot be Greater than Sale Quantity!");

                if (Entity.Transactions.Sum(x => x.CreditAmount) > _saleReturnHeader.Transactions.Sum(x => x.DebitAmount))
                    throw new Exception("Amount Cannot be Greater than Sale Amount!");

                var isSameDaySaleReturn = false;

                if (DateTime.UtcNow.Day == _saleReturnHeader.TransactionDate.Day)
                    isSameDaySaleReturn = true;

                foreach (var item in Entity.Transactions)
                {
                    var _existingItem = _existingEntity.Transactions.FirstOrDefault(x => x.Id == item.Id);

                    if (!isSameDaySaleReturn && _existingItem.StoreCode != item.StoreCode && item.StoreCode == Constants.SHOWROOM)
                    {
                        throw new Exception("Showroom Code (02) Not Allowed After 1 Day!");
                    }
                }
            }
            #endregion

            #region FOR PURCHASE RETURN CHECK
            if (Entity.Type == TransactionType.PRN && Entity.BranchCode == Constants.HEADOFFICE && !string.IsNullOrEmpty(Entity.ReferenceDescription?.Trim()))
            {
                if (string.IsNullOrEmpty(Entity.ReferenceDescription?.Trim()))
                {
                    throw new Exception("Purchase # Cannot Empty!");
                }

                if (Entity.ReferenceTransactionId == null || Entity.ReferenceTransactionId == 0)
                {
                    throw new Exception("Purchase Id # Cannot Empty!");
                }

                var _purchaseHeader = await _dbContext.Headers
                                                        .Include(x => x.Transactions)
                                                        .FirstOrDefaultAsync(x => x.Id == Entity.ReferenceTransactionId);

                if (Entity.Transactions.Sum(x => x.Quantity) > _purchaseHeader.Transactions.Sum(x => x.Quantity))
                    throw new Exception("Quantity Cannot be Greater than Purchase Quantity!");

                if (Entity.Transactions.Sum(x => x.DebitAmount) > _purchaseHeader.Transactions.Sum(x => x.CreditAmount))
                    throw new Exception("Amount Cannot be Greater than Purchase Amount!");
            }
            #endregion

            foreach (var detail in Entity.Details)
            {
                detail.TransactionNumber = Entity.TransactionNumber;
                detail.TransactionYear = Entity.TransactionYear;
                detail.Type = Entity.Type;
                detail.BranchCode = Entity.BranchCode;
                detail.TransactionDate = Entity.TransactionDate;

                //For Sale Order
                detail.OrderDate = Entity.OrderDate;
                detail.OrderNumber = Entity.OrderNumber;

                detail.Status = Entity.Status;

                if (_isSerialNumberAllowed.Value == SERIAL_NUMBER.YES && Entity.Type == TransactionType.GRN && Entity.BranchCode == Constants.HEADOFFICE)
                {
                    if (detail.SerialNumbers.Count != detail.SerialNumbers.Distinct().Count())
                        throw new Exception($"Duplicate Serial Numbers Found in Item {detail.ItemCode}!");

                    //To Detect if the Serial Number is Blank
                    //If Serial Number List is Empty then the Foreach will not run
                    if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES && detail.SerialNumbers.Count == 0 && _itemSerialStatus[detail.ItemCode ?? ""].IsSerialNumberRequired && Entity.TransactionDate.Date > _serialNumberImplementationDate.Date)
                    {
                        throw new Exception($"Serial Numbers are required for Item {detail.ItemCode}!");
                    }

                    foreach (var serialNumber in detail.SerialNumbers)
                    {
                        // Check duplicate across ALL transactions
                        if (serialItemMap.TryGetValue(serialNumber, out var existingItemCode))
                        {
                            throw new Exception(
                                $"Serial Number {serialNumber} is already assigned to Item {existingItemCode}. " +
                                $"It cannot be assigned again to Item {detail.ItemCode}.");
                        }

                        serialItemMap[serialNumber] = detail.ItemCode!;
                    }

                    //NOTE:
                    //Item Serial Numbers Stock Checking will be done on Frontend
                }
            }

            //////                                                       //////
            ///      Check if the detail collection has been changed        ///
            //////                                                       //////
            if (!_existingEntity.Details.SequenceEqual(Entity.Details, new Detail_Comparer()))
            {
                //////                                    //////
                ///      Get all new or updated Details        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.Details.Except(_existingEntity.Details, new Detail_Comparer());

                List<Detail> _alreadyAddedDetail = new();
                _alreadyAddedDetail.AddRange(_existingEntity.Details);

                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var detail in newOrUpdatedDetail)
                {
                    //////                                                         //////
                    ///      Checking Status of detail - Its new or updated one      ///
                    //////                                                        //////
                    ///

                    var _existingDetail = _alreadyAddedDetail.Where(x => x.Id == detail.Id).FirstOrDefault();

                    if (_existingDetail != null)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.TransactionDate = _ValueComparison.IsUpdatedValue(_existingDetail.TransactionDate, _existingDetail.TransactionDate, detail.TransactionDate, detail.TransactionDate, "TransactionDate", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingDetail.AccountCode, _existingDetail.AccountCode, detail.AccountCode, detail.AccountCode, "AccountCode", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.ReferenceCode = _ValueComparison.IsUpdatedValue(_existingDetail.ReferenceCode, _existingDetail.ReferenceCode, detail.ReferenceCode, detail.ReferenceCode, "ReferenceCode", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.Description = _ValueComparison.IsUpdatedValue(_existingDetail.Description, _existingDetail.Description, detail.Description, detail.Description, "Description", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.DebitAmount = _ValueComparison.IsUpdatedValue(_existingDetail.DebitAmount, _existingDetail.DebitAmount, detail.DebitAmount, detail.DebitAmount, "DebitAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.CreditAmount = _ValueComparison.IsUpdatedValue(_existingDetail.CreditAmount, _existingDetail.CreditAmount, detail.CreditAmount, detail.CreditAmount, "CreditAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.TaxAmount = _ValueComparison.IsUpdatedValue(_existingDetail.TaxAmount, _existingDetail.TaxAmount, detail.TaxAmount, detail.TaxAmount, "TaxAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.NetAmount = _ValueComparison.IsUpdatedValue(_existingDetail.NetAmount, _existingDetail.NetAmount, detail.NetAmount, detail.NetAmount, "NetAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.EmployeeCode = _ValueComparison.IsUpdatedValue(_existingDetail.EmployeeCode, _existingDetail.EmployeeCode, detail.EmployeeCode, detail.EmployeeCode, "EmployeeCode", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.EmployeeDay = _ValueComparison.IsUpdatedValue(_existingDetail.EmployeeDay, _existingDetail.EmployeeDay, detail.EmployeeDay, detail.EmployeeDay, "EmployeeDay", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.SalaryAmount = _ValueComparison.IsUpdatedValue(_existingDetail.SalaryAmount, _existingDetail.SalaryAmount, detail.SalaryAmount, detail.SalaryAmount, "SalaryAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.IncentiveAmount = _ValueComparison.IsUpdatedValue(_existingDetail.IncentiveAmount, _existingDetail.IncentiveAmount, detail.IncentiveAmount, detail.IncentiveAmount, "IncentiveAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.OverTime = _ValueComparison.IsUpdatedValue(_existingDetail.OverTime, _existingDetail.OverTime, detail.OverTime, detail.OverTime, "OverTime", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.GrossAmount = _ValueComparison.IsUpdatedValue(_existingDetail.GrossAmount, _existingDetail.GrossAmount, detail.GrossAmount, detail.GrossAmount, "GrossAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.EOBAmount = _ValueComparison.IsUpdatedValue(_existingDetail.EOBAmount, _existingDetail.EOBAmount, detail.EOBAmount, detail.EOBAmount, "EOBAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.InsuranceAmount = _ValueComparison.IsUpdatedValue(_existingDetail.InsuranceAmount, _existingDetail.InsuranceAmount, detail.InsuranceAmount, detail.InsuranceAmount, "InsuranceAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.OtherDeduction = _ValueComparison.IsUpdatedValue(_existingDetail.OtherDeduction, _existingDetail.OtherDeduction, detail.OtherDeduction, detail.OtherDeduction, "OtherDeduction", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.LoanDeduction = _ValueComparison.IsUpdatedValue(_existingDetail.LoanDeduction, _existingDetail.LoanDeduction, detail.LoanDeduction, detail.LoanDeduction, "LoanDeduction", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");
                        _existingDetail.AdvanceAmount = _ValueComparison.IsUpdatedValue(_existingDetail.AdvanceAmount, _existingDetail.AdvanceAmount, detail.AdvanceAmount, detail.AdvanceAmount, "AdvanceAmount", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.DiscountAmount = _ValueComparison.IsUpdatedValue(_existingDetail.DiscountAmount, _existingDetail.DiscountAmount, detail.DiscountAmount, detail.DiscountAmount, "DiscountAmount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.IncomeTax = _ValueComparison.IsUpdatedValue(_existingDetail.IncomeTax, _existingDetail.IncomeTax, detail.IncomeTax, detail.IncomeTax, "IncomeTax", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.OrderNumber = _ValueComparison.IsUpdatedValue(_existingDetail.OrderNumber, _existingDetail.OrderNumber, detail.OrderNumber, detail.OrderNumber, "OrderNumber", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.OrderDate = _ValueComparison.IsUpdatedValue(_existingDetail.OrderDate, _existingDetail.OrderDate, detail.OrderDate, detail.OrderDate, "OrderDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.SerialNumbers = _ValueComparison.IsUpdatedValue(_existingDetail.SerialNumbers, _existingDetail.SerialNumbers, detail.SerialNumbers, detail.SerialNumbers, "SerialNumbers", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Quantity = _ValueComparison.IsUpdatedValue(_existingDetail.Quantity, _existingDetail.Quantity, detail.Quantity, detail.Quantity, "Quantity", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.PurchaseRate = _ValueComparison.IsUpdatedValue(_existingDetail.PurchaseRate, _existingDetail.PurchaseRate, detail.PurchaseRate, detail.PurchaseRate, "PurchaseRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SalemanRate = _ValueComparison.IsUpdatedValue(_existingDetail.SalemanRate, _existingDetail.SalemanRate, detail.SalemanRate, detail.SalemanRate, "SalemanRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SaleRate = _ValueComparison.IsUpdatedValue(_existingDetail.SaleRate, _existingDetail.SaleRate, detail.SaleRate, detail.SaleRate, "SaleRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.FixRate = _ValueComparison.IsUpdatedValue(_existingDetail.FixRate, _existingDetail.FixRate, detail.FixRate, detail.FixRate, "FixRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.ActualRate = _ValueComparison.IsUpdatedValue(_existingDetail.ActualRate, _existingDetail.ActualRate, detail.ActualRate, detail.ActualRate, "ActualRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        //Discount Columns
                        _existingDetail.SalesmanCommission = _ValueComparison.IsUpdatedValue(_existingDetail.SalesmanCommission, _existingDetail.SalesmanCommission, detail.SalesmanCommission, detail.SalesmanCommission, "SalesmanCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.EarlyPaymentDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.EarlyPaymentDiscount, _existingDetail.EarlyPaymentDiscount, detail.EarlyPaymentDiscount, detail.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RebateDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.RebateDiscount, _existingDetail.RebateDiscount, detail.RebateDiscount, detail.RebateDiscount, "RebateDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SpecialDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.SpecialDiscount, _existingDetail.SpecialDiscount, detail.SpecialDiscount, detail.SpecialDiscount, "SpecialDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SlabDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.SlabDiscount, _existingDetail.SlabDiscount, detail.SlabDiscount, detail.SlabDiscount, "SlabDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SellInIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.SellInIncentive, _existingDetail.SellInIncentive, detail.SellInIncentive, detail.SellInIncentive, "SellInIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SellOutIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.SellOutIncentive, _existingDetail.SellOutIncentive, detail.SellOutIncentive, detail.SellOutIncentive, "SellOutIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.QuarterDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.QuarterDiscount, _existingDetail.QuarterDiscount, detail.QuarterDiscount, detail.QuarterDiscount, "QuarterDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.TourDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.TourDiscount, _existingDetail.TourDiscount, detail.TourDiscount, detail.TourDiscount, "TourDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other1 = _ValueComparison.IsUpdatedValue(_existingDetail.Other1, _existingDetail.Other1, detail.Other1, detail.Other1, "Other1", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other2 = _ValueComparison.IsUpdatedValue(_existingDetail.Other2, _existingDetail.Other2, detail.Other2, detail.Other2, "Other2", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other3 = _ValueComparison.IsUpdatedValue(_existingDetail.Other3, _existingDetail.Other3, detail.Other3, detail.Other3, "Other3", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other4 = _ValueComparison.IsUpdatedValue(_existingDetail.Other4, _existingDetail.Other4, detail.Other4, detail.Other4, "Other4", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other5 = _ValueComparison.IsUpdatedValue(_existingDetail.Other5, _existingDetail.Other5, detail.Other5, detail.Other5, "Other5", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.AnnualIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.AnnualIncentive, _existingDetail.AnnualIncentive, detail.AnnualIncentive, detail.AnnualIncentive, "AnnualIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(_existingDetail.HeadOfficeOverhead, _existingDetail.HeadOfficeOverhead, detail.HeadOfficeOverhead, detail.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.HalafRate = _ValueComparison.IsUpdatedValue(_existingDetail.HalafRate, _existingDetail.HalafRate, detail.HalafRate, detail.HalafRate, "HalafRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.LockRate = _ValueComparison.IsUpdatedValue(_existingDetail.LockRate, _existingDetail.LockRate, detail.LockRate, detail.LockRate, "LockRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RetailRate = _ValueComparison.IsUpdatedValue(_existingDetail.RetailRate, _existingDetail.RetailRate, detail.RetailRate, detail.RetailRate, "RetailRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.CashCommission = _ValueComparison.IsUpdatedValue(_existingDetail.CashCommission, _existingDetail.CashCommission, detail.CashCommission, detail.CashCommission, "CashCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.FixCommission = _ValueComparison.IsUpdatedValue(_existingDetail.FixCommission, _existingDetail.FixCommission, detail.FixCommission, detail.FixCommission, "FixCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.TaxRate = _ValueComparison.IsUpdatedValue(_existingDetail.TaxRate, _existingDetail.TaxRate, detail.TaxRate, detail.TaxRate, "TaxRate", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.StoreCode = _ValueComparison.IsUpdatedValue(_existingDetail.StoreCode, _existingDetail.StoreCode, detail.StoreCode, detail.StoreCode, "StoreCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.EmployeeCode, "DETAIL");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.Details.Update(_existingDetail);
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
                        detail.Item = null;

                        if (!string.IsNullOrEmpty(detail.EmployeeCode?.Trim()))
                        {
                            headerChangeLog.Details.Add(new ChangeLogDetail
                            {
                                Info = $"A New Employee - {detail.EmployeeCode} is Added.",
                                Type = Common.ChangeLogType.ADD,
                                EntryType = "DETAIL"
                            });
                        }

                        if (!string.IsNullOrEmpty(detail.ItemCode?.Trim()))
                        {
                            headerChangeLog.Details.Add(new ChangeLogDetail
                            {
                                Info = $"A New Item - {detail.ItemCode} is Added.",
                                Type = Common.ChangeLogType.ADD,
                                EntryType = "DETAIL"
                            });
                        }

                        _existingEntity.Details.Add(detail);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var detail in _existingEntity.Details.Except(Entity.Details, new Detail_Comparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.Details.Where(x => x.Id == detail.Id).FirstOrDefault();

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    if (!string.IsNullOrEmpty(detail.EmployeeCode?.Trim()))
                    {
                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"Employee - {detail.EmployeeCode} is Removed.",
                            Type = Common.ChangeLogType.DELETE,
                            EntryType = "DETAIL"
                        });
                    }

                    if (!string.IsNullOrEmpty(detail.ItemCode?.Trim()))
                    {
                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"Item - {detail.ItemCode} is Removed.",
                            Type = Common.ChangeLogType.DELETE,
                            EntryType = "DETAIL"
                        });
                    }


                    _dbContext.Details.Update(_detail);
                }
            }

            //////                                                       //////
            ///      Check if the ledger collection has been changed        ///
            //////                                                       //////
            if (!_existingEntity.Ledgers.SequenceEqual(Entity.Ledgers, new Ledger_Comparer()))
            {
                //////                                    //////
                ///      Get all new or updated ledgers        ///
                //////                                    //////
                var newOrUpdatedLedger = Entity.Ledgers.Except(_existingEntity.Ledgers, new Ledger_Comparer());

                List<Ledger> _alreadyAddedLedger = new();
                _alreadyAddedLedger.AddRange(_existingEntity.Ledgers);

                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var ledger in newOrUpdatedLedger)
                {
                    //////                                                      //////
                    ///      Checking Status of ledger - Its new or updated one      ///
                    //////                                                      //////

                    var _existing = _alreadyAddedLedger.Where(x => x.Id == ledger.Id).FirstOrDefault();

                    if (_existing != null)
                    {

                        //ChangeLog Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existing.TransactionDate = _ValueComparison.IsUpdatedValue(_existing.TransactionDate, _existing.TransactionDate, ledger.TransactionDate, ledger.TransactionDate, "TransactionDate", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.AccountCode = _ValueComparison.IsUpdatedValue(_existing.AccountCode, _existing.AccountCode, ledger.AccountCode, ledger.AccountCode, "AccountCode", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.ReferenceCode = _ValueComparison.IsUpdatedValue(_existing.ReferenceCode, _existing.ReferenceCode, ledger.ReferenceCode, ledger.ReferenceCode, "ReferenceCode", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.Description = _ValueComparison.IsUpdatedValue(_existing.Description, _existing.Description, ledger.Description, ledger.Description, "Description", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.DebitAmount = _ValueComparison.IsUpdatedValue(_existing.DebitAmount, _existing.DebitAmount, ledger.DebitAmount, ledger.DebitAmount, "DebitAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.CreditAmount = _ValueComparison.IsUpdatedValue(_existing.CreditAmount, _existing.CreditAmount, ledger.CreditAmount, ledger.CreditAmount, "CreditAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.ReceiptNumber = _ValueComparison.IsUpdatedValue(_existing.ReceiptNumber, _existing.ReceiptNumber, ledger.ReceiptNumber, ledger.ReceiptNumber, "ReceiptNumber", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.TransactionStatus = _ValueComparison.IsUpdatedValue(_existing.TransactionStatus, _existing.TransactionStatus, ledger.TransactionStatus, ledger.TransactionStatus, "TransactionStatus", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.TaxPercentage = _ValueComparison.IsUpdatedValue(_existing.TaxPercentage, _existing.TaxPercentage, ledger.TaxPercentage, ledger.TaxPercentage, "TaxPercentage", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.GrossAmount = _ValueComparison.IsUpdatedValue(_existing.GrossAmount, _existing.GrossAmount, ledger.GrossAmount, ledger.GrossAmount, "GrossAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.TaxAmount = _ValueComparison.IsUpdatedValue(_existing.TaxAmount, _existing.TaxAmount, ledger.TaxAmount, ledger.TaxAmount, "TaxAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.NetAmount = _ValueComparison.IsUpdatedValue(_existing.NetAmount, _existing.NetAmount, ledger.NetAmount, ledger.NetAmount, "NetAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.ChequeNumber = _ValueComparison.IsUpdatedValue(_existing.ChequeNumber, _existing.ChequeNumber, ledger.ChequeNumber, ledger.ChequeNumber, "ChequeNumber", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.ChequeDate = _ValueComparison.IsUpdatedValue(_existing.ChequeDate, _existing.ChequeDate, ledger.ChequeDate, ledger.ChequeDate, "ChequeDate", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.AccountTitle = _ValueComparison.IsUpdatedValue(_existing.AccountTitle, _existing.AccountTitle, ledger.AccountTitle, ledger.AccountTitle, "AccountTitle", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.BankAccount = _ValueComparison.IsUpdatedValue(_existing.BankAccount, _existing.BankAccount, ledger.BankAccount, ledger.BankAccount, "BankAccount", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.EmployeeCode = _ValueComparison.IsUpdatedValue(_existing.EmployeeCode, _existing.EmployeeCode, ledger.EmployeeCode, ledger.EmployeeCode, "EmployeeCode", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.BranchCode1 = _ValueComparison.IsUpdatedValue(_existing.BranchCode1, _existing.BranchCode1, ledger.BranchCode1, ledger.BranchCode1, "BranchCode1", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.SalaryAmount = _ValueComparison.IsUpdatedValue(_existing.SalaryAmount, _existing.SalaryAmount, ledger.SalaryAmount, ledger.SalaryAmount, "SalaryAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.InstallmentCode = _ValueComparison.IsUpdatedValue(_existing.InstallmentCode, _existing.InstallmentCode, ledger.InstallmentCode, ledger.InstallmentCode, "InstallmentCode", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.InstallmentAmount = _ValueComparison.IsUpdatedValue(_existing.InstallmentAmount, _existing.InstallmentAmount, ledger.InstallmentAmount, ledger.InstallmentAmount, "InstallmentAmount", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.IncentiveCategory = _ValueComparison.IsUpdatedValue(_existing.IncentiveCategory, _existing.IncentiveCategory, ledger.IncentiveCategory, ledger.IncentiveCategory, "IncentiveCategory", ref ChangeLog, _existing.AccountCode, "LEDGER");
                        _existing.IncentiveType = _ValueComparison.IsUpdatedValue(_existing.IncentiveType, _existing.IncentiveType, ledger.IncentiveType, ledger.IncentiveType, "IncentiveType", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.Status = _ValueComparison.IsUpdatedValue(_existing.Status, _existing.Status, ledger.Status, ledger.Status, "Status", ref ChangeLog, _existing.AccountCode, "LEDGER");

                        _existing.ModificationDate = DateTime.UtcNow;
                        _existing.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existing.ChangeLogs == null)
                            _existing.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existing.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.Ledgers.Update(_existing);
                    }
                    else
                    {
                        ledger.CreationDate = DateTime.UtcNow;
                        ledger.CreatedBy = _existingEntity.ModifiedBy;

                        ledger.ModificationDate = DateTime.UtcNow;
                        ledger.ModifiedBy = _existingEntity.ModifiedBy;
                        ledger.Status = Entity.Status;

                        //New Id will automatically assign to it.
                        ledger.Id = 0;


                        _existingEntity.Ledgers.Add(ledger);

                        if (Constants.FINANCIAL_TRANSACTION_TYPES.Contains(ledger.Type))
                        {
                            headerChangeLog.Details.Add(new ChangeLogDetail
                            {
                                Info = $"Added New Account Code - {ledger.AccountCode} <{ledger.Description}> . Having Debit Amount {ledger.DebitAmount}, Credit Amount {ledger.CreditAmount}",
                                Type = Common.ChangeLogType.ADD,
                                EntryType = "LEDGER"
                            });
                        }

                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var ledger in _existingEntity.Ledgers.Except(Entity.Ledgers, new Ledger_Comparer()).ToList())
                {
                    //Update Row Status
                    var _existing = _existingEntity.Ledgers.Where(x => x.Id == ledger.Id).FirstOrDefault();

                    _existing.Status = (int)Status.Deleted;
                    _existing.ModificationDate = DateTime.UtcNow;
                    _existing.ModifiedBy = _existingEntity.ModifiedBy;


                    _dbContext.Ledgers.Update(_existing);

                    if (Constants.FINANCIAL_TRANSACTION_TYPES.Contains(_existing.Type))
                    {
                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"Deleted Entry of Account Code - {_existing.AccountCode} <{_existing.Description}> . Having Debit Amount {_existing.DebitAmount}, Credit Amount {_existing.CreditAmount}",
                            Type = Common.ChangeLogType.DELETE,
                            EntryType = "LEDGER"
                        });
                    }
                }
            }

            //////                                                             //////
            ///      Check if the transaction collection has been changed        ///
            //////                                                            //////
            if (!_existingEntity.Transactions.SequenceEqual(Entity.Transactions, new Transaction_Comparer()))
            {
                //////                                           //////
                ///      Get all new or updated transactions        ///
                //////                                           //////
                var newOrUpdatedTransactions = Entity.Transactions.Except(_existingEntity.Transactions, new Transaction_Comparer());

                List<Transaction> _alreadyAddedTransactions = new();
                _alreadyAddedTransactions.AddRange(_existingEntity.Transactions);

                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var transaction in newOrUpdatedTransactions)
                {
                    //////                                                      //////
                    ///      Checking Status of Item - Its new or updated one      ///
                    //////                                                      //////
                    var _existingTransaction = _alreadyAddedTransactions.Where(x => x.Id == transaction.Id).FirstOrDefault();

                    if (_existingTransaction != null)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingTransaction.TransactionDate = _ValueComparison.IsUpdatedValue(_existingTransaction.TransactionDate, _existingTransaction.TransactionDate, transaction.TransactionDate, transaction.TransactionDate, "TransactionDate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.AccountCode = _ValueComparison.IsUpdatedValue(_existingTransaction.AccountCode, _existingTransaction.AccountCode, transaction.AccountCode, transaction.AccountCode, "AccountCode", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.ReferenceCode = _ValueComparison.IsUpdatedValue(_existingTransaction.ReferenceCode, _existingTransaction.ReferenceCode, transaction.ReferenceCode, transaction.ReferenceCode, "ReferenceCode", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Description = _ValueComparison.IsUpdatedValue(_existingTransaction.Description, _existingTransaction.Description, transaction.Description, transaction.Description, "Description", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.DebitAmount = _ValueComparison.IsUpdatedValue(_existingTransaction.DebitAmount, _existingTransaction.DebitAmount, transaction.DebitAmount, transaction.DebitAmount, "DebitAmount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.CreditAmount = _ValueComparison.IsUpdatedValue(_existingTransaction.CreditAmount, _existingTransaction.CreditAmount, transaction.CreditAmount, transaction.CreditAmount, "CreditAmount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.DigitalInvoiceNumber = _ValueComparison.IsUpdatedValue(_existingTransaction.DigitalInvoiceNumber, _existingTransaction.DigitalInvoiceNumber, transaction.DigitalInvoiceNumber, transaction.DigitalInvoiceNumber, "DigitalInvoiceNumber", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.TaxAmount = _ValueComparison.IsUpdatedValue(_existingTransaction.TaxAmount, _existingTransaction.TaxAmount, transaction.TaxAmount, transaction.TaxAmount, "TaxAmount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.TaxAmountPerUnit = _ValueComparison.IsUpdatedValue(_existingTransaction.TaxAmountPerUnit, _existingTransaction.TaxAmountPerUnit, transaction.TaxAmountPerUnit, transaction.TaxAmountPerUnit, "TaxAmountPerUnit", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.FurtherTax = _ValueComparison.IsUpdatedValue(_existingTransaction.FurtherTax, _existingTransaction.FurtherTax, transaction.FurtherTax, transaction.FurtherTax, "FurtherTax", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.FurtherTaxPerUnit = _ValueComparison.IsUpdatedValue(_existingTransaction.FurtherTaxPerUnit, _existingTransaction.FurtherTaxPerUnit, transaction.FurtherTaxPerUnit, transaction.FurtherTaxPerUnit, "FurtherTaxPerUnit", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.IncomeTax = _ValueComparison.IsUpdatedValue(_existingTransaction.IncomeTax, _existingTransaction.IncomeTax, transaction.IncomeTax, transaction.IncomeTax, "IncomeTax", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.IncomeTaxPerUnit = _ValueComparison.IsUpdatedValue(_existingTransaction.IncomeTaxPerUnit, _existingTransaction.IncomeTaxPerUnit, transaction.IncomeTaxPerUnit, transaction.IncomeTaxPerUnit, "IncomeTaxPerUnit", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.DiscountAmount = _ValueComparison.IsUpdatedValue(_existingTransaction.DiscountAmount, _existingTransaction.DiscountAmount, transaction.DiscountAmount, transaction.DiscountAmount, "DiscountAmount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.DiscountAmountPerUnit = _ValueComparison.IsUpdatedValue(_existingTransaction.DiscountAmountPerUnit, _existingTransaction.DiscountAmountPerUnit, transaction.DiscountAmountPerUnit, transaction.DiscountAmountPerUnit, "DiscountAmountPerUnit", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.OrderNumber = _ValueComparison.IsUpdatedValue(_existingTransaction.OrderNumber, _existingTransaction.OrderNumber, transaction.OrderNumber, transaction.OrderNumber, "OrderNumber", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.OrderDate = _ValueComparison.IsUpdatedValue(_existingTransaction.OrderDate, _existingTransaction.OrderDate, transaction.OrderDate, transaction.OrderDate, "OrderDate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.ItemCode = _ValueComparison.IsUpdatedValue(_existingTransaction.ItemCode, _existingTransaction.ItemCode, transaction.ItemCode, transaction.ItemCode, "ItemCode", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.ItemSerial = _ValueComparison.IsUpdatedValue(_existingTransaction.ItemSerial, _existingTransaction.ItemSerial, transaction.ItemSerial, transaction.ItemSerial, "ItemSerial", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SerialNumbers = _ValueComparison.IsUpdatedValue(_existingTransaction.SerialNumbers, _existingTransaction.SerialNumbers, transaction.SerialNumbers, transaction.SerialNumbers, "SerialNumbers", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Quantity = _ValueComparison.IsUpdatedValue(_existingTransaction.Quantity, _existingTransaction.Quantity, transaction.Quantity, transaction.Quantity, "Quantity", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.EmployeeCode = _ValueComparison.IsUpdatedValue(_existingTransaction.EmployeeCode, _existingTransaction.EmployeeCode, transaction.EmployeeCode, transaction.EmployeeCode, "EmployeeCode", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.PurchaseRate = _ValueComparison.IsUpdatedValue(_existingTransaction.PurchaseRate, _existingTransaction.PurchaseRate, transaction.PurchaseRate, transaction.PurchaseRate, "PurchaseRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SaleRate = _ValueComparison.IsUpdatedValue(_existingTransaction.SaleRate, _existingTransaction.SaleRate, transaction.SaleRate, transaction.SaleRate, "SaleRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SalemanRate = _ValueComparison.IsUpdatedValue(_existingTransaction.SalemanRate, _existingTransaction.SalemanRate, transaction.SalemanRate, transaction.SalemanRate, "SalemanRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.FixRate = _ValueComparison.IsUpdatedValue(_existingTransaction.FixRate, _existingTransaction.FixRate, transaction.FixRate, transaction.FixRate, "FixRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.ActualRate = _ValueComparison.IsUpdatedValue(_existingTransaction.ActualRate, _existingTransaction.ActualRate, transaction.ActualRate, transaction.ActualRate, "ActualRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.AverageRate = _ValueComparison.IsUpdatedValue(_existingTransaction.AverageRate, _existingTransaction.AverageRate, transaction.AverageRate, transaction.AverageRate, "AverageRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.HalafRate = _ValueComparison.IsUpdatedValue(_existingTransaction.HalafRate, _existingTransaction.HalafRate, transaction.HalafRate, transaction.HalafRate, "HalafRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.LockRate = _ValueComparison.IsUpdatedValue(_existingTransaction.LockRate, _existingTransaction.LockRate, transaction.LockRate, transaction.LockRate, "LockRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.RetailRate = _ValueComparison.IsUpdatedValue(_existingTransaction.RetailRate, _existingTransaction.RetailRate, transaction.RetailRate, transaction.RetailRate, "RetailRate", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.SalesmanCommission = _ValueComparison.IsUpdatedValue(_existingTransaction.SalesmanCommission, _existingTransaction.SalesmanCommission, transaction.SalesmanCommission, transaction.SalesmanCommission, "SalesmanCommission", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        //Discount Columns
                        _existingTransaction.EarlyPaymentDiscount = _ValueComparison.IsUpdatedValue(_existingTransaction.EarlyPaymentDiscount, _existingTransaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.RebateDiscount = _ValueComparison.IsUpdatedValue(_existingTransaction.RebateDiscount, _existingTransaction.RebateDiscount, transaction.RebateDiscount, transaction.RebateDiscount, "RebateDiscount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SpecialDiscount = _ValueComparison.IsUpdatedValue(_existingTransaction.SpecialDiscount, _existingTransaction.SpecialDiscount, transaction.SpecialDiscount, transaction.SpecialDiscount, "SpecialDiscount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SlabDiscount = _ValueComparison.IsUpdatedValue(_existingTransaction.SlabDiscount, _existingTransaction.SlabDiscount, transaction.SlabDiscount, transaction.SlabDiscount, "SlabDiscount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SellInIncentive = _ValueComparison.IsUpdatedValue(_existingTransaction.SellInIncentive, _existingTransaction.SellInIncentive, transaction.SellInIncentive, transaction.SellInIncentive, "SellInIncentive", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.SellOutIncentive = _ValueComparison.IsUpdatedValue(_existingTransaction.SellOutIncentive, _existingTransaction.SellOutIncentive, transaction.SellOutIncentive, transaction.SellOutIncentive, "SellOutIncentive", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.QuarterDiscount = _ValueComparison.IsUpdatedValue(_existingTransaction.QuarterDiscount, _existingTransaction.QuarterDiscount, transaction.QuarterDiscount, transaction.QuarterDiscount, "QuarterDiscount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.TourDiscount = _ValueComparison.IsUpdatedValue(_existingTransaction.TourDiscount, _existingTransaction.TourDiscount, transaction.TourDiscount, transaction.TourDiscount, "TourDiscount", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Other1 = _ValueComparison.IsUpdatedValue(_existingTransaction.Other1, _existingTransaction.Other1, transaction.Other1, transaction.Other1, "Other1", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Other2 = _ValueComparison.IsUpdatedValue(_existingTransaction.Other2, _existingTransaction.Other2, transaction.Other2, transaction.Other2, "Other2", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Other3 = _ValueComparison.IsUpdatedValue(_existingTransaction.Other3, _existingTransaction.Other3, transaction.Other3, transaction.Other3, "Other3", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Other4 = _ValueComparison.IsUpdatedValue(_existingTransaction.Other4, _existingTransaction.Other4, transaction.Other4, transaction.Other4, "Other4", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.Other5 = _ValueComparison.IsUpdatedValue(_existingTransaction.Other5, _existingTransaction.Other5, transaction.Other5, transaction.Other5, "Other5", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.AnnualIncentive = _ValueComparison.IsUpdatedValue(_existingTransaction.AnnualIncentive, _existingTransaction.AnnualIncentive, transaction.AnnualIncentive, transaction.AnnualIncentive, "AnnualIncentive", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(_existingTransaction.HeadOfficeOverhead, _existingTransaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.CashCommission = _ValueComparison.IsUpdatedValue(_existingTransaction.CashCommission, _existingTransaction.CashCommission, transaction.CashCommission, transaction.CashCommission, "CashCommission", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");
                        _existingTransaction.FixCommission = _ValueComparison.IsUpdatedValue(_existingTransaction.FixCommission, _existingTransaction.FixCommission, transaction.FixCommission, transaction.FixCommission, "FixCommission", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.StoreCode = _ValueComparison.IsUpdatedValue(_existingTransaction.StoreCode, _existingTransaction.StoreCode, transaction.StoreCode, transaction.StoreCode, "StoreCode", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.TransactionStatus = _ValueComparison.IsUpdatedValue(_existingTransaction.TransactionStatus, _existingTransaction.TransactionStatus, transaction.TransactionStatus, transaction.TransactionStatus, "TransactionStatus", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.Status = _ValueComparison.IsUpdatedValue(_existingTransaction.Status, _existingTransaction.Status, transaction.Status, transaction.Status, "Status", ref ChangeLog, _existingTransaction.ItemCode, "TRANSACTION");

                        _existingTransaction.ModificationDate = DateTime.UtcNow;
                        _existingTransaction.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingTransaction.ChangeLogs == null)
                            _existingTransaction.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingTransaction.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        #region SERIAL NUMBER UPDATE
                        //////                                                             //////
                        ///      Check if the detail collection has been changed          ///
                        //////                                                            //////
                        if (!_existingTransaction.ItemSerialNumberHistories.SequenceEqual(transaction.ItemSerialNumberHistories, new ItemSerialNumber_Comparer()))
                        {
                            //////                                    //////
                            ///      Get all new or updated items        ///
                            //////                                    //////
                            var newOrUpdatedItemSerialNumbers = transaction.ItemSerialNumberHistories.Except(_existingTransaction.ItemSerialNumberHistories, new ItemSerialNumber_Comparer());

                            List<ItemSerialNumberHistory> _alreadyAddedItemSerialNumbers = new();
                            _alreadyAddedItemSerialNumbers.AddRange(_existingTransaction.ItemSerialNumberHistories);

                            //////                                                                        //////
                            ///      Add or Update entities that were add or update from in collection       ///
                            //////                                                                        //////
                            foreach (var itemSerialNumber in newOrUpdatedItemSerialNumbers)
                            {
                                //////                                                      //////
                                ///      Checking Status of Item - Its new or updated one      ///
                                //////                                                      //////
                                var _existingItemSerialNumber = _alreadyAddedItemSerialNumbers.Where(x => x.SerialNumber == itemSerialNumber.SerialNumber).FirstOrDefault();

                                if (_existingItemSerialNumber != null)
                                {
                                    ChangeLog ChangeLog_SerialNumber = new ChangeLog();

                                    _existingItemSerialNumber.Status = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.Status, _existingItemSerialNumber.Status, itemSerialNumber.Status, itemSerialNumber.Status, "Status", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");

                                    _existingItemSerialNumber.TransactionNumber = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.TransactionNumber, _existingItemSerialNumber.TransactionNumber, itemSerialNumber.TransactionNumber, itemSerialNumber.TransactionNumber, "TransactionNumber", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");
                                    _existingItemSerialNumber.TransactionDate = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.TransactionDate, _existingItemSerialNumber.TransactionDate, itemSerialNumber.TransactionDate, itemSerialNumber.TransactionDate, "TransactionDate", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");
                                    _existingItemSerialNumber.BranchCode = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.BranchCode, _existingItemSerialNumber.BranchCode, itemSerialNumber.BranchCode, itemSerialNumber.BranchCode, "BranchCode", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");
                                    _existingItemSerialNumber.TransactionYear = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.TransactionYear, _existingItemSerialNumber.TransactionYear, itemSerialNumber.TransactionYear, itemSerialNumber.TransactionYear, "TransactionYear", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");
                                    _existingItemSerialNumber.Type = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.Type, _existingItemSerialNumber.Type, itemSerialNumber.Type, itemSerialNumber.Type, "Type", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");
                                    _existingItemSerialNumber.ItemCode = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.ItemCode, _existingItemSerialNumber.ItemCode, itemSerialNumber.ItemCode, itemSerialNumber.ItemCode, "ItemCode", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");
                                    _existingItemSerialNumber.StoreCode = _ValueComparison.IsUpdatedValue(_existingItemSerialNumber.StoreCode, _existingItemSerialNumber.StoreCode, itemSerialNumber.StoreCode, itemSerialNumber.StoreCode, "StoreCode", ref ChangeLog_SerialNumber, _existingItemSerialNumber?.ItemCode, "DETAIL");

                                    _existingItemSerialNumber.ModificationDate = DateTime.UtcNow;
                                    _existingItemSerialNumber.ModifiedBy = _existingEntity.ModifiedBy;

                                    if (_existingItemSerialNumber.ChangeLogs == null)
                                        _existingItemSerialNumber.ChangeLogs = new List<ChangeLog>();
                                    _existingItemSerialNumber.ChangeLogs.Add(ChangeLog_SerialNumber);

                                    _dbContext.ItemSerialNumberHistories.Update(_existingItemSerialNumber);
                                }
                                else
                                {
                                    itemSerialNumber.CreationDate = DateTime.UtcNow;
                                    itemSerialNumber.CreatedBy = _existingEntity.ModifiedBy;

                                    itemSerialNumber.ModificationDate = DateTime.UtcNow;
                                    itemSerialNumber.ModifiedBy = _existingEntity.ModifiedBy;
                                    itemSerialNumber.Status = Entity.Status;

                                    //New Id will automatically assign to it.
                                    itemSerialNumber.Id = 0;
                                    itemSerialNumber.Item = null;
                                    itemSerialNumber.Store = null;

                                    if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES && Entity.TransactionDate.Date > _serialNumberImplementationDate.Date)
                                    {
                                        if (transaction.SerialNumbers.Count != transaction.SerialNumbers.Distinct().Count())
                                            throw new Exception($"Duplicate Serial Numbers Found in Item {transaction.ItemCode}!");

                                        //Head Office Level Checks
                                        if (Entity.Type == TransactionType.BIL && Entity.BranchCode == Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (await IsSerialNumberItemInStock(BranchCode: Constants.ALLDATA, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: Constants.ALLDATA, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} already exists. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.PRN && Entity.BranchCode == Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: transaction.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {transaction.StoreCode}. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.ISS && Entity.BranchCode == Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: transaction.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {transaction.StoreCode}. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.REC && Entity.BranchCode == Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");
                                        }
                                        if (Entity.Type == TransactionType.MOV && Entity.BranchCode == Constants.HEADOFFICE && transaction.StoreCode != Constants.STOCK_IN_TRANSIT_STORE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            //In Case of Issue we Need to check that if there is stock or not
                                            if (transaction.Quantity < 0 && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: transaction.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {transaction.StoreCode}. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.INV && Entity.BranchCode == Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: transaction.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {transaction.StoreCode}. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.SRN && Entity.BranchCode == Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is already available in Head Office. Please Verify Serial Number!");
                                        }

                                        //Branch Level Checks
                                        if (Entity.Type == TransactionType.BIL && Entity.BranchCode != Constants.HEADOFFICE)
                                        {
                                            if (transaction.StoreCode == Constants.SHOWROOM && _itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (transaction.StoreCode == Constants.SHOWROOM && await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: Constants.ALLDATA, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} already exists in Showroom. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.PRN && Entity.BranchCode != Constants.HEADOFFICE)
                                        {
                                            if (transaction.StoreCode == Constants.SHOWROOM && _itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (transaction.StoreCode == Constants.SHOWROOM && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.INV && Entity.BranchCode != Constants.HEADOFFICE)
                                        {
                                            if (transaction.StoreCode == Constants.SHOWROOM && _itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (transaction.StoreCode == Constants.SHOWROOM && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.SRN && Entity.BranchCode != Constants.HEADOFFICE)
                                        {
                                            if (transaction.StoreCode == Constants.SHOWROOM && _itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (transaction.StoreCode == Constants.SHOWROOM && await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is already available in Showroom. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.ISS && Entity.BranchCode != Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");

                                            if (Entity.TrnId != TransactionType.SRN && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode, FinancialYear: Entity.TransactionYear))
                                                throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in Showroom. Please Verify Serial Number!");
                                        }
                                        if (Entity.Type == TransactionType.REC && Entity.BranchCode != Constants.HEADOFFICE)
                                        {
                                            if (_itemSerialStatus[transaction.ItemCode ?? ""].IsSerialNumberRequired && transaction.SerialNumbers.Count != Math.Abs(transaction.Quantity))
                                                throw new Exception($"Please Scan All Serial Numbers of Item {transaction.ItemCode}!");
                                        }
                                    }

                                    //if (_isSerialNumberRestricted.Value == SERIAL_NUMBER.YES)
                                    //{
                                    //    //Head Office Level Checks
                                    //    if (Entity.Type == TransactionType.BIL && Entity.BranchCode == Constants.HEADOFFICE)
                                    //    {
                                    //        if (await IsSerialNumberItemInStock(BranchCode: Constants.ALLDATA, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: Constants.ALLDATA))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} already exists. Please Verify Serial Number!");
                                    //    }
                                    //    if (Entity.Type == TransactionType.PRN && Entity.BranchCode == Constants.HEADOFFICE)
                                    //    {
                                    //        if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Entity.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {Entity.StoreCode}. Please Verify Serial Number!");
                                    //    }
                                    //    if (Entity.Type == TransactionType.ISS && Entity.BranchCode == Constants.HEADOFFICE)
                                    //    {
                                    //        if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Entity.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {Entity.StoreCode}. Please Verify Serial Number!");
                                    //    }
                                    //    if (Entity.Type == TransactionType.REC && Entity.BranchCode == Constants.HEADOFFICE)
                                    //    {
                                    //        //Here We Don't Need To Check Anything Because Entry will be Automated
                                    //    }
                                    //    if (Entity.Type == TransactionType.MOV && Entity.BranchCode == Constants.HEADOFFICE)
                                    //    {
                                    //        //In Case of Issue we Need to check that if there is stock or not
                                    //        if (transaction.Quantity < 0 && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: transaction.StoreCode, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in GD {Entity.StoreCode}. Please Verify Serial Number!");
                                    //    }

                                    //    //Branch Level Checks
                                    //    if (Entity.Type == TransactionType.INV && Entity.BranchCode != Constants.HEADOFFICE)
                                    //    {
                                    //        if (transaction.StoreCode == Constants.SHOWROOM && !await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in stock in Showroom. Please Verify Serial Number!");
                                    //    }
                                    //    if (Entity.Type == TransactionType.SRN && Entity.BranchCode != Constants.HEADOFFICE)
                                    //    {
                                    //        if (await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is already available in Showroom. Please Verify Serial Number!");
                                    //    }
                                    //    if (Entity.Type == TransactionType.ISS && Entity.BranchCode != Constants.HEADOFFICE)
                                    //    {
                                    //        if (!await IsSerialNumberItemInStock(BranchCode: Entity.BranchCode, StoreCode: Constants.ALLDATA, itemSerialNumber.SerialNumber, ItemCode: transaction.ItemCode))
                                    //            throw new Exception($"Serial Number {itemSerialNumber.SerialNumber} of item {transaction.ItemCode} is not available in Showroom. Please Verify Serial Number!");
                                    //    }
                                    //    if (Entity.Type == TransactionType.REC && Entity.BranchCode != Constants.HEADOFFICE)
                                    //    {
                                    //        //Here We Don't Need To Check Anything Because Entry will be Automated
                                    //    }
                                    //}

                                    _existingTransaction.ItemSerialNumberHistories.Add(itemSerialNumber);

                                    headerChangeLog.Details.Add(new ChangeLogDetail
                                    {
                                        Info = $"A New Serial Number {itemSerialNumber.SerialNumber} has Added of Item {_existingTransaction.ItemCode}.",
                                        Type = Common.ChangeLogType.ADD,
                                        EntryType = "DETAIL"
                                    });

                                }
                            }

                            //////                                                           //////
                            ///      Remove entities that were removed from the collection      ///
                            //////                                                           //////
                            foreach (var ItemSerialNumber in _existingTransaction.ItemSerialNumberHistories.Except(transaction.ItemSerialNumberHistories, new ItemSerialNumber_Comparer()).ToList())
                            {
                                //Update Row Status
                                var _itemSerialNumber = _existingTransaction.ItemSerialNumberHistories.Where(x => x.SerialNumber == ItemSerialNumber.SerialNumber).FirstOrDefault();

                                _itemSerialNumber.Status = (int)Status.Deleted;
                                _itemSerialNumber.ModificationDate = DateTime.UtcNow;
                                _itemSerialNumber.ModifiedBy = _existingEntity.ModifiedBy;

                                _dbContext.ItemSerialNumberHistories.Update(_itemSerialNumber);

                                headerChangeLog.Details.Add(new ChangeLogDetail
                                {
                                    Info = $"Serial Number {_itemSerialNumber.SerialNumber} is Removed of Item {_itemSerialNumber.ItemCode}",
                                    Type = Common.ChangeLogType.DELETE,
                                    EntryType = "TRANSACTION"
                                });
                            }
                        }
                        #endregion

                        _dbContext.Transactions.Update(_existingTransaction);
                    }
                    else
                    {
                        transaction.CreationDate = DateTime.UtcNow;
                        transaction.CreatedBy = _existingEntity.ModifiedBy;

                        transaction.ModificationDate = DateTime.UtcNow;
                        transaction.ModifiedBy = _existingEntity.ModifiedBy;
                        transaction.Status = Entity.Status;

                        //New Id will automatically assign to it.
                        transaction.Id = 0;
                        transaction.Item = null;

                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"A New Product - {transaction.ItemCode} is Added.",
                            Type = Common.ChangeLogType.ADD,
                            EntryType = "TRANSACTION"
                        });

                        _existingEntity.Transactions.Add(transaction);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var product in _existingEntity.Transactions.Except(Entity.Transactions, new Transaction_Comparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.Transactions.Where(x => x.Id == product.Id).FirstOrDefault();

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    foreach (var serialNumber in _detail.ItemSerialNumberHistories)
                    {
                        serialNumber.Status = (int)Status.Deleted;
                        serialNumber.ModificationDate = DateTime.UtcNow;
                        serialNumber.ModifiedBy = _existingEntity.ModifiedBy;

                        _dbContext.ItemSerialNumberHistories.Update(serialNumber);
                    }

                    _dbContext.Transactions.Update(_detail);

                    // Prepare serial number text
                    string serialInfo = (_detail.SerialNumbers != null && _detail.SerialNumbers.Count > 0)
                        ? $"Having Serial Numbers: {string.Join(", ", _detail.SerialNumbers)}"
                        : "";

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Product - {_detail.ItemCode} is Removed. {serialInfo}",
                        Type = Common.ChangeLogType.DELETE,
                        EntryType = "TRANSACTION"
                    });
                }
            }


            #region Account Entries Debit & Credit Check
            if (_existingEntity.Ledgers != null && _existingEntity.Ledgers.Count > 0)
            {
                if (_existingEntity.Ledgers.Where(x => x.Status == (int)Status.Active).Sum(x => x.DebitAmount - x.CreditAmount) != 0)
                    throw new Exception("This Transaction Doesn't Have Equal Debit & Credit After Changes!");
            }
            #endregion

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.Headers.Update(_existingEntity);
            }


            // Save changes to the database
            var result = await _dbContext.SaveChangesAsync();

            if (result > 0)
            {
                #region Update Bank Transaction
                if (Entity.Type == TransactionType.INV && Entity.OnlinePaymentDetail != null)
                {
                    List<BankTransaction> bankTransactions = new();
                    if (Entity.OnlinePaymentDetail.SaleTypeDetails == null || Entity.OnlinePaymentDetail.SaleTypeDetails.Count() == 0)
                    {
                        bankTransactions.Add(new BankTransaction
                        {
                            AccountTitle = Entity.OnlinePaymentDetail.ChequeNumber?.Trim()?.ToUpper(),
                            Amount = Entity.OnlinePaymentDetail.Amount,
                            FromBank = Entity.OnlinePaymentDetail.FromBankName,
                            ToBank = Entity.OnlinePaymentDetail.ToBankName,
                            ReferenceNumber = Entity.OnlinePaymentDetail.TransactionId?.Trim()?.ToUpper(),
                            InvoiceId = Entity.Id,
                            ModifiedBy = _existingEntity.ModifiedBy,
                        });
                    }
                    else
                    {
                        foreach (var onlinePaymentDetailEntry in Entity.OnlinePaymentDetail.SaleTypeDetails)
                        {
                            bankTransactions.Add(new BankTransaction
                            {
                                AccountTitle = onlinePaymentDetailEntry.ChequeNumber?.Trim()?.ToUpper(),
                                Amount = onlinePaymentDetailEntry.Amount,
                                FromBank = onlinePaymentDetailEntry.FromBankName,
                                ToBank = onlinePaymentDetailEntry.ToBankName,
                                ReferenceNumber = onlinePaymentDetailEntry.TransactionId?.Trim()?.ToUpper(),
                                InvoiceId = Entity.Id,
                                ModifiedBy = _existingEntity.ModifiedBy,
                            });
                        }
                    }

                    await InsertOrUpdateBankTransactionRange(bankTransactions);

                    //await UpdateBankTransaction(new BankTransaction
                    //{
                    //    AccountTitle = Entity.OnlinePaymentDetail.ChequeNumber?.Trim()?.ToUpper(),
                    //    Amount = Entity.OnlinePaymentDetail.Amount,
                    //    FromBank = Entity.OnlinePaymentDetail.FromBankName,
                    //    ToBank = Entity.OnlinePaymentDetail.ToBankName,
                    //    ReferenceNumber = Entity.OnlinePaymentDetail.TransactionId?.Trim()?.ToUpper(),
                    //}, Entity.Id);
                }
                #endregion

                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = _existingEntity.BranchCode,
                    Type = _existingEntity.Type,
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _existingEntity.TransactionYear,
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF {_existingEntity.Type}",
                    Priority = (ChangeLogInHeader.Where(x => x.VariableName == "DebitAmount" ||
                                                            x.VariableName == "CreditAmount" ||
                                                            x.VariableName == "Total").Count() > 0) ? Priority.High : Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            var _updatedResult = await _dbContext.Headers
                     .Include(x => x.ReferenceTransaction)
                     .Include(x => x.Ledgers)
                     .Include(x => x.Details)
                        .ThenInclude(x => x.Item)
                     .Include(x => x.Transactions)
                        .ThenInclude(x => x.Item)
                     .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                     .SingleOrDefaultAsync(q => q.Id == Entity.Id);

            if (_updatedResult != null)
            {
                #region Chart Of Account Of Branch
                var _master = await _dbContext.Masters.FirstOrDefaultAsync(x => x.BranchCode == _updatedResult.BranchCode && x.AccountCode == _updatedResult.ReferenceCode);
                #endregion

                if (_master != null)
                    _updatedResult.ReferenceAccountName = _master.AccountDescription;
            }

            //Nothing reloads when the whole document was deleted (the status filter hides it)
            if (result > 0)
                PublishGodownFeed(_existingEntity.Type, _existingEntity.BranchCode, _existingEntity.TransactionNumber, _existingEntity.TransactionYear,
                                  _updatedResult == null ? GodownFeed.DELETED : GodownFeed.SAVED,
                                  _godownsBeforeEdit.Union(GodownsOf(_updatedResult)));

            return (_updatedResult) == null ? new Header() : _updatedResult;
        }

        public async Task<bool> IsIncentiveJVAlreadyAdded(int month, int year, string companyCode)
        {
            return (await _dbContext.Headers
                .FirstOrDefaultAsync(x =>
                x.Type == TransactionType.JVR &&
                x.SubType == TransactionSubType.IJV &&
                x.BranchCode == Constants.HEADOFFICE &&
                x.TransactionDate.Month == month &&
                x.TransactionDate.Year == year &&
                x.TrnId == companyCode)) == null ? false : true;
        }

        public async Task<Header?> GetIncentiveJV(int month, int year, string companyCode)
        {
            return await _dbContext.Headers
                .Include(h => h.Ledgers)
                .FirstOrDefaultAsync(h =>
                    h.Type == TransactionType.JVR &&
                    h.SubType == TransactionSubType.IJV &&
                    h.TrnId == companyCode &&
                    h.TransactionDate.Month == month && // if stored as DateTime
                    h.TransactionDate.Year == year);
        }

        public async Task<Header?> GetIncentiveJVById(int headerId)
        {
            return await _dbContext.Headers
                .Include(h => h.Ledgers)
                .FirstOrDefaultAsync(h =>
                    h.Id == headerId);
        }

        /// <summary>
        /// The lines of this booking JV that already hold a receipt, one entry per line.
        /// Such lines must not be changed or removed - the receiving JVs point at them by their row id.
        /// Lines that hold no receipt yet are not returned, they are free to be edited.
        /// </summary>
        public async Task<List<ReceivedIncentiveLineVM>> GetReceivedIncentiveLinesOfJV(int HeaderId)
        {
            var _isIncentiveBookingJV = await _dbContext.Headers
                                                        .AnyAsync(x => x.Id == HeaderId &&
                                                                       x.Type == TransactionType.JVR &&
                                                                       x.SubType == TransactionSubType.IJV);

            if (!_isIncentiveBookingJV)
                return new();

            var _receipts = await _dbContext.Ledgers
                                            .Where(x => x.ReferenceLedgerId != null &&
                                                        x.ReferenceLedger.HeaderId == HeaderId &&
                                                        x.DebitAmount != 0 &&
                                                        x.Header.Type == TransactionType.JVR &&
                                                        x.Header.SubType == TransactionSubType.IRJV)
                                            .Select(x => new
                                            {
                                                LedgerId = x.ReferenceLedgerId.Value,
                                                x.ReferenceLedger.AccountCode,
                                                x.ReferenceLedger.Description,
                                                x.ReferenceLedger.DebitAmount,
                                                x.ReferenceLedger.CreditAmount,
                                                x.ReferenceLedger.IncentiveCategory,
                                                x.ReferenceLedger.IncentiveType,
                                                ReceivingJVNumber = x.Header.TransactionNumber,
                                                ReceivedAmount = x.DebitAmount
                                            })
                                            .ToListAsync();

            return _receipts.GroupBy(x => x.LedgerId)
                            .Select(x => new ReceivedIncentiveLineVM
                            {
                                LedgerId = x.Key,
                                AccountCode = x.First().AccountCode ?? "",
                                Description = x.First().Description ?? "",
                                DebitAmount = x.First().DebitAmount,
                                CreditAmount = x.First().CreditAmount,
                                IncentiveCategory = x.First().IncentiveCategory,
                                IncentiveType = x.First().IncentiveType,
                                ReceivedAmount = x.Sum(y => y.ReceivedAmount),
                                ReceivingJVNumbers = x.Select(y => y.ReceivingJVNumber ?? "").Distinct().ToList()
                            })
                            .OrderBy(x => x.LedgerId)
                            .ToList();
        }

        public async Task<dynamic> GetIncentiveReceivingJVDetails(int JVEntryId)
        {
            return await _dbContext.Ledgers
                       .Where(x => x.ReferenceLedgerId == JVEntryId)
                       .Where(x => x.Header.Type == TransactionType.JVR && x.Header.SubType == TransactionSubType.IRJV && x.DebitAmount != 0)
                       .Select(x => new
                       {
                           x.TransactionDate,
                           x.TransactionNumber,
                           x.AccountCode,
                           x.DebitAmount
                       })
                       .OrderBy(x => x.TransactionDate)
                       .ToListAsync();
        }

        /// <summary>
        /// The receiving JVs that hold a receipt against this booking JV, one entry per receiving JV.
        /// Used to name them in the error shown when someone tries to update an already received booking JV.
        /// </summary>
        public async Task<List<BlockingIncentiveReceivingJVVM>> GetIncentiveReceivingJVsAgainstBookingJV(int HeaderId)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.Ledgers
                       .Where(x => x.ReferenceLedgerId != null &&
                                   x.ReferenceLedger.HeaderId == HeaderId &&
                                   x.DebitAmount != 0 &&
                                   x.Header.Type == TransactionType.JVR &&
                                   x.Header.SubType == TransactionSubType.IRJV)
                       .GroupBy(x => new { x.Header.TransactionNumber, x.Header.TransactionDate })
                       .Select(x => new BlockingIncentiveReceivingJVVM
                       {
                           TransactionNumber = x.Key.TransactionNumber ?? "",
                           TransactionDate = x.Key.TransactionDate.AddHours(_utcTimeOffset),
                           Amount = x.Sum(y => y.DebitAmount),
                       })
                       .OrderBy(x => x.TransactionDate)
                       .ToListAsync();
        }

        public async Task<int> SaveAsDraftIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header)
        {
            if (header?.Ledgers == null || header.Ledgers.Count == 0)
                return 0;

            var ledgerMap = header.Ledgers.ToDictionary(l => l.Id);
            var ledgerIds = ledgerMap.Keys.ToList();

            var dbLedgers = await _dbContext.Ledgers
                .Where(l => ledgerIds.Contains(l.Id))
                .ToListAsync();

            foreach (var dbLedger in dbLedgers)
            {
                if (ledgerMap.TryGetValue(dbLedger.Id, out var updatedLedger))
                {
                    dbLedger.TaxAmount = updatedLedger.TaxAmount;
                    dbLedger.ReceiptNumber = updatedLedger.ReceiptNumber;
                }
            }

            return await _dbContext.SaveChangesAsync();
        }


        public async Task<List<IncentiveReceivingHeaderJVVM>> GetIncentiveJVs(string companyCode, string status)
        {
            var _result = await _dbContext.Headers
                .Include(h => h.Ledgers.OrderBy(x => x.Id).Where(x => x.DebitAmount != 0 && x.AccountCode.StartsWith(Accounts.ACCOUNT_RECEIVABLE_RANGE)))
                .Where(h =>
                    h.Type == TransactionType.JVR &&
                    h.SubType == TransactionSubType.IJV &&
                    h.TrnId == companyCode)
                .AsNoTracking()
                .ToListAsync();

            var _receivedAmount = await _dbContext.Ledgers
                      .Where(x => x.ReferenceLedgerId != null && x.ReferenceLedger.Header.TrnId == companyCode)
                      .Where(x => x.Header.Type == TransactionType.JVR && x.Header.SubType == TransactionSubType.IRJV)
                      .GroupBy(x => x.ReferenceLedgerId)
                      .Select(x => new
                      {
                          ReferenceLedgerId = x.Key,
                          TotalDebit = x.Sum(y => y.DebitAmount)
                      })
                      .ToDictionaryAsync(x => x.ReferenceLedgerId ?? 0);

            List<IncentiveReceivingHeaderJVVM> incentiveReceivingHeaderList = new();

            foreach (var header in _result)
            {
                IncentiveReceivingHeaderJVVM incentiveReceivingHeader = new IncentiveReceivingHeaderJVVM();

                foreach (var ledger in header.Ledgers)
                {
                    incentiveReceivingHeader.Ledgers.Add(new IncentiveReceivingLedgerJVVM
                    {
                        Id = ledger.Id,
                        CreditAccount = ledger.AccountCode ?? "",
                        Description = ledger.Description ?? "",
                        ReceiptNumber = ledger.ReceiptNumber,
                        TaxAmount = ledger.TaxAmount,
                        TotalReceivable = ledger.DebitAmount,
                        IncentiveCategory = ledger.IncentiveCategory,
                        IncentiveType = ledger.IncentiveType,
                        TotalReceived = _receivedAmount.ContainsKey(ledger.Id) ? _receivedAmount[ledger.Id].TotalDebit : 0,
                        RemainingAmount = ledger.DebitAmount - (_receivedAmount.ContainsKey(ledger.Id) ? _receivedAmount[ledger.Id].TotalDebit : 0),
                    });
                }
                incentiveReceivingHeader.Id = header.Id;
                incentiveReceivingHeader.TransactionDate = header.TransactionDate;
                incentiveReceivingHeader.TransactionNumber = header.TransactionNumber ?? "";
                incentiveReceivingHeader.Remarks = header.Remarks ?? "";
                incentiveReceivingHeader.CompanyCode = header.TrnId ?? "";
                incentiveReceivingHeader.TotalReceivable = incentiveReceivingHeader.Ledgers.Sum(x => x.TotalReceivable);
                incentiveReceivingHeader.TotalReceived = incentiveReceivingHeader.Ledgers.Sum(x => x.TotalReceived);
                incentiveReceivingHeader.RemainingAmount = incentiveReceivingHeader.Ledgers.Sum(x => x.RemainingAmount);

                if (incentiveReceivingHeader.TotalReceivable != 0 && incentiveReceivingHeader.RemainingAmount != 0)
                {
                    incentiveReceivingHeader.Status = "P"; // Pending
                }
                else if (incentiveReceivingHeader.TotalReceivable != 0 && incentiveReceivingHeader.RemainingAmount == 0)
                {
                    incentiveReceivingHeader.Status = "D"; // Done
                }

                incentiveReceivingHeaderList.Add(incentiveReceivingHeader);
            }

            return incentiveReceivingHeaderList
                .WhereIf(status.ToUpper() == "P", x => x.Status == "P")
                .WhereIf(status.ToUpper() == "D", x => x.Status == "D")
                .ToList();
        }

        public async Task<List<IncentiveReceivingLedgerJVVM>> GetIncentiveReceivedJVData(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Step 1: Fetch incentive booking entries
            var _incentiveBooking = await _dbContext.Ledgers
                .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Header.TrnId == CompanyCode)
                .WhereIf(IncentiveCategory.ToUpper() != Constants.ALLDATA, x => x.IncentiveCategory == IncentiveCategory)
                .WhereIf(!IsAnnualIncentiveRequired, x => x.IncentiveType != "ANL")
                .Where(x =>
                        x.TransactionDate.AddHours(_utcTimeOffset).Date >= FromDate.Date &&
                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= ToDate.Date)
                .Where(h =>
                    h.DebitAmount != 0 &&
                    h.Header.Type == TransactionType.JVR &&
                    h.Header.SubType == TransactionSubType.IJV)
                .AsNoTracking()
                .Select(x => new IncentiveReceivingLedgerJVVM
                {
                    Id = x.Id,
                    IncentiveCompany = x.Header.TrnId,
                    IncentiveCategory = x.IncentiveCategory,
                    IncentiveType = x.IncentiveType,

                    TotalReceivable = x.DebitAmount,
                })
                .ToListAsync();

            // ✅ Step 2: Filter received entries by only those IDs present in _incentiveBooking
            var bookingIds = _incentiveBooking.Select(x => x.Id).ToList();


            var _receivedAmount = await _dbContext.Ledgers
                      .Where(x => x.ReferenceLedgerId != null && bookingIds.Contains(x.ReferenceLedgerId.Value))
                      .Where(x => x.Header.Type == TransactionType.JVR && x.Header.SubType == TransactionSubType.IRJV)
                      .GroupBy(x => x.ReferenceLedgerId)
                      .Select(x => new
                      {
                          ReferenceLedgerId = x.Key,
                          TotalDebit = x.Sum(y => y.DebitAmount)
                      })
                      .ToDictionaryAsync(x => x.ReferenceLedgerId ?? 0);

            foreach (var incentiveEntry in _incentiveBooking)
            {
                if (_receivedAmount.ContainsKey(incentiveEntry.Id))
                {
                    incentiveEntry.TotalReceived = _receivedAmount[incentiveEntry.Id].TotalDebit;
                }
                else
                {
                    incentiveEntry.TotalReceived = 0;
                }
            }

            return _incentiveBooking;
        }

        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CompanyWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = FromDate.Date.AddHours(-_utcTimeOffset);
            var toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _allRequiredCompanies = await _dbContext.Companies
                                                  .Where(x => x.IsIncentiveAllowed == true)
                                                  .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Code == CompanyCode)
                                                  .Select(x => new IncentiveComparisonReport
                                                  {
                                                      Code = x.Code,
                                                      Name = x.Description,
                                                      PurchaseQuantity = 0,
                                                      PurchaseAmount = 0,
                                                      BookedIncentive = 0,
                                                      ReceivedIncentive = 0
                                                  })
                                                  .ToListAsync();

            var _incentiveData = await _dbContext.IncentiveHistories
                  .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                  .WhereIf(IncentiveCategory.ToUpper() != Constants.ALLDATA, x => x.Item.Category.IncentiveAbbreviation == IncentiveCategory)
                  .WhereIf(SeriesCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                  .Where(x =>
                            (x.Type == TransactionType.BIL || x.Type == TransactionType.PRN || x.Type == TransactionType.INV || x.Type == TransactionType.SRN) &&
                            x.Date >= fromDate && x.Date < toDate)
                  .GroupBy(x => new { x.Item.CompanyCode, x.Item.Company.Description })
                  .Select(x => new IncentiveComparisonReport
                  {
                      Code = x.Key.CompanyCode,
                      Name = x.Key.Description,
                      PurchaseQuantity = x.Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN).Sum(x => (x.Type == TransactionType.BIL) ? x.Quantity : -x.Quantity),
                      PurchaseAmount = x.Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN).Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.PurchaseRate) : -(x.Quantity * x.PurchaseRate)),
                      BookedIncentive = IsAnnualIncentiveRequired == true ? (x.Sum(x => ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) *
                      (
                         (x.EarlyPaymentDiscount * x.Quantity) +
                         (x.RebateDiscount * x.Quantity) +
                         (x.SpecialDiscount * x.Quantity) +
                         (x.SlabDiscount * x.Quantity) +
                         (x.SellInIncentive * x.Quantity) +
                         (x.QuarterDiscount * x.Quantity) +
                         (x.TourDiscount * x.Quantity) +
                         (x.Other1 * x.Quantity) +
                         (x.Other2 * x.Quantity) +
                         (x.Other3 * x.Quantity) +
                         (x.Other4 * x.Quantity) +
                         (x.Other5 * x.Quantity) +
                         (x.AnnualIncentive * x.Quantity) +
                         (x.SellOutIncentive * x.Quantity)
                      ))) :

                      (x.Sum(x => ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) *
                      (
                         (x.EarlyPaymentDiscount * x.Quantity) +
                         (x.RebateDiscount * x.Quantity) +
                         (x.SpecialDiscount * x.Quantity) +
                         (x.SlabDiscount * x.Quantity) +
                         (x.SellInIncentive * x.Quantity) +
                         (x.QuarterDiscount * x.Quantity) +
                         (x.TourDiscount * x.Quantity) +
                         (x.Other1 * x.Quantity) +
                         (x.Other2 * x.Quantity) +
                         (x.Other3 * x.Quantity) +
                         (x.Other4 * x.Quantity) +
                         (x.Other5 * x.Quantity) +
                         //(x.AnnualIncentive * x.Quantity) +
                         (x.SellOutIncentive * x.Quantity)
                      )))
                  })
                  .ToDictionaryAsync(x => x.Code);

            var _receivedIncentive = await GetIncentiveReceivedJVData(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);

            foreach (var company in _allRequiredCompanies)
            {
                if (_incentiveData.ContainsKey(company.Code))
                {
                    company.PurchaseQuantity = _incentiveData[company.Code].PurchaseQuantity;
                    company.PurchaseAmount = _incentiveData[company.Code].PurchaseAmount;
                    company.BookedIncentive = _incentiveData[company.Code].BookedIncentive;
                    company.ReceivedIncentive = _receivedIncentive
                                                                 .Where(x => x.IncentiveCompany == company.Code)
                                                                 .Sum(x => x.TotalReceived);

                }
            }

            return _allRequiredCompanies;
        }
        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveCategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _incentiveData = await _dbContext.IncentiveHistories
                  .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                  .WhereIf(IncentiveCategory.ToUpper() != Constants.ALLDATA, x => x.Item.Category.IncentiveAbbreviation == IncentiveCategory)
                  .WhereIf(SeriesCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(SeriesCode), x => SeriesCode.Contains(x.Item.SeriesCode))
                  .Where(x =>
                            (x.Type == TransactionType.BIL || x.Type == TransactionType.PRN || x.Type == TransactionType.INV || x.Type == TransactionType.SRN) &&
                            x.Date.AddHours(_utcTimeOffset).Date >= FromDate.Date &&
                            x.Date.AddHours(_utcTimeOffset).Date <= ToDate.Date)
                  .GroupBy(x => new { x.Item.Category.IncentiveAbbreviation })
                  .Select(x => new IncentiveComparisonReport
                  {
                      Code = x.Key.IncentiveAbbreviation,
                      Name = x.Key.IncentiveAbbreviation,
                      PurchaseQuantity = x.Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN).Sum(x => (x.Type == TransactionType.BIL) ? x.Quantity : -x.Quantity),
                      PurchaseAmount = x.Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN).Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.PurchaseRate) : -(x.Quantity * x.PurchaseRate)),
                      BookedIncentive = IsAnnualIncentiveRequired == true ? (x.Sum(x => ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) *
                      (
                         (x.EarlyPaymentDiscount * x.Quantity) +
                         (x.RebateDiscount * x.Quantity) +
                         (x.SpecialDiscount * x.Quantity) +
                         (x.SlabDiscount * x.Quantity) +
                         (x.SellInIncentive * x.Quantity) +
                         (x.QuarterDiscount * x.Quantity) +
                         (x.TourDiscount * x.Quantity) +
                         (x.Other1 * x.Quantity) +
                         (x.Other2 * x.Quantity) +
                         (x.Other3 * x.Quantity) +
                         (x.Other4 * x.Quantity) +
                         (x.Other5 * x.Quantity) +
                         (x.AnnualIncentive * x.Quantity) +
                         (x.SellOutIncentive * x.Quantity)
                      ))) :

                      (x.Sum(x => ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) *
                      (
                         (x.EarlyPaymentDiscount * x.Quantity) +
                         (x.RebateDiscount * x.Quantity) +
                         (x.SpecialDiscount * x.Quantity) +
                         (x.SlabDiscount * x.Quantity) +
                         (x.SellInIncentive * x.Quantity) +
                         (x.QuarterDiscount * x.Quantity) +
                         (x.TourDiscount * x.Quantity) +
                         (x.Other1 * x.Quantity) +
                         (x.Other2 * x.Quantity) +
                         (x.Other3 * x.Quantity) +
                         (x.Other4 * x.Quantity) +
                         (x.Other5 * x.Quantity) +
                         //(x.AnnualIncentive * x.Quantity) +
                         (x.SellOutIncentive * x.Quantity)
                      )))

                  })
                  .ToListAsync();

            var _receivedIncentive = await GetIncentiveReceivedJVData(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);

            foreach (var incentiveCategory in _incentiveData)
            {
                incentiveCategory.ReceivedIncentive = _receivedIncentive
                    .Where(x => x.IncentiveCategory == incentiveCategory.Code)
                    .Sum(x => x.TotalReceived);
            }

            return _incentiveData;
        }
        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveTypeWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            // Step 1: Get incentive history data
            var incentiveData = await _dbContext.IncentiveHistories
                .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                .WhereIf(IncentiveCategory.ToUpper() != Constants.ALLDATA, x => x.Item.Category.IncentiveAbbreviation == IncentiveCategory)
                .Where(x =>
                    (x.Type == TransactionType.BIL || x.Type == TransactionType.PRN || x.Type == TransactionType.INV || x.Type == TransactionType.SRN) &&
                    x.Date.AddHours(_utcTimeOffset).Date >= FromDate.Date &&
                    x.Date.AddHours(_utcTimeOffset).Date <= ToDate.Date)
                .ToListAsync();

            // Step 2: Define incentive type mapping
            var incentiveSelectors = new Dictionary<string, Func<IncentiveHistory, double>>
            {
                { "EPD", x => x.EarlyPaymentDiscount },
                { "REB", x => x.RebateDiscount },
                { "SLB", x => x.SlabDiscount },
                { "SPC", x => x.SpecialDiscount },
                { "SLI", x => x.SellInIncentive },
                { "QTR", x => x.QuarterDiscount },
                { "TUR", x => x.TourDiscount },
                { "OTR1", x => x.Other1 },
                { "OTR2", x => x.Other2 },
                { "OTR3", x => x.Other3 },
                { "OTR4", x => x.Other4 },
                { "EXT", x => x.Other5 },
                { "ANL", x => x.AnnualIncentive },
                { "SLO", x => x.SellOutIncentive }
            };

            // ✅ Remove "EPD" if IncentiveCategory is not "ALL"
            if (!string.Equals(IncentiveCategory, Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
            {
                incentiveSelectors.Remove("EPD");
            }

            // ✅ Remove "ANL" if IsAnnualIncentiveRequired is false
            if (IsAnnualIncentiveRequired == false)
            {
                incentiveSelectors.Remove("ANL");
            }

            // Step 3: Get received incentive data
            var receivedIncentive = await GetIncentiveReceivedJVData(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);

            // Step 4: Compute report efficiently
            var result = incentiveSelectors.Select(selector =>
            {
                double bookedIncentive = incentiveData.Sum(x =>
                    ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) * (selector.Value(x) * x.Quantity)
                );

                double received = receivedIncentive
                    .Where(r => r.IncentiveType == selector.Key)
                    .Sum(r => r.TotalReceived);

                return new IncentiveComparisonReport
                {
                    Code = selector.Key,
                    Name = selector.Key,
                    BookedIncentive = bookedIncentive,
                    ReceivedIncentive = received
                };
            }).ToList();

            return result;
        }
        public async Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _incentiveData = await _dbContext.IncentiveHistories
                  .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => x.Item.CompanyCode == CompanyCode)
                  .WhereIf(IncentiveCategory.ToUpper() != Constants.ALLDATA, x => x.Item.Category.IncentiveAbbreviation == IncentiveCategory)
                  .Where(x =>
                            (x.Type == TransactionType.BIL || x.Type == TransactionType.PRN || x.Type == TransactionType.INV || x.Type == TransactionType.SRN) &&
                            x.Date.AddHours(_utcTimeOffset).Date >= FromDate.Date &&
                            x.Date.AddHours(_utcTimeOffset).Date <= ToDate.Date)
                  .GroupBy(x => new { x.Item.Category.Code, x.Item.Category.Description })
                  .Select(x => new IncentiveComparisonReport
                  {
                      Code = x.Key.Code,
                      Name = x.Key.Description,
                      PurchaseQuantity = x.Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN).Sum(x => (x.Type == TransactionType.BIL) ? x.Quantity : -x.Quantity),
                      PurchaseAmount = x.Where(x => x.Type == TransactionType.BIL || x.Type == TransactionType.PRN).Sum(x => (x.Type == TransactionType.BIL) ? (x.Quantity * x.PurchaseRate) : -(x.Quantity * x.PurchaseRate)),
                      BookedIncentive = IsAnnualIncentiveRequired == true ? (x.Sum(x => ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) *
                      (
                         (x.EarlyPaymentDiscount * x.Quantity) +
                         (x.RebateDiscount * x.Quantity) +
                         (x.SpecialDiscount * x.Quantity) +
                         (x.SlabDiscount * x.Quantity) +
                         (x.SellInIncentive * x.Quantity) +
                         (x.QuarterDiscount * x.Quantity) +
                         (x.TourDiscount * x.Quantity) +
                         (x.Other1 * x.Quantity) +
                         (x.Other2 * x.Quantity) +
                         (x.Other3 * x.Quantity) +
                         (x.Other4 * x.Quantity) +
                         (x.Other5 * x.Quantity) +
                         (x.AnnualIncentive * x.Quantity) +
                         (x.SellOutIncentive * x.Quantity)
                      ))) :

                      (x.Sum(x => ((x.Type == TransactionType.BIL || x.Type == TransactionType.INV) ? 1 : -1) *
                      (
                         (x.EarlyPaymentDiscount * x.Quantity) +
                         (x.RebateDiscount * x.Quantity) +
                         (x.SpecialDiscount * x.Quantity) +
                         (x.SlabDiscount * x.Quantity) +
                         (x.SellInIncentive * x.Quantity) +
                         (x.QuarterDiscount * x.Quantity) +
                         (x.TourDiscount * x.Quantity) +
                         (x.Other1 * x.Quantity) +
                         (x.Other2 * x.Quantity) +
                         (x.Other3 * x.Quantity) +
                         (x.Other4 * x.Quantity) +
                         (x.Other5 * x.Quantity) +
                         //(x.AnnualIncentive * x.Quantity) +
                         (x.SellOutIncentive * x.Quantity)
                      )))

                  })
                  .ToListAsync();

            return _incentiveData;
        }
        public async Task<int> UpdateHeaderFieldsForCashSale(int headerId, SaleTypeHeaderVM onlineSaleHeader)
        {
            var _existingEntity = await _dbContext.Headers
                                                  .FirstOrDefaultAsync(x => x.Id == headerId);

            if (_existingEntity.OnlinePaymentDetail != null)
            {

                if (_existingEntity.OnlinePaymentDetail == null)
                {
                    _existingEntity.OnlinePaymentDetail = new();
                }

                _existingEntity.OnlinePaymentDetail = onlineSaleHeader;
            }

            // Save changes to the database
            return await _dbContext.SaveChangesAsync();
        }
        #endregion

        #region Transaction Posting
        public async Task<List<TransactionPostingVM>> GetDocumentPostingData(DateTime From, DateTime To, string Type, string Search, string BranchCode, string Nature)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            List<TransactionPostingVM> _result = new();

            _result.AddRange(await _dbContext.Headers
                .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.BranchCode == BranchCode)
                .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => Type.Contains(x.Type))
                .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.TransactionNumber.Contains(Search))
                .WhereIf(Nature.ToUpper() == "P", x => x.IsPosted == true)
                .WhereIf(Nature.ToUpper() == "U", x => x.IsPosted == false)
                .Select(x => new TransactionPostingVM
                {
                    Id = x.Id,
                    TransactionDate = x.TransactionDate,
                    TransactionNumber = x.TransactionNumber,
                    Type = x.Type,
                    Description = x.Remarks,
                    Total = x.Total,
                    IsPosted = x.IsPosted
                })
                .ToListAsync());

            if (BranchCode == Constants.HEADOFFICE && (Type.ToUpper() == Constants.ALLDATA || Type.Contains(TransactionType.ARC)))
                _result.AddRange(await _dbContext.PriceChangeHeaders
                .Where(x => x.CreationDate.AddHours(_utcTimeOffset).Date >= From.Date && x.CreationDate.AddHours(_utcTimeOffset).Date <= To.Date)
                .WhereIf(Search.ToUpper() != Constants.ALLDATA, x => x.TransactionNumber.Contains(Search))
                .WhereIf(Nature.ToUpper() == "P", x => x.IsPosted == true)
                .WhereIf(Nature.ToUpper() == "U", x => x.IsPosted == false)
                .Select(x => new TransactionPostingVM
                {
                    Id = x.Id,
                    TransactionDate = x.TransactionDate,
                    TransactionNumber = x.TransactionNumber,
                    Type = TransactionType.ARC,
                    Description = x.Description,
                    Total = 0,
                    IsPosted = x.IsPosted
                })
                .ToListAsync());

            return _result
                .OrderBy(x => x.TransactionDate)
                .ToList();
        }

        public async Task<int> UpdateDocumentPostingData(List<TransactionPostingVM> transactions)
        {
            var postingDictionary = transactions.ToDictionary(x => x.Id + x.Type);

            var _headerData = transactions.Where(x => x.Type != TransactionType.ARC).Select(x => x.Id).ToList();
            var _priceChangeHeaderData = transactions.Where(x => x.Type == TransactionType.ARC).Select(x => x.Id).ToList();

            //var _header = await _dbContext.Headers
            //                              .Where(x => _headerData.Contains(x.Id))
            //                              .ExecuteUpdateAsync(x => x.SetProperty(c => c.IsPosted, c => true));

            var _headerList = await _dbContext.Headers
                                          .Where(x => _headerData.Contains(x.Id))
                                          .ToListAsync();

            foreach (var header in _headerList)
            {
                header.IsPosted = postingDictionary[header.Id + header.Type].IsPosted;
            }

            if (_priceChangeHeaderData != null && _priceChangeHeaderData.Count != 0)
            {
                var _priceList = await _dbContext.PriceChangeHeaders
                                          .Where(x => _priceChangeHeaderData.Contains(x.Id))
                                          .ToListAsync();

                foreach (var price in _priceList)
                {
                    price.IsPosted = postingDictionary[price.Id + TransactionType.ARC].IsPosted;
                }
            }

            return await _dbContext.SaveChangesAsync();
        }

        #endregion

        public async Task<int> InsertOrUpdate(Header Entity)
        {
            var _result = 0;

            var _existingEntity = await _dbContext.Headers
             .Include(x => x.Transactions)
             .Include(x => x.Ledgers)
             .FirstOrDefaultAsync(x => x.TransactionYear == Entity.TransactionYear &&
                                       x.Type == Entity.Type &&
                                       x.BranchCode == Entity.BranchCode &&
                                       x.TransactionNumber == Entity.TransactionNumber);

            //Insert Case
            if (_existingEntity == null)
            {
                //For Audit Log
                Entity.CreationDate = DateTime.UtcNow;
                Entity.Status = (int)Common.Status.Active;

                //adding transaction year and number
                foreach (var item in Entity.Transactions)
                {
                    item.TransactionYear = Entity.TransactionYear;
                    item.TransactionNumber = Entity.TransactionNumber;
                    item.Type = Entity.Type;
                    item.CompanyCode = Entity.BranchCode;

                    item.CreationDate = Entity.CreationDate;
                    item.TransactionDate = Entity.TransactionDate;
                    item.Status = Entity.Status;
                }

                foreach (var item in Entity.Ledgers)
                {
                    item.TransactionYear = Entity.TransactionYear;
                    item.TransactionNumber = Entity.TransactionNumber;
                    item.Type = Entity.Type;
                    item.CompanyCode = Entity.BranchCode;

                    item.CreationDate = Entity.CreationDate;
                    item.TransactionDate = Entity.TransactionDate;
                    item.Status = Entity.Status;
                }

                //Add Header to DB
                _dbContext.Headers.Add(Entity);
                _result = await _dbContext.SaveChangesAsync();
                return _result;
            }
            else //Insert Case
            {
                #region Header Updation
                _existingEntity.TransactionDate = Entity.TransactionDate;
                _existingEntity.ReferenceCode = Entity.ReferenceCode;
                _existingEntity.Remarks = Entity.Remarks;
                _existingEntity.Total = Entity.Total;
                _existingEntity.EmployeeCode = Entity.EmployeeCode;
                _existingEntity.CustomerName = Entity.CustomerName;
                _existingEntity.ReferenceDescription = Entity.ReferenceDescription;
                _existingEntity.GSTInv = Entity.GSTInv;
                _existingEntity.InvDate = Entity.InvDate;
                _existingEntity.CreditDay = Entity.CreditDay;
                _existingEntity.OrderNumber = Entity.OrderNumber;
                _existingEntity.OrderDate = Entity.OrderDate;
                _existingEntity.Address = Entity.Address;
                //_existingEntity.Address2 = Entity.Address2;
                _existingEntity.MobileNumber = Entity.MobileNumber;
                _existingEntity.CashReceived = Entity.CashReceived;
                _existingEntity.TotalInstallments = Entity.TotalInstallments;
                _existingEntity.InstallmentAmount = Entity.InstallmentAmount;
                _existingEntity.PromiseDate = Entity.PromiseDate;
                _existingEntity.ChequeDate = Entity.ChequeDate;
                _existingEntity.ChequeNumber = Entity.ChequeNumber;
                _existingEntity.IssueDate = Entity.IssueDate;
                _existingEntity.IssueNumber = Entity.IssueNumber;
                _existingEntity.HOCode = Entity.HOCode;
                _existingEntity.TrnId = Entity.TrnId;

                _existingEntity.BranchCode1 = Entity.BranchCode1;
                _existingEntity.FromTransactionNumber = Entity.FromTransactionNumber;

                _existingEntity.CNIC = Entity.CNIC;
                _existingEntity.NTN = Entity.NTN;
                _existingEntity.STN = Entity.STN;
                _existingEntity.SalaryCode = Entity.SalaryCode;
                _existingEntity.SalaryType = Entity.SalaryType;

                _existingEntity.StoreCode = Entity.StoreCode;
                _existingEntity.Status = Entity.Status;
                _existingEntity.ModificationDate = DateTime.UtcNow;
                #endregion

                foreach (var item in Entity.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode))
                        throw new Exception("Account Code cannot be empty!");

                    item.TransactionNumber = Entity.TransactionNumber;
                    item.TransactionYear = Entity.TransactionYear;
                    item.Type = Entity.Type;
                    item.CompanyCode = Entity.BranchCode;
                    item.TransactionDate = Entity.TransactionDate;
                }

                foreach (var item in Entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                        throw new Exception("Item Code cannot be empty!");

                    item.TransactionNumber = Entity.TransactionNumber;
                    item.TransactionYear = Entity.TransactionYear;
                    item.Type = Entity.Type;
                    item.CompanyCode = Entity.BranchCode;
                    item.TransactionDate = Entity.TransactionDate;
                }

                // Check if the Ledgers collection has been changed
                if (!_existingEntity.Ledgers.SequenceEqual(Entity.Ledgers, new Ledger_Comparer()))
                {
                    // Add any new Ledgers entities that were added to the collection
                    foreach (var ledger in Entity.Ledgers.Except(_existingEntity.Ledgers, new Ledger_Comparer()))
                    {
                        //Maintain Logs
                        var _existingLedger = _existingEntity.Ledgers.Where(x => x.AccountCode == ledger.AccountCode && x.ReferenceCode == ledger.ReferenceCode && x.DebitAmount == ledger.DebitAmount && x.CreditAmount == ledger.CreditAmount).FirstOrDefault();

                        if (_existingLedger != null)
                        {
                            _existingLedger.TransactionDate = ledger.TransactionDate;
                            _existingLedger.ReferenceCode = ledger.ReferenceCode;
                            _existingLedger.Description = ledger.Description;
                            _existingLedger.DebitAmount = ledger.DebitAmount;
                            _existingLedger.CreditAmount = ledger.CreditAmount;
                            _existingLedger.TaxPercentage = ledger.TaxPercentage;

                            //_existingLedger.EmployeeDay = ledger.EmployeeDay;
                            //_existingLedger.SalaryAmount = ledger.SalaryAmount;
                            //_existingLedger.IncentiveAmount = ledger.IncentiveAmount;
                            //_existingLedger.OverTime = ledger.OverTime;
                            //_existingLedger.GrossAmount = ledger.GrossAmount;
                            //_existingLedger.EOBAmount = ledger.EOBAmount;
                            //_existingLedger.LoanDeduction = ledger.LoanDeduction;
                            //_existingLedger.AdvanceAmount = ledger.AdvanceAmount;
                            _existingLedger.TaxAmount = ledger.TaxAmount;
                            _existingLedger.NetAmount = ledger.NetAmount;

                            _existingLedger.ModificationDate = DateTime.UtcNow;
                            _existingLedger.Status = Entity.Status;
                        }
                        else
                        {
                            ledger.TransactionDate = Entity.TransactionDate;
                            ledger.CreationDate = DateTime.UtcNow;
                            ledger.ModificationDate = DateTime.UtcNow;
                            ledger.Status = Entity.Status;

                            //New Id will automatically assign to it.
                            ledger.Id = 0;
                            _existingEntity.Ledgers.Add(ledger);
                        }
                    }

                    // Remove any Ledgers entities that were removed from the collection
                    foreach (var ledger in _existingEntity.Ledgers.Except(Entity.Ledgers, new Ledger_Comparer()).ToList())
                    {
                        //Update Row Status
                        var _detail = _existingEntity.Ledgers.Where(x => x.AccountCode == ledger.AccountCode && x.ReferenceCode == ledger.ReferenceCode && x.DebitAmount == ledger.DebitAmount && x.CreditAmount == ledger.CreditAmount).FirstOrDefault();
                        _detail.Status = (int)Status.Deleted;
                        _detail.ModificationDate = DateTime.UtcNow;

                        _dbContext.Ledgers.Update(_detail);
                    }

                    // Existing Ledgers entities that have been edited will be updated with their new values when SaveChanges() is called
                }

                // Check if the Transaction collection has been changed
                if (!_existingEntity.Transactions.SequenceEqual(Entity.Transactions, new Transaction_Comparer()))
                {
                    // Add any new Transactions entities that were added to the collection
                    foreach (var product in Entity.Transactions.Except(_existingEntity.Transactions, new Transaction_Comparer()))
                    {
                        //Maintain Logs
                        var _existingProduct = _existingEntity.Transactions.Where(x => x.ItemCode == product.ItemCode).FirstOrDefault();

                        if (_existingProduct != null)
                        {
                            _existingProduct.TransactionDate = product.TransactionDate;
                            _existingProduct.AccountCode = product.AccountCode;
                            _existingProduct.ReferenceCode = product.ReferenceCode;
                            _existingProduct.Description = product.Description;
                            _existingProduct.DebitAmount = product.DebitAmount;
                            _existingProduct.CreditAmount = product.CreditAmount;

                            _existingProduct.TaxAmount = product.TaxAmount;
                            _existingProduct.FurtherTax = product.FurtherTax;
                            _existingProduct.IncomeTax = product.IncomeTax;
                            _existingProduct.DiscountAmount = product.DiscountAmount;
                            _existingProduct.OrderNumber = product.OrderNumber;
                            _existingProduct.OrderDate = product.OrderDate;

                            _existingProduct.Quantity = product.Quantity;
                            _existingProduct.EmployeeCode = product.EmployeeCode;

                            _existingProduct.PurchaseRate = product.PurchaseRate;
                            _existingProduct.SaleRate = product.SaleRate;
                            _existingProduct.SalemanRate = product.SalemanRate;
                            _existingProduct.FixRate = product.FixRate;
                            _existingProduct.ActualRate = product.ActualRate;
                            _existingProduct.HalafRate = product.HalafRate;
                            _existingProduct.LockRate = product.LockRate;
                            _existingProduct.RetailRate = product.RetailRate;

                            _existingProduct.StoreCode = product.StoreCode;

                            _existingProduct.ModificationDate = DateTime.UtcNow;
                            _existingProduct.Status = Entity.Status;
                        }
                        else
                        {
                            product.TransactionDate = Entity.TransactionDate;
                            product.CreationDate = DateTime.UtcNow;

                            product.ModificationDate = DateTime.UtcNow;
                            product.Status = Entity.Status;

                            //New Id will automatically assign to it.
                            product.Id = 0;
                            product.Item = null;
                            _existingEntity.Transactions.Add(product);
                        }
                    }

                    // Remove any Transactions entities that were removed from the collection.
                    // Matched by ItemCode (the key this method already uses to pair rows up),
                    // not by full equality - otherwise a row that was only EDITED is treated as
                    // removed and soft-deleted right after being updated.
                    var _sentItemCodes = Entity.Transactions.Select(x => x.ItemCode).ToHashSet();

                    foreach (var product in _existingEntity.Transactions
                                                           .Where(x => x.Status != (int)Status.Deleted
                                                                    && !_sentItemCodes.Contains(x.ItemCode))
                                                           .ToList())
                    {
                        //Update Row Status
                        var _detail = _existingEntity.Transactions.Where(x => x.ItemCode == product.ItemCode).FirstOrDefault();

                        _detail.Status = (int)Status.Deleted;
                        _detail.ModificationDate = DateTime.UtcNow;

                        _dbContext.Transactions.Update(_detail);
                    }

                    // Existing Transactions entities that have been edited will be updated with their new values when SaveChanges() is called
                }

                _result = await _dbContext.SaveChangesAsync();

                return _result;
            }
        }
        public async Task<int> InsertOrUpdateCustomerMobileDirectory(CustomerMobileDirectory customerMobile)
        {
            var _existing = await _dbContext.CustomerMobileDirectories
                                        .Where(x => x.MobileNumber == customerMobile.MobileNumber && x.BranchCode == customerMobile.BranchCode)
                                        .FirstOrDefaultAsync();

            if (_existing != null)
            {
                _existing.CustomerName = customerMobile.CustomerName;
                _existing.EmployeeCode = customerMobile.EmployeeCode;
                _existing.Address = customerMobile.Address;
                _existing.CNIC = customerMobile.CNIC;
                _existing.NTN = customerMobile.NTN;
                _existing.STN = customerMobile.STN;
                _existing.Date = customerMobile.Date;
                _existing.ModificationDate = DateTime.UtcNow;
                _existing.ModifiedBy = UserSession.CUser();
            }
            else
            {
                customerMobile.CreationDate = DateTime.UtcNow;
                customerMobile.CreatedBy = UserSession.CUser();
                customerMobile.Status = (int)Status.Active;
                _dbContext.CustomerMobileDirectories.Add(customerMobile);
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task<int> InsertBankTransaction(BankTransaction bankTransaction)
        {
            var _existing = await _dbContext.BankTransactions
                                        .Where(x =>
                                        x.AccountTitle == bankTransaction.AccountTitle &&
                                        x.Amount == bankTransaction.Amount &&
                                        x.ReferenceNumber == bankTransaction.ReferenceNumber &&
                                        x.FromBank == bankTransaction.FromBank &&
                                        x.ToBank == bankTransaction.ToBank)
                                        .Include(x => x.Invoice)
                                        .Include(x => x.Invoice.Branch)
                                        .FirstOrDefaultAsync();

            if (_existing != null)
            {
                throw new Exception($"SCAM ALERT! This Payment is already received against {_existing.Invoice.Type} - {_existing.Invoice.TransactionNumber} on Branch {_existing.Invoice.Branch.Name.Trim()} ");
            }
            else
            {
                bankTransaction.CreationDate = DateTime.UtcNow;
                bankTransaction.Status = (int)Status.Active;
                _dbContext.BankTransactions.Add(bankTransaction);
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task ValidateOnlinePaymentEntries(List<SaleTypeDetailsVM>? onlinePaymentEntries)
        {
            if (onlinePaymentEntries == null || onlinePaymentEntries.Count == 0)
                return;

            await ValidateBankTransactionRange(onlinePaymentEntries.Select(x => new BankTransaction
            {
                AccountTitle = x.ChequeNumber?.Trim()?.ToUpper(),
                Amount = x.Amount,
                FromBank = x.FromBankName,
                ToBank = x.ToBankName,
                ReferenceNumber = x.TransactionId?.Trim()?.ToUpper(),
            }).ToList());
        }
        public async Task<int> ValidateBankTransactionRange(List<BankTransaction> bankTransactions)
        {
            foreach (var bankTransaction in bankTransactions)
            {
                var _existing = await _dbContext.BankTransactions
                                        .Where(x =>
                                        x.AccountTitle == bankTransaction.AccountTitle &&
                                        x.Amount == bankTransaction.Amount &&
                                        x.ReferenceNumber == bankTransaction.ReferenceNumber &&
                                        x.FromBank == bankTransaction.FromBank &&
                                        x.ToBank == bankTransaction.ToBank)
                                        .Include(x => x.Invoice)
                                        .Include(x => x.Invoice.Branch)
                                        .FirstOrDefaultAsync();

                if (_existing != null)
                {
                    throw new Exception($"SCAM ALERT! This Payment is already received against {_existing.Invoice.Type} - {_existing.Invoice.TransactionNumber} on Branch {_existing.Invoice.Branch.Name.Trim()} ");
                }
            }

            return 1;
        }
        public async Task<int> InsertBankTransactionRange(List<BankTransaction> bankTransactions)
        {
            foreach (var bankTransaction in bankTransactions)
            {
                var _existing = await _dbContext.BankTransactions
                                        .Where(x =>
                                        x.AccountTitle == bankTransaction.AccountTitle &&
                                        x.Amount == bankTransaction.Amount &&
                                        x.ReferenceNumber == bankTransaction.ReferenceNumber &&
                                        x.FromBank == bankTransaction.FromBank &&
                                        x.ToBank == bankTransaction.ToBank)
                                        .Include(x => x.Invoice)
                                        .Include(x => x.Invoice.Branch)
                                        .FirstOrDefaultAsync();

                if (_existing != null)
                {
                    throw new Exception($"SCAM ALERT! This Payment is already received against {_existing.Invoice.Type} - {_existing.Invoice.TransactionNumber} on Branch {_existing.Invoice.Branch.Name.Trim()} ");
                }
                else
                {
                    bankTransaction.CreationDate = DateTime.UtcNow;
                    bankTransaction.Status = (int)Status.Active;
                    _dbContext.BankTransactions.Add(bankTransaction);
                }
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task<int> InsertOrUpdateBankTransactionRange(List<BankTransaction> bankTransactions)
        {
            foreach (var bankTransaction in bankTransactions)
            {
                var _existing = await _dbContext.BankTransactions
                                        .Where(x =>
                                        x.AccountTitle == bankTransaction.AccountTitle &&
                                        x.Amount == bankTransaction.Amount &&
                                        x.ReferenceNumber == bankTransaction.ReferenceNumber &&
                                        x.FromBank == bankTransaction.FromBank &&
                                        x.ToBank == bankTransaction.ToBank)
                                        .Include(x => x.Invoice)
                                        .Include(x => x.Invoice.Branch)
                                        .FirstOrDefaultAsync();

                if (_existing != null)
                {
                    _existing.AccountTitle = bankTransaction.AccountTitle;
                    _existing.Amount = bankTransaction.Amount;
                    _existing.ReferenceNumber = bankTransaction.ReferenceNumber;
                    _existing.FromBank = bankTransaction.FromBank;
                    _existing.ToBank = bankTransaction.ToBank;
                    _existing.ModificationDate = DateTime.UtcNow;
                }
                else
                {
                    bankTransaction.CreationDate = DateTime.UtcNow;
                    bankTransaction.Status = (int)Status.Active;
                    _dbContext.BankTransactions.Add(bankTransaction);
                }
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task<int> UpdateBankTransaction(BankTransaction bankTransaction, int attachedTransactionId)
        {
            var _existing = await _dbContext.BankTransactions
                                        .FirstOrDefaultAsync(x => x.InvoiceId == attachedTransactionId);
            if (_existing == null)
                throw new Exception("Payment not found!");

            _existing.AccountTitle = bankTransaction.AccountTitle;
            _existing.Amount = bankTransaction.Amount;
            _existing.ReferenceNumber = bankTransaction.ReferenceNumber;
            _existing.FromBank = bankTransaction.FromBank;
            _existing.ToBank = bankTransaction.ToBank;
            _existing.ModificationDate = DateTime.UtcNow;
            _existing.ModifiedBy = UserSession.CUser();

            return await _dbContext.SaveChangesAsync();
        }
    }
}
