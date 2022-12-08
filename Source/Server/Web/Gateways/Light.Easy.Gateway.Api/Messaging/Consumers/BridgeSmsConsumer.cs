namespace Light.Easy.Gateway.Api.Messaging.Consumers
{
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using System.Linq;

    public class BridgeSmsConsumer : IConsumer<IBridgeSmsRequest>
    {
        private readonly ILogger<BridgeSmsConsumer> logger;
        private readonly IBridgeService bridgeService;

        public BridgeSmsConsumer(ILogger<BridgeSmsConsumer> logger, IBridgeService bridgeService)
        {
            this.logger = logger;
            this.bridgeService = bridgeService;
        }

        public Task Consume(ConsumeContext<IBridgeSmsRequest> context)
        {
            OperationContextTyped<Bridges> oc = new OperationContextTyped<Bridges>()
            {
                //Principal = EasyPrincipal.FromToken(context.Message.Context.Data.Authorization),
                Model = new Bridges()
                {
                    Messages = new System.Collections.Generic.List<object>() { context.Message.Model.First() }
                }
            };

            _ = this.bridgeService.Send(oc);
            return Task.CompletedTask;
        }
    }
}
