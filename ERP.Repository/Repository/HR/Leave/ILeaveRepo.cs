using ERP.Common;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository
{
    public interface ILeaveRepo
    {
        public Task<Leave?> Insert(Leave entity);
        public Task<Leave?> Update(Leave entity);
        public Task<int?> ResolveLeaveTypeIdByName(string? typeName);
        public Task<List<DateTime>> GetChargeableLeaveDates(int masterEmployeeId, DateTime from, DateTime to);
        public Task<(IEnumerable<Leave> List, int TotalCount, int All, int Pending, int Approved, int PartiallyApproved, int Rejected, int Cancelled)> GetAllLeaves(QueryParameters queryParameters);

        // ---------------- Employee self-service (ESS dashboard) ----------------
        public Task<LeaveApplyResultVM> Apply(int masterEmployeeId, LeaveApplyVM vm);
        public Task<IEnumerable<Leave>> GetMyLeaves(int masterEmployeeId, int? year);
        public Task<List<LeaveTeamMemberVM>> GetTeamMembers(int headMasterEmployeeId);
        public Task<IEnumerable<Leave>> GetTeamLeaves(int headMasterEmployeeId, int? year);

        // ---------------- Approval workflow (Leave Approvals inbox) ----------------
        public Task<(int? MasterEmployeeId, bool IsHrRole)> GetCallerIdentity(string userId, string userRole);
        public Task<(IEnumerable<Leave> List, int TotalCount, int Pending)> GetPendingApprovals(int? approverMasterEmployeeId, bool isHrRole, QueryParameters queryParameters);
        public Task<Leave?> Approve(int leaveId, List<DateTime> approvedDates, string? remarks, int? actorMasterEmployeeId, bool isHrRole, string? actedBy, bool payBeyondMonthlyLimit = false);
        public Task<Leave?> Reject(int leaveId, string rejectionReason, int? actorMasterEmployeeId, bool isHrRole, string? actedBy);
        public Task<Leave?> Cancel(int leaveId, int? actorMasterEmployeeId, bool isHrRole, string? actedBy);
        public Task<Leave?> Delete(int leaveId, int? actorMasterEmployeeId, bool isHrRole, string? actedBy);
        public Task<List<DateTime>> GetPendingDates(int leaveId);
        public void DiscardTrackedChanges();

        // ---------------- HR Leave Dashboard (Step 7) ----------------
        public Task<List<OnLeaveTodayVM>> GetOnLeaveToday(DateTime? date = null);
        public Task<List<UpcomingLeaveVM>> GetUpcomingLeaves(int days = 7);
    }
}
