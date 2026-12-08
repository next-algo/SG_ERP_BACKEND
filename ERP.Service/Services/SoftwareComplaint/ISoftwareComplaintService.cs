using ERP.Common;
using ERP.Repository;

namespace ERP.Service
{
    public interface ISoftwareComplaintService
    {
        public Task<SoftwareComplaint?> Insert(SoftwareComplaint Entity);
        public Task<SoftwareComplaint?> Update(SoftwareComplaint Entity);
        public Task<dynamic> GetDetailsForDashboard(string UserName);
        public Task<dynamic> GetComplaints(ComplaintsQueryParameters QueryParameters);
    }
}
