using ERP.Common;

namespace ERP.Service.Services.Complaint
{
    public interface IComplaintService
    {
        public Task<ComplaintVM> Insert(ComplaintVM entity);
        public Task<ComplaintVM> Update(ComplaintVM entity);
        public Task<ERP.Repository.WhatsappMessageLog> SendWhatsappMessage(int id, string? userName);
        public Task<(IEnumerable<ComplaintVM> List, int TotalCount)> GetAllComplaints(QueryParameters queryParameters);
        public Task<ComplaintVM?> GetDetails(GetDetailsParameters queryParameters);
        public Task<int[]> GetComplaintStatusCounts(QueryParameters queryParameters);
        public Task<(IEnumerable<RepeatComplaintVM> List, int TotalCount)> GetRepeatedComplaints(int? invoiceNo, string? itemCode, string? phoneNumber);
        public Task<List<dynamic>> TechnicianAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode);
        public Task<int> BackfillComplaintTypeLinks();
    }
}
