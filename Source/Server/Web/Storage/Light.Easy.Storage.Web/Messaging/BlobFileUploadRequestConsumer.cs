namespace Light.Easy.Storage.Web.Messaging
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using MassTransit;
    using Microsoft.Extensions.Logging;

    public class BlobFileUploadRequestConsumer : IConsumer<IBlobFileUploadRequest>
    {
        private readonly IStorageService storageService;
        private readonly ILogger logger;

        public BlobFileUploadRequestConsumer(
            IStorageService storageService,
            ILogger<BlobFileUploadRequestConsumer> logger)
        {
            this.logger = logger;

            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobFileUploadRequest> context)
        {
            this.logger.LogInformation($"Try to store: {context.Message.BlobName} -> {context.Message.ContainerName}");

            if (await this.storageService.Save(context.Message.BlobName, context.Message.ContainerName, await context.Message.Data.Value, context.Message.ContentType, context.Message.Tags))
            {
                await context.RespondAsync<IBlobFileUploadResponse<string>>(new { Id = context.Message.BlobName });
            }
        }
    }
}
