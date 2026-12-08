using AutoMapper;
using ERP.Common;
using ERP.Repository.Repository;
using Type = ERP.Repository.Type;

namespace ERP.Service.Services
{
    public class TypeService : ITypeService
    {
        private readonly ITypeRepo _typeRepo;
        private readonly IMapper _mapper;
        public TypeService(ITypeRepo typeRepo, IMapper mapper)
        {
            _typeRepo = typeRepo;
            _mapper = mapper;
        }
        public async Task<int> Count(QueryParameters parameters)
        {
            return await _typeRepo.Count(parameters);
        }

        public async Task<dynamic> GetAll(QueryParameters parameters)
        {
            return await _typeRepo.GetAll(parameters);
        }

        public async Task<TypeVM> Insert(TypeVM type)
        {
            return _mapper.Map<TypeVM>(await _typeRepo.Insert(_mapper.Map<Type>(type)));
        }

        public async Task<TypeVM> Update(TypeVM type)
        {
            return _mapper.Map<TypeVM>(await _typeRepo.Update(_mapper.Map<Type>(type)));
        }

        public async Task<int> InsertOrUpdate(TypeDVM type)
        {
            var entity = _mapper.Map<Repository.Type>(type);

            if (type.TypeStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _typeRepo.InsertOrUpdate(entity);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _typeRepo.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _typeRepo.GetNextCode();
        }

    }
}
