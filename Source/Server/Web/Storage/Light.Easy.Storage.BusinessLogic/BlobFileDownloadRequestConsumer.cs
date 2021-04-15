namespace Light.Easy.Storage.BusinessLogic
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Storage.Domain;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class BlobFileDownloadRequestConsumer : IConsumer<IBlobFileDownloadRequest>
    {
        private readonly IStorageService storageService;

        public BlobFileDownloadRequestConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobFileDownloadRequest> context)
        {
            var file = await this.storageService.GetByName(context.Message.FileName, context.Message.ContainerName);

            await context.RespondAsync<IBlobFileDownloadResponse>(new { Data = file });
        }
    }
}
