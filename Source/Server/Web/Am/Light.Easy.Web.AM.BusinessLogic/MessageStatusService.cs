namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.DTO;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class MessageStatusService : IMessageStatusService
    {
        private readonly IMessageStatusRepository messageStatusRepository;

        public MessageStatusService(IMessageStatusRepository messageStatusRepository)
        {
            this.messageStatusRepository = messageStatusRepository;
        }

        public async Task<MessageStatusDTO> Add(MessageStatusDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<MessageStatus>(entity);
            await this.messageStatusRepository.Add(mapped);

            return entity;
        }

        public async Task<IEnumerable<MessageStatusDTO>> AddRange(IEnumerable<MessageStatusDTO> entities)
        {
            var mapped = MappingProfile.MapperInstance.Map<List<MessageStatus>>(entities);
            await this.messageStatusRepository.AddRange(mapped);

            return entities;
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MessageStatusDTO>> Get()
        {
            var groups = await this.messageStatusRepository.Get();

            var mapped = MappingProfile.MapperInstance.Map<IEnumerable<MessageStatusDTO>>(groups);

            return mapped;
        }

        public async Task<MessageStatusDTO> GetByKey(params object[] keyValues)
        {
            var groupByKey = await this.messageStatusRepository.GetByKey(keyValues);

            var mapped = MappingProfile.MapperInstance.Map<MessageStatusDTO>(groupByKey);

            return mapped;
        }

        public async Task Remove(MessageStatusDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<MessageStatus>(entity);

            await this.messageStatusRepository.Remove(mapped);
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public async Task Update(MessageStatusDTO entity)
        {
            var group = MappingProfile.MapperInstance.Map<MessageStatus>(entity);
            await this.messageStatusRepository.Update(group);
        }
    }
}
