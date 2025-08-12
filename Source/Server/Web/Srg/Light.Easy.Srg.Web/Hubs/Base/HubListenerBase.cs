namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

    public abstract class HubListenerBase<TStatisticsTracker, TStatistics> : Hub
        where TStatisticsTracker : StatisticsTrackerBase<TStatistics>
        where TStatistics : StatisticsBase
    {
        protected readonly IHubSender<TStatisticsTracker, TStatistics> Sender;
        protected readonly ILogger<HubListenerBase<TStatisticsTracker, TStatistics>> logger;

        public HubListenerBase(ILogger<HubListenerBase<TStatisticsTracker, TStatistics>> logger)
        {
            Sender = HubProvider.GetSender<TStatisticsTracker, TStatistics>(GetType());
            this.logger = logger;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void HandleDisconnectWithException(string connectionId, Exception exception)
        {
            var statisticsTracker = Sender.StatisticsTracker;

            if (
                    exception is OperationCanceledException ocex
                    && ocex.Message.StartsWith("Client hasn't sent a message/ping within the configured ClientTimeoutInterval")
               )
            {
                //Is it a ghost disconnect?
                var isKnownConnection = Sender.HasConnectionId(connectionId);
                
                if (isKnownConnection)
                {
                    statisticsTracker.TotalRealInactivityDisconnects.Increment();
                    this.logger.LogWarning($"REAL inactivity disconnect by {connectionId}");
                }
                else
                {
                    statisticsTracker.TotalGhostInactivityDisconnects.Increment();
                    this.logger.LogInformation($"Ghost inactivity disconnet by {connectionId}");                    
                }

                return;
            }

            statisticsTracker.TotalOtherDisconnectsWithException.Increment();
            this.logger.LogError(exception, $"{connectionId} Disconnect with exception occured");
        }

        public abstract Task ProcessMessageInner(IncomingMessage message);

        public async Task ProcessMessage(IncomingMessage message)
        {
            var communicationType = message.Type;

            var statisticsTracker = this.Sender.StatisticsTracker;

            statisticsTracker.Incoming.Increment(communicationType);
            statisticsTracker.TotalIncomingCount.Increment();
            statisticsTracker.TotalIncomingSize.Increment(message.Payload.Length);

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
                HandleDisconnectWithException(connId, exception);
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
            logger.LogInformation("In NackFalure");

            var windowId = Sender.GetWindowId(Context.ConnectionId);
            var communicationChainId = nack.CommunicationChainId;

            var id = new CommunicationIdentifier(windowId, communicationChainId);

            logger.LogInformation("Pre-send");
            Sender.HandleNackFailure(id, nack);
            logger.LogInformation("Post-send");
        }
    }
}
