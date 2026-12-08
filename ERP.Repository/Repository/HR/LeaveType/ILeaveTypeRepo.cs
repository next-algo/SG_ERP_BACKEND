using ERP.Common;
using ERP.Repository.Model.Domain.HR;

namespace ERP.Repository
{
    public interface ILeaveTypeRepo
    {
        Task<LeaveType?> Insert(LeaveType entity);
        Task<LeaveType?> Update(LeaveType entity);
        Task<(IEnumerable<LeaveType> List, int TotalCount, int All, int Active, int Inactive)> GetAllLeaveTypes(QueryParameters queryParameters);
        Task<IEnumerable<LeaveType>> GetActiveLeaveTypes();
    }
}
