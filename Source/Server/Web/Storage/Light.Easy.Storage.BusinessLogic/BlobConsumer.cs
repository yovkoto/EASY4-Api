namespace Light.Easy.Storage.BusinessLogic
{
    using System;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using MassTransit;
    using System.Threading.Tasks;

    public class BlobConsumer : IConsumer<BlobFile>
    {
        private readonly IStorageService storageService;

        public BlobConsumer(IStorageService storageService)
        {
            this.storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        public Task Consume(ConsumeContext<BlobFile> context) => this.storageService.Save(context.Message.BlobName, context.Message.ContainerName, context.Message.Stream, context.Message.ContentType);
    }
}
