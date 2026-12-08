using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.Header;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class QuotationService : IQuotationService
    {
        private readonly IQuotationRepo _quotationRepo;
        private readonly IMapper _mapper;

        public QuotationService(IQuotationRepo quotationRepo, IMapper mapper)
        {
            _quotationRepo = quotationRepo;
            _mapper = mapper;
        }

        public async Task<List<QuotationHeaderVM>> Get(QueryParameters queryParameters)
        {
            return _mapper.Map<List<QuotationHeaderVM>>(await _quotationRepo.Get(queryParameters));
        }

        public async Task<QuotationHeaderVM> Insert(QuotationHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Quotation_Header>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<QuotationHeaderVM>(await _quotationRepo.Insert(_Entity));
        }

        public async Task<QuotationHeaderVM> Update(QuotationHeaderVM Entity)
        {
            var _Entity = _mapper.Map<Quotation_Header>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<QuotationHeaderVM>(await _quotationRepo.Update(_Entity));
        }
    }
}
