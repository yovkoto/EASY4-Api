namespace Light.Easy.Gateway.Api.OperationReactionService
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
    using MassTransit;
    using Microsoft.AspNetCore.SignalR;
    using Newtonsoft.Json;

    public class OperationReactionService : IOperationReactionService
    {
        private readonly IBus bus;
        private readonly IHubContext<PortalHub> portalHub;
        private readonly ICache cache;

        public OperationReactionService(
            IBus bus,
            IHubContext<PortalHub> portalHub,
            ICache cache)
        {
            this.bus = bus;
            this.portalHub = portalHub;
            this.cache = cache;
        }

        // maybe it is a good idea to use interceptor
        public async Task ProcessMessage(OperationContext operation)
        {
            OperationReaction operationReaction = operation.Reaction;
            switch (operationReaction.Type)
            {
                case EOperationResponse.Hub:
                    break;
                case EOperationResponse.Return:
                    break;
                case EOperationResponse.Bus:
                    this.ProcessBusMessage(operation);
                    break;
                case EOperationResponse.Callback:
                    await this.ProcessCallbackMessage(operation);
                    break;
                default:
                    throw new EasyException("Unknown response type");
            }
        }

        private Task ProcessCallbackMessage(OperationContext operation)
        {
            var callbackUrl = operation.Reaction.Url;
            return Task.CompletedTask; // TODO: needed cause : fix for warn: http://83.169.48.73:9000/project/issues?resolved=false&types=BUG&open=AYv0q30pnieAnBAr5eAJ&id=Easy4_Api_AYllqwBE_GqxX3cqoSdB
        }

        private async Task ProcessBusMessage(OperationContext operation)
        {
            // Here we will take the full type name from mongo or redis
            string fullTypeName = "Light.Easy.Web.Vf.Messaging.LoginDataConsumer";
            Type consumerType = Type.GetType(fullTypeName)
                ?? throw new EasyException("Type is not found");

            // type arguments for generic methods or classes must be known at compile-time, and you cannot use a runtime instance as a type argument in this way.
            await this.bus.Publish(JsonConvert.DeserializeObject((string)operation.Model), consumerType);
        }
    }
}
