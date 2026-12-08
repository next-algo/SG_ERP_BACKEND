using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository.Complaint
{
    public interface IComplaintRepository
    {
        public Task<CustomerComplaint?> Insert(CustomerComplaint entity);
        public Task<CustomerComplaint?> Update(CustomerComplaint entity);
        public Task<CustomerComplaint?> GetById(int id);
        public Task<(IEnumerable<CustomerComplaint> List, int TotalCount)> GetAllComplaints(QueryParameters queryParameters);
        public Task<int[]> GetComplaintStatusCounts(QueryParameters queryParameters);
        public Task<(IEnumerable<RepeatComplaintVM> List, int TotalCount)> GetRepeatedComplaints(int? InvoiceNo, string? ItemCode, string? PhoneNumber);
        public Task<CustomerComplaint?> GetDetails(GetDetailsParameters queryParameters);
        public Task<List<dynamic>> TechnicianAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode);
        public Task<int> BackfillComplaintTypeLinks();
    }
}
