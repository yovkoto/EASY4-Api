namespace Light.Easy.Web.Gateway.Messaging.Consumers
{
    //public class BridgeOperationConsumer : IConsumer<ContainerContextBridge>
    //{
    //    private readonly ILogger<BridgeOperationConsumer> logger;
    //    private readonly IBridgeService bridgeService;
    //    private readonly IBus bus;
    //    private readonly IHubContext<PortalHub> portalHub;

    //    public BridgeOperationConsumer(
    //        ILogger<BridgeOperationConsumer> logger,
    //        IBridgeService bridgeService,
    //        IBus bus,
    //        IHubContext<PortalHub> portalHub)
    //    {
    //        this.logger = logger;
    //        this.bridgeService = bridgeService;
    //        this.bus = bus;
    //        this.portalHub = portalHub;
    //    }

    //    public async Task Consume(ConsumeContext<ContainerContextBridge> context)
    //    {
    //        this.portalHub.PushToAllUsers(context.Message.Operation.Reaction.Hub, context.Message.Data);
    //    }
    //}
}
