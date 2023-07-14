namespace Light.Easy.Storage.Web.Messaging
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;

    public class BlobFileListConsumer : IConsumer<IBlobListRequest>
    {
        private readonly IStorageService storageService;

        public BlobFileListConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobListRequest> context)
        {
            var res = (await this.storageService.List(context.Message.ContainerName));

            await context.RespondAsync<IBlobList>(new { Data = res.Select(x => new { Name = x.Name, Tags = x.Tags }).ToList() });
        }
    }
}
