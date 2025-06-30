namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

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

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.groupMembershipRepository.GetByKey(keyValues[0]);

            if (existing == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
            }

            await this.groupMembershipRepository.Remove(existing);
        }

        public async Task Update(GroupMembershipDTO entity)
        {
            var message = MappingProfile.MapperInstance.Map<GroupMembership>(entity);
            await this.groupMembershipRepository.Update(message);
        }

        public async Task<IEnumerable<GroupMembershipDTO>> GetByVoid(string voId) => MappingProfile.MapperInstance.Map<IEnumerable<GroupMembershipDTO>>(await this.groupMembershipRepository.Query().Where(x => x.Void == voId).ToListAsync());

        public async Task<GroupMembershipFilterResponse> Filter(GroupMembershipFilterCriteria model) => await this.groupMembershipRepository
                    .Filter(model)
                    .ContinueWith(x => this.PrepareFilterData(x.Result).Result);

        private async Task<GroupMembershipFilterResponse> PrepareFilterData(GroupMembershipFilterResponse model)
        {
            var ids = model.TempSet.Select(x => x.Id).ToList();

            var gm = await this.groupMembershipRepository.Query()
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            model.GroupMemberships = gm
                .Select(x => MappingProfile.MapperInstance.Map<GroupMembership, GroupMembershipDTO>(x))
                .ToList();

            return model;
        }
    }
}
