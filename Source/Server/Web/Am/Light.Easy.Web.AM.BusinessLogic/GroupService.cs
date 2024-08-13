namespace Light.Easy.Web.AM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.DTO;
    using MassTransit.Initializers;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Web.AM.Domain.Filter;
    using Light.Easy.Domain.Shared.Models.Filter;

    public class GroupService : IGroupService
    {
        private readonly IGroupRepository repository;

        public GroupService(IGroupRepository repository)
        {
            this.repository = repository;
        }

        public async Task<GroupDTO> Add(GroupDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<Group>(entity);
            await this.repository.Add(mapped);

            return entity;
        }

        public async Task<IEnumerable<GroupDTO>> AddRange(IEnumerable<GroupDTO> entities)
        {
            var mapped = MappingProfile.MapperInstance.Map<List<Group>>(entities);
            await this.repository.AddRange(mapped);

            return entities;
        }

        public void Clear()
        {
            throw new System.NotImplementedException();
        }

        public async Task<IEnumerable<GroupDTO>> Get()
        {
            var groups = await this.repository.Get();

            var mapped = MappingProfile.MapperInstance.Map<IEnumerable<GroupDTO>>(groups);

            return mapped;
        }

        public async Task<GroupDTO> GetByKey(params object[] keyValues)
        {
            var groupByKey = await this.repository.GetByKey(keyValues);

            var mapped = MappingProfile.MapperInstance.Map<GroupDTO>(groupByKey);

            return mapped;
        }

        public async Task<IEnumerable<ListBase<int>>> GetGroupTypes() => await this.repository.Query().Select(x => new ListBase<int>() { Id = x.Id, Name = x.Name }).ToListAsync();

        public async Task Remove(GroupDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<Group>(entity);

            await this.repository.Remove(mapped);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public async Task Update(GroupDTO entity)
        {
            var group = MappingProfile.MapperInstance.Map<Group>(entity);
            await this.repository.Update(group);
        }

        public async Task<LinqFilterResponse> LinqFilter(GroupFilterCriteria model) => await this.repository.LinqFilter(model);
    }
}
