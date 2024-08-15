namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Light.Easy.Web.AM.Domain.DTO;
    using Light.Easy.Web.AM.Domain.Enums;
    using Light.Easy.Web.AM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Security.Principal;
    using System.Text;
    using System.Text.Json;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class MessageService : IMessageService
    {
        private readonly IMessageRepository messageRepository;

        private readonly EasyContainer easy3;
        private readonly AmDbContext amDbContext;

        public MessageService(IMessageRepository messageRepository, AmDbContext amDbContext)
        {
            this.messageRepository = messageRepository;

            this.easy3 = ContainerContext.Current.GetContainer(Light.Easy.Domain.Common.Constants.Containers.Easy3Local);

            this.amDbContext = amDbContext;
        }

        public async Task<MessageDTO> Add(MessageDTO entity)
        {
            var messageInDb = this.messageRepository.Get().Result.FirstOrDefault(x => x.Id == entity.Id);

            if (messageInDb != null)
            {
                throw new EasyException(ErrorCodes.Database.AddFailed);
            }

            var message = MappingProfile.MapperInstance.Map<Message>(entity);

            await this.messageRepository.Add(message);

            NetHelper.Run(new NetRequest
            {
                Method = HttpMethod.Post,

                Url = this.easy3.Url + "defconeasy/push",

                Data = JsonConvert.SerializeObject(message),

                Headers = new Dictionary<string, string>
                 {
                { "content-type", Constants.HttpContentType.ApplicationJson },
                {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                }
                 }
            });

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

        public async Task<MessageFilterResponse> Filter(MessageFilterCriteria model) => await this.messageRepository
            .Filter(model)
            .ContinueWith(x => this.PrepareFilterData(x.Result).Result);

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
            var messageInDb = this.messageRepository.Get().Result.FirstOrDefault(x => x.Id == entity.Id);

            if (messageInDb == null)
            {
                throw new EasyException(ErrorCodes.Database.DeleteFailed);
            }

            var message = MappingProfile.MapperInstance.Map<Message>(entity);

            NetHelper.Run(new NetRequest
            {
                Method = HttpMethod.Post,

                Url = this.easy3.Url + "defconeasy/remove",

                Data = JsonConvert.SerializeObject(message),

                Headers = new Dictionary<string, string>
                 {
                { "content-type", Constants.HttpContentType.ApplicationJson },
                {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                }
                 }
            });

            this.amDbContext.Messages.Remove(messageInDb);
            await this.amDbContext.SaveChangesAsync();
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public async Task Update(MessageDTO entity)
        {
            var messageInDb = await this.messageRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (messageInDb == null)
            {
                throw new EasyException(ErrorCodes.Database.UpdateFailed);
            }

            var message = MappingProfile.MapperInstance.Map<Message>(entity);

            NetHelper.Run(new NetRequest
            {
                Method = HttpMethod.Post,

                Url = this.easy3.Url + "defconeasy/update",

                Data = JsonConvert.SerializeObject(message),

                Headers = new Dictionary<string, string>
                 {
                { "content-type", Constants.HttpContentType.ApplicationJson },
                {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                }
                 }
            });

            messageInDb = message;

            await this.messageRepository.Update(messageInDb);
        }

        private async Task<MessageFilterResponse> PrepareFilterData(MessageFilterResponse model)
        {
            var ids = model.TempSet.Select(x => x.Id).ToList();

            var messagesFromQuery = await this.messageRepository.Query()
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            model.Messages = messagesFromQuery
                .Select(x => MappingProfile.MapperInstance.Map<Message, MessageDTO>(x))
                .ToList();

            return model;
        }
    }
}
