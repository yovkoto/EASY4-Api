namespace Light.Easy.Web.Gateway.Messaging.Consumers
{
    using Light.Easy.Bridge.Abstractions;
    using Light.Easy.Bridge.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.AM.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class BridgeSmsConsumer : IConsumer<IBridgeSmsRequest>
    {
        private readonly ILogger<BridgeSmsConsumer> logger;
        private readonly IBridgeService bridgeService;
        private readonly IBus bus;

        public BridgeSmsConsumer(
            ILogger<BridgeSmsConsumer> logger,
            IBridgeService bridgeService,
            IBus bus)
        {
            this.logger = logger;
            this.bridgeService = bridgeService;
            this.bus = bus;
        }

        public async Task Consume(ConsumeContext<IBridgeSmsRequest> context)
        {
            OperationContextTyped<Bridges> oc = new OperationContextTyped<Bridges>()
            {
                // Principal = EasyPrincipal.FromToken(context.Message.Context.Data.Authorization),
                Model = new Bridges()
                {
                    Messages = new List<object>
                    {
                        await this.Prepare(context.Message.Model.First())
                    }
                }
            };

            var resp = this.bridgeService.Send(oc);

            await context.RespondAsync<IBridgeResponse>(new
            {
                CorrelationId = context.CorrelationId,
                Response = resp
            });
        }

        private async Task<Sms> Prepare(Sms message)
        {
            if (message.Properties != null)
            {
                var user = message.Properties.FirstOrDefault(x => x.Key == Constants.Properties.Username);

                if (user.Key != null && user.Value.Length > 8 && message.Body != null && message.Body.IndexOf("[[") > 0)
                {
                    AccountDTO account = await this.GetAccount(user.Value[..8]);

                    message.Body = message.Body.Replace("[[account.name]]", account.Name);
                }
            }

            return message;
        }

        private async Task<AccountDTO> GetAccount(string id)
        {
            var client = this.bus.CreateRequestClient<IAccountGetRequest>();

            using var request = client.Create(new
            {
                CorrelationId = Guid.NewGuid(),
                Void = id
            });

            var response = await request.GetResponse<IAccountGetResponse>();

            return response.Message.Account;
        }
    }
}
