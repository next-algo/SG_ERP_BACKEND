using ERP.Common;

namespace ERP.Repository
{
    public interface IInstallerPriceListRepo
    {
        public Task<(IEnumerable<InstallerPriceList> List, int TotalCount)> GetAll(QueryParameters queryParameters);
        public Task<InstallerPriceList?> Insert(InstallerPriceList entity);
        public Task<InstallerPriceList?> Update(InstallerPriceList entity);
    }
}
