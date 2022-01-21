namespace Light.Easy.Cable.Web.Messaging.Consumers
{
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Cable.Web.Messaging.Messages;
    using MassTransit;
    using System.Threading.Tasks;

    public class ServicessAddressRequestConsumer : IConsumer<IServicesAddressRequest>
    {
        private readonly ICableService cableService;

        public ServicessAddressRequestConsumer(ICableService cableService)
        {
            this.cableService = cableService;
        }

        public async Task Consume(ConsumeContext<IServicesAddressRequest> context)
        {
            var res = this.cableService.GetAddress(context.Message.OperationContext);

            await context.Publish<IServicesAddressResponse>(new { context.Message.CorrelationId, ServiceAddresses = res.serviceAddresses }); // to catch it in saga

            await context.RespondAsync<IServicesAddressResponse>(new { context.Message.CorrelationId, ServiceAddresses = res.serviceAddresses }); // to return it to controller
        }
    }
}
