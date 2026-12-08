using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository.Repository
{
    public class BankAlfalahQRRepo : IBankAlfalahQRRepo
    {
        private readonly DbContext _dbContext;

        public BankAlfalahQRRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>The same STAN already accepted once - the payment is recorded, so it is not stored twice.</summary>
        public async Task<bool> IsAlreadyAccepted(string stan)
        {
            return await _dbContext.BankQRNotifications
                                   .AnyAsync(x => x.STAN == stan && x.ResponseCode == BAFL_QR.CODE_SUCCESS);
        }

        /// <summary>Only installment accounts carry a QR, so the Reference ID must land on one of them.</summary>
        public async Task<bool> InstallmentAccountExists(string branchCode, string accountCode)
        {
            return await _dbContext.Masters
                                   .AnyAsync(x => x.BranchCode == branchCode && x.AccountCode == accountCode &&
                                                  x.AccountCode.StartsWith(SaleCode.Installment));
        }

        public async Task Insert(BankQRNotification notification)
        {
            await _dbContext.BankQRNotifications.AddAsync(notification);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Utilities → Alfa QR Payments. Dates are Pakistan days (the rows are stored in UTC). The
        /// totals cover the whole range, so switching the status filter does not change them.
        /// </summary>
        public async Task<BankQrPaymentListVM> GetPayments(BankQrPaymentQueryVM query)
        {
            var _offset = _DateTime.GetUTCOffset();
            var _from = query.From.Date.AddHours(-_offset);
            var _to = query.To.Date.AddDays(1).AddHours(-_offset);
            var _search = (query.Search ?? "").Trim().ToUpper();
            var _status = (query.Status ?? Constants.ALLDATA).Trim().ToUpper();

            var _inRange = _dbContext.BankQRNotifications.AsNoTracking()
                                     .Where(x => x.CreationDate >= _from && x.CreationDate < _to);

            var _result = new BankQrPaymentListVM();

            var _totals = await _inRange
                                .GroupBy(x => x.ProcessingStatus)
                                .Select(g => new { Status = g.Key, Count = g.Count(), Amount = g.Sum(x => x.Amount) })
                                .ToListAsync();

            foreach (var t in _totals)
            {
                if (t.Status == BAFL_QR.RECEIVED) { _result.ReceivedCount = t.Count; _result.ReceivedAmount = t.Amount; }
                if (t.Status == BAFL_QR.UNMATCHED) { _result.UnmatchedCount = t.Count; _result.UnmatchedAmount = t.Amount; }
                if (t.Status == BAFL_QR.REJECTED) { _result.RejectedCount = t.Count; _result.RejectedAmount = t.Amount; }
            }

            _result.Rows = await _inRange
                                .WhereIf(_status != Constants.ALLDATA, x => x.ProcessingStatus == _status)
                                .WhereIf(_search != "", x => (x.STAN ?? "").ToUpper().Contains(_search) ||
                                                             (x.OrderID ?? "").ToUpper().Contains(_search) ||
                                                             (x.AccountCode ?? "").ToUpper().Contains(_search))
                                .OrderByDescending(x => x.Id)
                                .Select(x => new BankQrPaymentVM
                                {
                                    Id = x.Id,
                                    ReceivedAt = x.CreationDate,
                                    STAN = x.STAN,
                                    OrderID = x.OrderID,
                                    BranchCode = x.BranchCode,
                                    BranchName = _dbContext.Branches.Where(b => b.Code == x.BranchCode).Select(b => b.Name).FirstOrDefault(),
                                    AccountCode = x.AccountCode,
                                    CustomerName = _dbContext.Masters.Where(m => m.BranchCode == x.BranchCode && m.AccountCode == x.AccountCode)
                                                                     .Select(m => m.AccountDescription).FirstOrDefault(),
                                    Amount = x.Amount,
                                    ProcessingStatus = x.ProcessingStatus,
                                    ResponseCode = x.ResponseCode,
                                    ResponseDescription = x.ResponseDescription,
                                    TerminalID = x.TerminalID,
                                    RemoteIp = x.RemoteIp,
                                })
                                .ToListAsync();

            return _result;
        }
    }
}
