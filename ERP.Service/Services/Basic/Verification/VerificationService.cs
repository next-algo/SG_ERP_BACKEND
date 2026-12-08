using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class VerificationService : IVerificationService
    {
        private readonly IVerificationRepo _verificationRepository;
        private readonly IMapper _mapper;

        public VerificationService(IVerificationRepo verificationRepository, IMapper mapper)
        {
            _verificationRepository = verificationRepository;
            _mapper = mapper;
        }
        public async Task<int> InsertOrUpdate(VerificationDVM verification)
        {
            var entity = _mapper.Map<Verification>(verification);

            if (verification.VerificationStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _verificationRepository.InsertOrUpdate(entity);
        }

        public async Task<dynamic> GetAll(QueryParameters parameters)
        {
            return await _verificationRepository.GetAll(parameters);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _verificationRepository.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _verificationRepository.GetNextCode();
        }

        public async Task<VerificationOfficerVM> Insert(VerificationOfficerVM entity)
        {
            return _mapper.Map<VerificationOfficerVM>(await _verificationRepository.Insert(_mapper.Map<Verification>(entity)));
        }

        public async Task<VerificationOfficerVM> Update(VerificationOfficerVM entity)
        {
            return _mapper.Map<VerificationOfficerVM>(await _verificationRepository.Update(_mapper.Map<Verification>(entity)));
        }
    }
}
