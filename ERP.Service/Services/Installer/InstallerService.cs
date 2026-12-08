using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.Installer;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services.Installer
{
    public class InstallerService : IInstallerService
    {
        private readonly IInstallerRepo _installerRepo;
        private readonly IMapper _mapper;

        public InstallerService(IInstallerRepo installerRepo, IMapper mapper)
        {
            _installerRepo = installerRepo;
            _mapper = mapper;
        }
        public async Task<InstallerHeaderVM> Insert(InstallerHeaderVM Entity)
        {
            var _Entity = _mapper.Map<InstallerHeader>(Entity);

            _Entity.CreatedBy = Entity.UserName;


            #region STATUS UPDATION ON INSERT

            if (Entity.InstallerId != null)
            {
                if (Entity.ForwardOn == null)
                {
                    _Entity.ForwardOn = DateTime.UtcNow;
                    _Entity.InstallerStatus = INSTALLER_STATUS.Forwarded;
                    _Entity.CompletedOn = null;
                }
            }
            else if (Entity.InstallerId == null)
            {
                _Entity.ForwardOn = null;
                _Entity.InstallerStatus = INSTALLER_STATUS.Pending;
                _Entity.CompletedOn = null;
            }
            #endregion
            return _mapper.Map<InstallerHeaderVM>(await _installerRepo.Insert(_Entity));
        }
        public async Task<List<InstallerHeaderVM>> Get(QueryParameters queryParameters)
        {
            return _mapper.Map<List<InstallerHeaderVM>>(await _installerRepo.Get(queryParameters));
        }
        public async Task<InstallerHeaderVM> Update(InstallerHeaderVM Entity)
        {
            var _Entity = _mapper.Map<InstallerHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;


            #region STATUS UPDATION
            if (_Entity.InstallerStatus == INSTALLER_STATUS.Pending)
            {
                if (_Entity.ForwardOn == null)
                    _Entity.ForwardOn = DateTime.UtcNow;

                _Entity.CompletedOn = null;
            }
            else if (_Entity.InstallerStatus == INSTALLER_STATUS.Forwarded)
            {
                if (_Entity.ForwardOn == null)
                    _Entity.ForwardOn = DateTime.UtcNow;

                _Entity.CompletedOn = null;
            }
            else if (_Entity.InstallerStatus == INSTALLER_STATUS.Installed && _Entity.CompletedOn == null)
            {
                _Entity.CompletedOn = null;
            }
            else if (_Entity.InstallerStatus == INSTALLER_STATUS.Completed && _Entity.CompletedOn == null)
            {
                _Entity.CompletedOn = DateTime.UtcNow;
            }
            else if (_Entity.InstallerStatus == INSTALLER_STATUS.Closed && _Entity.ClosedOn == null)
            {
                _Entity.ClosedOn = DateTime.UtcNow;
            }
            else if (_Entity.InstallerStatus == INSTALLER_STATUS.Cancel && _Entity.CancelOn == null)
            {
                _Entity.CancelOn = DateTime.UtcNow;
            }
            #endregion

            return _mapper.Map<InstallerHeaderVM>(await _installerRepo.Update(_Entity));
        }
        //public async Task<int[]> GetInstallerStatusCounts(QueryParameters queryParameters)
        //{
        //    return _mapper.Map<int[]>(await _installerRepo.GetInstallerStatusCounts(queryParameters));
        //}
        public async Task<Dictionary<string, int>> GetInstallerStatusCounts(QueryParameters queryParameters)
        {
            return await _installerRepo.GetInstallerStatusCounts(queryParameters);
        }
        public async Task<List<InstallerDetailVM>> DailyInstallationReport(QueryParameters queryParameters)
        {
            return _mapper.Map<List<InstallerDetailVM>>(await _installerRepo.DailyInstallationReport(queryParameters));
        }

        public async Task<List<InstallationComparisionVM>> InstallerAndBranchWiseInstallationComparisonReport(QueryParameters queryParameters)
        {
            return _mapper.Map<List<InstallationComparisionVM>>(await _installerRepo.InstallerAndBranchWiseInstallationComparisonReport(queryParameters));
        }
        public async Task<List<dynamic>> InstallerAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode)
        {
            return _mapper.Map<List<dynamic>>(await _installerRepo.InstallerAgeingReport(FromDate, ToDate, BranchCode, DaysGap, CategoryCode, CapacityCode, CompanyCode, TypeCode));
        }
        public async Task<InstallerHeaderVM?> GetDetails(GetDetailsParameters queryParameters)
        {
            return _mapper.Map<InstallerHeaderVM>(await _installerRepo.GetDetails(queryParameters));
        }
        public async Task<MonthlySaleComparisonResult> MonthlyInstallerComparisonReport(ItemFilterVM salesFilter)
        {
            return _mapper.Map<MonthlySaleComparisonResult>(await _installerRepo.MonthlyInstallerComparisonReport(salesFilter));
        }
        public async Task<List<dynamic>> SalesVsInstallationReport(QueryParameters queryParameters)
        {
            return _mapper.Map<dynamic>(await _installerRepo.SalesVsInstallationReport(queryParameters));
        }
    }
}
