using AutoMapper;
using ERP.Common;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class SoftwareComplaintRepo : ISoftwareComplaintRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public SoftwareComplaintRepo(DbContext dbContext, IMapper mapper/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<string> GetTicketNumber()
        {
            var code = await _dbContext.SoftwareComplaints
                                       .IgnoreQueryFilters()
                                       .MaxAsync(x => x.TicketNumber);
            if (code != null)
            {
                var maxId = int.Parse(code);
                return (maxId + 1).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');
            }

            // In Case if there is not record available
            return Common.Constants.DEFAULT_TRANSACTION_NUMBER;
        }
        public async Task<SoftwareComplaint?> Insert(SoftwareComplaint Entity)
        {
            Entity.TicketNumber = await GetTicketNumber();
            //For Audit Log
            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            if (Entity.Type == TicketType.BUG)
                Entity.Status = (int)TicketStatus.Open;
            else
                Entity.Status = (int)TicketStatus.Pending_Approval;

            if (Entity.Type == TicketType.BUG)
                Entity.Priority = Priority.High;
            else
                Entity.Priority = Priority.Low;

            //Add to DB
            _dbContext.SoftwareComplaints.Add(Entity);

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
                    Entity.TicketNumber = await GetTicketNumber();
                }
            }
            #endregion

            if (_isAdded > 0)
            {
                var _updatedResult = await _dbContext.SoftwareComplaints
                      .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                      .SingleOrDefaultAsync(q => q.TicketNumber == Entity.TicketNumber);

                return (_updatedResult) == null ? new SoftwareComplaint() : _updatedResult;
            }

            return null;
        }
        public async Task<SoftwareComplaint?> Update(SoftwareComplaint Entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            var _existingEntity = await _dbContext.SoftwareComplaints
                                                  .FirstOrDefaultAsync(x => x.TicketNumber == Entity.TicketNumber);

            #region Error Handling
            //if (_existingEntity.Status == (int)TicketStatus.Closed || _existingEntity.Status == (int)TicketStatus.Complete)
            //    throw new Exception("You cannot Edit Closed or Completed Ticket!");

            if (Entity.Status == (int)TicketStatus.InProgress && Entity.Type != TicketType.BUG && string.IsNullOrEmpty(Entity.ApprovedBy?.Trim()))
                throw new Exception("You cannot start this ticket without approval!");
            #endregion

            if (_existingEntity == null)
            {
                throw new ArgumentException("The entity could not be found in the database.");
            }

            #region Header Updation
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();
            //Status Change Logs
            ChangeLog statusChangeLog = new ChangeLog();

            _existingEntity.Location = _ValueComparison.IsUpdatedValue(_existingEntity.Location, _existingEntity.Location, Entity.Location, Entity.Location, "Location", ref headerChangeLog, "", "HEADER");

            if (_existingEntity.Type != Entity.Type && _existingEntity.Type == TicketType.BUG)
                Entity.Status = (int)TicketStatus.Pending_Approval;

            if (_existingEntity.Priority != Entity.Priority && Entity.Type == TicketType.BUG)
                Entity.Priority = Priority.High;

            _existingEntity.Type = _ValueComparison.IsUpdatedValue(_existingEntity.Type, _existingEntity.Type, Entity.Type, Entity.Type, "Type", ref headerChangeLog, "", "HEADER");
            _existingEntity.Subject = _ValueComparison.IsUpdatedValue(_existingEntity.Subject, _existingEntity.Subject, Entity.Subject, Entity.Subject, "Subject", ref headerChangeLog, "", "HEADER");
            _existingEntity.Detail = _ValueComparison.IsUpdatedValue(_existingEntity.Detail, _existingEntity.Detail, Entity.Detail, Entity.Detail, "Detail", ref headerChangeLog, "", "HEADER");
            _existingEntity.ContactNumber = _ValueComparison.IsUpdatedValue(_existingEntity.ContactNumber, _existingEntity.ContactNumber, Entity.ContactNumber, Entity.ContactNumber, "ContactNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.Priority = _ValueComparison.IsUpdatedValue(_existingEntity.Priority, _existingEntity.Priority, Entity.Priority, Entity.Priority, "Priority", ref headerChangeLog, "", "HEADER");
            _existingEntity.AdminRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.AdminRemarks, _existingEntity.AdminRemarks, Entity.AdminRemarks, Entity.AdminRemarks, "AdminRemarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApprovedBy = _ValueComparison.IsUpdatedValue(_existingEntity.ApprovedBy, _existingEntity.ApprovedBy, Entity.ApprovedBy, Entity.ApprovedBy, "ApprovedBy", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApprovedRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.ApprovedRemarks, _existingEntity.ApprovedRemarks, Entity.ApprovedRemarks, Entity.ApprovedRemarks, "ApprovedRemarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApprovedDate = _ValueComparison.IsUpdatedValue(_existingEntity.ApprovedDate, _existingEntity.ApprovedDate, Entity.ApprovedDate, Entity.ApprovedDate, "ApprovedDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.Documents = Entity.Documents;
            _existingEntity.Chats = Entity.Chats;

            if (_existingEntity.Status != Entity.Status && Entity.Status == (int)TicketStatus.InProgress)
                _existingEntity.StartDate = DateTime.UtcNow;

            if (_existingEntity.Status != Entity.Status && (Entity.Status == (int)TicketStatus.Closed || Entity.Status == (int)TicketStatus.Complete))
                _existingEntity.CloseDate = DateTime.UtcNow;

            _existingEntity.InternalRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.InternalRemarks, _existingEntity.InternalRemarks, Entity.InternalRemarks, Entity.InternalRemarks, "InternalRemarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.CUser();
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref statusChangeLog, "", "STATUS");

            #endregion

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
            }

            // Append statusChangeLog to ChangeLogs
            if (statusChangeLog.Details.Count > 0)
            {
                if (_existingEntity.StatusChangeLogs == null)
                    _existingEntity.StatusChangeLogs = new List<ChangeLog>();

                statusChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.StatusChangeLogs.Add(statusChangeLog);

                ChangeLogInHeader.AddRange(statusChangeLog.Details);
            }

            _dbContext.SoftwareComplaints.Update(_existingEntity);
            // Save changes to the database
            var result = await _dbContext.SaveChangesAsync();

            if (result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);
            }

            var _updatedResult = await _dbContext.SoftwareComplaints
                     .AsNoTracking() // As no tracking is very important here, it will generate new query to db.
                     .SingleOrDefaultAsync(q => q.TicketNumber == Entity.TicketNumber);

            return (_updatedResult) == null ? new SoftwareComplaint() : _updatedResult;
        }

        public async Task<dynamic> GetDetailsForDashboard(string UserName)
        {
            var Open_InProgress_Tickets = await _dbContext.SoftwareComplaints
                .Where(x => x.CreatedBy.ToUpper() == UserName.ToUpper() && (x.Status == (int)TicketStatus.Open || x.Status == (int)TicketStatus.InProgress))
                .OrderByDescending(x => x.CreationDate)
                .ToListAsync();

            var Completed_Closed_Tickets = await _dbContext.SoftwareComplaints
                .Where(x => x.CreatedBy.ToUpper() == UserName.ToUpper() && (x.Status == (int)TicketStatus.Complete || x.Status == (int)TicketStatus.Closed))
                .OrderByDescending(x => x.CreationDate)
                .Take(100)
                .ToListAsync();

            var Awaiting_Tickets = await _dbContext.SoftwareComplaints
                .Where(x => x.CreatedBy.ToUpper() == UserName.ToUpper() && (x.Status == (int)TicketStatus.Awaiting))
                .OrderByDescending(x => x.CreationDate)
                .ToListAsync();

            var Pending_Tickets = await _dbContext.SoftwareComplaints
                .Where(x => x.CreatedBy.ToUpper() == UserName.ToUpper() && (x.Status == (int)TicketStatus.Pending_Approval))
                .OrderByDescending(x => x.CreationDate)
                .ToListAsync();

            var FutureTask_Tickets = await _dbContext.SoftwareComplaints
               .Where(x => x.CreatedBy.ToUpper() == UserName.ToUpper() && (x.Status == (int)TicketStatus.Future_Task))
               .OrderByDescending(x => x.CreationDate)
               .ToListAsync();

            var Testing_Tickets = await _dbContext.SoftwareComplaints
               .Where(x => x.CreatedBy.ToUpper() == UserName.ToUpper() && (x.Status == (int)TicketStatus.Testing))
               .OrderByDescending(x => x.CreationDate)
               .ToListAsync();

            return new
            {
                total_open_InProgress_Tickets = Open_InProgress_Tickets.Count,
                total_completed_Closed_Tickets = Completed_Closed_Tickets.Count,
                total_awaiting_Tickets = Awaiting_Tickets.Count,
                total_pending_Tickets = Pending_Tickets.Count,
                total_future_Task_Tickets = FutureTask_Tickets.Count,
                total_testing_Tickets = Testing_Tickets.Count,
                Open_InProgress_Tickets,
                Completed_Closed_Tickets,
                Awaiting_Tickets,
                Pending_Tickets,
                FutureTask_Tickets,
                Testing_Tickets,
            };
        }

        public async Task<dynamic> GetComplaints(ComplaintsQueryParameters QueryParameters)
        {
            var _result = await _dbContext.SoftwareComplaints
                .WhereIf(QueryParameters.AllowDate == true, x => x.CreationDate.Date >= QueryParameters.From.Value.Date && x.CreationDate.Date <= QueryParameters.To.Value.Date)
                .WhereIf(QueryParameters.Status.ToUpper() != Constants.ALLDATA, x => QueryParameters.Status.Contains(x.Status.ToString() ?? "0"))
                .WhereIf(QueryParameters.Priority.ToUpper() != Constants.ALLDATA, x => QueryParameters.Priority.Contains(x.Priority.ToString() ?? "0"))
                .WhereIf(QueryParameters.Type.ToUpper() != Constants.ALLDATA, x => QueryParameters.Type.Contains(x.Type))
                .WhereIf(QueryParameters.Search.ToUpper() != Constants.ALLDATA, x => x.TicketNumber.Contains(QueryParameters.Search) || x.CreatedBy.ToUpper().Contains(QueryParameters.Search.ToUpper()) || x.Subject!.ToUpper().Contains(QueryParameters.Search.ToUpper()))
                .OrderBy(x => x.TicketNumber)
                .ThenBy(x => x.Priority)
                .ToListAsync();

            return new
            {
                Result = _result,
                TotalOpen = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Open).CountAsync(),
                TotalInProgress = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.InProgress).CountAsync(),
                TotalComplete = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Complete).CountAsync(),
                TotalClosed = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Closed).CountAsync(),
                TotalAwaiting = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Awaiting).CountAsync(),
                TotalPending_Approval = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Pending_Approval).CountAsync(),
                TotalFutureTask = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Future_Task).CountAsync(),
                TotalTesting = await _dbContext.SoftwareComplaints.Where(x => x.Status == (int)TicketStatus.Testing).CountAsync(),
            };
        }

    }
}
