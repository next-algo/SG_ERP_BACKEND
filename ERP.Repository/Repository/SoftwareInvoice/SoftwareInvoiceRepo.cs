using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class SoftwareInvoiceRepo : ISoftwareInvoiceRepo
    {
        private DbContext _dbContext;

        public SoftwareInvoiceRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<dynamic> GetInvoiceList(InvoiceQueryParameters queryParameters)
        {
            IQueryable<SoftwareInvoice> _allData = _dbContext.SoftwareInvoices
                                                    .WhereIf(queryParameters.InvoiceType != 0, x => x.InvoiceStatus == queryParameters.InvoiceType);


            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                queryParameters.Search = queryParameters.Search.ToLower();

                _allData = _allData.Where(x =>
                    x.InvoiceNumber.ToLower().Contains(queryParameters.Search.ToLower())
                );
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            var _result = await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return _result;
        }
        public async Task<SoftwareInvoiceAlert?> GetPendingInvoiceAlert()
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var today = DateTime.Now;

            var unpaidInvoices = await _dbContext.SoftwareInvoices
                .Where(x => x.InvoiceStatus == SoftwareInvoiceStatus.UNPAID)
                .Select(x => new
                {
                    x.InvoiceNumber,
                    Amount = (x.DueAmount - x.PaidAmount),
                    DaysRemaining = (x.DueDate.Value.AddHours(_utcTimeOffset).Date - today.Date).Days // Calculates the days difference
                })
                .ToListAsync();

            bool isSkipable = true;
            bool isClosed = false;

            if (unpaidInvoices.Any())
            {
                var message = "Dear Customer, the following invoice(s) are due soon:<br>";

                foreach (var invoice in unpaidInvoices)
                {
                    if (invoice.DaysRemaining > 0)
                    {
                        message += $"- Invoice {invoice.InvoiceNumber} will due in {invoice.DaysRemaining} day(s).<br>";

                        if (invoice.DaysRemaining <= 2)
                            isSkipable = false;
                    }
                    else if (invoice.DaysRemaining == 0)
                    {
                        message += $"- Invoice {invoice.InvoiceNumber} is due today.<br>";
                        isSkipable = false;
                    }
                    else // Overdue
                    {
                        message += $"- Invoice {invoice.InvoiceNumber} has overdue by {-invoice.DaysRemaining} day(s).<br>";
                        isSkipable = false;
                        isClosed = true;
                    }
                }

                message += "Please clear your dues promptly to avoid any interruption in your software services.";

                return new SoftwareInvoiceAlert
                {
                    Message = message,
                    IsSkipable = isSkipable,
                    IsClosed = isClosed
                };
            }

            return null;
        }
        public async Task<string?> GetInvoiceDueAlert()
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var today = DateTime.Now;

            var unpaidInvoices = await _dbContext.SoftwareInvoices
                .Where(x => x.InvoiceStatus == SoftwareInvoiceStatus.UNPAID)
                .Select(x => new
                {
                    x.InvoiceNumber,
                    Amount = (x.DueAmount - x.PaidAmount),
                    DaysRemaining = (x.DueDate.Value.AddHours(_utcTimeOffset).Date - today.Date).Days // Calculates the days difference
                })
                .ToListAsync();

            if (unpaidInvoices.Any())
            {
                return $"You have ({unpaidInvoices.Count}) invoice(s) currently unpaid with a total balance of Rs. {unpaidInvoices.Sum(x => x.Amount):#,0}";
            }

            return null;
        }
        public async Task<SoftwareInvoice> InsertInvoice(SoftwareInvoice Entity)
        {
            var _existingEntity = await _dbContext.SoftwareInvoices
                                                  .FirstOrDefaultAsync(x => x.InvoiceNumber == Entity.InvoiceNumber);

            if (_existingEntity != null)
            {
                throw new Exception("Invoice Already Exist!");
            }

            //For Audit Log
            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            Entity.Status = (int)Status.Active;

            _dbContext.SoftwareInvoices.Add(Entity);
            _dbContext.SaveChanges();

            return Entity;
        }
        public async Task<SoftwareInvoice> UpdateInvoice(SoftwareInvoice Entity)
        {
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.SoftwareInvoices
                                                  .FirstOrDefaultAsync(x => x.InvoiceNumber == Entity.InvoiceNumber);

            _existingEntity.InvoiceNumber = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceNumber, _existingEntity.InvoiceNumber, Entity.InvoiceNumber, Entity.InvoiceNumber, "InvoiceNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvoiceDate = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceDate, _existingEntity.InvoiceDate, Entity.InvoiceDate, Entity.InvoiceDate, "InvoiceDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.DueDate = _ValueComparison.IsUpdatedValue(_existingEntity.DueDate, _existingEntity.DueDate, Entity.DueDate, Entity.DueDate, "DueDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.Subject = _ValueComparison.IsUpdatedValue(_existingEntity.Subject, _existingEntity.Subject, Entity.Subject, Entity.Subject, "Subject", ref headerChangeLog, "", "HEADER");
            _existingEntity.PaymentMode = _ValueComparison.IsUpdatedValue(_existingEntity.PaymentMode, _existingEntity.PaymentMode, Entity.PaymentMode, Entity.PaymentMode, "PaymentMode", ref headerChangeLog, "", "HEADER");
            _existingEntity.DueAmount = _ValueComparison.IsUpdatedValue(_existingEntity.DueAmount, _existingEntity.DueAmount, Entity.DueAmount, Entity.DueAmount, "DueAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.PaidAmount = _ValueComparison.IsUpdatedValue(_existingEntity.PaidAmount, _existingEntity.PaidAmount, Entity.PaidAmount, Entity.PaidAmount, "PaidAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvoiceStatus = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceStatus, _existingEntity.InvoiceStatus, Entity.InvoiceStatus, Entity.InvoiceStatus, "InvoiceStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.Documents = _ValueComparison.IsUpdatedValue(_existingEntity.Documents, _existingEntity.Documents, Entity.Documents, Entity.Documents, "Documents", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.CUser();
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                _dbContext.SoftwareInvoices.Update(_existingEntity);
            }

            await _dbContext.SaveChangesAsync();

            return Entity;
        }
    }
}
