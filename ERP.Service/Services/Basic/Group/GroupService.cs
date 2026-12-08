using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepo _groupRepository;
        private readonly IMapper _mapper;

        public GroupService(IGroupRepo groupRepository, IMapper mapper)
        {
            _groupRepository = groupRepository;
            _mapper = mapper;
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _groupRepository.GetAll(queryParameters);
        }

        public async Task<int> InsertOrUpdate(GroupDVM group)
        {
            var entity = _mapper.Map<Group>(group);

            if (group.GroupStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _groupRepository.InsertOrUpdate(entity);
        }
    }
}
