using ERP.Common;
using ERP.Common.ViewModel.HR;

namespace ERP.Service.Services.HR
{
    public interface ILeaveTypeService
    {
        Task<LeaveTypeVM> Insert(LeaveTypeVM entity);
        Task<LeaveTypeVM> Update(LeaveTypeVM entity);
        Task<(IEnumerable<LeaveTypeCountVM> List, int TotalCount)> GetAllLeaveTypes(QueryParameters queryParameters);
        Task<IEnumerable<LeaveTypeVM>> GetActiveLeaveTypes();
    }
}
