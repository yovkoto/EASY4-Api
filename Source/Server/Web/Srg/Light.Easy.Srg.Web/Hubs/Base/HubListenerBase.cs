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

        public abstract Task ProcessMessageInner(IncomingMessage message);

        public async Task ProcessMessage(IncomingMessage message)
        {
            var communicationType = message.Type;

            var statisticsTracker = this.Sender.StatisticsTracker;

            statisticsTracker.Incoming.Operate((x) =>
            {
                if (!x.ContainsKey(communicationType))
                {
                    x.Add(communicationType, 0);
                }

                x[communicationType]++;
            });

            statisticsTracker.TotalIncomingSize.Mutate((x) => x + (ulong)message.Payload.Length);

            await ProcessMessageInner(message);
        }

        public override async Task OnConnectedAsync()
        {
            var connId = Context.ConnectionId;

            this.logger.LogInformation($"Connection established by {connId}");

            Sender.OnConnect();

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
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

            await base.OnDisconnectedAsync(exception);
        }

        public void Identify(IdenitifiactionRequest idenitifiactionRequest)
        {
            Sender.Identify(idenitifiactionRequest.WindowId, this.Context.ConnectionId);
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

            var id = new CommunicationIdentifier(windowId, communicationChainId);

            Sender.HandleNackFailure(id, nack);
        }
    }
}
