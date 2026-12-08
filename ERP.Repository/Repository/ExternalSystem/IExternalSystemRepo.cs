namespace ERP.Repository.Repository
{
    public interface IExternalSystemRepo
    {
        public ExternalSystem GetExternalSystem(string name);
        public Task<string?> GetKeyValue(string key);
        public Task<string?> SetKeyValue(string key, string value);
    }
}
