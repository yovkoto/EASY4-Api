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

    public class MessageService : IMessageService
    {
        private readonly IMessageRepository messageRepository;

        public MessageService(IMessageRepository messageRepository)
        {
            this.messageRepository = messageRepository;
        }

        public async Task<MessageDTO> Add(MessageDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<Message>(entity);

            await this.messageRepository.Add(mapped);

            return entity;
        }

        public async Task<IEnumerable<MessageDTO>> AddRange(IEnumerable<MessageDTO> entities)
        {
            var mapped = MappingProfile.MapperInstance.Map<List<Message>>(entities);
            await this.messageRepository.AddRange(mapped);

            return entities;
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<MessageDTO>> Get()
        {
            var messages = await this.messageRepository.Get();

            var mapped = MappingProfile.MapperInstance.Map<IEnumerable<MessageDTO>>(messages);

            return mapped;
        }

        public async Task<MessageDTO> GetByKey(params object[] keyValues)
        {
            var groupByKey = await this.messageRepository.GetByKey(keyValues);

            var mapped = MappingProfile.MapperInstance.Map<MessageDTO>(groupByKey);

            return mapped;
        }

        public async Task Remove(MessageDTO entity)
        {
            var mapped = MappingProfile.MapperInstance.Map<Message>(entity);

            await this.messageRepository.Remove(mapped);
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public async Task Update(MessageDTO entity)
        {
            var message = MappingProfile.MapperInstance.Map<Message>(entity);
            await this.messageRepository.Update(message);
        }
    }
}
