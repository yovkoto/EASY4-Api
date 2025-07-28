namespace Light.Easy.Storage.Web.Messaging
{
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using System;
    using System.Threading.Tasks;

    public class BlobFileDeleteConsumer : IConsumer<IBlobFileDeleteRequest>
    {
        private readonly IStorageService storageService;

        public BlobFileDeleteConsumer(IStorageService storageSevice)
        {
            this.storageService = storageSevice ?? throw new ArgumentNullException(nameof(storageSevice));
        }

        public async Task Consume(ConsumeContext<IBlobFileDeleteRequest> context)
        {
            await this.storageService.Delete(context.Message.BlobName, context.Message.ContainerName);
            await context.RespondAsync(context.Message);
        }
    }
}
