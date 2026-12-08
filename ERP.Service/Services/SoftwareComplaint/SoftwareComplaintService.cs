using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service
{
    public class SoftwareComplaintService : ISoftwareComplaintService
    {
        private readonly ISoftwareComplaintRepo _softwareComplaintRepo;

        public SoftwareComplaintService(ISoftwareComplaintRepo softwareComplaintRepo)
        {
            _softwareComplaintRepo = softwareComplaintRepo;
        }

        public async Task<SoftwareComplaint?> Insert(SoftwareComplaint Entity)
        {
            return await _softwareComplaintRepo.Insert(Entity);
        }

        public async Task<SoftwareComplaint?> Update(SoftwareComplaint Entity)
        {
            return await _softwareComplaintRepo.Update(Entity);
        }

        public async Task<dynamic> GetDetailsForDashboard(string UserName)
        {
            return await _softwareComplaintRepo.GetDetailsForDashboard(UserName);
        }

        public async Task<dynamic> GetComplaints(ComplaintsQueryParameters QueryParameters)
        {
            return await _softwareComplaintRepo.GetComplaints(QueryParameters);
        }
    }
}
