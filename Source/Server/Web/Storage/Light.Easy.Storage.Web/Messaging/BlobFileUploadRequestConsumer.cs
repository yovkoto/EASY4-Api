namespace Light.Easy.Storage.Web.Messaging
{
    using System;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using System.Threading.Tasks;

    public class BlobFileUploadRequestConsumer : IConsumer<IBlobFileUploadRequest>
    {
        private readonly IStorageService storageService;

        public BlobFileUploadRequestConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobFileUploadRequest> context)
        {
            if (await this.storageService.Save(context.Message.BlobName, context.Message.ContainerName, await context.Message.Data.Value, context.Message.ContentType, context.Message.Tags))
            {
                await context.RespondAsync<IBlobFileUploadResponse<string>>(new { Id = context.Message.BlobName });
            }
        }
    }
}
