namespace Light.Easy.Web.Gateway.Messaging.Consumers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Web.AM.Domain.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;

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
