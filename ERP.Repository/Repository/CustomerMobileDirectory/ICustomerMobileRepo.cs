namespace ERP.Repository
{
    public interface ICustomerMobileRepo
    {
        public Task<int> InsertOrUpdate(CustomerMobileDirectory customerMobile);
        public Task<int> GetCustomerMobileCountByBranchCode(string BranchCode);
    }
}
