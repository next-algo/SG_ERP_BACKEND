using ERP.Common;
using ERP.Common.ViewModel.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface ILeaveService
    {
        public Task<LeaveVM> Insert(LeaveVM entity);
        public Task<LeaveVM> Update(LeaveVM entity);
        public Task<(IEnumerable<LeaveCountVM> List, int TotalCount)> GetAllLeaves(QueryParameters queryParameters);

        // ---------------- Employee self-service (ESS dashboard) ----------------
        public Task<LeaveApplyResultVM> Apply(LeaveApplyVM entity, string userId, string userRole);
        public Task<IEnumerable<LeaveVM>> GetMyLeaves(string userId, string userRole, int? year);
        public Task<List<LeaveTeamMemberVM>> GetTeamMembers(string userId, string userRole);
        public Task<IEnumerable<LeaveVM>> GetTeamLeaves(string userId, string userRole, int? year);

        // ---------------- Approval workflow (Leave Approvals inbox) ----------------
        public Task<(IEnumerable<LeaveVM> List, int TotalCount, int Pending)> GetPendingApprovals(string userId, string userRole, QueryParameters queryParameters);
        public Task<LeaveVM> Approve(LeaveActionVM action, string userId, string userRole);
        public Task<LeaveVM> Reject(LeaveActionVM action, string userId, string userRole);
        public Task<LeaveVM> Cancel(LeaveActionVM action, string userId, string userRole);
        public Task<LeaveVM> Delete(LeaveActionVM action, string userId, string userRole);
        public Task<List<LeaveBulkResultVM>> BulkApprove(LeaveActionVM action, string userId, string userRole);
        public Task<List<LeaveBulkResultVM>> BulkReject(LeaveActionVM action, string userId, string userRole);

        // ---------------- HR Leave Dashboard (Step 7) ----------------
        public Task<List<OnLeaveTodayVM>> GetOnLeaveToday(DateTime? date = null);
        public Task<List<DateTime>> GetChargeableLeaveDates(int masterEmployeeId, DateTime from, DateTime to);
        public Task<List<UpcomingLeaveVM>> GetUpcomingLeaves(int days);
    }
}
