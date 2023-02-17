namespace Light.Easy.Storage.Web.Messaging
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    public class BlobFileSearchConsumer : IConsumer<IBlobSearchRequest>
    {
        private readonly IStorageService storageService;

        public BlobFileSearchConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobSearchRequest> context)
        {
            var res = (await this.storageService.Search(context.Message.BlobName, context.Message.ContainerName));

            await context.RespondAsync<IBlobList>(new { Data = res.Select(x => new { Name = x.Name, Tags = x.Tags }).ToList() });
        }
    }
}
