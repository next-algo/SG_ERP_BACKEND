using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class ExternalSystemService : IExternalSystemService
    {
        private readonly IExternalSystemRepo _externalSystemRepo;
        public ExternalSystemService(IExternalSystemRepo externalSystemRepo)
        {
            _externalSystemRepo = externalSystemRepo;
        }

        public async Task<string?> GetKeyValue(string key)
        {
            return await _externalSystemRepo.GetKeyValue(key);
        }

        public async Task<string?> SetKeyValue(string key, string value)
        {
            return await _externalSystemRepo.SetKeyValue(key, value);
        }
    }
}
