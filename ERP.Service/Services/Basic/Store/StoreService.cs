using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class StoreService : IStoreService
    {
        private readonly IStoreRepo _storeRepo;
        private readonly IMapper _mapper;

        public StoreService(IStoreRepo storeRepo, IMapper mapper)
        {
            _storeRepo = storeRepo;
            _mapper = mapper;
        }
        public async Task<int> GetCount(QueryParameters parameters)
        {
            return await _storeRepo.Count(parameters);
        }

        public async Task<dynamic> GetList(QueryParameters parameters)
        {
            return await _storeRepo.GetAll(parameters);
        }

        public async Task<StoreVM?> Insert(StoreVM entity)
        {
            return _mapper.Map<StoreVM>(await _storeRepo.Insert(_mapper.Map<Store>(entity)));
        }

        public async Task<StoreVM?> Update(StoreVM entity)
        {
            return _mapper.Map<StoreVM>(await _storeRepo.Update(_mapper.Map<Store>(entity)));
        }

        public async Task<string?> GetNextCode()
        {
            return await _storeRepo.GetNextCode();
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _storeRepo.CheckCodeAvailability(code);
        }

        public async Task<int> InsertOrUpdate(StoreDVM store)
        {
            var entity = _mapper.Map<Store>(store);

            if (store.StoreStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            if (store.StoreStock == "Y")
                entity.Stock = true;
            else
                entity.Stock = false;


            return await _storeRepo.InsertOrUpdate(entity);
        }

    }
}
