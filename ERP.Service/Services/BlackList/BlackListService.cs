using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class BlackListService : IBlackListService
    {
        private readonly IBlackListRepo _blackListRepo;
        private readonly IMapper _mapper;

        public BlackListService(IBlackListRepo customerRepo, IMapper mapper)
        {
            _blackListRepo = customerRepo;
            _mapper = mapper;
        }
        public async Task<bool> CheckCodeAvailability(string mobileNumber)
        {
            return await _blackListRepo.CheckCodeAvailability(mobileNumber);
        }

        public async Task<dynamic> CheckMobileNumber(string? MobileNumber)
        {
            return await _blackListRepo.CheckMobileNumber(MobileNumber);
        }

        public async Task<dynamic> CheckMobileNumberBranchWise(string? MobileNumber, string? BranchCode)
        {
            return await _blackListRepo.CheckMobileNumberBranchWise(MobileNumber, BranchCode);
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _blackListRepo.GetAll(queryParameters);
        }

        public async Task<BlackListVM> Insert(BlackListVM entity)
        {
            return _mapper.Map<BlackListVM>(await _blackListRepo.Insert(_mapper.Map<BlackListNumber>(entity)));
        }

        public async Task<BlackListVM> Update(BlackListVM entity)
        {
            return _mapper.Map<BlackListVM>(await _blackListRepo.Update(_mapper.Map<BlackListNumber>(entity)));
        }
    }
}
