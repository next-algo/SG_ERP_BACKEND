using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;
using Microsoft.EntityFrameworkCore;

namespace ERP.Service.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepo _companyRepo;
        private readonly IMapper _mapper;
        public CompanyService(ICompanyRepo companyRepo, IMapper mapper)
        {
            _companyRepo = companyRepo;
            _mapper = mapper;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _companyRepo.CheckCodeAvailability(code);
        }

        public async Task<int> Count(QueryParameters parameters)
        {
            return await _companyRepo.Count(parameters);
        }

        public async Task<dynamic> GetAllCompanies(QueryParameters parameters)
        {
            return _mapper.Map<IEnumerable<CompanyVM>>(await _companyRepo.GetAll(parameters));
        }

        public async Task<List<Company>> GetCompanyOfType(string typeCode)
        {
            return await _companyRepo.GetCompanyOfType(typeCode).ToListAsync();
        }

        public async Task<string?> GetNextCode()
        {
            return await _companyRepo.GetNextCode();
        }

        public async Task<CompanyVM> Insert(CompanyVM entity)
        {
            return _mapper.Map<CompanyVM>(await _companyRepo.Insert(_mapper.Map<Company>(entity)));
        }
        public async Task<CompanyVM> Update(CompanyVM entity)
        {
            return _mapper.Map<CompanyVM>(await _companyRepo.Update(_mapper.Map<Company>(entity)));
        }

        public async Task<int> InsertOrUpdate(CompanyDVM company)
        {
            var entity = _mapper.Map<Company>(company);

            if (company.CompanyStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _companyRepo.InsertOrUpdate(entity);
        }


    }
}
