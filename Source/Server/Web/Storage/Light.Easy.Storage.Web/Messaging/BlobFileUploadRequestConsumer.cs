namespace Light.Easy.Storage.Web.Messaging
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common.Log;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class BlobFileUploadRequestConsumer(
        IStorageServiceFactory storageServiceFactory,
        ILogger<BlobFileUploadRequestConsumer> logger)
        : IConsumer<IBlobFileUploadRequest>
    {
        private readonly IStorageServiceFactory storageServiceFactory = storageServiceFactory ?? throw new ArgumentNullException(nameof(storageServiceFactory));
        private readonly ILogger<BlobFileUploadRequestConsumer> logger = logger;

        public async Task Consume(ConsumeContext<IBlobFileUploadRequest> context)
        {
            var storageService = await this.storageServiceFactory.GetStorageService(context.Message);

            if (await storageService.Save(
                    context.Message.BlobName,
                    context.Message.ContainerName,
                    await context.Message.Data.Value,
                    context.Message.ContentType,
                    context.Message.Tags))
            {
                await context.RespondAsync<IBlobFileUploadResponse<string>>(new { Id = context.Message.BlobName });
            }

            this.logger.Information($"Stored: {context.Message.BlobName} -> {context.Message.ContainerName}", context.Message.LogContext);
        }
    }
}
