namespace Light.Easy.Storage.BusinessLogic
{
    using System;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using MassTransit;
    using System.Threading.Tasks;

    public class BlobConsumer : IConsumer<IBlobFile>
    {
        private readonly IStorageService storageService;

        public BlobConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public async Task Consume(ConsumeContext<IBlobFile> context)
        {
            if (await this.storageService.Save(context.Message.BlobName, context.Message.ContainerName, context.Message.Bytes, context.Message.ContentType))
            {
                await context.RespondAsync<IBlobFileSaved<string>>(new { Id = context.Message.BlobName });
            }
        }
    }
}
