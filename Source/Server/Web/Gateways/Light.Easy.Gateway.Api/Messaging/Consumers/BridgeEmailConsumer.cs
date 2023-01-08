namespace Light.Easy.Web.Gateway.Messaging.Consumers
{
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Security;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using System.Linq;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.AM.Domain.Messages;
    using System;
    using Light.Easy.Domain.Common;

    public class BridgeEmailConsumer : IConsumer<IBridgeEmailRequest>
    {
        private readonly ILogger<BridgeEmailConsumer> logger;
        private readonly IBridgeService bridgeService;
        private readonly IBus bus;

        public BridgeEmailConsumer(ILogger<BridgeEmailConsumer> logger,
            IBridgeService bridgeService,
            IBus bus)
        {
            this.logger = logger;
            this.bridgeService = bridgeService;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<IBridgeEmailRequest> context)
        {
            OperationContextTyped<Bridges> oc = new OperationContextTyped<Bridges>()
            {
                //Principal = EasyPrincipal.FromToken(context.Message.Context.Data.Authorization),
                Model = new Bridges()
                {
                    Messages = new System.Collections.Generic.List<object>() { context.Message.Model.First() }
                }
            };

            var resp = this.bridgeService.Send(oc);

            await context.RespondAsync<IBridgeResponse>(new
            {
                CorrelationId = context.CorrelationId,
                Response = resp
            });
        }
    }
}
