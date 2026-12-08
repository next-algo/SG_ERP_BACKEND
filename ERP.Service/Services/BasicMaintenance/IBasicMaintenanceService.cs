using ERP.Common;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.Common.ViewModel.Complaint;

namespace ERP.Service.Services.Complaint
{
    public interface IBasicMaintenanceService
    {
        public Task<IEnumerable<ComplaintTypeVM>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code, string type);
        public Task<string?> GetNextCode(string type);
        #region CUSTOMER_COMPLAINT
        public Task<ComplaintTypeVM?> Insert(ComplaintTypeVM entity);
        public Task<ComplaintTypeVM?> Update(ComplaintTypeVM entity);
        #endregion

        #region TECHNICIAN
        public Task<IEnumerable<TechnicianVM>> GetAllTechnician(QueryParameters queryParameters);
        public Task<TechnicianVM?> Insert(TechnicianVM entity);
        public Task<TechnicianVM?> Update(TechnicianVM entity);
        #endregion

        #region INSTALLATION
        public Task<IEnumerable<InstallerVM>> GetAllInstaller(QueryParameters queryParameters);
        public Task<InstallerVM?> Insert(InstallerVM entity);
        public Task<InstallerVM?> Update(InstallerVM entity);
        #endregion

        #region EMPLOYEE DOCUMENT MANTENANCE
        public Task<IEnumerable<EmployeeDocumentVM>> GetAllEmployeeDocument(QueryParameters queryParameters);
        public Task<IEnumerable<LocationVM>> GetAllLocation(QueryParameters queryParameters);
        public Task<LocationVM?> Insert(LocationVM entity);
        public Task<LocationVM?> Update(LocationVM entity);
        public Task<List<LocationVM>> GetLocationListForUserWithUserCount();
        public Task<EmployeeDocumentVM?> Insert(EmployeeDocumentVM entity);
        public Task<EmployeeDocumentVM?> Update(EmployeeDocumentVM entity);
        #endregion

    }
}
