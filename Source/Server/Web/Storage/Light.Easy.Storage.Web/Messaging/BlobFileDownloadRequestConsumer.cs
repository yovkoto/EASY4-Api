namespace Light.Easy.Storage.Web.Messaging
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class BlobFileDownloadRequestConsumer : IConsumer<IBlobFileDownloadRequest>
    {
        private readonly IStorageService storageService;
        private readonly IStorageServiceFactory storageServiceFactory;

        public BlobFileDownloadRequestConsumer(
            IStorageService storageService,
            IStorageServiceFactory storageServiceFactory)
        {
            this.storageServiceFactory = storageServiceFactory ?? throw new ArgumentNullException(nameof(storageServiceFactory));

            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobFileDownloadRequest> context)
        {
            var service = await this.storageServiceFactory.GetStorageService(context.Message);

            var res = await service.GetByName(context.Message.BlobName, context.Message.ContainerName);

            await context.RespondAsync<IBlobFileDownloadResponse>(new { res.Data, res.ContentType, Name = context.Message.BlobName });
        }
    }
}
