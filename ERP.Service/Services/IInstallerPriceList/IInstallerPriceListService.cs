using ERP.Common;

namespace ERP.Service.Services
{
    public interface IInstallerPriceListService
    {
        public Task<(IEnumerable<InstallerPriceListVM> List, int TotalCount)> GetAll(QueryParameters queryParameters);
        public Task<InstallerPriceListVM?> Insert(InstallerPriceListVM entity);
        public Task<InstallerPriceListVM?> Update(InstallerPriceListVM entity);
    }
}
