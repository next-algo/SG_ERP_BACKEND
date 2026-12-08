using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    public class CustomerMobileRepo : ICustomerMobileRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public CustomerMobileRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<int> InsertOrUpdate(CustomerMobileDirectory customerMobile)
        {
            var _duplicateCheck = await _dbContext.CustomerMobileDirectories
                                        .Where(x => x.MobileNumber == customerMobile.MobileNumber && x.BranchCode == customerMobile.BranchCode)
                                        .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.CustomerName = customerMobile.CustomerName;
                _duplicateCheck.EmployeeCode = customerMobile.EmployeeCode;
                _duplicateCheck.Address = customerMobile.Address;
                _duplicateCheck.CNIC = customerMobile.CNIC;
                _duplicateCheck.NTN = customerMobile.NTN;
                _duplicateCheck.STN = customerMobile.STN;
                _duplicateCheck.Date = customerMobile.Date;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                customerMobile.CreationDate = DateTime.UtcNow;
                _dbContext.CustomerMobileDirectories.Add(customerMobile);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> GetCustomerMobileCountByBranchCode(string BranchCode)
        {
            return await _dbContext.CustomerMobileDirectories
                                        .Where(x => x.BranchCode == BranchCode)
                                        .CountAsync();
        }
    }
}
