using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Transactions;

namespace ERP.Repository.Repository
{
    public class BookedIncentiveHistoryRepo : IBookedIncentiveHistoryRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public BookedIncentiveHistoryRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<int> Insert(List<IncentiveHistory> IncentiveHistory)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _dbContext.IncentiveHistories.AddRangeAsync(IncentiveHistory);
                var _result = await _dbContext.SaveChangesAsync();
                scope.Complete(); // Commit the transaction

                return _result;
            }
        }

        public async Task<bool> IsSnapshotAdded(int HeaderId)
        {
            //Snapshot is scoped by the JV it was booked against, so a changed ToDate cannot orphan the old rows.
            return await _dbContext.IncentiveHistories
                                   .AnyAsync(x => x.HeaderId == HeaderId);
        }
        public async Task<List<IncentiveOfCompanyDetailVM>> GetAllRawData(int HeaderId)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.IncentiveHistories
                                   .Where(x => x.HeaderId == HeaderId)
                                   .OrderBy(x => x.Type)
                                   .Select(x => new IncentiveOfCompanyDetailVM
                                   {
                                       Id = x.Id,

                                       PurchaseField = x.PurchaseField,
                                       Date = x.Date.AddHours(_utcTimeOffset).Date,

                                       TransactionNumber = x.TransactionNumber,
                                       TransactionDate = x.TransactionDate.AddHours(_utcTimeOffset).Date,
                                       Type = x.Type,

                                       AccountCode = x.AccountCode,
                                       RefOrDO = x.RefOrDO,

                                       InvoiceNumber = x.InvoiceNumber,
                                       InvoiceDate = x.InvoiceDate,

                                       CompanyCode = x.Item.CompanyCode,
                                       CompanyName = x.Item.Company.Description,

                                       CategoryCode = x.Item.CategoryCode,
                                       CategoryName = x.Item.Category.Description,
                                       CategoryIncentiveAbbreviation = x.Item.Category.IncentiveAbbreviation,

                                       ItemCode = x.ItemCode,
                                       ItemDescription = x.Item.ItemDescription,

                                       Quantity = x.Quantity,

                                       PurchaseRatePerUnit = x.PurchaseRate,
                                       SaleRatePerUnit = x.SaleRate,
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

                                       SellOutIncentive = x.SellOutIncentive,
                                       SalesmanCommission = x.SalesmanCommission ?? 0,
                                   })
                                   .OrderBy(x => x.Type)
                                   .ThenBy(x => x.TransactionNumber)
                                   .ToListAsync();
        }

        /// <summary>
        /// Incentive Type of the booking JV against the column it was calculated from.
        /// Must stay in sync with the incentive types used while generating the JV in IncentiveService.
        /// </summary>
        private static readonly Dictionary<string, (Func<IncentiveHistory, double> Get, Action<IncentiveHistory, double> Set)> _incentiveColumns = new()
        {
            { "EPD",  (x => x.EarlyPaymentDiscount, (x, v) => x.EarlyPaymentDiscount = v) },
            { "REB",  (x => x.RebateDiscount,       (x, v) => x.RebateDiscount = v) },
            { "SLB",  (x => x.SlabDiscount,         (x, v) => x.SlabDiscount = v) },
            { "SPC",  (x => x.SpecialDiscount,      (x, v) => x.SpecialDiscount = v) },
            { "SLI",  (x => x.SellInIncentive,      (x, v) => x.SellInIncentive = v) },
            { "QTR",  (x => x.QuarterDiscount,      (x, v) => x.QuarterDiscount = v) },
            { "TUR",  (x => x.TourDiscount,         (x, v) => x.TourDiscount = v) },
            { "OTR1", (x => x.Other1,               (x, v) => x.Other1 = v) },
            { "OTR2", (x => x.Other2,               (x, v) => x.Other2 = v) },
            { "OTR3", (x => x.Other3,               (x, v) => x.Other3 = v) },
            { "OTR4", (x => x.Other4,               (x, v) => x.Other4 = v) },
            { "EXT",  (x => x.Other5,               (x, v) => x.Other5 = v) },
            { "ANL",  (x => x.AnnualIncentive,      (x, v) => x.AnnualIncentive = v) },
            { "SLO",  (x => x.SellOutIncentive,     (x, v) => x.SellOutIncentive = v) },
        };

        /// <summary>
        /// Pulls the snapshot back in line with the amounts that are actually booked in the incentive JV.
        /// The JV can be edited by hand from the Incentive JV module, and the reports read the snapshot,
        /// so without this the two drift apart - a zeroed JV would still be reported as booked and pending.
        /// To bring a zeroed month back, re-run Update JV from the Incentive Automation JV screen - that
        /// rebuilds the snapshot from the transactions again.
        /// </summary>
        public async Task<int> ResyncSnapshotWithJV(int HeaderId, string ModifiedBy)
        {
            var _header = await _dbContext.Headers
                                          .Include(x => x.Ledgers)
                                          .FirstOrDefaultAsync(x => x.Id == HeaderId &&
                                                                    x.Type == TransactionType.JVR &&
                                                                    x.SubType == TransactionSubType.IJV);

            //Not an incentive booking JV, nothing to keep in sync.
            if (_header == null)
                return 0;

            var _incentiveDebitCode = await _dbContext.Companies
                                                      .Where(x => x.Code == _header.TrnId)
                                                      .Select(x => x.IncentiveDebitCode)
                                                      .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(_incentiveDebitCode))
                return 0;

            var _snapshot = await _dbContext.IncentiveHistories
                                            .Include(x => x.Item)
                                            .ThenInclude(x => x.Category)
                                            .Where(x => x.HeaderId == HeaderId)
                                            .ToListAsync();

            if (_snapshot.Count == 0)
                return 0;

            //Amount booked per Incentive Category & Type. A reversal sits on the credit side of the same
            //account, so Debit - Credit gives the net amount that was booked for that combination.
            var _bookedInJV = _header.Ledgers
                                     .Where(x => x.AccountCode == _incentiveDebitCode)
                                     .GroupBy(x => (Category: x.IncentiveCategory ?? "", Type: x.IncentiveType ?? ""))
                                     .ToDictionary(x => x.Key, x => x.Sum(y => y.DebitAmount - y.CreditAmount));

            var _isSnapshotChanged = false;

            foreach (var column in _incentiveColumns)
            {
                //EPD is booked company wide (no category on the JV entry), every other type is booked category wise.
                var _groups = column.Key == "EPD"
                    ? _snapshot.GroupBy(x => string.Empty)
                    : _snapshot.GroupBy(x => x.Item?.Category?.IncentiveAbbreviation ?? "");

                foreach (var group in _groups)
                {
                    var _booked = _bookedInJV.TryGetValue((group.Key, column.Key), out var _amount) ? _amount : 0;
                    var _inSnapshot = group.Sum(x => GetSign(x.Type) * x.Quantity * column.Value.Get(x));

                    //Ledger amounts are stored rounded, so anything within a rupee is already in sync.
                    if (Math.Abs(_inSnapshot - _booked) < 1)
                        continue;

                    //No underlying rate to spread the booked amount over - leave the snapshot as it is.
                    if (_inSnapshot == 0)
                        continue;

                    var _factor = _booked / _inSnapshot;

                    foreach (var detail in group)
                    {
                        var _rate = column.Value.Get(detail);

                        if (_rate == 0)
                            continue;

                        column.Value.Set(detail, _rate * _factor);

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = ModifiedBy;

                        _isSnapshotChanged = true;
                    }
                }
            }

            if (!_isSnapshotChanged)
                return 0;

            return await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Purchase returns and sale returns reduce the booked incentive.
        /// </summary>
        private static int GetSign(string? Type)
        {
            return (Type == TransactionType.BIL || Type == TransactionType.INV) ? 1 : -1;
        }

        public async Task<List<IncentiveHistory>> Update(List<IncentiveHistory> IncentiveHistory, int HeaderId, string ModifiedBy)
        {
            List<ChangeLogDetail> ChangeLogInDetail = new();

            var _existingEntity = await _dbContext.IncentiveHistories
                                                  .Where(x => x.HeaderId == HeaderId)
                                                  .ToListAsync();

            if (_existingEntity == null)
                throw new Exception("Incentive History Not Found!");

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            // Check if the collection has been changed
            if (!_existingEntity.SequenceEqual(IncentiveHistory, new IncentiveHistoryComparer()))
            {
                //////                                    //////
                ///      Get all new or updated ledgers        ///
                //////                                    //////
                //Materialised up front - the loop below mutates the existing rows it is being compared against.
                var newOrUpdatedDetail = IncentiveHistory.Except(_existingEntity, new IncentiveHistoryComparer()).ToList();

                List<IncentiveHistory> _alreadyAddedDetails = new();
                _alreadyAddedDetails.AddRange(_existingEntity);

                // Add any new entities that were added to the collection
                // Update any entity that is updated in collection
                foreach (var detail in newOrUpdatedDetail)
                {
                    //Maintain Logs
                    //Matched on the source transaction - the snapshot Id is database generated, so a
                    //recalculated row coming in from the report never carries one.
                    var _existingDetail = _existingEntity.Where(x => x.TransactionId != null &&
                                                                     x.TransactionId == detail.TransactionId).FirstOrDefault();

                    //Update Existing Entity
                    if (_existingDetail != null)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.PurchaseField = _ValueComparison.IsUpdatedValue(_existingDetail.PurchaseField, _existingDetail.PurchaseField, detail.PurchaseField, detail.PurchaseField, "PurchaseField", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Date = _ValueComparison.IsUpdatedValue(_existingDetail.Date, _existingDetail.Date, detail.Date, detail.Date, "Date", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        //These four are compared by IncentiveHistoryComparer, so they have to be copied here as well -
                        //otherwise a row whose transaction date or number changed never matches the incoming one and
                        //gets dropped by the removal pass instead of being updated and logged.
                        _existingDetail.TransactionNumber = _ValueComparison.IsUpdatedValue(_existingDetail.TransactionNumber, _existingDetail.TransactionNumber, detail.TransactionNumber, detail.TransactionNumber, "TransactionNumber", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.TransactionDate = _ValueComparison.IsUpdatedValue(_existingDetail.TransactionDate, _existingDetail.TransactionDate, detail.TransactionDate, detail.TransactionDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Type = _ValueComparison.IsUpdatedValue(_existingDetail.Type, _existingDetail.Type, detail.Type, detail.Type, "Type", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.AccountCode = _ValueComparison.IsUpdatedValue(_existingDetail.AccountCode, _existingDetail.AccountCode, detail.AccountCode, detail.AccountCode, "AccountCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RefOrDO = _ValueComparison.IsUpdatedValue(_existingDetail.RefOrDO, _existingDetail.RefOrDO, detail.RefOrDO, detail.RefOrDO, "RefOrDO", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.InvoiceNumber = _ValueComparison.IsUpdatedValue(_existingDetail.InvoiceNumber, _existingDetail.InvoiceNumber, detail.InvoiceNumber, detail.InvoiceNumber, "InvoiceNumber", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.InvoiceDate = _ValueComparison.IsUpdatedValue(_existingDetail.InvoiceDate, _existingDetail.InvoiceDate, detail.InvoiceDate, detail.InvoiceDate, "InvoiceDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Quantity = _ValueComparison.IsUpdatedValue(_existingDetail.Quantity, _existingDetail.Quantity, detail.Quantity, detail.Quantity, "Quantity", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.PurchaseRate = _ValueComparison.IsUpdatedValue(_existingDetail.PurchaseRate, _existingDetail.PurchaseRate, detail.PurchaseRate, detail.PurchaseRate, "PurchaseRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SaleRate = _ValueComparison.IsUpdatedValue(_existingDetail.SaleRate, _existingDetail.SaleRate, detail.SaleRate, detail.SaleRate, "SaleRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.TaxAmount = _ValueComparison.IsUpdatedValue(_existingDetail.TaxAmount, _existingDetail.TaxAmount, detail.TaxAmount, detail.TaxAmount, "TaxAmount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.DiscountAmount = _ValueComparison.IsUpdatedValue(_existingDetail.DiscountAmount, _existingDetail.DiscountAmount, detail.DiscountAmount, detail.DiscountAmount, "DiscountAmount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.IncomeTax = _ValueComparison.IsUpdatedValue(_existingDetail.IncomeTax, _existingDetail.IncomeTax, detail.IncomeTax, detail.IncomeTax, "IncomeTax", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.EarlyPaymentDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.EarlyPaymentDiscount, _existingDetail.EarlyPaymentDiscount, detail.EarlyPaymentDiscount, detail.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RebateDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.RebateDiscount, _existingDetail.RebateDiscount, detail.RebateDiscount, detail.RebateDiscount, "RebateDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SpecialDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.SpecialDiscount, _existingDetail.SpecialDiscount, detail.SpecialDiscount, detail.SpecialDiscount, "SpecialDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SlabDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.SlabDiscount, _existingDetail.SlabDiscount, detail.SlabDiscount, detail.SlabDiscount, "SlabDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SellInIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.SellInIncentive, _existingDetail.SellInIncentive, detail.SellInIncentive, detail.SellInIncentive, "SellInIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.QuarterDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.QuarterDiscount, _existingDetail.QuarterDiscount, detail.QuarterDiscount, detail.QuarterDiscount, "QuarterDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.TourDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.TourDiscount, _existingDetail.TourDiscount, detail.TourDiscount, detail.TourDiscount, "TourDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other1 = _ValueComparison.IsUpdatedValue(_existingDetail.Other1, _existingDetail.Other1, detail.Other1, detail.Other1, "Other1", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other2 = _ValueComparison.IsUpdatedValue(_existingDetail.Other2, _existingDetail.Other2, detail.Other2, detail.Other2, "Other2", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other3 = _ValueComparison.IsUpdatedValue(_existingDetail.Other3, _existingDetail.Other3, detail.Other3, detail.Other3, "Other3", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other4 = _ValueComparison.IsUpdatedValue(_existingDetail.Other4, _existingDetail.Other4, detail.Other4, detail.Other4, "Other4", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other5 = _ValueComparison.IsUpdatedValue(_existingDetail.Other5, _existingDetail.Other5, detail.Other5, detail.Other5, "Other5", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.AnnualIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.AnnualIncentive, _existingDetail.AnnualIncentive, detail.AnnualIncentive, detail.AnnualIncentive, "AnnualIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SellOutIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.SellOutIncentive, _existingDetail.SellOutIncentive, detail.SellOutIncentive, detail.SellOutIncentive, "SellOutIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SalesmanCommission = _ValueComparison.IsUpdatedValue(_existingDetail.SalesmanCommission, _existingDetail.SalesmanCommission, detail.SalesmanCommission, detail.SalesmanCommission, "SalesmanCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingDetail.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.IncentiveHistories.Update(_existingDetail);
                    }
                    else //Add new Entity
                    {
                        detail.CreationDate = DateTime.UtcNow;
                        detail.CreatedBy = ModifiedBy;

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = ModifiedBy;

                        detail.Status = (int)Status.Active;
                        //New Id will automatically assign to it.
                        detail.Id = 0;

                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = ChangeLogType.ADD,
                            EntryType = "DETAIL"
                        });

                        _dbContext.IncentiveHistories.Add(detail);
                    }
                }

                // Remove any entities that were removed from the collection (HARD delete)
                // Driven by the source transaction, not by field equality - a row that merely changed its
                // values is handled by the update pass above and must not be deleted here.
                // Rows booked before TransactionId existed carry no key, so they are replaced by the fresh ones.
                var _incomingTransactions = IncentiveHistory.Where(x => x.TransactionId != null)
                                                            .Select(x => x.TransactionId)
                                                            .ToHashSet();

                foreach (var _detail in _existingEntity.Where(x => x.TransactionId == null ||
                                                                   !_incomingTransactions.Contains(x.TransactionId)).ToList())
                {
                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {_detail.ItemCode} is Removed.",
                        Type = ChangeLogType.DELETE,
                        EntryType = "DETAIL"
                    });

                    _dbContext.IncentiveHistories.Remove(_detail);
                }

                // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
            }

            // Save changes to the database
            var result = await _dbContext.SaveChangesAsync();

            return IncentiveHistory;
        }
    }
}
