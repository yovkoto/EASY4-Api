namespace Light.Easy.Storage.Web.Messaging
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;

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
