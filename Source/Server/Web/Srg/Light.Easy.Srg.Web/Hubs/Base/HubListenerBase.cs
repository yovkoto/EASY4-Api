namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Microsoft.AspNetCore.SignalR;
    using System;
    using System.Threading.Tasks;

    public abstract class HubListenerBase : Hub
    {
        protected readonly IHubSender Sender;

        public HubListenerBase()
        {
            Sender = HubProvider.GetSender(GetType());
        }

        public override Task OnConnectedAsync()
        {
            var connId = Context.ConnectionId;

            Sender.OnConnect(connId);

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            var connId = Context.ConnectionId;

            Sender.OnDisconnect(connId);

            return base.OnDisconnectedAsync(exception);
        }

        public void Identify(string windowId)
        {
            Sender.Identify(windowId, this.Context.ConnectionId);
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
