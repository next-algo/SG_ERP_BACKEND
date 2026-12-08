using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class BankService : IBankService
    {
        private readonly IBankRepo _bankRepository;
        private readonly IMapper _mapper;

        public BankService(IBankRepo bankRepository, IMapper mapper)
        {
            _bankRepository = bankRepository;
            _mapper = mapper;
        }

        public async Task<int> Count(QueryParameters parameters)
        {
            return await _bankRepository.Count(parameters);
        }

        public async Task<dynamic> GetList(QueryParameters parameters)
        {
            return _mapper.Map<IEnumerable<BankVM>>(await _bankRepository.GetAll(parameters));
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _bankRepository.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _bankRepository.GetNextCode();
        }

        public async Task<BankVM> Insert(BankVM entity)
        {
            return _mapper.Map<BankVM>(await _bankRepository.Insert(_mapper.Map<Bank>(entity)));
        }

        public async Task<BankVM> Update(BankVM entity)
        {
            return _mapper.Map<BankVM>(await _bankRepository.Update(_mapper.Map<Bank>(entity)));
        }
    }
}
