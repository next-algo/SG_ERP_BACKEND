using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public class LeaveService : ILeaveService
    {
        private readonly IMapper _mapper;
        private readonly ILeaveRepo _leaveRepo;

        public LeaveService(IMapper _mapper, ILeaveRepo _leaveRepo)
        {
            this._mapper = _mapper;
            this._leaveRepo = _leaveRepo;
        }

        public async Task<LeaveVM> Insert(LeaveVM entity)
        {
            var _Entity = _mapper.Map<Leave>(entity);

            _Entity.CreatedBy = entity.UserName;

            // Legacy bridge: old screens send the type as an enum-name string instead of
            // LeaveTypeId — resolve it against the LeaveType master by name.
            if (_Entity.LeaveTypeId == null && !string.IsNullOrWhiteSpace(entity.Type))
                _Entity.LeaveTypeId = await _leaveRepo.ResolveLeaveTypeIdByName(entity.Type);

            return _mapper.Map<LeaveVM>(await _leaveRepo.Insert(_Entity));
        }

        public async Task<LeaveVM> Update(LeaveVM entity)
        {
            var _Entity = _mapper.Map<Leave>(entity);

            _Entity.ModifiedBy = entity.UserName;

            // Legacy bridge (same as Insert): old screens send the type as a name string,
            // not LeaveTypeId — without this the update would null the type out.
            if (_Entity.LeaveTypeId == null && !string.IsNullOrWhiteSpace(entity.Type))
                _Entity.LeaveTypeId = await _leaveRepo.ResolveLeaveTypeIdByName(entity.Type);

            return _mapper.Map<LeaveVM>(await _leaveRepo.Update(_Entity));
        }

        // ---------------- Employee self-service (ESS dashboard) ----------------

        public async Task<LeaveApplyResultVM> Apply(LeaveApplyVM entity, string userId, string userRole)
        {
            var (masterEmployeeId, _) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            if (!masterEmployeeId.HasValue)
                throw new Exception("Your user account is not linked to an employee — ask HR to link it (User → Unique Employee ID).");

            // Own request — the normal ESS path.
            var _forId = entity.ForMasterEmployeeId;
            if (!_forId.HasValue || _forId.Value == masterEmployeeId.Value)
                return await _leaveRepo.Apply(masterEmployeeId.Value, entity);

            // A head applying for a direct report (who has no login): only their own team.
            var _team = await _leaveRepo.GetTeamMembers(masterEmployeeId.Value);
            if (!_team.Any(x => x.MasterEmployeeId == _forId.Value))
                throw new Exception("You can only apply for your own team members.");

            var _result = await _leaveRepo.Apply(_forId.Value, entity);

            // The head is this request's approver, so their submission is their approval —
            // all days at once. A backdated request routed to HR stays pending for HR.
            if (_result.Saved && _result.LeaveId.HasValue && _result.ApproverEmployeeId == masterEmployeeId.Value)
            {
                try
                {
                    await _leaveRepo.Approve(_result.LeaveId.Value, _result.Days.Select(d => d.Date).ToList(),
                        "Applied by the head on the employee's behalf", masterEmployeeId.Value, false, entity.UserName);
                    _result.AutoApproved = true;
                }
                catch (Exception ex)
                {
                    // Saved either way — it then waits in the head's Leave Approvals like any request.
                    _result.Notes.Add("Saved, but it could not be approved automatically (" + ex.Message + "). Approve it from Leave Approvals.");
                }
            }
            return _result;
        }

        public async Task<List<LeaveTeamMemberVM>> GetTeamMembers(string userId, string userRole)
        {
            var (masterEmployeeId, _) = await _leaveRepo.GetCallerIdentity(userId, userRole);
            return masterEmployeeId.HasValue ? await _leaveRepo.GetTeamMembers(masterEmployeeId.Value) : new List<LeaveTeamMemberVM>();
        }

        public async Task<IEnumerable<LeaveVM>> GetTeamLeaves(string userId, string userRole, int? year)
        {
            var (masterEmployeeId, _) = await _leaveRepo.GetCallerIdentity(userId, userRole);
            if (!masterEmployeeId.HasValue)
                return Enumerable.Empty<LeaveVM>();

            return _mapper.Map<IEnumerable<LeaveVM>>(await _leaveRepo.GetTeamLeaves(masterEmployeeId.Value, year));
        }

        public async Task<IEnumerable<LeaveVM>> GetMyLeaves(string userId, string userRole, int? year)
        {
            var (masterEmployeeId, _) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            if (!masterEmployeeId.HasValue)
                throw new Exception("Your user account is not linked to an employee — ask HR to link it (User → Unique Employee ID).");

            return _mapper.Map<IEnumerable<LeaveVM>>(await _leaveRepo.GetMyLeaves(masterEmployeeId.Value, year));
        }

        // ---------------- Approval workflow (Leave Approvals inbox) ----------------

        public async Task<(IEnumerable<LeaveVM> List, int TotalCount, int Pending)> GetPendingApprovals(string userId, string userRole, QueryParameters queryParameters)
        {
            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            var (list, totalCount, pending) = await _leaveRepo.GetPendingApprovals(masterEmployeeId, isHr, queryParameters);

            return (_mapper.Map<IEnumerable<LeaveVM>>(list), totalCount, pending);
        }

        public async Task<LeaveVM> Approve(LeaveActionVM action, string userId, string userRole)
        {
            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            return _mapper.Map<LeaveVM>(await _leaveRepo.Approve(
                action.Id, action.ApprovedDates ?? new List<DateTime>(), action.Remarks, masterEmployeeId, isHr, action.UserName,
                action.PayBeyondMonthlyLimit));
        }

        public async Task<LeaveVM> Reject(LeaveActionVM action, string userId, string userRole)
        {
            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            return _mapper.Map<LeaveVM>(await _leaveRepo.Reject(
                action.Id, action.Remarks ?? "", masterEmployeeId, isHr, action.UserName));
        }

        public async Task<LeaveVM> Cancel(LeaveActionVM action, string userId, string userRole)
        {
            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            return _mapper.Map<LeaveVM>(await _leaveRepo.Cancel(
                action.Id, masterEmployeeId, isHr, action.UserName));
        }

        public async Task<LeaveVM> Delete(LeaveActionVM action, string userId, string userRole)
        {
            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            return _mapper.Map<LeaveVM>(await _leaveRepo.Delete(
                action.Id, masterEmployeeId, isHr, action.UserName));
        }

        // Most requests one bulk call may carry — keeps a single call short.
        private const int BulkLimit = 200;

        /// <summary>
        /// Approve many requests at once — every pending day of each. Runs the same Approve as
        /// the review popup (paid/unpaid pricing, monthly limit, ledger debit, attendance stamp),
        /// one request at a time, so a failure only skips that request.
        /// </summary>
        public async Task<List<LeaveBulkResultVM>> BulkApprove(LeaveActionVM action, string userId, string userRole)
        {
            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            return await RunBulk(action, async id => await _leaveRepo.Approve(
                id, await _leaveRepo.GetPendingDates(id), action.Remarks, masterEmployeeId, isHr, action.UserName,
                action.PayBeyondMonthlyLimit));
        }

        /// <summary>Reject many requests at once with one reason (mandatory).</summary>
        public async Task<List<LeaveBulkResultVM>> BulkReject(LeaveActionVM action, string userId, string userRole)
        {
            if (string.IsNullOrWhiteSpace(action.Remarks))
                throw new Exception("Rejection reason is required!");

            var (masterEmployeeId, isHr) = await _leaveRepo.GetCallerIdentity(userId, userRole);

            return await RunBulk(action, async id => await _leaveRepo.Reject(
                id, action.Remarks!, masterEmployeeId, isHr, action.UserName));
        }

        private async Task<List<LeaveBulkResultVM>> RunBulk(LeaveActionVM action, Func<int, Task<Leave?>> act)
        {
            var _ids = (action.Ids ?? new List<int>()).Distinct().ToList();

            if (_ids.Count == 0)
                throw new Exception("No leave requests selected!");

            if (_ids.Count > BulkLimit)
                throw new Exception($"Select at most {BulkLimit} requests at a time.");

            var _results = new List<LeaveBulkResultVM>();

            foreach (var id in _ids)
            {
                try
                {
                    var _leave = await act(id);
                    _results.Add(new LeaveBulkResultVM { Id = id, Success = true, Leave = _mapper.Map<LeaveVM>(_leave) });
                }
                catch (Exception ex)
                {
                    _leaveRepo.DiscardTrackedChanges();
                    _results.Add(new LeaveBulkResultVM { Id = id, Success = false, Message = ex.Message });
                }
            }

            return _results;
        }

        public async Task<(IEnumerable<LeaveCountVM> List, int TotalCount)> GetAllLeaves(QueryParameters queryParameters)
        {
            var result = await _leaveRepo.GetAllLeaves(queryParameters);

            var response = new List<LeaveCountVM>
            {
                new LeaveCountVM
                {
                    All = result.All,
                    Pending = result.Pending,
                    Approved = result.Approved,
                    PartiallyApproved = result.PartiallyApproved,
                    Rejected = result.Rejected,
                    Cancelled = result.Cancelled,
                    Leave = _mapper.Map<List<LeaveVM>>(result.List)
                }
            };

            return (response, result.TotalCount);
        }

        // ---------------- HR Leave Dashboard (Step 7) ----------------

        public async Task<List<OnLeaveTodayVM>> GetOnLeaveToday(DateTime? date = null)
        {
            return await _leaveRepo.GetOnLeaveToday(date);
        }

        public async Task<List<DateTime>> GetChargeableLeaveDates(int masterEmployeeId, DateTime from, DateTime to)
        {
            return await _leaveRepo.GetChargeableLeaveDates(masterEmployeeId, from, to);
        }

        public async Task<List<UpcomingLeaveVM>> GetUpcomingLeaves(int days)
        {
            return await _leaveRepo.GetUpcomingLeaves(days);
        }
    }
}
