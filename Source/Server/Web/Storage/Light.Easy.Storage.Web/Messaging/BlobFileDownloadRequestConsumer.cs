namespace Light.Easy.Storage.Web.Messaging
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;

    public class BlobFileDownloadRequestConsumer : IConsumer<IBlobFileDownloadRequest>
    {
        private readonly IStorageService storageService;

        public BlobFileDownloadRequestConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobFileDownloadRequest> context)
        {
            var res = await this.storageService.GetByName(context.Message.BlobName, context.Message.ContainerName);

            await context.RespondAsync<IBlobFileDownloadResponse>(new { res.Data, res.ContentType, Name = context.Message.BlobName });
        }
    }
}
