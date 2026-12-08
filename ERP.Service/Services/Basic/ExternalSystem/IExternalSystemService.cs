namespace ERP.Service.Services
{
    public interface IExternalSystemService
    {
        public Task<string?> GetKeyValue(string key);
        public Task<string?> SetKeyValue(string key, string value);

    }
}
