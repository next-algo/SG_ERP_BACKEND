using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.Common.ViewModel.Complaint;
using ERP.Repository.Model;
using ERP.Repository.Repository.Complaint;

namespace ERP.Service.Services.Complaint
{
    public class BasicMaintenanceService : IBasicMaintenanceService
    {
        private readonly IBasicMaintenanceRepository _basicMaintenanceRepository;
        private readonly IMapper _mapper;

        public BasicMaintenanceService(IBasicMaintenanceRepository _basicMaintenanceRepository, IMapper _mapper)
        {
            this._basicMaintenanceRepository = _basicMaintenanceRepository;
            this._mapper = _mapper;
        }

        public async Task<bool> CheckCodeAvailability(string code, string type)
        {
            return await _basicMaintenanceRepository.CheckCodeAvailability(code, type);
        }
        public async Task<IEnumerable<ComplaintTypeVM>> GetAll(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<ComplaintTypeVM>>(await _basicMaintenanceRepository.GetAll(queryParameters));
        }
        public async Task<string?> GetNextCode(string type)
        {
            return await _basicMaintenanceRepository.GetNextCode(type);
        }

        #region CUSTOMER COMPLAINT
        public async Task<ComplaintTypeVM?> Insert(ComplaintTypeVM entity)
        {
            return _mapper.Map<ComplaintTypeVM>(await _basicMaintenanceRepository.Insert(_mapper.Map<BasicMaintenance>(entity)));
        }

        public async Task<ComplaintTypeVM?> Update(ComplaintTypeVM entity)
        {
            return _mapper.Map<ComplaintTypeVM>(await _basicMaintenanceRepository.Update(_mapper.Map<BasicMaintenance>(entity)));
        }
        #endregion
        #region TECHNICIAN
        public async Task<IEnumerable<TechnicianVM>> GetAllTechnician(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<TechnicianVM>>(await _basicMaintenanceRepository.GetAll(queryParameters));
        }
        public async Task<TechnicianVM?> Insert(TechnicianVM entity)
        {
            return _mapper.Map<TechnicianVM>(await _basicMaintenanceRepository.Insert(_mapper.Map<BasicMaintenance>(entity)));
        }

        public async Task<TechnicianVM?> Update(TechnicianVM entity)
        {
            return _mapper.Map<TechnicianVM>(await _basicMaintenanceRepository.Update(_mapper.Map<BasicMaintenance>(entity)));
        }
        #endregion
        #region INSTALLATION
        public async Task<IEnumerable<InstallerVM>> GetAllInstaller(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<InstallerVM>>(await _basicMaintenanceRepository.GetAll(queryParameters));
        }
        public async Task<InstallerVM?> Insert(InstallerVM entity)
        {
            return _mapper.Map<InstallerVM>(await _basicMaintenanceRepository.Insert(_mapper.Map<BasicMaintenance>(entity)));
        }

        public async Task<InstallerVM?> Update(InstallerVM entity)
        {
            return _mapper.Map<InstallerVM>(await _basicMaintenanceRepository.Update(_mapper.Map<BasicMaintenance>(entity)));
        }
        #endregion
        #region EMPLOYEE DOCUMENT MANTENANCE
        public async Task<IEnumerable<EmployeeDocumentVM>> GetAllEmployeeDocument(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<EmployeeDocumentVM>>(await _basicMaintenanceRepository.GetAll(queryParameters));
        }
        public async Task<EmployeeDocumentVM?> Insert(EmployeeDocumentVM entity)
        {
            return _mapper.Map<EmployeeDocumentVM>(await _basicMaintenanceRepository.Insert(_mapper.Map<BasicMaintenance>(entity)));
        }

        public async Task<EmployeeDocumentVM?> Update(EmployeeDocumentVM entity)
        {
            return _mapper.Map<EmployeeDocumentVM>(await _basicMaintenanceRepository.Update(_mapper.Map<BasicMaintenance>(entity)));
        }
        #endregion
        #region LOCATION MAINTENANCE
        public async Task<IEnumerable<LocationVM>> GetAllLocation(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<LocationVM>>(await _basicMaintenanceRepository.GetAll(queryParameters));
        }
        public async Task<LocationVM?> Insert(LocationVM entity)
        {
            return _mapper.Map<LocationVM>(await _basicMaintenanceRepository.Insert(_mapper.Map<BasicMaintenance>(entity)));
        }

        public async Task<LocationVM?> Update(LocationVM entity)
        {
            return _mapper.Map<LocationVM>(await _basicMaintenanceRepository.Update(_mapper.Map<BasicMaintenance>(entity)));
        }
        public async Task<List<LocationVM>> GetLocationListForUserWithUserCount()
        {
            return await _basicMaintenanceRepository.GetLocationListForUserWithUserCount();
        }
        #endregion
    }
}
