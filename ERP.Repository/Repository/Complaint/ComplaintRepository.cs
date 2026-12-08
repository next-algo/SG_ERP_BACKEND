using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
namespace ERP.Repository.Repository.Complaint
{
    public class ComplaintRepository : IComplaintRepository
    {
        private readonly DbContext _dbContext;

        public ComplaintRepository(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.CustomerComplaints
                                       .IgnoreQueryFilters()
                                       .Select(x => x.TransactionNumber)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.COMPLAINT_LENGTH);
        }

        /// <summary>
        /// Copies the legacy CustomerComplaints.ComplaintTypeId into the junction table so
        /// complaints raised before multi-select existed still report their complaint type.
        ///
        /// Safe to run repeatedly: a complaint already linked to its legacy type is skipped,
        /// so the job can stay on a schedule and keep catching complaints that older clients
        /// are still writing through the single-type path.
        /// </summary>
        /// <returns>Number of junction rows created by this run.</returns>
        public async Task<int> BackfillComplaintTypeLinks()
        {
            // Every link that physically exists, soft-deleted ones included. The junction is
            // keyed on (ComplaintId, ComplaintTypeId), so re-inserting a pair whose row was
            // only soft-deleted would fail on the primary key.
            var _existingLinks = (await _dbContext.ComplaintComplaintTypes
                                                  .IgnoreQueryFilters()
                                                  .Select(x => new { x.ComplaintId, x.ComplaintTypeId })
                                                  .ToListAsync())
                                                  .Select(x => (x.ComplaintId, x.ComplaintTypeId))
                                                  .ToHashSet();

            // Complaint types that still exist, so one complaint pointing at a removed type
            // cannot fail the whole batch on a foreign key violation.
            var _complaintTypeIds = (await _dbContext.BasicMaintenances
                                                     .IgnoreQueryFilters()
                                                     .Select(x => x.Id)
                                                     .ToListAsync())
                                                     .ToHashSet();

            // Soft-deleted complaints are included on purpose: the link is kept so restoring
            // a complaint later does not silently lose its complaint type.
            var _complaints = await _dbContext.CustomerComplaints
                                              .IgnoreQueryFilters()
                                              .Where(x => x.ComplaintTypeId != null)
                                              .Select(x => new { x.Id, ComplaintTypeId = x.ComplaintTypeId!.Value })
                                              .ToListAsync();

            foreach (var complaint in _complaints)
            {
                if (_existingLinks.Contains((complaint.Id, complaint.ComplaintTypeId)))
                    continue;

                if (!_complaintTypeIds.Contains(complaint.ComplaintTypeId))
                    continue;

                await _dbContext.ComplaintComplaintTypes.AddAsync(new ComplaintComplaintTypes
                {
                    ComplaintId = complaint.Id,
                    ComplaintTypeId = complaint.ComplaintTypeId,
                    CreationDate = DateTime.UtcNow,
                    CreatedBy = Constants.COMPLAINT_TYPE_BACKFILL_USER,
                    Status = (int)Status.Active
                });
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<CustomerComplaint?> Insert(CustomerComplaint entity)
        {
            entity.TransactionNumber = await GetNextCode();

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;

            var complaintTypeIds = entity.ComplaintTypes?.Select(x => x.Id).ToList() ?? new List<int>();

            entity.Branch = null;
            entity.Item = null;
            entity.Invoice = null;
            entity.Technician = null;


            entity.ComplaintTypes = await _dbContext.BasicMaintenances
                                                    .Where(x => complaintTypeIds.Contains(x.Id))
                                                    .ToListAsync();

            await _dbContext.CustomerComplaints.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.CustomerComplaints
                                   .Include(x => x.Branch)
                                   .Include(x => x.Invoice)
                                     .ThenInclude(x => x.Branch)
                                   .Include(x => x.Invoice)
                                     .ThenInclude(x => x.Transactions)
                                   .Include(x => x.Item)
                                   .Include(x => x.Technician)
                                   .Include(x => x.ComplaintTypes)
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<CustomerComplaint?> GetById(int id)
        {
            return await _dbContext.CustomerComplaints
                                   .AsNoTracking()
                                   .Include(x => x.Branch)
                                   .Include(x => x.Invoice)
                                   .Include(x => x.Item)
                                   .Include(x => x.Technician)
                                   .Include(x => x.ComplaintTypes)
                                   .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<CustomerComplaint?> Update(CustomerComplaint entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            //Status  ChangeLog Object
            ChangeLog statusChangeLog = new ChangeLog();


            var _existingEntity = await _dbContext.CustomerComplaints
                                                  .Include(x => x.ComplaintTypes)
                                                  .FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.Remarks, _existingEntity.Remarks, entity.Remarks, entity.Remarks, "Remarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.CustomerName = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerName, _existingEntity.CustomerName, entity.CustomerName, entity.CustomerName, "CustomerName", ref headerChangeLog, "", "HEADER");
            _existingEntity.CustomerAddress = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerAddress, _existingEntity.CustomerAddress, entity.CustomerAddress, entity.CustomerAddress, "CustomerAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.MobileNumber = _ValueComparison.IsUpdatedValue(_existingEntity.MobileNumber, _existingEntity.MobileNumber, entity.MobileNumber, entity.MobileNumber, "MobileNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.WhatsAppNumber = _ValueComparison.IsUpdatedValue(_existingEntity.WhatsAppNumber, _existingEntity.WhatsAppNumber, entity.WhatsAppNumber, entity.WhatsAppNumber, "WhatsAppNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.CustomerRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.CustomerRemarks, _existingEntity.CustomerRemarks, entity.CustomerRemarks, entity.CustomerRemarks, "CustomerRemarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.Source = _ValueComparison.IsUpdatedValue(_existingEntity.Source, _existingEntity.Source, entity.Source, entity.Source, "Source", ref headerChangeLog, "", "HEADER");
            _existingEntity.Location = _ValueComparison.IsUpdatedValue(_existingEntity.Location, _existingEntity.Location, entity.Location, entity.Location, "Location", ref headerChangeLog, "", "HEADER");


            _existingEntity.BranchCode = _ValueComparison.IsUpdatedValue(_existingEntity.BranchCode, _existingEntity.BranchCode, entity.BranchCode, entity.BranchCode, "BranchCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.IsInvoiceNumberAvailable = _ValueComparison.IsUpdatedValue(_existingEntity.IsInvoiceNumberAvailable, _existingEntity.IsInvoiceNumberAvailable, entity.IsInvoiceNumberAvailable, entity.IsInvoiceNumberAvailable, "IsInvoiceNumberAvailable", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvoiceId = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceId, _existingEntity.InvoiceId, entity.InvoiceId, entity.InvoiceId, "InvoiceId", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvoiceNo = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceNo, _existingEntity.InvoiceNo, entity.InvoiceNo, entity.InvoiceNo, "InvoiceNo", ref headerChangeLog, "", "HEADER");
            _existingEntity.InvoiceDate = _ValueComparison.IsUpdatedValue(_existingEntity.InvoiceDate, _existingEntity.InvoiceDate, entity.InvoiceDate, entity.InvoiceDate, "InvoiceDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.ItemCode = _ValueComparison.IsUpdatedValue(_existingEntity.ItemCode, _existingEntity.ItemCode, entity.ItemCode, entity.ItemCode, "ItemCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.SerialNumber = _ValueComparison.IsUpdatedValue(_existingEntity.SerialNumber, _existingEntity.SerialNumber, entity.SerialNumber, entity.SerialNumber, "SerialNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.Warranty = _ValueComparison.IsUpdatedValue(_existingEntity.Warranty, _existingEntity.Warranty, entity.Warranty, entity.Warranty, "Warranty", ref headerChangeLog, "", "HEADER");
            //_existingEntity.ComplaintTypes = _ValueComparison.IsUpdatedValue(_existingEntity.ComplaintTypes, _existingEntity.ComplaintTypeId, entity.ComplaintTypeId, entity.ComplaintTypeId, "ComplaintTypeId", ref headerChangeLog, "", "HEADER");
            if (entity.Chat != null)
                _existingEntity.Chat = entity.Chat;
            var newComplaintTypeIds = entity.ComplaintTypes.Select(x => x.Id).ToList();
            var newComplaintTypes = await _dbContext.BasicMaintenances.Where(x => newComplaintTypeIds.Contains(x.Id)).ToListAsync();

            _ValueComparison.CompareComplaintTypes(_existingEntity.ComplaintTypes, newComplaintTypes, ref headerChangeLog, "", "HEADER");

            _existingEntity.ComplaintTypes.Clear();

            foreach (var complaintType in newComplaintTypes)
            {
                _existingEntity.ComplaintTypes.Add(complaintType);
            }

            //_existingEntity.TechnicianId = _ValueComparison.IsUpdatedValue(_existingEntity.TechnicianId, _existingEntity.TechnicianId, entity.TechnicianId, entity.TechnicianId, "TechnicianId", ref headerChangeLog, "", "HEADER");

            var oldTechnicianName = await _dbContext.BasicMaintenances
                .Where(x => x.Id == _existingEntity.TechnicianId)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();

            var newTechnicianName = await _dbContext.BasicMaintenances
                .Where(x => x.Id == entity.TechnicianId)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();

            var technicianId = _ValueComparison.IsUpdatedValue(_existingEntity.TechnicianId?.ToString(), oldTechnicianName, entity.TechnicianId?.ToString(), newTechnicianName, "TechnicianId", ref headerChangeLog, "", "HEADER");

            _existingEntity.TechnicianId = int.TryParse(technicianId, out var parsedId) ? parsedId : null;

            _existingEntity.TechnicianRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.TechnicianRemarks, _existingEntity.TechnicianRemarks, entity.TechnicianRemarks, entity.TechnicianRemarks, "TechnicianRemarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.CompanyComplaintNumber = _ValueComparison.IsUpdatedValue(_existingEntity.CompanyComplaintNumber, _existingEntity.CompanyComplaintNumber, entity.CompanyComplaintNumber, entity.CompanyComplaintNumber, "CompanyComplaintNumber", ref headerChangeLog, "", "HEADER");


            _existingEntity.ForwardOn = _ValueComparison.IsUpdatedValue(_existingEntity.ForwardOn, _existingEntity.ForwardOn, entity.ForwardOn, entity.ForwardOn, "ForwardOn", ref headerChangeLog, "", "HEADER");
            _existingEntity.AttendedOn = _ValueComparison.IsUpdatedValue(_existingEntity.AttendedOn, _existingEntity.AttendedOn, entity.AttendedOn, entity.AttendedOn, "AttendedOn", ref headerChangeLog, "", "HEADER");
            _existingEntity.CompletedOn = _ValueComparison.IsUpdatedValue(_existingEntity.CompletedOn, _existingEntity.CompletedOn, entity.CompletedOn, entity.CompletedOn, "CompletedOn", ref headerChangeLog, "", "HEADER");


            _existingEntity.FollowUp1Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp1Date, _existingEntity.FollowUp1Date, entity.FollowUp1Date, entity.FollowUp1Date, "FollowUp1Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp1Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp1Remarks, _existingEntity.FollowUp1Remarks, entity.FollowUp1Remarks, entity.FollowUp1Remarks, "FollowUp1Remarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.FollowUp2Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp2Date, _existingEntity.FollowUp2Date, entity.FollowUp2Date, entity.FollowUp2Date, "FollowUp2Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp2Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp2Remarks, _existingEntity.FollowUp2Remarks, entity.FollowUp2Remarks, entity.FollowUp2Remarks, "FollowUp2Remarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.FollowUp3Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp3Date, _existingEntity.FollowUp3Date, entity.FollowUp3Date, entity.FollowUp3Date, "FollowUp3Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp3Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp3Remarks, _existingEntity.FollowUp3Remarks, entity.FollowUp3Remarks, entity.FollowUp3Remarks, "FollowUp3Remarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.FollowUp4Date = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp4Date, _existingEntity.FollowUp4Date, entity.FollowUp4Date, entity.FollowUp4Date, "FollowUp4Date", ref headerChangeLog, "", "HEADER");
            _existingEntity.FollowUp4Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.FollowUp4Remarks, _existingEntity.FollowUp4Remarks, entity.FollowUp4Remarks, entity.FollowUp4Remarks, "FollowUp4Remarks", ref headerChangeLog, "", "HEADER");


            _existingEntity.ComplaintStatus = _ValueComparison.IsUpdatedValue(_existingEntity.ComplaintStatus, _existingEntity.ComplaintStatus, entity.ComplaintStatus, entity.ComplaintStatus, "ComplaintStatus", ref statusChangeLog, "", "STATUS");
            _existingEntity.IsCustomerSatisfied = _ValueComparison.IsUpdatedValue(_existingEntity.IsCustomerSatisfied, _existingEntity.IsCustomerSatisfied, entity.IsCustomerSatisfied, entity.IsCustomerSatisfied, "IsCustomerSatisfied", ref headerChangeLog, "", "HEADER");


            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            //  Append statusChangeLog to StatusChangeLogs
            if (statusChangeLog.Details.Count > 0)
            {
                if (_existingEntity.StatusChangeLogs == null)
                    _existingEntity.StatusChangeLogs = new List<ChangeLog>();

                statusChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                statusChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.StatusChangeLogs.Add(statusChangeLog);
            }

            _dbContext.Entry(_existingEntity).State = EntityState.Modified;
            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.CustomerComplaints
                                   .Include(x => x.Branch)
                                   .Include(x => x.Invoice)
                                    .ThenInclude(x => x.Branch)
                                   .Include(x => x.Invoice)
                                    .ThenInclude(x => x.Transactions)
                                   .Include(x => x.Technician)
                                   .Include(x => x.ComplaintTypes)
                                   .Include(x => x.Item)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        /// <summary>
        /// True when a code sent by the UI is a real filter value. A caller that never
        /// sets the parameter reaches us as the literal "undefined"/"null" string, which
        /// would otherwise be treated as a code and silently filter every row out.
        /// </summary>
        private static bool IsRealFilterCode(string? code)
        {
            return !string.IsNullOrWhiteSpace(code)
                && !code.Equals("undefined", StringComparison.OrdinalIgnoreCase)
                && !code.Equals("null", StringComparison.OrdinalIgnoreCase)
                && code.ToUpper() != Constants.ALLDATA;
        }

        public async Task<(IEnumerable<CustomerComplaint> List, int TotalCount)> GetAllComplaints(QueryParameters queryParameters)
        {
            IQueryable<CustomerComplaint> _query = _dbContext.CustomerComplaints
            .WhereIf(queryParameters.BranchCode?.ToUpper() != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
            .WhereIf(IsRealFilterCode(queryParameters.ControlCode), x => queryParameters.ControlCode.Contains(x.Technician.Code!))
            .WhereIf(IsRealFilterCode(queryParameters.CategoryCode), x => queryParameters.CategoryCode.Contains(x.Item.CategoryCode!))
            .WhereIf(IsRealFilterCode(queryParameters.CompanyCode), x => queryParameters.CompanyCode.Contains(x.Item.CompanyCode!))
            .WhereIf(IsRealFilterCode(queryParameters.TypeCode), x => queryParameters.TypeCode.Contains(x.Item.TypeCode!))
            .WhereIf(IsRealFilterCode(queryParameters.CapacityCode), x => queryParameters.CapacityCode.Contains(x.Item.CapacityCode!))
            .WhereIf(queryParameters.ReportType?.ToUpper() != Constants.ALLDATA, x => queryParameters.ReportType.Contains(x.ComplaintStatus.Trim().ToUpper()))
            .Include(x => x.Branch)
            .Include(x => x.Invoice)
                .ThenInclude(x => x.Branch)
            .Include(x => x.Invoice)
                .ThenInclude(x => x.Transactions)
            .Include(x => x.Item)
            .Include(x => x.Technician)
            .Include(x => x.ComplaintTypes);


            if (!string.IsNullOrWhiteSpace(queryParameters.FilterDescription)
              && queryParameters.FilterDescription != Constants.ALLDATA
              && int.TryParse(queryParameters.FilterDescription, out int technicianId))
            {
                _query = _query.Where(x => x.TechnicianId == technicianId);
            }

            // =========================
            // Date Filtering
            // =========================

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _query = _query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>

                //Filter Grids and Search bars

                x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.CustomerName.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.MobileNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.Item.ItemDescription.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.Item.ItemCode.ToUpper().Contains(queryParameters.Search.ToUpper())
                );
            }
            var totalCount = await _query.CountAsync();

            var list = await _query
                 .Skip(queryParameters.Skip)
                 .Take(queryParameters.PageCount)
                 .AsNoTracking()
                 .ToListAsync();

            return (list, totalCount);
        }

        public async Task<int[]> GetComplaintStatusCounts(QueryParameters queryParameters)
        {
            IQueryable<CustomerComplaint> query = _dbContext.CustomerComplaints
            .WhereIf(IsRealFilterCode(queryParameters.ControlCode), x => queryParameters.ControlCode.Contains(x.Technician.Code!))
            .WhereIf(IsRealFilterCode(queryParameters.CategoryCode), x => queryParameters.CategoryCode.Contains(x.Item.CategoryCode!))
            .WhereIf(IsRealFilterCode(queryParameters.CompanyCode), x => queryParameters.CompanyCode.Contains(x.Item.CompanyCode!))
            .WhereIf(IsRealFilterCode(queryParameters.TypeCode), x => queryParameters.TypeCode.Contains(x.Item.TypeCode!))
            .WhereIf(IsRealFilterCode(queryParameters.CapacityCode), x => queryParameters.CapacityCode.Contains(x.Item.CapacityCode!))
            .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
            .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterDescription)
              && queryParameters.FilterDescription != Constants.ALLDATA
              && int.TryParse(queryParameters.FilterDescription, out int technicianId))
            {
                query = query.Where(x => x.TechnicianId == technicianId);
            }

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
                .GroupBy(x => x.ComplaintStatus)
                .Select(x => new
                {
                    Status = x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            var totalCount = counts.Sum(x => x.Count);

            int[] result = new int[10];

            result[0] = totalCount;

            foreach (var item in counts)
            {
                switch (item.Status)
                {
                    case COMPLAINT_STATUS.Pending:
                        result[1] = item.Count;
                        break;

                    case COMPLAINT_STATUS.Assigned:
                        result[2] = item.Count;
                        break;

                    case COMPLAINT_STATUS.OnTheWay:
                        result[3] = item.Count;
                        break;

                    case COMPLAINT_STATUS.Workshop:
                        result[4] = item.Count;
                        break;

                    case COMPLAINT_STATUS.PartsRequired:
                        result[5] = item.Count;
                        break;

                    case COMPLAINT_STATUS.OnHold:
                        result[6] = item.Count;
                        break;

                    case COMPLAINT_STATUS.Resolved:
                        result[7] = item.Count;
                        break;

                    case COMPLAINT_STATUS.Completed:
                        result[8] = item.Count;
                        break;

                    case COMPLAINT_STATUS.Cancelled:
                        result[9] = item.Count;
                        break;
                }
            }

            return result;
        }

        public async Task<(IEnumerable<RepeatComplaintVM> List, int TotalCount)> GetRepeatedComplaints(int? invoiceNo, string? itemCode, string? phoneNumber)
        {

            var splitMobileNumber = phoneNumber?
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .ToList();

            string? MobileNumber = splitMobileNumber?.FirstOrDefault()?.Trim();
            string? PH_For_Insertion = splitMobileNumber?.Count > 1 ? splitMobileNumber[1].Trim().ToUpper() : null;

            var query = _dbContext.CustomerComplaints
                .AsNoTracking()
                .WhereIf(invoiceNo != null && !string.IsNullOrEmpty(itemCode), x => x.InvoiceId == invoiceNo && x.ItemCode == itemCode)
                .WhereIf(MobileNumber != null && string.IsNullOrEmpty(itemCode), x => x.MobileNumber == MobileNumber);

            var totalCount = await query.CountAsync();



            if (PH_For_Insertion == "PH")
            {
                var ph = await query
                .Where(x => x.MobileNumber == MobileNumber)
                .OrderByDescending(x => x.TransactionDate)
                .Take(1)
                .Select(x => new RepeatComplaintVM
                {
                    CustomerName = x.CustomerName,
                    CustomerAddress = x.CustomerAddress,
                })

                .ToListAsync();
                return (ph, totalCount);
            }
            var list = await query
                .OrderByDescending(x => x.TransactionDate)
                .Select(x => new RepeatComplaintVM
                {
                    ComplaintNo = x.TransactionNumber,
                    Date = x.TransactionDate,
                    CustomerName = x.CustomerName,
                    MobileNumber = x.MobileNumber,
                    ProductComplaintType = string.Join(", ", x.ComplaintTypes.Select(ct => ct.Name)),
                    ComplaintStatus = x.ComplaintStatus,
                    Source = x.Source,
                    Location = x.Location ?? x.BranchCode,
                })
                .ToListAsync();

            return (list, totalCount);
        }

        public async Task<CustomerComplaint?> GetDetails(GetDetailsParameters queryParameters)
        {
            string transactionNumber = "";
            string maxTransactionNumber = "";

            CustomerComplaint? _complaint = null;

            IQueryable<CustomerComplaint> _query =
                       _dbContext.CustomerComplaints

                       .WhereIf(queryParameters.BranchCode != Constants.ALLDATA,
                       x => queryParameters.BranchCode.Contains(x.BranchCode))
                       .Include(x => x.Invoice)
                       //.ThenInclude(x => x.Branch)
                       .Include(x => x.Item)
                       .Include(x => x.Branch)
                       .Include(x => x.ComplaintTypes)
                       .Include(x => x.Technician);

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
                return new CustomerComplaint
                {
                    TransactionNumber = transactionNumber
                };
            }

            // =============================================
            // Upper Bound Check
            // =============================================

            if (transactionNumber == maxTransactionNumber && queryParameters.UpOrDown > 0)
            {
                return new CustomerComplaint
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

        public async Task<List<dynamic>> TechnicianAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int HoursGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var fromDate = FromDate.Date.AddHours(-_utcTimeOffset);
            var toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            List<dynamic> ageingReportList = new();

            List<dynamic> ageingReport = new();

            // =========================
            // Query Installations
            // =========================

            var complaints = await _dbContext.CustomerComplaints

                        .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode!))
                        .WhereIf(CompanyCode.ToUpper() != Constants.ALLDATA, x => CompanyCode.Contains(x.Item.CompanyCode!))
                        .WhereIf(CategoryCode.ToUpper() != Constants.ALLDATA, x => CategoryCode.Contains(x.Item.CategoryCode!))
                        .WhereIf(CapacityCode.ToUpper() != Constants.ALLDATA, x => CapacityCode.Contains(x.Item.CapacityCode!))
                        .WhereIf(TypeCode.ToUpper() != Constants.ALLDATA, x => TypeCode.Contains(x.Item.TypeCode!))
                        .Where(x => x.ForwardOn >= fromDate && x.ForwardOn < toDate)
                        .Where(x =>
                         //x.InstallerHeader != null &&
                         x.Technician != null)
                        .Include(x => x.Technician)
                        .ToListAsync();

            // =========================
            // Group Installer Wise
            // =========================

            var groupedtechnicians = complaints

                .GroupBy(x => new
                {
                    x.Technician.Code,
                    x.Technician.Name,
                });
            static bool IsCompleted(CustomerComplaint x) =>
                x.ComplaintStatus == COMPLAINT_STATUS.Completed;

            foreach (var technician in groupedtechnicians)
            {
                List<TechnicianAgeingReport> Ledgers = technician

                    .Select(x => new TechnicianAgeingReport
                    {
                        InstallerCode = technician.Key.Code,

                        InstallerName = technician.Key.Name,

                        TransactionNumber = x.TransactionNumber,

                        ForwardOn = x.ForwardOn?.AddHours(_utcTimeOffset),

                        CompletedOn = x.CompletedOn?.AddHours(_utcTimeOffset),

                        CreationDate = x.TransactionDate.AddHours(_utcTimeOffset),

                        ToDate = x.CompletedOn ?? ToDate,

                        Quantity = 1,

                        IsCompleted = IsCompleted(x)
                    })
                    .ToList();

                ageingReport.Add(new
                {
                    TechnicianCode = technician.Key.Code,

                    TechnicianName = technician.Key.Name,

                    TotalAmount = technician.Count(IsCompleted),

                    TotalComplaints = technician.Count(IsCompleted),

                    Ageing = _Converter.ConvertTechnicianToAgeingIndex(Ledgers, HoursGap)
                });
            }

            ageingReportList.Add(ageingReport);

            ageingReportList.Add(_Converter.GenerateRanges(HoursGap, 6));

            return ageingReportList;
        }
    }
}
