namespace ERP.Service.Services.UniqueCode
{
    public interface IUniqueCodeService
    {
        public string GetNewUserCode();
        public Task<string> GetNewBranchCode();
    }

}
