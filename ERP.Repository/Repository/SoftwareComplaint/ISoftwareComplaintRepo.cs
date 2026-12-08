using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ISoftwareComplaintRepo
    {
        public Task<string> GetTicketNumber();
        public Task<SoftwareComplaint?> Insert(SoftwareComplaint Entity);
        public Task<SoftwareComplaint?> Update(SoftwareComplaint Entity);
        public Task<dynamic> GetDetailsForDashboard(string UserName);
        public Task<dynamic> GetComplaints(ComplaintsQueryParameters QueryParameters);
    }
}
