namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public abstract class HubListenerBase : Hub
    {
        protected readonly IHubSender Sender;
        protected readonly ILogger<HubListenerBase> logger;

        public HubListenerBase(ILogger<HubListenerBase> logger)
        {
            Sender = HubProvider.GetSender(GetType());
            this.logger = logger;
        }

        public abstract Task ProcessMessage(IncomingMessage message);

        public override Task OnConnectedAsync()
        {
            var connId = Context.ConnectionId;

            this.logger.LogInformation($"Connection established by {connId}");

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            var connId = Context.ConnectionId;

            if (exception != null)
            {
                this.logger.LogError(exception, $"{connId} Disconnect with exception occured");
            }
            else
            {
                this.logger.LogInformation($"{connId} disconnected.");
            }

            Sender.OnDisconnect(connId);

            return base.OnDisconnectedAsync(exception);
        }

        public void Identify(IdenitifiactionRequest idenitifiactionRequest)
        {
            Sender.Identify(idenitifiactionRequest.WindowId, this.Context.ConnectionId, idenitifiactionRequest.Token);
        }

        public void AckReceived(string communicationChainId)
        {
            var windowId = Sender.GetWindowId(Context.ConnectionId);

            var id = new CommunicationIdentifier(windowId, communicationChainId);

            Sender.HandleAckReceived(id);
        }

        public void AckSuccess(string communicationChainId)
        {
            var windowId = Sender.GetWindowId(Context.ConnectionId);

            var id = new CommunicationIdentifier(windowId, communicationChainId);

            Sender.HandleAckSuccess(id);
        }

        public void NackFailure(Nack nack)
        {
            var windowId = Sender.GetWindowId(Context.ConnectionId);
            var communicationChainId = nack.CommunicationChainId;
            var failureInfo = nack.FailureInfo;

            var id = new CommunicationIdentifier(windowId, communicationChainId);

            Sender.HandleNackFailure(id, failureInfo);
        }
    }
}
