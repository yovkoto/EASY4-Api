namespace Light.Easy.Web.AM.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.DTO;
    using Microsoft.EntityFrameworkCore;

    public class GroupMembershipService : IGroupMembershipService
    {
        private readonly IGroupMembershipRepository groupMembershipRepository;

        public GroupMembershipService(IGroupMembershipRepository groupMembershipRepository)
        {
            this.groupMembershipRepository = groupMembershipRepository;
        }

        public async Task<GroupMembershipDTO> Add(GroupMembershipDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<GroupMembership>(entity);

            await this.groupMembershipRepository.Add(mapped);

            return entity;
        }

        public async Task<IEnumerable<GroupMembershipDTO>> AddRange(IEnumerable<GroupMembershipDTO> entities)
        {
            var mapped = MappingProfile.MapperInstance.Map<List<GroupMembership>>(entities);
            await this.groupMembershipRepository.AddRange(mapped);

            return entities;
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<GroupMembershipDTO>> Get()
        {
            var groupMemberships = await this.groupMembershipRepository.Get();

            var mapped = MappingProfile.MapperInstance.Map<IEnumerable<GroupMembershipDTO>>(groupMemberships);

            return mapped;
        }

        public async Task<GroupMembershipDTO> GetByKey(params object[] keyValues)
        {
            var groupByKey = await this.groupMembershipRepository.GetByKey(keyValues);

            var mapped = MappingProfile.MapperInstance.Map<GroupMembershipDTO>(groupByKey);

            return mapped;
        }

        public async Task<IEnumerable<GroupMembershipDTO>> GetByGroup(int groupId) =>
            MappingProfile.MapperInstance.Map<IEnumerable<GroupMembershipDTO>>(await this.groupMembershipRepository.Query().Where(x => x.GroupId == groupId).ToListAsync());

        public async Task Remove(GroupMembershipDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<GroupMembership>(entity);

            await this.groupMembershipRepository.Remove(mapped);
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public async Task Update(GroupMembershipDTO entity)
        {
            var message = MappingProfile.MapperInstance.Map<GroupMembership>(entity);
            await this.groupMembershipRepository.Update(message);
        }

        public async Task<IEnumerable<GroupMembershipDTO>> GetByVoid(string voId) => MappingProfile.MapperInstance.Map<IEnumerable<GroupMembershipDTO>>(await this.groupMembershipRepository.Query().Where(x => x.Void == voId).ToListAsync());
    }
}
