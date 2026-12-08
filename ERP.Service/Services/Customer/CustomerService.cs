using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepo _customerRepo;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepo customerRepo, IMapper mapper)
        {
            _customerRepo = customerRepo;
            _mapper = mapper;
        }
        public async Task<int> InsertOrUpdate(CustomerDVM customer)
        {
            var entity = _mapper.Map<Customer>(customer);

            if (customer.CustomerStatus == "A")
                entity.Status = (int)Status.Active;
            else
                entity.Status = (int)Status.NotActive;

            entity.BranchCode = entity.BranchCode.PadLeft(entity.BranchCode.Length + 1, '0');

            return await _customerRepo.InsertOrUpdate(entity);
        }

        public async Task<bool> CheckCodeAvailability(string code, string branchCode)
        {
            return await _customerRepo.CheckCodeAvailability(code, branchCode);
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _customerRepo.GetAll(queryParameters);
        }

        public async Task<string?> GetNextCode(string branchCode)
        {
            return await _customerRepo.GetNextCode(branchCode);
        }

        public async Task<CustomerVM> Insert(CustomerVM entity)
        {
            var _Entity = _mapper.Map<Customer>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<CustomerVM>(await _customerRepo.Insert(_Entity));
        }

        public async Task<CustomerVM> Update(CustomerVM entity)
        {
            var _Entity = _mapper.Map<Customer>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<CustomerVM>(await _customerRepo.Update(_Entity));
        }
        public async Task<List<Dictionary<string, int>>> GetCustomerCounts(string? BranchCode)
        {
            return await _customerRepo.GetCustomerCounts(BranchCode);
        }
    }
}
